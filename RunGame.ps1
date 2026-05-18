# Run Car Racing Game - works even if dotnet is not in PATH
$dotnetPaths = @(
    "dotnet",
    "${env:ProgramFiles}\dotnet\dotnet.exe",
    "${env:ProgramFiles(x86)}\dotnet\dotnet.exe"
)

$dotnet = $null
foreach ($path in $dotnetPaths) {
    if ($path -eq "dotnet") {
        if (Get-Command dotnet -ErrorAction SilentlyContinue) {
            $dotnet = "dotnet"
            break
        }
    } elseif (Test-Path $path) {
        $dotnet = $path
        break
    }
}

if (-not $dotnet) {
    Write-Host "ERROR: .NET SDK not found." -ForegroundColor Red
    Write-Host ""
    Write-Host "Install .NET 6 SDK (or later) from:" -ForegroundColor Yellow
    Write-Host "  https://dotnet.microsoft.com/download/dotnet/6.0" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "After installing, close and reopen the terminal, then run:" -ForegroundColor Yellow
    Write-Host "  dotnet run" -ForegroundColor Cyan
    exit 1
}

& $dotnet run
