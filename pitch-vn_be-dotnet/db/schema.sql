-- Schema khớp với Data/AppDbContext.cs (sinh từ EF Core GenerateCreateScript).
-- Khi đổi Model, nhớ cập nhật file này.

CREATE TYPE user_role AS ENUM ('admin', 'field_owner', 'player');

CREATE TABLE challenge_fee_splits (
    id uuid NOT NULL,
    code text NOT NULL,
    name text NOT NULL,
    description text,
    sort_order integer NOT NULL,
    is_active boolean NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_challenge_fee_splits" PRIMARY KEY (id)
);


CREATE TABLE challenge_formats (
    id uuid NOT NULL,
    code text NOT NULL,
    name text NOT NULL,
    description text,
    sort_order integer NOT NULL,
    is_active boolean NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_challenge_formats" PRIMARY KEY (id)
);


CREATE TABLE challenge_individual_subtypes (
    id uuid NOT NULL,
    code text NOT NULL,
    name text NOT NULL,
    description text,
    sort_order integer NOT NULL,
    is_active boolean NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_challenge_individual_subtypes" PRIMARY KEY (id)
);


CREATE TABLE challenge_needed_positions (
    challenge_id uuid NOT NULL,
    position_id uuid NOT NULL,
    CONSTRAINT "PK_challenge_needed_positions" PRIMARY KEY (challenge_id, position_id)
);


CREATE TABLE challenge_target_ranks (
    challenge_id uuid NOT NULL,
    rank_id uuid NOT NULL,
    CONSTRAINT "PK_challenge_target_ranks" PRIMARY KEY (challenge_id, rank_id)
);


CREATE TABLE challenge_types (
    id uuid NOT NULL,
    code text NOT NULL,
    name text NOT NULL,
    description text,
    sort_order integer NOT NULL,
    is_active boolean NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_challenge_types" PRIMARY KEY (id)
);


CREATE TABLE chat_messages (
    id uuid NOT NULL,
    conversation_id uuid,
    sender_id uuid,
    sender_type text,
    text text,
    created_at timestamp with time zone,
    is_deleted boolean,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_chat_messages" PRIMARY KEY (id)
);


CREATE TABLE facilities (
    id uuid NOT NULL,
    code text NOT NULL,
    name text NOT NULL,
    description text,
    sort_order integer NOT NULL,
    is_active boolean NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_facilities" PRIMARY KEY (id)
);


CREATE TABLE foots (
    id uuid NOT NULL,
    code text NOT NULL,
    name text NOT NULL,
    description text,
    sort_order integer NOT NULL,
    is_active boolean NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_foots" PRIMARY KEY (id)
);


CREATE TABLE payment_methods (
    id uuid NOT NULL,
    code text NOT NULL,
    name text NOT NULL,
    description text,
    sort_order integer NOT NULL,
    is_active boolean NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_payment_methods" PRIMARY KEY (id)
);


CREATE TABLE pitch_bookings (
    id uuid NOT NULL,
    booking_code text,
    pitch_id uuid,
    sub_pitch_id uuid,
    time_slot_id uuid,
    user_id uuid,
    user_name text,
    user_phone text,
    user_note text,
    total_price integer,
    payment_method_id uuid,
    payment_status text,
    created_at timestamp with time zone,
    is_deleted boolean,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_pitch_bookings" PRIMARY KEY (id)
);


CREATE TABLE pitch_types (
    id uuid NOT NULL,
    code text NOT NULL,
    name text NOT NULL,
    description text,
    sort_order integer NOT NULL,
    is_active boolean NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_pitch_types" PRIMARY KEY (id)
);


CREATE TABLE pitches (
    id uuid NOT NULL,
    owner_id uuid,
    name text,
    address text,
    district text,
    city text,
    lat double precision,
    lng double precision,
    phone text,
    cover_image text,
    images text,
    description text,
    open_hours text,
    facilities jsonb NOT NULL,
    rating double precision,
    review_count integer,
    min_price integer,
    max_price integer,
    is_deleted boolean,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_pitches" PRIMARY KEY (id)
);


CREATE TABLE player_positions (
    player_profile_id uuid NOT NULL,
    position_id uuid NOT NULL,
    CONSTRAINT "PK_player_positions" PRIMARY KEY (player_profile_id, position_id)
);


CREATE TABLE player_profiles (
    id uuid NOT NULL,
    user_id uuid,
    name text,
    avatar text,
    cover_photo text,
    bio text,
    foot_id uuid,
    rank_id uuid,
    province_id text,
    district_id text,
    ward_id text,
    elo_score integer,
    matches_played integer,
    matches_won integer,
    followers_count integer,
    following_count integer,
    social_links jsonb,
    is_private boolean,
    is_deleted boolean,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_player_profiles" PRIMARY KEY (id)
);


CREATE TABLE position_groups (
    id uuid NOT NULL,
    code text NOT NULL,
    name text NOT NULL,
    description text,
    sort_order integer NOT NULL,
    is_active boolean NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_position_groups" PRIMARY KEY (id)
);


CREATE TABLE positions (
    id uuid NOT NULL,
    group_id uuid NOT NULL,
    code text NOT NULL,
    name text NOT NULL,
    description text,
    sort_order integer NOT NULL,
    is_active boolean NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_positions" PRIMARY KEY (id)
);


CREATE TABLE post_interactions (
    id uuid NOT NULL,
    post_id uuid,
    user_id uuid,
    content text,
    reply_to_id uuid,
    created_at timestamp with time zone,
    is_deleted boolean,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_post_interactions" PRIMARY KEY (id)
);


CREATE TABLE post_likes (
    id uuid NOT NULL,
    post_id uuid NOT NULL,
    user_id uuid NOT NULL,
    created_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_post_likes" PRIMARY KEY (id)
);


