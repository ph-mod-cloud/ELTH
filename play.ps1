# Starts a local ELTH test session: login service, zone server and the Godot client.
# Usage: right-click > Run with PowerShell, or: powershell -ExecutionPolicy Bypass -File .\play.ps1 [-Clients 2]
param([int]$Clients = 1)

$root = $PSScriptRoot
$godot = $env:GODOT
if (-not $godot) {
    $godot = Get-ChildItem "$env:LOCALAPPDATA\Microsoft\WinGet\Packages" -Recurse -Filter "Godot_v4*_mono_win64.exe" -ErrorAction SilentlyContinue |
        Where-Object Name -notmatch "console" | Select-Object -First 1 -ExpandProperty FullName
}
if (-not $godot) { Write-Error "Godot .NET not found. Set the GODOT environment variable to Godot_v4...mono_win64.exe"; exit 1 }

Write-Host "Building..."
dotnet build "$root\Elth.slnx" -v q -nologo | Out-Null
dotnet build "$root\client" -v q -nologo | Out-Null

Start-Process powershell -ArgumentList "-NoExit", "-Command", "`$host.UI.RawUI.WindowTitle='ELTH Auth'; dotnet run --no-build --project '$root\server\Elth.Auth' --launch-profile http"
Start-Process powershell -ArgumentList "-NoExit", "-Command", "`$host.UI.RawUI.WindowTitle='ELTH Zone'; dotnet run --no-build --project '$root\server\Elth.Zone'"
Start-Sleep -Seconds 5

for ($i = 1; $i -le $Clients; $i++) {
    Start-Process $godot -ArgumentList "--path", "`"$root\client`"", "--", "--email", "player$i@dev.test", "--password", "devpassword$i"
}
Write-Host "Started. In the game window press 'Register (dev)', then move with WASD. Close the Auth and Zone windows to stop."
