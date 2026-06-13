@echo off
echo ======================================
echo Unit Conversion API - Quick Start
echo ======================================
echo.

echo Starting the Unit Conversion API...
echo.

cd UnitConversion.Api

echo Building the application...
dotnet build

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo Build failed! Please check the errors above.
    pause
    exit /b 1
)

echo.
echo Starting the API server...
echo.
echo The application will be available at:
echo   - HTTPS: https://localhost:5001
echo   - HTTP:  http://localhost:5000
echo.
echo Swagger UI will open automatically in your browser.
echo Press Ctrl+C to stop the server.
echo.

dotnet run

pause
