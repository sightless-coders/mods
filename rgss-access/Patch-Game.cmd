@echo off
rem Adds RGSS Access to an RPG Maker game on this machine. The archive is only read.
setlocal
if "%~1"=="" (
  echo Usage: Patch-Game.cmd "C:\path\to\the\game\folder"
  pause
  exit /b 1
)
where py >nul 2>nul
if errorlevel 1 (
  where python >nul 2>nul
  if errorlevel 1 (
    echo Python 3 is needed. Install it from https://www.python.org/downloads/ and run this again.
    pause
    exit /b 1
  )
  set RUNNER=python
) else (
  set RUNNER=py
)
%RUNNER% "%~dp0tools\rgss_patcher.py" "%~1"
pause
