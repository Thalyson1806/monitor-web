#Requires -RunAsAdministrator

param(
    [string]$ApiUrl = "",
    [string]$InstallDir = "C:\MonitorAgent"
)

$ErrorActionPreference = "Stop"
$ServiceName = "MonitorAgent"
$DisplayName = "MonitorAgent - Server Monitoring"
$BinaryName = "MonitorAgent.exe"

Write-Host "=== MonitorAgent Windows Installer ===" -ForegroundColor Cyan

# Create install directory
if (-not (Test-Path $InstallDir)) {
    New-Item -ItemType Directory -Path $InstallDir -Force | Out-Null
}
New-Item -ItemType Directory -Path "$InstallDir\logs" -Force | Out-Null

# Find and copy binary
$binaryPath = $null
if (Test-Path ".\$BinaryName") {
    $binaryPath = ".\$BinaryName"
} elseif (Test-Path ".\publish\$BinaryName") {
    Get-ChildItem ".\publish" | Copy-Item -Destination $InstallDir -Recurse -Force
    $binaryPath = ".\publish\$BinaryName"
}

if (-not $binaryPath) {
    Write-Error "Binary not found. Run 'dotnet publish -c Release -r win-x64 --self-contained' first."
    exit 1
}

if (Test-Path ".\appsettings.json") {
    Copy-Item ".\appsettings.json" "$InstallDir\" -Force
}

# Configure API URL
if (-not $ApiUrl) {
    $ApiUrl = Read-Host "Enter MonitorWeb API URL (e.g., http://192.168.1.100:5000)"
}

if ($ApiUrl) {
    $configPath = "$InstallDir\appsettings.json"
    if (Test-Path $configPath) {
        $content = Get-Content $configPath -Raw
        $content = $content -replace "http://YOUR_API_SERVER:5000", $ApiUrl
        Set-Content $configPath $content
    }
}

# Stop and remove existing service
$existingService = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
if ($existingService) {
    Write-Host "Removing existing service..." -ForegroundColor Yellow
    Stop-Service -Name $ServiceName -Force -ErrorAction SilentlyContinue
    sc.exe delete $ServiceName | Out-Null
    Start-Sleep -Seconds 2
}

# Install Windows Service
$exePath = "$InstallDir\$BinaryName"
sc.exe create $ServiceName `
    binPath= "`"$exePath`"" `
    start= auto `
    DisplayName= $DisplayName | Out-Null

sc.exe description $ServiceName "MonitorAgent collects server metrics and sends them to MonitorWeb API" | Out-Null
sc.exe failure $ServiceName reset= 60 actions= restart/5000/restart/10000/restart/30000 | Out-Null

Start-Service -Name $ServiceName

Write-Host ""
Write-Host "=== Installation Complete ===" -ForegroundColor Green
Write-Host "Service: $ServiceName" -ForegroundColor White
Write-Host "Install Dir: $InstallDir" -ForegroundColor White
Write-Host ""
Write-Host "Commands:" -ForegroundColor Cyan
Write-Host "  Status:  Get-Service $ServiceName" -ForegroundColor Gray
Write-Host "  Logs:    Get-Content '$InstallDir\logs\agent-*.log' -Tail 50" -ForegroundColor Gray
Write-Host "  Stop:    Stop-Service $ServiceName" -ForegroundColor Gray
Write-Host "  Start:   Start-Service $ServiceName" -ForegroundColor Gray
Write-Host ""
Get-Service -Name $ServiceName | Format-List Name, DisplayName, Status
