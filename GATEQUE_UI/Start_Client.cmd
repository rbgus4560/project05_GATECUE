@echo off
rem 1. 목적 - 인증 클라이언트 실행
rem 2. 입력 - 현재 프로젝트 위치, .NET SDK
rem 3. 주요 기능 - 인증 앱 빌드, 빌드 성공 후 실행
setlocal
cd /d "%~dp0"
echo AccessControl 12.4 - Client PC - .NET 10
dotnet build "%~dp0GATEQUE_Client\GATEQUE_Client.csproj" -c Debug
if errorlevel 1 goto failed
start "" "%~dp0GATEQUE_Client\bin\Debug\net10.0-windows\GATEQUE_Client.exe"
exit /b 0
:failed
echo Build failed. Copy the error text from this window.
pause
exit /b 1
