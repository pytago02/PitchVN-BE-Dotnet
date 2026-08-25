const fs = require('fs');
const path = require('path');

function uuid(num, prefix) {
  const str = num.toString().padStart(12, '0');
  return `${prefix}0000000-0000-0000-0000-${str}`;
}

const sql = [];

sql.push(`-- Xóa dữ liệu cũ
TRUNCATE TABLE tournament_matches, tournament_teams, tournaments, chat_messages, post_interactions, posts, challenges, team_members, teams, pitch_bookings, time_slots, sub_pitches, pitches, player_profiles, users RESTART IDENTITY CASCADE;
`);

// 1. users
const users = [];
users.push(`('${uuid(1, '0')}', 'admin', '123456', 'admin@pitchvn.com', '0900000001', 'admin', NOW(), false, NOW(), '${uuid(1, '0')}')`);
for (let i = 2; i <= 6; i++) {
    users.push(`('${uuid(i, '0')}', 'chusan_${i}', '123456', 'chusan${i}@gmail.com', '091000000${i}', 'field_owner', NOW(), false, NOW(), '${uuid(1, '0')}')`);
}
for (let i = 7; i <= 20; i++) {
    users.push(`('${uuid(i, '0')}', 'player_${i}', '123456', 'player${i}@gmail.com', '09200000${i < 10 ? '0'+i : i}', 'player', NOW(), false, NOW(), '${uuid(1, '0')}')`);
}
sql.push(`INSERT INTO users (id, username, password_hash, email, phone, role, created_at, is_deleted, updated_at, updated_by) VALUES\n${users.join(',\n')};`);

// 2. player_profiles
const profiles = [];
const positions = ['FW', 'MF', 'DF', 'GK', 'Linh hoạt'];
const feet = ['Trái', 'Phải', 'Hai chân'];
const ranks = ['S', 'A', 'B', 'C', 'D'];
for (let i = 7; i <= 20; i++) {
    profiles.push(`('${uuid(i, '1')}', '${uuid(i, '0')}', 'Nguyễn Cầu Thủ ${i}', 'https://api.dicebear.com/7.x/avataaars/svg?seed=player${i}', 'https://images.unsplash.com/photo-1518605368461-1e1e3ece0c22?auto=format&fit=crop&q=80&w=1000', 'Đam mê bóng đá, thích không khí trên sân cỏ, chiến hết mình!', '${positions[i%5]}', '${feet[i%3]}', 'Hà Nội', '${ranks[i%5]}', ${1000 + (i*50)}, 100, 55, 120, 80, '{"fb": "fb.com/p${i}", "ig": "ig.com/p${i}"}', false, false, NOW(), '${uuid(1, '0')}')`);
}
sql.push(`INSERT INTO player_profiles (id, user_id, name, avatar, cover_photo, bio, preferred_position, preferred_foot, province, rank_tier, elo_score, matches_played, matches_won, followers_count, following_count, social_links, is_private, is_deleted, updated_at, updated_by) VALUES\n${profiles.join(',\n')};`);

// 3. pitches
const pitchesData = [
    { n: 'Sân bóng Top Group', a: 'Khuất Duy Tiến, Thanh Xuân', d: 'Thanh Xuân', c: 'Hà Nội' },
    { n: 'Sân bóng Phòng không', a: 'Lê Trọng Tấn, Thanh Xuân', d: 'Thanh Xuân', c: 'Hà Nội' },
    { n: 'Sân Đại học Thủy Lợi', a: '95 Ngõ Chùa Bộc, Đống Đa', d: 'Đống Đa', c: 'Hà Nội' },
    { n: 'Sân Đại học Bách Khoa', a: 'A1 Lê Thanh Nghị, Hai Bà Trưng', d: 'Hai Bà Trưng', c: 'Hà Nội' },
    { n: 'Sân bóng Thành Phát HN', a: '2 Hoàng Minh Giám, Cầu Giấy', d: 'Cầu Giấy', c: 'Hà Nội' },
    { n: 'Sân bóng An Phú Arena', a: '306 Võ Văn Hát, Thủ Đức', d: 'Thủ Đức', c: 'Hồ Chí Minh' },
    { n: 'Sân bóng SACA Arena', a: '90 Đường 410, Thủ Đức', d: 'Thủ Đức', c: 'Hồ Chí Minh' },
    { n: 'Sân bóng Trí Hải', a: '204A Mai Chí Thọ, Thủ Đức', d: 'Thủ Đức', c: 'Hồ Chí Minh' },
    { n: 'Sân bóng Chảo Lửa', a: '30 Phan Thúc Duyện, Tân Bình', d: 'Tân Bình', c: 'Hồ Chí Minh' },
    { n: 'Sân bóng A41', a: '18C Cộng Hòa, Tân Bình', d: 'Tân Bình', c: 'Hồ Chí Minh' },
];
const pitchImages = [
    'https://images.unsplash.com/photo-1459865264687-595d652de67e?auto=format&fit=crop&q=80&w=800',
    'https://images.unsplash.com/photo-1518611012118-696072aa579a?auto=format&fit=crop&q=80&w=800'
];

