-- 1. 목적
--    직원 삭제 수명 주기 지원
--
-- 2. 입력
--    직원 및 관련 DB 스키마
--
-- 3. 주요 기능
--    삭제 상태 기록에 필요한 스키마 반영

-- 복원 가능한 삭제 대기 상태를 위한 필드만 추가합니다.
-- 이 SQL은 직원 개인정보나 얼굴 특징을 삭제하지 않습니다.
BEGIN;
ALTER TABLE access_control.persons ADD COLUMN IF NOT EXISTS deleted_at timestamptz;
ALTER TABLE access_control.persons ADD COLUMN IF NOT EXISTS delete_after timestamptz;
COMMIT;
