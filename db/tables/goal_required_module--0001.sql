-- The modules a goal needs.
CREATE TABLE goal_required_module (
    goal_id  VARCHAR(100) NOT NULL REFERENCES goal (goal_id) ON DELETE CASCADE,
    position SMALLINT NOT NULL,
    module_key VARCHAR(50) NOT NULL,
    PRIMARY KEY (goal_id, position)
)