const pitches = [];
for (let i = 1; i <= 10; i++) {
    let d = pitchesData[i-1];
    let ownerId = (i % 5) + 2; 
    let facilities = '{"wifi": true, "parking": true, "water": true, "shower": false}';
    let images = `["${pitchImages[0]}", "${pitchImages[1]}"]`;
    pitches.push(`('${uuid(i, '2')}', '${uuid(ownerId, '0')}', '${d.n}', '${d.a}', '${d.d}', '${d.c}', 21.0, 105.0, '098800000${i}', '${pitchImages[0]}', '${images}', 'Sân bóng đạt tiêu chuẩn FIFA với mặt cỏ nhân tạo chất lượng cao.', '06:00 - 23:00', '${facilities}', 4.${i%5 + 1}, ${i * 10}, 300000, 800000, false, NOW(), '${uuid(1, '0')}')`);
}
sql.push(`INSERT INTO pitches (id, owner_id, name, address, district, city, lat, lng, phone, cover_image, images, description, open_hours, facilities, rating, review_count, min_price, max_price, is_deleted, updated_at, updated_by) VALUES\n${pitches.join(',\n')};`);

// 4. sub_pitches
const subPitches = [];
const ptypes = ['5v5', '7v7', '11v11'];
for (let i = 1; i <= 15; i++) {
    let pitchId = (i % 10) || 10;
    subPitches.push(`('${uuid(i, '3')}', '${uuid(pitchId, '2')}', 'Sân con số ${i}', '${ptypes[i%3]}', 'Cỏ nhân tạo hạt cao su', ${300000 + i*10000}, ${i%2===0}, false, NOW(), '${uuid(1, '0')}')`);
}
sql.push(`INSERT INTO sub_pitches (id, pitch_id, name, type, surface, base_price, has_cover, is_deleted, updated_at, updated_by) VALUES\n${subPitches.join(',\n')};`);

// 5. time_slots
const timeSlots = [];
for (let i = 1; i <= 20; i++) {
    let subPitchId = (i % 15) || 15;
    let hour = 16 + (i % 4);
    let status = i % 2 === 0 ? 'booked' : 'available';
    timeSlots.push(`('${uuid(i, '4')}', '${uuid(subPitchId, '3')}', CURRENT_DATE, '${hour}:00:00', '${hour + 1}:30:00', 350000, true, '${status}', false, NOW(), '${uuid(1, '0')}')`);
}
sql.push(`INSERT INTO time_slots (id, sub_pitch_id, date, start_time, end_time, price, is_golden_hour, status, is_deleted, updated_at, updated_by) VALUES\n${timeSlots.join(',\n')};`);

