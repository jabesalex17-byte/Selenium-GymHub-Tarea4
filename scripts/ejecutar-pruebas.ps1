param(
    [switch]$Rapido,
    [int]$PausaMs = 700
)

$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
Set-Location $raiz

if ($Rapido) {
    $env:HEADLESS = '1'
    Remove-Item Env:SLOWMO_MS -ErrorAction SilentlyContinue
    Write-Host "Modo rápido: Chrome sin ventana." -ForegroundColor Cyan
}
else {
    Remove-Item Env:HEADLESS -ErrorAction SilentlyContinue
    $env:SLOWMO_MS = "$PausaMs"
    Write-Host "Modo demostración: Chrome visible con $PausaMs ms de pausa entre acciones (ideal para grabar el video)." -ForegroundColor Cyan
}

dotnet build GymHub.sln --nologo -v q
dotnet test tests/GymHub.E2E/GymHub.E2E.csproj --no-build --nologo

$reporte = Join-Path $raiz 'reports\reporte.html'
if (Test-Path $reporte) {
    Write-Host "Reporte generado: $reporte" -ForegroundColor Green
    Start-Process $reporte
}
