-- Task 17: first migration. Player state only; static content lives in data/.
-- Progression values stored here as separate columns (never merged or derived):
--   character.character_level, character.jp, character.unspent_skill_points, character_skill.skill_level.
-- Companion Level and Companion Evolution Stage come with the companion table (task 18).

BEGIN;

CREATE TABLE account (
    id          BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email_hash  TEXT        NOT NULL UNIQUE,
    created_at  TIMESTAMPTZ NOT NULL DEFAULT now(),
    status      TEXT        NOT NULL DEFAULT 'active'
                CHECK (status IN ('active', 'suspended', 'banned', 'deleted'))
);

CREATE TABLE "character" (
    id                    BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    account_id            BIGINT      NOT NULL REFERENCES account(id),
    name                  TEXT        NOT NULL UNIQUE,
    race_id               TEXT        NOT NULL,
    class_id              TEXT        NOT NULL,
    character_level       INTEGER     NOT NULL DEFAULT 1 CHECK (character_level >= 1),
    character_xp          BIGINT      NOT NULL DEFAULT 0 CHECK (character_xp >= 0),
    jp                    INTEGER     NOT NULL DEFAULT 0 CHECK (jp >= 0),
    unspent_skill_points  INTEGER     NOT NULL DEFAULT 0 CHECK (unspent_skill_points >= 0),
    zone_id               TEXT        NOT NULL,
    pos_x                 REAL        NOT NULL DEFAULT 0,
    pos_y                 REAL        NOT NULL DEFAULT 0,
    pos_z                 REAL        NOT NULL DEFAULT 0,
    gold                  BIGINT      NOT NULL DEFAULT 0 CHECK (gold >= 0),
    created_at            TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX character_account_id_idx ON "character" (account_id);

CREATE TABLE character_skill (
    character_id  BIGINT  NOT NULL REFERENCES "character"(id) ON DELETE CASCADE,
    skill_id      TEXT    NOT NULL,
    skill_level   INTEGER NOT NULL DEFAULT 1 CHECK (skill_level >= 1),
    PRIMARY KEY (character_id, skill_id)
);

COMMIT;
