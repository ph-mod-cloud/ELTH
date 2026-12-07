# ELTH: installs the tools needed to build and run the project on Windows.
# Run once in PowerShell from this folder:  powershell -ExecutionPolicy Bypass -File .\setup.ps1
$tools = @(
  @{ Id = "Git.Git";                       Name = "Git" },
  @{ Id = "Microsoft.DotNet.SDK.10";       Name = ".NET 10 SDK" },
  @{ Id = "GodotEngine.GodotEngine.Mono";  Name = "Godot 4 (.NET edition)" },  # if this id fails: download the .NET build from https://godotengine.org/download/windows/
  @{ Id = "Docker.DockerDesktop";          Name = "Docker Desktop" }
)
foreach ($t in $tools) {
  Write-Host "Installing $($t.Name)..."
  winget install --id $t.Id -e --accept-source-agreements --accept-package-agreements
}
Write-Host "Done. Close and reopen PowerShell, then run:  dotnet build ; dotnet test"
