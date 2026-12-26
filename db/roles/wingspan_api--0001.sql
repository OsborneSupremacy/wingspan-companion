-- The role the API Lambda connects as. Migrations and seeding run as admin from CI.
CREATE ROLE wingspan_api WITH LOGIN
