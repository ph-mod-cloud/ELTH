-- D21 (death can drop a level): remember the best level reached, so regaining a lost level
-- does not grant its Skill Points again. Bookkeeping only, not a progression value of its own.

BEGIN;

ALTER TABLE "character" ADD COLUMN highest_level INTEGER NOT NULL DEFAULT 1;
UPDATE "character" SET highest_level = character_level;

COMMIT;
