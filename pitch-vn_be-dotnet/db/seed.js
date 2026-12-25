// Tạo bảng (nếu DB trống) và nạp dữ liệu mẫu cho môi trường dev: npm run db:seed
// Script không xoá gì: nếu DB đã có dữ liệu thì dừng lại.
const fs = require('fs');
const path = require('path');
const { Client } = require('pg');

const envFile = path.join(__dirname, '..', '.env');
if (fs.existsSync(envFile)) process.loadEnvFile(envFile);
const { DB_HOST, DB_PORT, DB_NAME, DB_USERNAME, DB_PASSWORD } = process.env;

// bcrypt của "123456", dùng chung cho mọi tài khoản mẫu
const PASSWORD_HASH = '$2a$11$kONINWbAl7CVX9T/fErulObrNar7cbVCwL77VUd9rOxkfKPdSg4Qy';

// UUID cố định: 2 ký tự đầu là loại bảng, phần cuối là số thứ tự
const uuid = (prefix, n) => `${prefix}000000-0000-4000-8000-${String(n).padStart(12, '0')}`;
const range = (n) => Array.from({ length: n }, (_, i) => i + 1);
const pick = (list, i) => list[i % list.length];

const now = new Date();
// Ngày/giờ lưu theo UTC vì API so sánh ngày và TimeOfDay theo UTC
const day = (offset, hour = 0, minute = 0) =>
  new Date(Date.UTC(now.getFullYear(), now.getMonth(), now.getDate() + offset, hour, minute));

const tables = [];
const add = (table, rows) => tables.push([table, rows]);

// ---------- Master data ----------
const master = {};
function addMaster(table, prefix, items) {
  master[table] = {};
  add(table, items.map(([code, name, extra], i) => {
    const id = uuid(prefix, i + 1);
    master[table][code] = id;
    return { id, code, name, sort_order: i + 1, is_active: true, created_at: now, updated_at: now, ...extra };
  }));
}

addMaster('position_groups', 'a0', [['GK', 'Thủ môn'], ['DF', 'Hậu vệ'], ['MF', 'Tiền vệ'], ['FW', 'Tiền đạo']]);
const group = (code) => ({ group_id: master.position_groups[code] });
addMaster('positions', 'a1', [
  ['GK', 'Thủ môn', group('GK')],
  ['CB', 'Trung vệ', group('DF')],
  ['LB', 'Hậu vệ trái', group('DF')],
  ['RB', 'Hậu vệ phải', group('DF')],
  ['CM', 'Tiền vệ trung tâm', group('MF')],
  ['CAM', 'Tiền vệ tấn công', group('MF')],
  ['LW', 'Tiền vệ cánh trái', group('MF')],
  ['RW', 'Tiền vệ cánh phải', group('MF')],
  ['FW', 'Tiền đạo', group('FW')],
]);
addMaster('foots', 'a2', [['left', 'Chân trái'], ['right', 'Chân phải'], ['both', 'Hai chân']]);
addMaster('ranks', 'a3', [['S', 'Hạng S'], ['A', 'Hạng A'], ['B', 'Hạng B'], ['C', 'Hạng C'], ['D', 'Hạng D']]);
addMaster('pitch_types', 'a4', [['5v5', 'Sân 5'], ['7v7', 'Sân 7'], ['11v11', 'Sân 11']]);
addMaster('facilities', 'a5', [
  ['wifi', 'Wifi'], ['parking', 'Bãi đỗ xe'], ['water', 'Nước uống'], ['shower', 'Phòng tắm'],
  ['changing_room', 'Phòng thay đồ'], ['canteen', 'Căng tin'],
]);
addMaster('payment_methods', 'a6', [['vietqr', 'VietQR'], ['momo', 'Ví MoMo'], ['vnpay', 'VNPay'], ['cash', 'Tiền mặt']]);
addMaster('challenge_types', 'a7', [['team', 'Đội tìm đối'], ['individual', 'Ghép người']]);
addMaster('challenge_individual_subtypes', 'a8', [
  ['team_needs_player', 'Đội cần người'], ['player_needs_team', 'Cầu thủ tìm đội'],
]);
addMaster('challenge_formats', 'a9', [['5v5', 'Sân 5'], ['7v7', 'Sân 7'], ['11v11', 'Sân 11']]);
addMaster('challenge_fee_splits', 'aa', [['50-50', 'Chia đôi'], ['60-40', 'Chia 60-40'], ['loser-pays', 'Đội thua trả']]);
addMaster('post_types', 'ab', [['general', 'Bài viết'], ['find_opponent', 'Tìm đối'], ['find_player', 'Tìm cầu thủ'], ['review', 'Đánh giá sân']]);
addMaster('tournament_formats', 'ac', [
  ['vong_bang', 'Vòng bảng'], ['loai_truc_tiep', 'Loại trực tiếp'], ['ket_hop', 'Vòng bảng + loại trực tiếp'],
]);

