-- The sets a goal needs.
CREATE TABLE goal_required_set (
    goal_id  VARCHAR(100) NOT NULL REFERENCES goal (goal_id) ON DELETE CASCADE,
    position SMALLINT NOT NULL,
    set_key VARCHAR(50) NOT NULL,
    PRIMARY KEY (goal_id, position)
)
