# Build Skill-Adjustment and deploy to Mods folder

$ErrorActionPreference = 'Stop'
$projDir  = $PSScriptRoot
$modsDir  = "$projDir\..\Mods"

Write-Host "=== Building Skill-Adjustment ===" -ForegroundColor Cyan

Push-Location $projDir
try {
    dotnet build --configuration Release
    if ($LASTEXITCODE -ne 0) { throw "Build failed (exit $LASTEXITCODE)" }

    $dll = Get-ChildItem "$projDir\bin\Release\net6.0\Skill-Adjustment.dll" -ErrorAction Stop
    Write-Host "Build succeeded: $($dll.FullName)" -ForegroundColor Green
    Write-Host "DLL copied to Mods folder by MSBuild post-build target." -ForegroundColor Green
} finally {
    Pop-Location
}
