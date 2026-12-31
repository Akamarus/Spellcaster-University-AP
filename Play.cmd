@echo off
cd /d "%~dp0"
if not exist "Prepare.exe" goto build
if not exist "mod\UniversityAP.dll" goto build
".\Prepare.exe"
if errorlevel 1 pause
exit /b
:build
echo Build the client first. See INSTALL.md for setup instructions.
pause
exit /b 1
