@echo off
echo ========================================
echo HR Management System - Startup Script
echo ========================================
echo.
echo This will start both Backend and Frontend
echo.
echo Press Ctrl+C to stop the services
echo ========================================
echo.

echo [1/2] Starting Backend API...
start "HR Backend API" cmd /k "cd Backend && dotnet run"

timeout /t 5 /nobreak

echo [2/2] Starting Frontend...
start "HR Frontend" cmd /k "cd frontend && npm run dev"

echo.
echo ========================================
echo Both services are starting...
echo.
echo Backend:  http://localhost:5000
echo Frontend: http://localhost:5173
echo.
echo Wait 10 seconds, then open your browser to:
echo http://localhost:5173
echo.
echo Login with: admin / admin123
echo ========================================