CREATE TABLE post_types (
    id uuid NOT NULL,
    code text NOT NULL,
    name text NOT NULL,
    description text,
    sort_order integer NOT NULL,
    is_active boolean NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_post_types" PRIMARY KEY (id)
);


CREATE TABLE posts (
    id uuid NOT NULL,
    author_id uuid,
    author_type text,
    post_type_id uuid,
    content text,
    images text,
    location text,
    district text,
    city text,
    reach_score double precision,
    likes_count integer,
    comments_count integer,
    reposts_count integer,
    shares_count integer,
    created_at timestamp with time zone,
    is_deleted boolean,
    updated_at timestamp with time zone,
    updated_by uuid,
    quoted_post_id uuid,
    visibility text DEFAULT 'public' NOT NULL,
    CONSTRAINT "PK_posts" PRIMARY KEY (id)
);


CREATE TABLE ranks (
    id uuid NOT NULL,
    code text NOT NULL,
    name text NOT NULL,
    description text,
    sort_order integer NOT NULL,
    is_active boolean NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_ranks" PRIMARY KEY (id)
);


CREATE TABLE sub_pitches (
    id uuid NOT NULL,
    pitch_id uuid,
    name text,
    pitch_type_id uuid NOT NULL,
    surface text,
    base_price integer,
    has_cover boolean,
    is_deleted boolean,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_sub_pitches" PRIMARY KEY (id)
);


CREATE TABLE team_members (
    id uuid NOT NULL,
    team_id uuid,
    player_id uuid,
    role text,
    jersey_number integer,
    joined_at timestamp with time zone,
    is_deleted boolean,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_team_members" PRIMARY KEY (id)
);


CREATE TABLE teams (
    id uuid NOT NULL,
    captain_id uuid,
    name text,
    logo text,
    district text,
    city text,
    home_pitch text,
    main_kit_color text,
    sub_kit_color text,
    rank_id uuid,
    elo_score integer,
    total_matches integer,
    wins integer,
    draws integer,
    losses integer,
    fair_play_rating double precision,
    description text,
    is_deleted boolean,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_teams" PRIMARY KEY (id)
);


CREATE TABLE time_slots (
    id uuid NOT NULL,
    sub_pitch_id uuid,
    date timestamp with time zone,
    start_time timestamp with time zone,
    end_time timestamp with time zone,
    price integer,
    is_golden_hour boolean,
    status text,
    is_deleted boolean,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_time_slots" PRIMARY KEY (id)
);


CREATE TABLE tournament_formats (
    id uuid NOT NULL,
    code text NOT NULL,
    name text NOT NULL,
    description text,
    sort_order integer NOT NULL,
    is_active boolean NOT NULL,
    created_at timestamp with time zone NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_tournament_formats" PRIMARY KEY (id)
);


CREATE TABLE tournament_matches (
    id uuid NOT NULL,
    tournament_id uuid,
    team_a_id uuid,
    team_b_id uuid,
    stage text,
    round_name text,
    score_a integer,
    score_b integer,
    status text,
    match_time timestamp with time zone,
    pitch_name text,
    is_deleted boolean,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_tournament_matches" PRIMARY KEY (id)
);


CREATE TABLE tournament_teams (
    tournament_id uuid NOT NULL,
    team_id uuid NOT NULL,
    group_name text,
    is_deleted boolean,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_tournament_teams" PRIMARY KEY (tournament_id, team_id)
);


CREATE TABLE tournaments (
    id uuid NOT NULL,
    name text,
    tournament_format_id uuid,
    status text,
    min_rank text,
    fee integer,
    prize text,
    location text,
    start_date timestamp with time zone,
    end_date timestamp with time zone,
    organizer_id uuid,
    max_teams integer,
    is_deleted boolean,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_tournaments" PRIMARY KEY (id)
);


CREATE TABLE post_reposts (
    post_id uuid NOT NULL,
    user_id uuid NOT NULL,
    created_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_post_reposts" PRIMARY KEY (post_id, user_id)
);


CREATE TABLE user_follows (
    follower_id uuid NOT NULL,
    followed_id uuid NOT NULL,
    created_at timestamp with time zone NOT NULL,
    CONSTRAINT "PK_user_follows" PRIMARY KEY (follower_id, followed_id)
);


CREATE TABLE users (
    id uuid NOT NULL,
    username text,
    password_hash text,
    email text,
    phone text,
    role user_role,
    created_at timestamp with time zone,
    is_deleted boolean,
    updated_at timestamp with time zone,
    updated_by uuid,
    facebook_id text,
    CONSTRAINT "PK_users" PRIMARY KEY (id)
);


CREATE TABLE challenges (
    id uuid NOT NULL,
    challenge_type_id uuid NOT NULL,
    challenge_individual_subtype_id uuid,
    creator_team_id uuid,
    creator_user_id uuid,
    title text,
    challenge_format_id uuid NOT NULL,
    match_date timestamp with time zone,
    match_time text,
    pitch_id uuid,
    district text,
    challenge_fee_split_id uuid,
    estimated_price integer,
    needed_slots integer,
    note text,
    has_pitch_already boolean,
    status text,
    applicants_count integer,
    created_at timestamp with time zone,
    is_deleted boolean,
    updated_at timestamp with time zone,
    updated_by uuid,
    CONSTRAINT "PK_challenges" PRIMARY KEY (id),
    CONSTRAINT "FK_challenges_pitches_pitch_id" FOREIGN KEY (pitch_id) REFERENCES pitches (id) ON DELETE SET NULL
);


CREATE INDEX "IX_challenges_pitch_id" ON challenges (pitch_id);


CREATE UNIQUE INDEX "IX_post_likes_post_id_user_id" ON post_likes (post_id, user_id);


