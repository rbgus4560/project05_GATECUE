@echo off
rem 1. 목적 - 관제 서버 및 등록 앱 실행 준비
rem 2. 입력 - 현재 프로젝트 위치, .NET SDK
rem 3. 주요 기능 - 서버·등록 앱 빌드, 빌드 성공 후 서버 실행
setlocal
cd /d "%~dp0"
echo AccessControl 12.4 - Server PC - .NET 10
dotnet build "%~dp0GATEQUE_Server\GATEQUE_Server.csproj" -c Debug
if errorlevel 1 goto failed
dotnet build "%~dp0GATEQUE_Enrollment\GATEQUE_Enrollment.csproj" -c Debug
if errorlevel 1 goto failed
start "" "%~dp0GATEQUE_Server\bin\Debug\net10.0-windows\GATEQUE_Server.exe"
exit /b 0
:failed
echo Build failed. Copy the error text from this window.
pause
exit /b 1
