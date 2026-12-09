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
call :docs_win local dev
goto command_result

:run_local
call :docs_win local serve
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
call :docs_win production generate
goto command_result

:build_local
call :docs_win local generate
goto command_result

:command_result
exit /b %errorlevel%

:docs_win
setlocal
set "APP_ENV=%~1"
set "DOCS_ACTION=%~2"
pushd "%~dp0.theme" || (endlocal & exit /b 1)
call npm.cmd run lint
if errorlevel 1 goto docs_win_fail
call npm.cmd run setup -- "dotenv_config_path=.env.%APP_ENV%"
if errorlevel 1 goto docs_win_fail
if /i "%DOCS_ACTION%"=="dev" (
    call npm.cmd run dev -- --dotenv .env.%APP_ENV%
) else if /i "%DOCS_ACTION%"=="generate" (
    call npm.cmd run generate -- --dotenv .env.%APP_ENV%
) else if /i "%DOCS_ACTION%"=="serve" (
    call npm.cmd run generate -- --dotenv .env.%APP_ENV%
    if errorlevel 1 goto docs_win_fail
    call npm.cmd run local
) else (
    endlocal & popd & exit /b 2
)
set "DOCS_RC=%errorlevel%"
popd
endlocal & exit /b %DOCS_RC%

:docs_win_fail
set "DOCS_RC=%errorlevel%"
popd
endlocal & exit /b %DOCS_RC%
