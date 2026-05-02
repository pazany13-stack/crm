@echo off
setlocal

set "SCRIPT_DIR=%~dp0"

if not exist "%SCRIPT_DIR%warehouse_crm.exe" (
  echo warehouse_crm.exe not found in "%SCRIPT_DIR%".
  pause
  exit /b 1
)

if not defined WAREHOUSE_CRM_STORAGE_MODE set "WAREHOUSE_CRM_STORAGE_MODE=json"
if not defined WAREHOUSE_CRM_PORT set "WAREHOUSE_CRM_PORT=5000"
if not defined WAREHOUSE_CRM_PUBLIC_URL set "WAREHOUSE_CRM_PUBLIC_URL=http://127.0.0.1:%WAREHOUSE_CRM_PORT%"
if not defined WAREHOUSE_CRM_BOOTSTRAP_FILE set "WAREHOUSE_CRM_BOOTSTRAP_FILE=%SCRIPT_DIR%client_crm_data.json"
if not defined WAREHOUSE_CRM_NO_BROWSER set "WAREHOUSE_CRM_NO_BROWSER=0"
if /I "%WAREHOUSE_CRM_STORAGE_MODE%"=="json" set "WAREHOUSE_CRM_CONNECTION_STRING="

echo Starting Warehouse CRM on %WAREHOUSE_CRM_PUBLIC_URL%
echo Storage mode: %WAREHOUSE_CRM_STORAGE_MODE%
"%SCRIPT_DIR%warehouse_crm.exe"
set "EXITCODE=%ERRORLEVEL%"

if not "%EXITCODE%"=="0" (
  echo.
  echo Warehouse CRM exited with code %EXITCODE%.
  if /I "%WAREHOUSE_CRM_STORAGE_MODE%"=="json" (
    echo Check access to "%WAREHOUSE_CRM_BOOTSTRAP_FILE%".
  ) else (
    echo Check PostgreSQL settings in WAREHOUSE_CRM_CONNECTION_STRING.
  )
  pause
)

endlocal & exit /b %EXITCODE%
