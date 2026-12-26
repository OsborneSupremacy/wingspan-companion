-- Which catalog is loaded. Always one row, with id 1, written last by CatalogSeed. The API checks it
-- on each request to find out whether its in-memory copy is current.
CREATE TABLE catalog_version (
    id        SMALLINT PRIMARY KEY,
    version   VARCHAR(20) NOT NULL,
    seeded_at TIMESTAMPTZ NOT NULL
)
