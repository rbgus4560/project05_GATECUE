# 얼굴 인식 출입 통제 통합 프로젝트

.NET 10 WPF 관리 서버·얼굴 등록 앱·인증 클라이언트와 Python 얼굴 AI를 연결한다. 현재 기준은 12.4 연결·화면 개선과 12.3 전체 직원 자동 식별이다.

## 실행

- 서버 PC: `Start_Server.cmd`로 빌드하고 서버를 실행한다.
- 카메라 클라이언트 PC: `Start_Client.cmd`로 빌드하고 인증 앱을 실행한다.
- PostgreSQL과 Python 3.11 환경 및 모델 준비가 필요하다. 기존 DB·AppData·모델 캐시는 보존한다.
- [최신 자동 식별 안내](../docs/05_%EA%B8%B0%EB%8A%A5%EA%B3%BC_%EC%BD%94%EB%93%9C/03_%EC%A0%84%EC%B2%B4%EC%A7%81%EC%9B%90_%EC%9E%90%EB%8F%99%EC%8B%9D%EB%B3%84_%EC%84%A4%EC%A0%95.md)를 우선 읽는다. 과거 1:1 직원 선택 절차와 구분한다.

## 문서



- [실행·검사 스크립트 안내](../docs/04_%EC%84%A4%EC%B9%98%EC%99%80_%EC%8B%A4%ED%96%89/01_%EC%84%9C%EB%B2%84%EC%99%80_%ED%81%B4%EB%9D%BC%EC%9D%B4%EC%96%B8%ED%8A%B8_%EC%8B%A4%ED%96%89.md)
- [관련 문서](../README.md#8-관련-문서)
- [시스템 구성](../README.md#2-시스템-구성)
- [변경 기록](CHANGELOG.md)

단계별 검증은 `docs/validation`, 버전 이력은 `docs/history`, 사용 안내는 `docs/guides`, 장애 수정 원문은 `docs/fixes`에 보관한다. 원문 기록의 PASS를 최신 버전의 전체 현장 검증으로 확대하지 않는다.

## 2026-10-22 최신 변경 · 12.4

DB 세션 재사용·선택형 암호화 자동 연결·TCP 자동 시작·저장된 페어링 자동 연결과 UI를 개선했다. [현재 시작 안내](../docs/04_%EC%84%A4%EC%B9%98%EC%99%80_%EC%8B%A4%ED%96%89/02_%EC%84%9C%EB%B2%84_%EC%9E%90%EB%8F%99%EC%97%B0%EA%B2%B0%EA%B3%BC_%ED%99%94%EB%A9%B4%EC%82%AC%EC%9A%A9.md)를 참고한다. 얼굴 식별은 기존 12.3 흐름을 유지한다.

[아래 방향 얼굴 샘플 수집 정체](../README.md#4-1-아래-방향-얼굴-샘플-수집-정체): 앱 재시작 후 새 안내에 따라 실제 카메라 확인 필요.

[등록 방향 안내 애니메이션](../docs/05_%EA%B8%B0%EB%8A%A5%EA%B3%BC_%EC%BD%94%EB%93%9C/06_%EC%96%BC%EA%B5%B4%EB%93%B1%EB%A1%9D_%EB%B0%A9%ED%96%A5%EC%95%88%EB%82%B4_%EC%95%A0%EB%8B%88%EB%A9%94%EC%9D%B4%EC%85%98.md)은 시험 적용이다. 불편하면 등록 화면의 ‘움직이는 방향 안내’를 해제한다.

[실시간 영상 30 FPS 목표 설정과 적용](../docs/05_%EA%B8%B0%EB%8A%A5%EA%B3%BC_%EC%BD%94%EB%93%9C/07_%EC%8B%A4%EC%8B%9C%EA%B0%84%EC%98%81%EC%83%81_30FPS_%EB%AA%A9%ED%91%9C%EC%84%A4%EC%A0%95.md). 앱 재시작 필요, 실제 카메라/네트워크 성능은 추가 확인.

## 폴더 역할

관제 서버, 직원 얼굴 등록 앱, 인증 클라이언트를 하나의 WPF 솔루션으로 구성합니다.

## 핵심 파일과 폴더

- [GATEQUE.sln](GATEQUE.sln) · WPF 솔루션입니다.
- [GATEQUE_Server/README.md](GATEQUE_Server/README.md) · 직원 관리·출입 판정·실시간 관제 서버를 설명합니다.
- [GATEQUE_Enrollment/README.md](GATEQUE_Enrollment/README.md) · 직원 얼굴 등록 앱을 설명합니다.
- [GATEQUE_Client/README.md](GATEQUE_Client/README.md) · 현장 카메라 인증 클라이언트를 설명합니다.
- [Network/](Network/) · 서버와 클라이언트 간 연결 및 메시지 처리를 담습니다.
- [Database/](Database/) · PostgreSQL 관련 변경 SQL을 담습니다.