// ---------- Dữ liệu mẫu ----------
const ADMIN = uuid('00', 1);
const audit = { is_deleted: false, updated_at: now, updated_by: ADMIN };
const userId = (n) => uuid('00', n);
const RANKS = ['S', 'A', 'B', 'C', 'D'];
const IMAGES = [
  'https://images.unsplash.com/photo-1459865264687-595d652de67e?auto=format&fit=crop&q=80&w=800',
  'https://images.unsplash.com/photo-1574629810360-7efbbe195018?auto=format&fit=crop&q=80&w=800',
];

// 1: admin, 2-6: chủ sân, 7-20: cầu thủ
add('users', range(20).map((i) => {
  const [username, email, role] = i === 1
    ? ['admin', 'admin@example.com', 'admin']
    : i <= 6 ? [`chusan_${i}`, `chusan${i}@example.com`, 'field_owner']
      : [`player_${i}`, `player${i}@example.com`, 'player'];
  return { id: userId(i), username, password_hash: PASSWORD_HASH, email, phone: `09000000${String(i).padStart(2, '0')}`, role, created_at: day(-30), ...audit };
}));

const players = range(14).map((i) => i + 6);
const NAMES = [
  'Nguyễn Minh Quân', 'Trần Đức Anh', 'Lê Hoàng Long', 'Phạm Tuấn Kiệt', 'Hoàng Gia Bảo', 'Vũ Quốc Huy', 'Đặng Thành Nam',
  'Bùi Văn Hậu', 'Đỗ Hải Đăng', 'Ngô Nhật Minh', 'Dương Khánh Duy', 'Phan Trọng Nghĩa', 'Lý Anh Tú', 'Hồ Việt Cường',
];
const profileId = (user) => uuid('01', user);
const positionCodes = Object.keys(master.positions);
add('player_profiles', players.map((u, i) => ({
  id: profileId(u), user_id: userId(u), name: NAMES[i],
  avatar: `https://api.dicebear.com/7.x/avataaars/svg?seed=player${u}`, cover_photo: IMAGES[1],
  bio: 'Đam mê bóng đá phong trào, sẵn sàng giao lưu mỗi cuối tuần.',
  foot_id: master.foots[pick(['right', 'left', 'both'], i)], rank_id: master.ranks[pick(RANKS, i)],
  province_id: i % 2 ? '79' : '1', district_id: i % 2 ? '769' : '9', ward_id: null,
  elo_score: 1800 - (i % 5) * 150, matches_played: 20 + i, matches_won: 8 + (i % 9),
  followers_count: 10 * i, following_count: 5 * i,
  social_links: JSON.stringify({ facebook: '', instagram: '', zalo: '' }), is_private: false, ...audit,
})));
add('player_positions', players.flatMap((u, i) => [
  { player_profile_id: profileId(u), position_id: master.positions[pick(positionCodes, i)] },
  { player_profile_id: profileId(u), position_id: master.positions[pick(positionCodes, i + 4)] },
]));