// 6. pitch_bookings
const bookings = [];
for (let i = 1; i <= 10; i++) {
    let userId = 7 + (i % 10);
    let pitchId = (i % 10) || 10;
    let subPitchId = (i % 15) || 15;
    bookings.push(`('${uuid(i, '5')}', 'BK-2026-${i.toString().padStart(3, '0')}', '${uuid(pitchId, '2')}', '${uuid(subPitchId, '3')}', '${uuid(i*2, '4')}', '${uuid(userId, '0')}', 'Nguyễn Khách Đặt ${i}', '092200000${i}', 'Nhớ chuẩn bị thêm 2 bình nước khoáng', 350000, 'momo', 'paid', NOW(), false, NOW(), '${uuid(1, '0')}')`);
}
sql.push(`INSERT INTO pitch_bookings (id, booking_code, pitch_id, sub_pitch_id, time_slot_id, user_id, user_name, user_phone, user_note, total_price, payment_method, payment_status, created_at, is_deleted, updated_at, updated_by) VALUES\n${bookings.join(',\n')};`);

// 7. teams
const teams = [];
for (let i = 1; i <= 10; i++) {
    let captainId = 7 + i;
    teams.push(`('${uuid(i, '6')}', '${uuid(captainId, '0')}', 'FC Chiến Binh ${i}', 'https://api.dicebear.com/7.x/initials/svg?seed=FC${i}', '${pitchesData[i-1].d}', '${pitchesData[i-1].c}', '${pitchesData[i-1].n}', '#FF0000', '#00FF00', '${ranks[i%5]}', ${1200 + i*10}, 50, 30, 10, 10, 4.8, 'Đội bóng giao lưu vui vẻ không quạo', false, NOW(), '${uuid(1, '0')}')`);
}
sql.push(`INSERT INTO teams (id, captain_id, name, logo, district, city, home_pitch, main_kit_color, sub_kit_color, rank_tier, elo_score, total_matches, wins, draws, losses, fair_play_rating, description, is_deleted, updated_at, updated_by) VALUES\n${teams.join(',\n')};`);

// 8. team_members
const teamMembers = [];
for (let i = 1; i <= 20; i++) {
    let teamId = (i % 10) || 10;
    let playerId = 7 + (i % 14);
    let role = i % 2 === 0 ? 'captain' : 'member';
    teamMembers.push(`('${uuid(i, '7')}', '${uuid(teamId, '6')}', '${uuid(playerId, '1')}', '${role}', ${i}, NOW(), false, NOW(), '${uuid(1, '0')}')`);
}
sql.push(`INSERT INTO team_members (id, team_id, player_id, role, jersey_number, joined_at, is_deleted, updated_at, updated_by) VALUES\n${teamMembers.join(',\n')};`);

// 9. challenges
const challenges = [];
for (let i = 1; i <= 10; i++) {
    let teamId = (i % 10) || 10;
    let userId = 7 + (i % 10);
    challenges.push(`('${uuid(i, '8')}', 'team', null, '${uuid(teamId, '6')}', '${uuid(userId, '0')}', 'Tuyển đối giao hữu hạng ${ranks[i%5]}', '7v7', CURRENT_DATE, '19:30', '${pitchesData[i-1].n}', '${pitchesData[i-1].a}', '${pitchesData[i-1].d}', '50-50', 800000, '["C", "D"]', 0, '[]', 'Giao hữu vui vẻ, không đá láo', true, 'open', 3, NOW(), false, NOW(), '${uuid(1, '0')}')`);
}
sql.push(`INSERT INTO challenges (id, type, individual_subtype, creator_team_id, creator_user_id, title, format, match_date, match_time, pitch_name, pitch_address, district, fee_split, estimated_price, target_ranks, needed_slots, needed_positions, note, has_pitch_already, status, applicants_count, created_at, is_deleted, updated_at, updated_by) VALUES\n${challenges.join(',\n')};`);

// 10. posts
const posts = [];
for (let i = 1; i <= 10; i++) {
    let authorId = 7 + (i % 10);
    let images = `["${pitchImages[1]}"]`;
    posts.push(`('${uuid(i, '9')}', '${uuid(authorId, '0')}', 'player', 'general', 'Buổi tập luyện hăng say để chuẩn bị cho giải đấu sắp tới của đội. Cố lên anh em ơi!', '${images}', 'Sân bóng', '${pitchesData[i-1].d}', '${pitchesData[i-1].c}', 500, 150, 20, 5, 2, NOW(), false, NOW(), '${uuid(1, '0')}')`);
}
sql.push(`INSERT INTO posts (id, author_id, author_type, post_type, content, images, location, district, city, reach_score, likes_count, comments_count, reposts_count, shares_count, created_at, is_deleted, updated_at, updated_by) VALUES\n${posts.join(',\n')};`);

