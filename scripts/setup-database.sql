-- Manual PostgreSQL setup (run as a superuser, e.g. postgres) when NOT using Docker.
--   psql -U postgres -f scripts/setup-database.sql
-- NOTE: identifiers are quoted to preserve the mixed-case "productLLM" role name
-- so it matches the connection string Username=productLLM.

-- Create user (if not exists)
DO
$do$
BEGIN
   IF NOT EXISTS (SELECT FROM pg_catalog.pg_roles WHERE rolname = 'productLLM') THEN
      CREATE ROLE "productLLM" LOGIN PASSWORD 'Qwerty123!';
   END IF;
END
$do$;

-- Create database (skips automatically if it already exists)
SELECT 'CREATE DATABASE product_chatbot OWNER "productLLM"'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'product_chatbot')\gexec

-- Connect to the new database
\c product_chatbot

-- Enable required extensions
CREATE EXTENSION IF NOT EXISTS vector;
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- Grant privileges
GRANT ALL PRIVILEGES ON DATABASE product_chatbot TO "productLLM";
GRANT ALL ON SCHEMA public TO "productLLM";
ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT ALL ON TABLES TO "productLLM";

\echo '✅ Database setup complete! Role "productLLM" + database "product_chatbot" ready.'
\echo '✅ pgvector extension enabled'
\echo '✅ Run "dotnet ef database update" (or just start the API) to create tables and seed data'
