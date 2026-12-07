@echo off
rem ---------------------------------------------------------------------------
rem  Start KnowledgeNetwork. Double-click this file.
rem
rem  It checks the programs this project needs, builds the backend, starts the
rem  backend (http://localhost:5100) and the page (http://localhost:5180), waits
rem  until the page can reach the backend, and opens the page in your browser.
rem
rem  Where there is Windows Terminal, both halves share one window, split into
rem  two panes: the backend on the left, the page server on the right. Closing
rem  that window stops both. Without Windows Terminal each half gets a window of
rem  its own, and both are closed to stop.
rem
rem  Started again while it is already running, it starts nothing and only opens
rem  the page: building over a running backend fails, because Windows does not
rem  let the compiler replace a program that is in use.
rem
rem  The same idea as KnowledgeNetwork-Code's start.cmd, at the size this project
rem  needs. The ports are not that tool's (5000 and 5173), so both run at once.
rem ---------------------------------------------------------------------------

setlocal
cd /d "%~dp0"

set "BACKEND=src\backend\KnowledgeNetwork.Api"
set "FRONTEND=%CD%\src\frontend"
set "API=http://localhost:5100"
set "PAGE=http://localhost:5180"

rem  --- Is it already running? -------------------------------------------------
rem  The backend is asked its name rather than the port merely poked, so a
rem  different program that happens to hold 5100 is told apart from this one.
where curl.exe >nul 2>&1
if errorlevel 1 goto :check
curl -s -m 5 "%API%/api/status" 2>nul | findstr /c:"KnowledgeNetwork" >nul
if not errorlevel 1 goto :alreadyrunning
rem  Not this backend answering. curl's 7 means nothing holds the address, the
rem  ordinary case; anything else means something holds it but is not this
rem  backend answering, and building over it would be no use.
curl -s -o nul -m 5 "%API%" >nul 2>&1
if errorlevel 8 goto :portheld
if errorlevel 7 goto :check
goto :portheld

rem  --- What this machine has ---------------------------------------------------
rem  Checked before building, because a missing program is better said plainly
rem  than discovered in a compiler log. Nothing is installed from here.
:check
set "MISSING="
where dotnet >nul 2>&1
if errorlevel 1 set "MISSING=1" & echo Missing: the .NET 10 SDK - https://dotnet.microsoft.com/download
where npm >nul 2>&1
if errorlevel 1 set "MISSING=1" & echo Missing: Node 22 - https://nodejs.org
where gh >nul 2>&1
if errorlevel 1 set "MISSING=1" & echo Missing: the GitHub CLI - https://cli.github.com
if defined MISSING goto :missing

rem  Signed out of gh is not fatal: the page starts and says what to do. It is
rem  said here too, because here is where somebody is looking.
gh auth status >nul 2>&1 || (
  echo.
  echo Note: the GitHub CLI is not signed in, so the page will not be able to read
  echo the board. Run   gh auth login   and press Refresh on the page.
)

rem  --- Build --------------------------------------------------------------------
rem  Built every time, so what runs is the code as it stands. The output is kept
rem  rather than shown: on success nobody reads it, on failure it is all that
rem  matters.
echo.
echo Building the backend...
set "BUILDLOG=%TEMP%\knowledgenetwork-build.log"
dotnet build "%BACKEND%" --nologo -v quiet > "%BUILDLOG%" 2>&1
if not errorlevel 1 goto :packages

findstr /c:"being used by another process" /c:"locked by" "%BUILDLOG%" >nul 2>&1
if not errorlevel 1 (
  echo.
  echo The backend could not be rebuilt because a copy of it is still running.
  echo Close its window and start again. Nothing is wrong with the code.
  goto :failed
)
echo.
echo The backend did not compile:
echo.
type "%BUILDLOG%"
goto :failed

rem  The page's packages are installed only when they are not there yet; after a
rem  package change, run   npm ci   in src\frontend by hand.
:packages
if exist "%FRONTEND%\node_modules" goto :launch
echo Installing the page's packages, first start only...
pushd "%FRONTEND%"
call npm ci --no-audit --no-fund
if errorlevel 1 (
  popd
  echo.
  echo Installing the page's packages failed. The reason is printed above.
  goto :failed
)
popd

rem  --- Start both halves -------------------------------------------------------
rem  cmd /k keeps a pane open after its program stops, so an error stays readable.
:launch
echo Starting the backend and the page...
where wt.exe >nul 2>&1
if errorlevel 1 goto :twowindows

wt.exe -w new --title "KnowledgeNetwork backend" -d "%CD%" cmd /k dotnet run --no-build --project "%BACKEND%" --launch-profile http ; split-pane -V --size 0.5 --title "KnowledgeNetwork page" -d "%FRONTEND%" cmd /k npm run dev
if not errorlevel 1 goto :wait

:twowindows
start "KnowledgeNetwork backend" /d "%CD%" cmd /k dotnet run --no-build --project "%BACKEND%" --launch-profile http
start "KnowledgeNetwork page" /d "%FRONTEND%" cmd /k npm run dev

rem  --- Wait until it really answers ------------------------------------------
rem  Asked through the page server, so an answer means both halves are up and
rem  the page can reach the backend.
:wait
set /a TRIES=0
:waitloop
curl -s -m 2 "%PAGE%/api/status" 2>nul | findstr /c:"KnowledgeNetwork" >nul
if not errorlevel 1 goto :ready
set /a TRIES+=1
if %TRIES% GEQ 90 goto :slow
rem  A one-second pause. ping rather than timeout, which refuses to run when its
rem  input is not a keyboard, as when a script starts this file.
ping -n 2 127.0.0.1 >nul
goto :waitloop

:ready
echo.
echo KnowledgeNetwork is running.
echo   Page      %PAGE%
echo   Backend   %API%
echo.
echo To stop it, close its window.
start "" "%PAGE%"
endlocal
exit /b 0

:slow
echo.
echo It did not answer within 90 seconds. Look at its window for the reason;
echo if it is still starting, open %PAGE% yourself in a moment.
goto :failed

:alreadyrunning
echo.
echo KnowledgeNetwork is already running, so this start left it alone.
echo   Page      %PAGE%
echo.
echo To restart it instead, close its window first.
start "" "%PAGE%"
endlocal
exit /b 0

:portheld
echo.
echo Something is using %API% but is not answering as KnowledgeNetwork's backend.
echo It may be a copy that is still starting - wait a moment and start again - or
echo another program holding the same address, which needs closing first.
goto :failed

:missing
echo.
echo Install what is missing above, then start this again.
goto :failed

:failed
echo.
pause
endlocal
exit /b 1
