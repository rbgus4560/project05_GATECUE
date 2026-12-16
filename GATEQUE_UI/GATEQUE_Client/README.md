# 12.0 구역 카메라 클라이언트

Start_Client.cmd로 실행한다. PostgreSQL에 직접 접속하지 않는다. 서버 연결 코드 적용·기준 직원 선택·카메라/AI 설정 후 인증한다.

로컬 녹화·72시간 정리·메타데이터 재동기화와 서버 요청 원본/클립 전송을 수행한다. 직원 수정·얼굴 등록·타임라인 재생·클립 요청 화면은 서버에 있다.

설치와 배치 절차는 [서버와 클라이언트 두 PC 배치](../../docs/04_설치와_실행/03_서버와_클라이언트_두PC_배치.md)를 참고하세요.

## 폴더 역할

구역 카메라 영상으로 직원 얼굴을 식별해 서버에 관측 결과를 전달합니다. 로컬 녹화와 서버 요청에 따른 영상 전송도 담당합니다.

## 핵심 파일과 폴더

- [MainWindow.xaml.cs](MainWindow.xaml.cs) · 인증 화면 동작과 연결 흐름을 처리합니다.
- [ObservationSource.cs](ObservationSource.cs) · 인증에 사용하는 관측 데이터의 소스를 정의합니다.
- [GallerySynchronizer.cs](GallerySynchronizer.cs) · 얼굴 식별에 사용하는 등록 데이터를 동기화합니다.
- [RecordingSync.cs](RecordingSync.cs) · 로컬 녹화 관련 정보를 서버와 동기화합니다.
- [ClipExporter.cs](ClipExporter.cs) · 요청된 영상 클립의 추출을 담당합니다.
