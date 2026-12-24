@echo off
rem Elite speech companion. Double click this file.
title Elite speech companion
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0companion.ps1" %*
echo.
echo The companion has stopped.
pause
