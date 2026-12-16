# 12.0 서버·관리 PC

기존 PostgreSQL과 암호화 얼굴 기준을 유지하는 학교 PC에서 Start_Server.cmd 실행. DB 연결·관리자 선택·LAN 서버 시작·클라이언트 연결 코드 복사 순서다.

직원 관리·로컬 얼굴 등록·최종 출입 판정·로그 DB 저장·JPEG 관제·DB 타임라인·원격 원본 재생·클립 수신을 담당한다. 설치와 배치 절차는 [서버와 클라이언트 두 PC 배치](../../docs/04_설치와_실행/03_서버와_클라이언트_두PC_배치.md)를 참고하세요.

## 폴더 역할

직원 관리, 최종 출입 판정, 카메라 관제, 출입 기록과 영상 조회를 담당합니다.

## 핵심 파일과 폴더

- [MainWindow.xaml](MainWindow.xaml) · 서버 관제 화면의 레이아웃입니다.
- [MainWindow.Cameras.cs](MainWindow.Cameras.cs) · 카메라 관련 관제 화면 동작을 처리합니다.
- [AccessEventDatabase.cs](AccessEventDatabase.cs) · 출입 이벤트의 DB 처리를 담당합니다.
- [EventPlaybackDatabase.cs](EventPlaybackDatabase.cs) · 출입 이벤트에 연결된 재생 데이터를 조회합니다.
