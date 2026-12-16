@echo off
rem 1. 목적 - 얼굴 AI용 Python 실행 환경 준비
rem 2. 입력 - Conda와 프로젝트 의존성 목록
rem 3. 주요 기능 - 가상환경 생성, 패키지 설치, 모델 준비 명령 안내
setlocal
cd /d "%~dp0"
where conda >nul 2>nul
if errorlevel 1 (
 echo Open Anaconda Prompt, then run this file from its extracted folder.
 pause
 exit /b 1
)
call conda create -n access_face_ai -c conda-forge python=3.11 "dlib>=19.24,<21" pip -y
if errorlevel 1 goto failed
call conda run -n access_face_ai python -m pip install -r requirements.txt
if errorlevel 1 goto failed
call conda run -n access_face_ai python -m pip check
if errorlevel 1 goto failed
echo.
echo Environment ready. Run: conda activate access_face_ai
echo Then: python check_setup.py --prepare
pause
exit /b 0
:failed
echo Setup stopped. Copy the error text for diagnosis. Existing project is unchanged.
pause
exit /b 1
