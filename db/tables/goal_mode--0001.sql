-- The game modes a goal works in: standard, duet or both.
CREATE TABLE goal_mode (
    goal_id  VARCHAR(100) NOT NULL REFERENCES goal (goal_id) ON DELETE CASCADE,
    position SMALLINT NOT NULL,
    mode VARCHAR(20) NOT NULL,
    PRIMARY KEY (goal_id, position)
)
