@echo off
rem Starts the Coromon Access speech companion. Leave this window open while you play.
setlocal
set "HERE=%~dp0"

rem Windows PowerShell is already on every Windows, so there is nothing to install.
rem The 32-bit one is preferred: JAWS's API and the usual 32-bit Tolk.dll are 32-bit,
rem and a 64-bit PowerShell cannot reach them. On 32-bit Windows this path does not
rem exist and the normal one is used, which is already 32-bit there.
set "PS32=%SystemRoot%\SysWOW64\WindowsPowerShell\v1.0\powershell.exe"
set "PS64=%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe"

if exist "%PS32%" (
  "%PS32%" -NoProfile -ExecutionPolicy Bypass -File "%HERE%coromon-access.ps1" %*
) else if exist "%PS64%" (
  "%PS64%" -NoProfile -ExecutionPolicy Bypass -File "%HERE%coromon-access.ps1" %*
) else (
  echo Windows PowerShell was not found on this computer, which is unusual.
  echo Please say so on the forum thread: https://forum.audiogames.net/topic/61424/mods-by-us/
  pause
  exit /b 1
)

if errorlevel 1 (
  echo.
  echo The companion stopped with an error. The lines above say why.
  echo Its log is companion.log, in the folder above this one.
  pause
)
