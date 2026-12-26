-- One approved end-of-round goal. The repo's catalog JSON is the source of truth: CatalogSeed
-- rewrites these rows on every deploy, and nothing else writes to them.
--
-- Authoring-only fields (measure, tags, status, review notes) stay in the repo.
CREATE TABLE goal (
    goal_id          VARCHAR(100) PRIMARY KEY,
    title            VARCHAR(200) NOT NULL,
    card_label       VARCHAR(44) NOT NULL,
    notes            VARCHAR(2000),
    friendly_variant VARCHAR(1000),
    tiebreaker       VARCHAR(1000),
    source_type      VARCHAR(20) NOT NULL,
    source_set       VARCHAR(50),
    source_credit    VARCHAR(200),
    category         VARCHAR(50) NOT NULL,
    similarity_group VARCHAR(100) NOT NULL,
    difficulty       SMALLINT,
    bird_share       DOUBLE PRECISION,
    needs_review     BOOLEAN NOT NULL
)
