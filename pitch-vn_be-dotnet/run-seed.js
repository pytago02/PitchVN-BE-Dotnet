const { Client } = require('pg');
const fs = require('fs');
const path = require('path');

const client = new Client({
  host: 'localhost',
  port: 5432,
  database: 'pitchVN_db_v1',
  user: 'postgres',
  password: '000000'
});

async function runSeed() {
  try {
    await client.connect();
    console.log('Connected to PostgreSQL database');
    
    // First, let's also ensure the database schema exists if init.sql hasn't been run yet
    const initSqlPath = path.join(__dirname, '..', '..', 'db', 'init.sql');
    if (fs.existsSync(initSqlPath)) {
       const initSql = fs.readFileSync(initSqlPath, 'utf8');
       try {
           // This might throw if tables already exist, which is fine
           await client.query(initSql);
           console.log('init.sql executed (or partially skipped if tables exist)');
       } catch (err) {
           console.log('Skipping init.sql schema creation, tables probably already exist.');
       }
    }

    const seedSqlPath = path.join(__dirname, '..', '..', 'db', 'seed.sql');
    const seedSql = fs.readFileSync(seedSqlPath, 'utf8');
    
    await client.query(seedSql);
    console.log('Data successfully inserted into the database!');
  } catch (err) {
    console.error('Error executing seed.sql:', err.message);
  } finally {
    await client.end();
  }
}

runSeed();
