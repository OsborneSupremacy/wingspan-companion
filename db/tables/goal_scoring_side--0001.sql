-- The goal board sides a goal works on in standard mode. Duet-only goals have none.
CREATE TABLE goal_scoring_side (
    goal_id  VARCHAR(100) NOT NULL REFERENCES goal (goal_id) ON DELETE CASCADE,
    position SMALLINT NOT NULL,
    side VARCHAR(20) NOT NULL,
    PRIMARY KEY (goal_id, position)
)
