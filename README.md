<h1 align="center">GATEQUE · 얼굴 인식 출입 통제 및 영상 관제</h1>

<p align="center">카메라로 등록 직원을 식별하고 서버의 최종 권한 판정과 출입 이력·영상 조회를 연결한 데스크톱 시스템</p>

<p align="center"><strong>개인 프로젝트</strong></p>

<p align="center">
  <code>C#</code> · <code>WPF</code> · <code>Python</code> · <code>ArcFace</code> · <code>MediaPipe</code> · <code>OpenCV</code> · <code>PostgreSQL</code> · <code>TCP/TLS</code>
</p>

<p align="center"><img src="assets/readme/overview.png" alt="인증 클라이언트의 판정과 서버의 영상 관제·출입 이력 화면" width="100%"></p>

## 1. 프로젝트 개요

### 1-1. 개발 배경과 목표

- **배경** · 얼굴을 식별한 뒤에도 직원의 출입 권한과 해당 시점의 기록을 확인할 필요
- **목표** · 직원 등록, 얼굴 식별, 서버 권한 판정, 이력·영상 조회를 하나의 흐름으로 연결

### 1-2. 구현 범위

- WPF 서버·등록·인증 앱과 Python 얼굴 분석 연동
- PostgreSQL 직원·권한·이력 처리, TCP/TLS 통신, 실시간 영상 전송 및 녹화 조회

### 1-3. 기술 스택

| Category | Technologies |
| --- | --- |
| Languages | C# · Python 3.11 |
| Desktop UI | WPF · .NET 10 |
| Face Analysis | dlib · DeepFace · ArcFace · MediaPipe |
| Video Processing | OpenCV · JPEG · MP4 |
| Networking | TCP/IP · TLS |
| Database | PostgreSQL · Npgsql |

### 1-4. 실행 환경 및 지원 범위

- **실행 환경** · Windows x64 · .NET 10 SDK · Conda · PostgreSQL · 웹캠
- **지원 범위** · 등록 직원 얼굴 비교, 서버의 출입 허가·거부 응답, 카메라 관제와 기록 조회

## 2. 시스템 구성

### 2-1. 시스템 아키텍처

![얼굴 등록과 출입 판정 및 영상 관제 구성](AccessControl_UI/docs/images/system-architecture.png)

- **등록 앱** · 등록할 직원을 선택하고 자세 안내에 따라 얼굴 샘플 수집
- **인증 클라이언트** · 카메라 입력, 얼굴 식별 후보 전달, 로컬 영상 녹화
- **관리 서버** · 직원과 장치 설정 관리, 최종 권한 판정, 출입 기록 및 관제 화면 제공

### 2-2. 서비스 흐름도

```mermaid
flowchart LR
  A["직원 선택 및 안내형 얼굴 등록"] --> B["등록 기준 저장"]
  B --> C["카메라 입력 · 등록 직원과 비교"]
  C --> D["서버 권한 판정"]
  D --> E["출입 결과 표시 및 기록"]
  E --> F["기록과 관련 영상 조회"]
```

### 2-3. 출입 판정 및 기록 흐름

1. 인증 클라이언트에서 카메라 영상의 얼굴을 등록 직원과 비교
2. 얼굴 식별 후보를 전달하면 서버가 직원·장치·출입 권한 확인
3. 허가·거부 결과를 클라이언트에 표시하고 서버에 출입 이력 기록
4. 관제 화면에서 판정 결과와 관련 영상 조회

### 2-4. 시스템 화면

![왼쪽은 출입 인증 클라이언트, 오른쪽은 서버의 카메라 관제 및 출입 이력.](assets/readme/overview.png)

> 왼쪽은 출입 인증 클라이언트, 오른쪽은 서버의 카메라 관제 및 출입 이력.

## 3. 주요 기능

### 3-1. 안내형 얼굴 등록

- 정면·좌우·상하 자세를 안내해 여러 각도의 얼굴 수집
- 각도와 품질 기준을 만족하는 샘플을 등록에 사용

### 3-2. 직원 식별 및 출입 권한 판정

- 인증 클라이언트에서 얼굴을 비교해 후보를 서버에 전달
- 서버에서 직원·장치·권한을 확인하고 허가 또는 거부 응답

### 3-3. 실시간 관제와 출입 기록 조회

- 서버에서 카메라 영상과 최근 출입 결과 확인
- 출입 기록과 관련된 녹화 영상을 찾아 클립으로 조회

## 4. 문제 해결 및 배운 점

### 4-1. 아래 방향 얼굴 샘플 수집 정체

- **증상** · 얼굴이 검출돼도 아래 방향의 샘플 수집이 진행되지 않는 사례
- **원인·조치** · 분석 요청 주기와 샘플 수집 간격이 다르고 정면 복귀도 대기 시간을 갱신. 정면 복귀와 샘플 수집을 분리하고 시점이 달라지는 경우의 수집 간격을 조정
- **검증** · 합성 입력에서 얕은 각도를 놓치는 경로를 재현하고 회귀 검사 통과. 실제 카메라 개선율 미측정
- **배운 점** · 등록 품질 기준을 조정하기 전에 요청 주기, 대기 상태, 샘플 선택 조건을 함께 추적해야 함

### 4-2. 얼굴 등록 창 종료 중 예외

- **증상** · 등록 창을 닫는 중 이미 종료 중인 창에 다시 `Close()` 호출
- **원인·조치** · 자원 해제의 `await`가 즉시 완료되면 같은 Closing 이벤트 안에서 닫기가 재호출될 수 있음. 다음 Dispatcher 작업으로 종료 예약
- **검증** · 등록 설정 창을 두 번 열고 닫는 진단과 앱 종료 확인
- **배운 점** · 비동기 호출의 완료 시점과 UI 이벤트의 수명을 함께 확인해야 함

## 5. 한계와 개선 방향

**실물 검증**

- **한계** · 빌드·loopback 통신·합성 입력 검사 기록 보유
- **개선 방향** · 다른 PC 간 LAN 연결, 카메라 지연 및 실제 인식 정확도 측정 필요

**출입 장치 연동**

- **한계** · 소프트웨어 권한 판정과 이력 관리 구현
- **개선 방향** · 실물 출입 장치와 연동한 동작 검증 필요

## 6. 프로젝트 구조

```text
.
├─ AccessControl_UI/            # WPF 통합 서버·등록·인증 앱
│  ├─ AccessControlServer/      # 서버와 관제 화면
│  ├─ FaceAI/                   # 통합 Python 얼굴 분석
│  ├─ Database/                 # DB 변경 SQL
│  └─ docs/                     # 실행·설계·검증 문서
└─ AccessControl_FaceAI_Python/ # 초기 독립 얼굴 분석 도구
```

## 7. 설치 및 실행

- [서버·클라이언트 시작 및 연결 안내](AccessControl_UI/docs/guides/STARTUP_UI_12_4_KO.md)
- [AI 실행 환경 및 모델 준비](AccessControl_UI/FaceAI/README.md)
- [실행·검사 명령](AccessControl_UI/docs/guides/COMMANDS.md)

## 8. 관련 문서

- [프로젝트 문서 목차](AccessControl_UI/docs/README.md)
- [아래 방향 등록 수정 및 검증](AccessControl_UI/docs/fixes/GUIDED_DOWN_20261022_KO.md)
- [트러블슈팅 기록](AccessControl_UI/docs/troubleshooting.md)
- [Windows 검증 기록](AccessControl_UI/docs/validation/VALIDATION_STAGE12_4_WINDOWS.md)
