-- Task 18: companion, item, currency, taming and audit tables (design section 5.2).
-- Companion Level (companion.companion_level) and Companion Evolution Stage
-- (companion.evolution_stage) are separate stored columns; neither derives the other.

BEGIN;

-- Auth (task 19) stores a PBKDF2 string: "pbkdf2-sha256$iterations$saltB64$hashB64".
ALTER TABLE account ADD COLUMN password_hash TEXT NOT NULL;

CREATE TABLE companion (
    id                  BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    account_id          BIGINT      NOT NULL REFERENCES account(id),
    owner_character_id  BIGINT      REFERENCES "character"(id) ON DELETE SET NULL,
    species_id          TEXT        NOT NULL,
    nickname            TEXT,
    companion_level     INTEGER     NOT NULL DEFAULT 1 CHECK (companion_level >= 1),
    companion_xp        BIGINT      NOT NULL DEFAULT 0 CHECK (companion_xp >= 0),
    banked_xp           BIGINT      NOT NULL DEFAULT 0 CHECK (banked_xp >= 0),
    evolution_stage     SMALLINT    NOT NULL DEFAULT 1 CHECK (evolution_stage BETWEEN 1 AND 3),
    state               TEXT        NOT NULL DEFAULT 'roster'
                        CHECK (state IN ('roster', 'loadout', 'summoned')),
    tamed_at            TIMESTAMPTZ NOT NULL DEFAULT now(),
    tamed_zone_id       TEXT        NOT NULL
);

CREATE INDEX companion_account_id_idx ON companion (account_id);
CREATE INDEX companion_owner_character_id_idx ON companion (owner_character_id);
-- At most one summoned companion per character (approved rule: one summoned companion in combat).
CREATE UNIQUE INDEX companion_one_summoned_idx ON companion (owner_character_id) WHERE state = 'summoned';

CREATE TABLE companion_skill (
    companion_id  BIGINT  NOT NULL REFERENCES companion(id) ON DELETE CASCADE,
    skill_id      TEXT    NOT NULL,
    skill_level   INTEGER NOT NULL DEFAULT 1 CHECK (skill_level >= 1),
    PRIMARY KEY (companion_id, skill_id)
);

-- Slot unlock against evolution_stage is enforced by server rules, not here.
CREATE TABLE companion_passive_slot (
    companion_id  BIGINT   NOT NULL REFERENCES companion(id) ON DELETE CASCADE,
    slot_index    SMALLINT NOT NULL CHECK (slot_index >= 0),
    passive_id    TEXT,
    passive_rank  SMALLINT NOT NULL DEFAULT 0 CHECK (passive_rank >= 0),
    unlocked      BOOLEAN  NOT NULL DEFAULT false,
    PRIMARY KEY (companion_id, slot_index),
    CHECK (passive_id IS NULL OR unlocked)
);

-- Every item instance has a unique ID; a repeated uid means duplication.
CREATE TABLE item_instance (
    uid                 UUID        PRIMARY KEY DEFAULT gen_random_uuid(),
    item_id             TEXT        NOT NULL,
    owner_character_id  BIGINT      NOT NULL REFERENCES "character"(id),
    location            TEXT        NOT NULL CHECK (location IN ('bag', 'equipped', 'bank', 'mail')),
    slot_index          INTEGER     CHECK (slot_index >= 0),
    enhancement         SMALLINT    NOT NULL DEFAULT 0 CHECK (enhancement >= 0),
    bound               BOOLEAN     NOT NULL DEFAULT false,
    created_reason      TEXT        NOT NULL,
    created_at          TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX item_instance_owner_idx ON item_instance (owner_character_id, location);

-- One row per gold change, with a reason code.
CREATE TABLE currency_ledger (
    id             BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    character_id   BIGINT      NOT NULL REFERENCES "character"(id),
    delta          BIGINT      NOT NULL CHECK (delta <> 0),
    balance_after  BIGINT      NOT NULL CHECK (balance_after >= 0),
    reason_code    TEXT        NOT NULL CHECK (reason_code <> ''),
    ref_id         TEXT,
    created_at     TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX currency_ledger_character_idx ON currency_ledger (character_id, created_at);

CREATE TABLE taming_log (
    id            BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    character_id  BIGINT      NOT NULL REFERENCES "character"(id),
    species_id    TEXT        NOT NULL,
    spawn_id      TEXT        NOT NULL,
    attempts      INTEGER     NOT NULL CHECK (attempts >= 1),
    result        TEXT        NOT NULL CHECK (result IN ('success', 'failure', 'fled', 'interrupted')),
    created_at    TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX taming_log_character_idx ON taming_log (character_id, created_at);

CREATE TABLE audit_event (
    id            BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    type          TEXT        NOT NULL,
    actor_id      BIGINT,
    payload_json  JSONB       NOT NULL DEFAULT '{}'::jsonb,
    created_at    TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX audit_event_type_idx ON audit_event (type, created_at);

COMMIT;