const PITCHES = [
  ['Sân bóng Top Group', 'Khuất Duy Tiến, Thanh Xuân', 'Thanh Xuân', 'Hà Nội', 20.9985, 105.7985],
  ['Sân bóng Phòng không', 'Lê Trọng Tấn, Thanh Xuân', 'Thanh Xuân', 'Hà Nội', 20.9935, 105.8300],
  ['Sân Đại học Thủy Lợi', '95 Ngõ Chùa Bộc, Đống Đa', 'Đống Đa', 'Hà Nội', 21.0075, 105.8245],
  ['Sân Đại học Bách Khoa', 'Lê Thanh Nghị, Hai Bà Trưng', 'Hai Bà Trưng', 'Hà Nội', 21.0030, 105.8455],
  ['Sân bóng Thành Phát', '2 Hoàng Minh Giám, Cầu Giấy', 'Cầu Giấy', 'Hà Nội', 21.0055, 105.7995],
  ['Sân bóng An Phú Arena', '306 Võ Văn Hát, Thủ Đức', 'Thủ Đức', 'Hồ Chí Minh', 10.8080, 106.8130],
  ['Sân bóng SACA Arena', '90 Đường 410, Thủ Đức', 'Thủ Đức', 'Hồ Chí Minh', 10.8410, 106.7890],
  ['Sân bóng Trí Hải', '204A Mai Chí Thọ, Thủ Đức', 'Thủ Đức', 'Hồ Chí Minh', 10.7930, 106.7480],
  ['Sân bóng Chảo Lửa', '30 Phan Thúc Duyện, Tân Bình', 'Tân Bình', 'Hồ Chí Minh', 10.8040, 106.6620],
  ['Sân bóng A41', '18C Cộng Hòa, Tân Bình', 'Tân Bình', 'Hồ Chí Minh', 10.8010, 106.6570],
];
const pitchId = (n) => uuid('02', n);
const facilityIds = Object.values(master.facilities);
add('pitches', PITCHES.map(([name, address, district, city, lat, lng], i) => ({
  id: pitchId(i + 1), owner_id: userId((i % 5) + 2), name, address, district, city, lat, lng,
  phone: `09110000${String(i + 1).padStart(2, '0')}`, cover_image: IMAGES[0], images: JSON.stringify(IMAGES),
  description: 'Sân cỏ nhân tạo, hệ thống đèn chiếu sáng tốt, phù hợp giao lưu buổi tối.', open_hours: '06:00 - 22:00',
  facilities: JSON.stringify(facilityIds.slice(0, 3 + (i % 4))),
  rating: 4 + (i % 10) / 10, review_count: 12 + i * 3, min_price: 300000, max_price: 700000, ...audit,
})));

// Mỗi sân có 2 sân con
const subPitchId = (n) => uuid('03', n);
const subPitches = range(20).map((i) => ({
  id: subPitchId(i), pitch_id: pitchId(Math.ceil(i / 2)), name: `Sân số ${i % 2 ? 1 : 2}`,
  pitch_type_id: master.pitch_types[pick(['5v5', '7v7', '11v11'], i)], surface: 'Cỏ nhân tạo',
  base_price: 300000 + (i % 3) * 100000, has_cover: i % 4 === 0, ...audit,
}));
add('sub_pitches', subPitches);

// 7 ngày tới, mỗi sân con 4 khung giờ; khung đầu của 10 sân con đầu đã được đặt
const slots = [];
const bookings = [];
subPitches.forEach((sub, s) => {
  for (let d = 0; d < 7; d++) {
    [6, 16, 18, 20].forEach((hour, h) => {
      const golden = hour >= 18;
      const booked = d === 1 && h === 0 && s < 10;
      const slot = {
        id: uuid('04', slots.length + 1), sub_pitch_id: sub.id, date: day(d),
        start_time: day(d, hour), end_time: day(d, hour + 1, 30),
        price: sub.base_price + (golden ? 100000 : 0), is_golden_hour: golden, status: booked ? 'booked' : 'available', ...audit,
      };
      slots.push(slot);
      if (booked) {
        const n = bookings.length;
        const method = pick(['vietqr', 'momo', 'vnpay', 'cash'], n);
        bookings.push({
          id: uuid('05', n + 1), booking_code: `BK-${String(n + 1).padStart(5, '0')}`, pitch_id: sub.pitch_id,
          sub_pitch_id: sub.id, time_slot_id: slot.id, user_id: userId(players[n]), user_name: NAMES[n],
          user_phone: `09000000${String(players[n]).padStart(2, '0')}`, user_note: 'Cho mình mượn thêm bóng.',
          total_price: slot.price, payment_method_id: master.payment_methods[method],
          payment_status: method === 'cash' ? 'pending' : 'paid', created_at: now, ...audit,
        });
      }
    });
  }
});
add('time_slots', slots);
add('pitch_bookings', bookings);

