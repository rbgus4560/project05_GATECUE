# GATEQUE AI

GATEQUE 서버의 직원 등록 앱과 인증 클라이언트가 이 폴더의 Python 작업자에 얼굴 분석을 요청합니다.

## 환경 준비

1. Anaconda Prompt에서 이 폴더로 이동합니다.
2. `setup_environment.bat`을 실행해 Python 3.11 기반 `access_face_ai` 가상환경을 준비합니다.
3. 가상환경을 활성화하고 모델을 준비합니다.

```bat
conda activate access_face_ai
python check_setup.py --prepare
```

앱의 카메라·AI 설정에 가상환경의 `python.exe`, 이 폴더, 모델 캐시 위치를 지정합니다. 프로젝트 폴더 구조를 유지하면 WPF 앱이 이 폴더를 자동으로 찾습니다. dlib이 한글 경로의 모델을 열지 못하는 경우는 트러블슈팅을 참고하세요.

## 주요 코드

- [wpf_bridge.py](wpf_bridge.py)에서 WPF와 JSON 메시지를 주고받습니다.
- [face_engine.py](face_engine.py)에서 얼굴 검출·정렬과 특징 추출을 처리합니다.
- [face_gallery.py](face_gallery.py)에서 등록된 직원 목록과 얼굴 특징을 비교합니다.
- [guided_enrollment.py](guided_enrollment.py)에서 등록 방향과 샘플을 관리합니다.

## 폴더 역할

WPF 앱의 얼굴 등록과 인증 요청을 Python에서 처리하며, 얼굴 검출·특징 추출·등록 특징 비교와 영상 저장 작업을 담당합니다.

## 핵심 파일과 폴더

- [ai_worker.py](ai_worker.py) · 얼굴 분석 작업을 처리하는 Python 작업자입니다.
- [segment_recorder.py](segment_recorder.py) · 영상 구간을 파일로 녹화합니다.
- [export_clip.py](export_clip.py) · 녹화 데이터에서 요청된 구간을 클립으로 추출합니다.
- [models/](models/) · 얼굴 분석 모델과 모델 출처 자료를 담습니다.
