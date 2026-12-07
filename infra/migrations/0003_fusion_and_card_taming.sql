-- D12 and D13 (2026-12-07): card + fight + chance taming, and companion fusion.
-- Companion Enhancement is a seventh stored progression value (D13); it never derives from or changes
-- Companion Level or Evolution Stage.

BEGIN;

ALTER TABLE companion
    ADD COLUMN enhancement SMALLINT NOT NULL DEFAULT 0 CHECK (enhancement BETWEEN 0 AND 10);

-- Taming is now one fight plus one roll per card, so a log row is one attempt with its card level.
ALTER TABLE taming_log DROP CONSTRAINT taming_log_result_check;
ALTER TABLE taming_log
    ADD CONSTRAINT taming_log_result_check
        CHECK (result IN ('success', 'failure', 'fled', 'interrupted', 'tamed', 'failed_roll', 'failed_fight')),
    ADD COLUMN card_level SMALLINT CHECK (card_level BETWEEN 1 AND 10),
    ADD COLUMN chance_pct REAL CHECK (chance_pct BETWEEN 0 AND 100);

COMMIT;
