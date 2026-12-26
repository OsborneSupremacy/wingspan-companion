-- Read only, because the API writes nothing in Release 1.
GRANT SELECT
    ON goal,
       goal_icon,
       goal_required_set,
       goal_required_module,
       goal_mode,
       goal_scoring_side,
       catalog_version
    TO wingspan_api
