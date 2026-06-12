# PowerShell script for applying Entity Framework Core migrations.
# Usage:  ./scripts/migrate-database.ps1

$ErrorActionPreference = "Stop"

Write-Host "Applying Entity Framework Core migrations..." -ForegroundColor Cyan

$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root "src/ProductChatbot.Infrastructure"
$startup = Join-Path $root "src/ProductChatbot.API"

# To create a new migration, uncomment the next line:
# dotnet ef migrations add InitialCreate --project $project --startup-project $startup --output-dir Data/Migrations

dotnet ef database update --project $project --startup-project $startup

if ($LASTEXITCODE -eq 0) {
    Write-Host "Migrations applied successfully!" -ForegroundColor Green
} else {
    Write-Host "Migration failed!" -ForegroundColor Red
    exit $LASTEXITCODE
}
