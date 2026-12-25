-- Thay đổi schema sau bản đầu tiên, cho các DB đã tạo trước đó: npm run db:update
-- Mọi câu lệnh phải chạy lại được nhiều lần. Nhớ cập nhật cả schema.sql.

CREATE TABLE IF NOT EXISTS user_follows (
    follower_id uuid NOT NULL,
    followed_id uuid NOT NULL,
    created_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_user_follows" PRIMARY KEY (follower_id, followed_id)
);

CREATE TABLE IF NOT EXISTS post_reposts (
    post_id uuid NOT NULL,
    user_id uuid NOT NULL,
    created_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_post_reposts" PRIMARY KEY (post_id, user_id)
);

ALTER TABLE posts ADD COLUMN IF NOT EXISTS quoted_post_id uuid;

ALTER TABLE posts ADD COLUMN IF NOT EXISTS visibility text DEFAULT 'public' NOT NULL;
