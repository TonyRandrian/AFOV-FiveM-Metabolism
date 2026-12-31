CREATE TABLE metabolism.gauge
(
    code TEXT PRIMARY KEY
);

INSERT INTO metabolism.gauge (code) VALUES
    ('Health'),
    ('Apnea'),
    ('Stamina'),
    ('Hunger'),
    ('Thirst'),
    ('Sleep'),
    ('Hygiene'),
    ('Bladder'),
    ('Temperature'),
    ('Head'),
    ('Torso'),
    ('LeftArm'),
    ('RightArm'),
    ('LeftLeg'),
    ('RightLeg'),
    ('Load');

CREATE TABLE metabolism.character_state
(
    character_id    TEXT PRIMARY KEY,
    saved_at        TIMESTAMPTZ NOT NULL
);

CREATE TABLE metabolism.character_gauge
(
    character_id    TEXT NOT NULL REFERENCES metabolism.character_state (character_id) ON DELETE CASCADE,
    gauge_code      TEXT NOT NULL REFERENCES metabolism.gauge (code),
    value           REAL NOT NULL,
    PRIMARY KEY (character_id, gauge_code)
);

CREATE TABLE metabolism.character_gauge_change
(
    character_id    TEXT NOT NULL REFERENCES metabolism.character_state (character_id) ON DELETE CASCADE,
    change_id       TEXT NOT NULL,
    gauge_code      TEXT NOT NULL REFERENCES metabolism.gauge (code),
    amount_per_second   REAL NOT NULL,
    remaining_seconds   REAL NOT NULL CHECK (remaining_seconds > 0),
    PRIMARY KEY (character_id, change_id, gauge_code)
);