@echo off
set "DOTNET=%ProgramFiles%\dotnet\dotnet.exe"
if not exist "%DOTNET%" set "DOTNET=dotnet"

"%DOTNET%" run
if errorlevel 1 (
    echo.
    echo .NET SDK not found. Install it from:
    echo   https://dotnet.microsoft.com/download/dotnet/6.0
    echo.
    pause
)
