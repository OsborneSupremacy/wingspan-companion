-- The icons on a goal's card, in display order.
CREATE TABLE goal_icon (
    goal_id  VARCHAR(100) NOT NULL REFERENCES goal (goal_id) ON DELETE CASCADE,
    position SMALLINT NOT NULL,
    icon_key VARCHAR(50) NOT NULL,
    PRIMARY KEY (goal_id, position)
)
