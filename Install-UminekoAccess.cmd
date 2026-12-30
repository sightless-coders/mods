@echo off
setlocal enabledelayedexpansion
rem Umineko access: put the patched engine in place, once.
rem
rem Put this file and ponscr.exe in the game folder, next to the game's own
rem exe, and double-click this. It backs the original engine up once and copies
rem the patched one over it. Run it again after a new build and it will only
rem replace the engine; the backup is never touched again.
rem
rem If it cannot tell which file is the game's engine, it changes nothing.
rem
rem If you use the 7th Mod translation: install 7th Mod first, then run this.
rem 7th Mod's installer puts its own engine back, so run this file again after
rem every 7th Mod update. Same folder, both work together.

cd /d "%~dp0"

if not exist "ponscr.exe" (
  echo ponscr.exe is not in this folder.
  echo Put this file and ponscr.exe in the game folder, next to the game's exe.
  echo Nothing has been changed.
  pause
  exit /b 1
)

set "TARGET="
for %%N in (umineko5to8.exe umineko_ep1.exe umineko.exe Umineko.exe) do (
  if not defined TARGET if exist "%%~N" set "TARGET=%%~N"
)

if not defined TARGET (
  set "COUNT=0"
  set "CAND="
  for %%F in ("*.exe") do (
    if /i not "%%~nxF"=="ponscr.exe" if /i not "%%~nxF"=="UminekoReader.exe" (
      set /a COUNT+=1
      set "CAND=%%~nxF"
    )
  )
  if "!COUNT!"=="1" set "TARGET=!CAND!"
)

if not defined TARGET (
  echo Could not tell which file is the game's engine.
  echo There is either no .exe here, or more than one that could be it.
  echo Nothing has been changed.
  pause
  exit /b 2
)

if exist "!TARGET!.original" (
  echo The original engine is already backed up as !TARGET!.original
  echo It will not be touched.
) else (
  copy /y "!TARGET!" "!TARGET!.original" >nul
  if errorlevel 1 (
    echo Could not back up !TARGET!. Nothing has been changed.
    pause
    exit /b 3
  )
  echo Backed up the original engine as !TARGET!.original
)

echo.
echo About to replace !TARGET! with the access engine.
echo Close this window to stop, or
pause
copy /y "ponscr.exe" "!TARGET!" >nul
if errorlevel 1 (
  echo Could not copy ponscr.exe over !TARGET!.
  echo The backup is still there and the game is unchanged.
  pause
  exit /b 4
)

echo Done. !TARGET! is now the access engine.
echo The game's own engine is kept as !TARGET!.original
echo.
echo If you use the 7th Mod translation: install 7th Mod first, then run this
echo file again. 7th Mod's installer puts its own engine back, so run this after
echo every 7th Mod update. Same folder, both work together.
pause
