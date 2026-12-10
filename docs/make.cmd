@echo off
setlocal enabledelayedexpansion
title Project Runner

if "%1"=="" (
    echo Usage: %0 ^<run^|build^>
    echo.
    echo Commands: run, build
    exit /b 1
)

if /i "%~1"=="run" goto run
if /i "%~1"=="build" goto build

echo Invalid command: %~1
exit /b 1

:run
cls
echo (1) Dev
echo (2) Local
echo.
set /p "choice=Please select 1-2: "
if "%choice%"=="1" goto run_dev
if "%choice%"=="2" goto run_local
echo Invalid selection!
exit /b 1

:run_dev
call :run_npm dev
goto command_result

:run_local
call :run_npm local
goto command_result

:build
cls
echo (1) Production
echo (2) Local
echo.
set /p "choice=Please select 1-2: "
if "%choice%"=="1" goto build_production
if "%choice%"=="2" goto build_local
echo Invalid selection!
exit /b 1

:build_production
call :run_npm generate:production
goto command_result

:build_local
call :run_npm generate:local
goto command_result

:command_result
exit /b %errorlevel%

:run_npm
setlocal
pushd "%~dp0.theme" || (endlocal & exit /b 1)
call npm.cmd run %~1
set "DOCS_RC=%errorlevel%"
popd
endlocal & exit /b %DOCS_RC%
