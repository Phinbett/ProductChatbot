-- Runs automatically on first container start (database + user already created
-- by the POSTGRES_* environment variables in docker-compose.yml).
-- Only responsible for enabling the required extensions.
CREATE EXTENSION IF NOT EXISTS vector;
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
