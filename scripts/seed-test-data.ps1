# Verifies seeded data by querying the database after migrations have run.
# The API seeds data automatically on startup; this script is for verification.
# Usage:  ./scripts/seed-test-data.ps1

$ErrorActionPreference = "Stop"

$env:PGPASSWORD = "Qwerty123!"
$psql = "psql"
$conn = @("-h", "localhost", "-p", "5432", "-U", "productLLM", "-d", "product_chatbot")

Write-Host "Verifying seeded data..." -ForegroundColor Cyan

& $psql @conn -c "SELECT COUNT(*) AS products FROM products;"
& $psql @conn -c "SELECT COUNT(*) AS products_with_embeddings FROM products WHERE ""Embedding"" IS NOT NULL;"
& $psql @conn -c "SELECT COUNT(*) AS training_examples FROM training_data;"
& $psql @conn -c "SELECT COUNT(*) AS conversations FROM conversations;"

if ($LASTEXITCODE -eq 0) {
    Write-Host "Verification complete. Expecting 22 products (with embeddings after first API run)." -ForegroundColor Green
} else {
    Write-Host "Verification failed - is PostgreSQL running and migrated?" -ForegroundColor Red
    exit $LASTEXITCODE
}
