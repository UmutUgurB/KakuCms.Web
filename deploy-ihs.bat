@echo off
echo ========================================
echo KakuCms IHS Deployment Script
echo ========================================
echo.

echo [1/5] Cleaning previous build...
if exist publish rmdir /s /q publish
echo Done.
echo.

echo [2/5] Publishing project...
dotnet publish src/Presentation/KakuCms.WebApi/KakuCms.WebApi.csproj -c Release -o ./publish --self-contained false -r win-x64
if %errorlevel% neq 0 (
    echo ERROR: Publish failed!
    pause
    exit /b 1
)
echo Done.
echo.

echo [3/5] Creating wwwroot/uploads directory...
if not exist publish\wwwroot mkdir publish\wwwroot
if not exist publish\wwwroot\uploads mkdir publish\wwwroot\uploads
echo Done.
echo.

echo [4/5] Creating logs directory...
if not exist publish\logs mkdir publish\logs
echo Done.
echo.

echo [5/5] Creating ZIP file...
powershell Compress-Archive -Path publish\* -DestinationPath KakuCms-API-IHS.zip -Force
echo Done.
echo.

echo ========================================
echo Deployment package ready!
echo ========================================
echo.
echo Next steps:
echo 1. Upload KakuCms-API-IHS.zip to IHS File Manager
echo 2. Extract the ZIP file in httpdocs folder
echo 3. Configure environment variables in IHS Panel
echo 4. Set up api.kakucms.com subdomain
echo 5. Install SSL certificate
echo.
echo See docs/IHS-DEPLOYMENT-REHBERI.txt for details.
echo.
pause

