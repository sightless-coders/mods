@echo off
rem Starts the Coromon Access speech companion. Keep it running while you play.
setlocal
where pwsh >nul 2>nul
if errorlevel 1 (
  echo PowerShell 7 is needed. Install it from https://aka.ms/powershell and run this again.
  pause
  exit /b 1
)
pwsh -NoProfile -File "%~dp0coromon-access.ps1" %*
