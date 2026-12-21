$ErrorActionPreference = "Stop"
Set-Location (Join-Path $PSScriptRoot "..")
if (-not (Get-ChildItem -Filter *.sln*)) { Write-Error "Brak pliku solution (.sln/.slnx)"; exit 1 }
dotnet build
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
dotnet test --no-build
exit $LASTEXITCODE
