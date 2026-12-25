// Cập nhật schema cho DB đã có dữ liệu (chỉ thêm, không xoá gì): npm run db:update
const fs = require('fs');
const path = require('path');
const { Client } = require('pg');

const envFile = path.join(__dirname, '..', '.env');
if (fs.existsSync(envFile)) process.loadEnvFile(envFile);
const { DB_HOST, DB_PORT, DB_NAME, DB_USERNAME, DB_PASSWORD } = process.env;

async function main() {
  const client = new Client({ host: DB_HOST, port: Number(DB_PORT), database: DB_NAME, user: DB_USERNAME, password: DB_PASSWORD });
  await client.connect();
  try {
    await client.query(fs.readFileSync(path.join(__dirname, 'updates.sql'), 'utf8'));
    console.log(`Đã cập nhật schema của ${DB_NAME}.`);
  } finally {
    await client.end();
  }
}

main().catch((err) => {
  console.error('Cập nhật thất bại:', err.message);
  process.exit(1);
});
