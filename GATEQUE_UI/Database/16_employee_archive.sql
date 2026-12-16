-- 1. 목적
--    직원 보관 상태 지원
--
-- 2. 입력
--    직원 테이블
--
-- 3. 주요 기능
--    직원 보관 관련 스키마 반영

-- 직원 삭제 표시를 추가합니다. 출입 이력과 직원 행은 보존합니다.
-- 기존 DB를 백업하고 관제 서버의 대상 DB인지 확인한 후 한 번 적용합니다.
BEGIN;
ALTER TABLE access_control.persons ADD COLUMN IF NOT EXISTS deleted_at timestamptz;
COMMIT;
