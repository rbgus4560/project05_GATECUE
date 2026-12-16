-- 1. 목적
--    클라이언트 녹화 메타데이터 저장 지원
--
-- 2. 입력
--    기존 녹화 구간 스키마
--
-- 3. 주요 기능
--    클라이언트 원본 기록에 필요한 컬럼 추가

BEGIN;
SET LOCAL lock_timeout='5s';
ALTER TABLE access_control.recording_segments ADD COLUMN IF NOT EXISTS client_metadata JSONB;
COMMIT;
-- Client original file keys use client://CAM-01/<segment UUID>; they are not server paths.
SELECT column_name,data_type FROM information_schema.columns
WHERE table_schema='access_control' AND table_name='recording_segments' AND column_name='client_metadata';