const teamId = (n) => uuid('06', n);
add('teams', range(10).map((i) => ({
  id: teamId(i), captain_id: userId(players[i - 1]), name: `FC Chiến Binh ${i}`,
  logo: `https://api.dicebear.com/7.x/initials/svg?seed=FC${i}`, district: PITCHES[i - 1][2], city: PITCHES[i - 1][3],
  home_pitch: PITCHES[i - 1][0], main_kit_color: pick(['#d32f2f', '#1976d2', '#388e3c'], i), sub_kit_color: '#ffffff',
  rank_id: master.ranks[pick(RANKS, i)], elo_score: 1800 - (i % 5) * 150, total_matches: 20, wins: 10, draws: 4, losses: 6,
  fair_play_rating: 4.5, description: 'Đội bóng phong trào, đá đẹp và fair-play.', ...audit,
})));
// Mỗi đội có đội trưởng và 2 thành viên
add('team_members', range(10).flatMap((t) => [0, 1, 2].map((k) => ({
  id: uuid('07', (t - 1) * 3 + k + 1), team_id: teamId(t), player_id: profileId(pick(players, t - 1 + k * 4)),
  role: k === 0 ? 'captain' : 'member', jersey_number: 7 + k, joined_at: day(-20), ...audit,
}))));

const challengeId = (n) => uuid('08', n);
add('challenges', range(10).map((i) => {
  const individual = i > 6;
  return {
    id: challengeId(i), challenge_type_id: master.challenge_types[individual ? 'individual' : 'team'],
    challenge_individual_subtype_id: individual ? master.challenge_individual_subtypes.team_needs_player : null,
    creator_team_id: teamId(i), creator_user_id: userId(players[i - 1]),
    title: individual ? 'Cần thêm người đá tối cuối tuần' : `Tìm đối giao hữu hạng ${pick(RANKS, i)}`,
    challenge_format_id: master.challenge_formats[pick(['5v5', '7v7'], i)], match_date: day(i % 7 + 1),
    match_time: '19:30 - 21:00', pitch_id: pitchId(i), district: PITCHES[i - 1][2],
    challenge_fee_split_id: master.challenge_fee_splits[pick(['50-50', '60-40', 'loser-pays'], i)],
    estimated_price: 400000, needed_slots: individual ? 2 : null, note: 'Đá vui vẻ, đúng giờ.', has_pitch_already: true,
    status: 'open', applicants_count: 0, created_at: now, ...audit,
  };
}));
add('challenge_target_ranks', range(10).map((i) => ({ challenge_id: challengeId(i), rank_id: master.ranks[pick(RANKS, i)] })));
add('challenge_needed_positions', [7, 8, 9, 10].map((i) => ({
  challenge_id: challengeId(i), position_id: master.positions[pick(positionCodes, i)],
})));

const postId = (n) => uuid('09', n);
add('posts', range(10).map((i) => ({
  id: postId(i), author_id: userId(players[i - 1]), author_type: 'player',
  post_type_id: master.post_types[pick(['general', 'find_opponent', 'find_player', 'review'], i)],
  content: pick(['Buổi tập hôm nay quá chất lượng, cảm ơn anh em!', 'Cuối tuần này đội nào giao lưu không?', 'Sân đẹp, đèn sáng, sẽ quay lại.'], i),
  images: JSON.stringify([pick(IMAGES, i)]), location: PITCHES[i - 1][0], district: PITCHES[i - 1][2], city: PITCHES[i - 1][3],
  reach_score: 50 + i, likes_count: 2, comments_count: 1, reposts_count: 0, shares_count: 0, created_at: day(-i), ...audit,
})));
add('post_interactions', range(10).map((i) => ({
  id: uuid('0a', i), post_id: postId(i), user_id: userId(pick(players, i)), content: 'Đá hay lắm anh em!',
  reply_to_id: null, created_at: now, ...audit,
})));
add('post_likes', range(10).flatMap((i) => [0, 1].map((k) => ({
  id: uuid('0b', (i - 1) * 2 + k + 1), post_id: postId(i), user_id: userId(pick(players, i + k)), created_at: now,
}))));
add('chat_messages', range(10).map((i) => ({
  id: uuid('0c', i), conversation_id: uuid('0d', Math.ceil(i / 5)), sender_id: userId(players[i % 2]), sender_type: 'player',
  text: pick(['Tối nay 7h nhé anh em.', 'Ok, mình tới sớm khởi động.', 'Nhớ mang áo đấu nhé!'], i),
  created_at: new Date(now.getTime() - (10 - i) * 60000), ...audit,
})));

