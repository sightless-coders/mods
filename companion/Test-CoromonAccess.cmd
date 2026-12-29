@echo off
rem Says one test line, so you can hear whether the companion can talk at all,
rem without starting the game. It should say: "Coromon Access companion test.
rem Speaking through JAWS" (or through the Windows voice).
setlocal
set "HERE=%~dp0"

set "PS32=%SystemRoot%\SysWOW64\WindowsPowerShell\v1.0\powershell.exe"
set "PS64=%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe"

if exist "%PS32%" (
  "%PS32%" -NoProfile -ExecutionPolicy Bypass -File "%HERE%coromon-access.ps1" -Test %*
) else if exist "%PS64%" (
  "%PS64%" -NoProfile -ExecutionPolicy Bypass -File "%HERE%coromon-access.ps1" -Test %*
) else (
  echo Windows PowerShell was not found on this computer, which is unusual.
  pause
  exit /b 1
)

echo.
echo If you heard the test line, the companion works: start it with Start-CoromonAccess.cmd.
echo If you did not, companion.log in the folder above this one says which voice it tried.
pause