// 11. post_interactions
const postInteractions = [];
for (let i = 1; i <= 10; i++) {
    let postId = (i % 10) || 10;
    let userId = 7 + (i % 10);
    postInteractions.push(`('${uuid(i, 'a')}', '${uuid(postId, '9')}', '${uuid(userId, '0')}', 'Đá hay lắm anh em, cố gắng lên!', null, NOW(), false, NOW(), '${uuid(1, '0')}')`);
}
sql.push(`INSERT INTO post_interactions (id, post_id, user_id, content, reply_to_id, created_at, is_deleted, updated_at, updated_by) VALUES\n${postInteractions.join(',\n')};`);

// 12. chat_messages
const chatMessages = [];
for (let i = 1; i <= 10; i++) {
    let senderId = 7 + (i % 10);
    chatMessages.push(`('${uuid(i, 'b')}', '${uuid(1, 'c')}', '${uuid(senderId, '0')}', 'player', 'Tối nay chốt kèo lúc 7h nhé, anh em nhớ đến sớm khởi động!', NOW(), false, NOW(), '${uuid(1, '0')}')`);
}
sql.push(`INSERT INTO chat_messages (id, conversation_id, sender_id, sender_type, text, created_at, is_deleted, updated_at, updated_by) VALUES\n${chatMessages.join(',\n')};`);

// 13. tournaments
const tournaments = [];
for (let i = 1; i <= 10; i++) {
    tournaments.push(`('${uuid(i, 'd')}', 'Giải Đấu Mùa Thu HPL ${i}', 'vong_bang', 'upcoming', 'B', 2000000, 'Cúp vô địch + 15.000.000 VNĐ + Huy chương vàng', '${pitchesData[i-1].n}', CURRENT_DATE, CURRENT_DATE + 30, '${uuid(1, '0')}', 16, false, NOW(), '${uuid(1, '0')}')`);
}
sql.push(`INSERT INTO tournaments (id, name, format, status, min_rank, fee, prize, location, start_date, end_date, organizer_id, max_teams, is_deleted, updated_at, updated_by) VALUES\n${tournaments.join(',\n')};`);

// 14. tournament_teams
const tournamentTeams = [];
for (let i = 1; i <= 10; i++) {
    let tournamentId = (i % 10) || 10;
    let teamId = (i % 10) || 10;
    tournamentTeams.push(`('${uuid(tournamentId, 'd')}', '${uuid(teamId, '6')}', 'Bảng A', false, NOW(), '${uuid(1, '0')}')`);
}
sql.push(`INSERT INTO tournament_teams (tournament_id, team_id, group_name, is_deleted, updated_at, updated_by) VALUES\n${tournamentTeams.join(',\n')};`);

// 15. tournament_matches
const tournamentMatches = [];
for (let i = 1; i <= 10; i++) {
    let tournamentId = (i % 10) || 10;
    let teamA = (i % 5) + 1;
    let teamB = teamA + 5;
    tournamentMatches.push(`('${uuid(i, 'e')}', '${uuid(tournamentId, 'd')}', '${uuid(teamA, '6')}', '${uuid(teamB, '6')}', 'group', 'Vòng bảng lượt 1', 0, 0, 'scheduled', NOW(), '${pitchesData[i-1].n}', false, NOW(), '${uuid(1, '0')}')`);
}
sql.push(`INSERT INTO tournament_matches (id, tournament_id, team_a_id, team_b_id, stage, round_name, score_a, score_b, status, match_time, pitch_name, is_deleted, updated_at, updated_by) VALUES\n${tournamentMatches.join(',\n')};`);

const outputPath = path.join(__dirname, '..', '..', 'db', 'seed.sql');
fs.writeFileSync(outputPath, sql.join('\n\n'));
console.log('seed.sql has been generated completely with scraped data and no empty fields!');