const tournamentId = (n) => uuid('0e', n);
const TOURNAMENTS = [
  ['Giải Phong Trào Hà Nội Mở Rộng', 'upcoming', 'vong_bang', 14],
  ['Cúp Mùa Đông Thủ Đức', 'ongoing', 'ket_hop', -3],
  ['Giải Sinh Viên Bách Khoa', 'completed', 'vong_bang', -40],
];
add('tournaments', TOURNAMENTS.map(([name, status, format, start], i) => ({
  id: tournamentId(i + 1), name, tournament_format_id: master.tournament_formats[format], status, min_rank: 'C', fee: 2000000,
  prize: 'Cúp vô địch + 15.000.000đ', location: PITCHES[i * 3][0], start_date: day(start), end_date: day(start + 14),
  organizer_id: ADMIN, max_teams: 8, ...audit,
})));
add('tournament_teams', [1, 2, 3].flatMap((t) => [1, 2, 3, 4].map((team) => ({
  tournament_id: tournamentId(t), team_id: teamId(team), group_name: team <= 2 ? 'Bảng A' : 'Bảng B', ...audit,
}))));
add('tournament_matches', [1, 2, 3].flatMap((t) => [[1, 2], [3, 4]].map(([a, b], k) => {
  const finished = t === 3 || (t === 2 && k === 0);
  return {
    id: uuid('0f', (t - 1) * 2 + k + 1), tournament_id: tournamentId(t), team_a_id: teamId(a), team_b_id: teamId(b),
    stage: 'group', round_name: 'Vòng bảng lượt 1', score_a: finished ? 2 : 0, score_b: finished ? 1 : 0,
    status: finished ? 'finished' : 'scheduled', match_time: day(TOURNAMENTS[t - 1][3] + (finished ? 0 : 5), 19), pitch_name: PITCHES[(t - 1) * 3][0], ...audit,
  };
})));

async function insert(client, table, rows) {
  const columns = Object.keys(rows[0]);
  const params = [];
  const values = rows.map((row) => `(${columns.map((c) => `$${params.push(row[c])}`).join(', ')})`);
  await client.query(`INSERT INTO ${table} (${columns.join(', ')}) VALUES ${values.join(', ')}`, params);
}

async function main() {
  if (!['localhost', '127.0.0.1', '::1'].includes(DB_HOST)) {
    throw new Error(`Chỉ seed DB local, DB_HOST hiện là "${DB_HOST}".`);
  }
  const client = new Client({ host: DB_HOST, port: Number(DB_PORT), database: DB_NAME, user: DB_USERNAME, password: DB_PASSWORD });
  await client.connect();
  try {
    await client.query('BEGIN');
    const { rows: [{ exists }] } = await client.query("SELECT to_regclass('public.users') IS NOT NULL AS exists");
    if (!exists) {
      await client.query(fs.readFileSync(path.join(__dirname, 'schema.sql'), 'utf8'));
      console.log('Đã tạo schema.');
    }
    for (const [table] of tables) {
      const { rowCount } = await client.query(`SELECT 1 FROM ${table} LIMIT 1`);
      if (rowCount) throw new Error(`Bảng ${table} đã có dữ liệu, dừng lại và không thay đổi gì.`);
    }
    for (const [table, rows] of tables) {
      await insert(client, table, rows);
      console.log(`${table}: ${rows.length}`);
    }
    await client.query('COMMIT');
    console.log(`Đã seed xong database ${DB_NAME}.`);
  } catch (err) {
    await client.query('ROLLBACK').catch(() => {});
    throw err;
  } finally {
    await client.end();
  }
}

main().catch((err) => {
  console.error('Seed thất bại:', err.message);
  process.exit(1);
});
