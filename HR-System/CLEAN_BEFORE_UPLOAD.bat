@echo off
echo ========================================
echo Cleaning Project for GitHub Upload
echo ========================================
echo.
echo This will delete build files and dependencies
echo that should NOT be uploaded to GitHub.
echo.
pause
echo.

echo [1/6] Deleting Backend/bin folder...
if exist "Backend\bin" (
    rmdir /s /q "Backend\bin"
    echo ✓ Deleted Backend\bin
) else (
    echo ✓ Already clean
)

echo [2/6] Deleting Backend/obj folder...
if exist "Backend\obj" (
    rmdir /s /q "Backend\obj"
    echo ✓ Deleted Backend\obj
) else (
    echo ✓ Already clean
)

echo [3/6] Deleting Backend/publish folder...
if exist "Backend\publish" (
    rmdir /s /q "Backend\publish"
    echo ✓ Deleted Backend\publish
) else (
    echo ✓ Already clean
)

echo [4/6] Deleting database files...
if exist "Backend\*.db" (
    del /q "Backend\*.db"
    del /q "Backend\*.db-shm" 2>nul
    del /q "Backend\*.db-wal" 2>nul
    echo ✓ Deleted database files
) else (
    echo ✓ No database files found
)

echo [5/6] Deleting frontend/node_modules folder...
if exist "frontend\node_modules" (
    echo This may take a minute...
    rmdir /s /q "frontend\node_modules"
    echo ✓ Deleted frontend\node_modules
) else (
    echo ✓ Already clean
)

echo [6/6] Deleting frontend/dist folder...
if exist "frontend\dist" (
    rmdir /s /q "frontend\dist"
    echo ✓ Deleted frontend\dist
) else (
    echo ✓ Already clean
)

echo.
echo ========================================
echo ✓ Cleanup Complete!
echo ========================================
echo.
echo Your project is now ready for GitHub upload!
echo.
echo Removed:
echo   • Backend build files (bin, obj, publish)
echo   • Database files (.db)
echo   • Frontend dependencies (node_modules)
echo   • Frontend build files (dist)
echo.
echo What's left:
echo   • All source code (.cs, .tsx, .ts files)
echo   • Configuration files (.json, .config.js)
echo   • Documentation (.md files)
echo.
echo Total size should be: 1-2 MB
echo.
echo Next step: Upload to GitHub!
echo See: 📤_UPLOAD_THESE_FILES.md
echo.
pause

