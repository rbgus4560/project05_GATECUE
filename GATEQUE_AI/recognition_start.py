# 1. 목적
#    식별 시작에 사용할 정면 자세 기준 수집
#
# 2. 입력
#    연속 프레임의 얼굴 자세
#
# 3. 주요 기능
#    정면 유지 여부 확인, 자세 기준 확정 및 초기화

"""Single-face neutral-pose gate for automatic recognition startup.
This estimates pose only; identity and access permission are still decided separately.
"""

import numpy as np


class NeutralPoseGate:
    # 인스턴스 초기 상태 및 의존성 설정
    def __init__(self):
        self.reset()

    # 내부 상태 초기화
    def reset(self):
        self.anchor = None
        self.since = self.last = None
        self.count = 0

    # 정면 범위·자세 변화·프레임 간격을 함께 확인 / 같은 분석 결과의 재표시는 안정화 횟수를 늘리지 못
    # 연속 프레임의 정면 자세 수집과 초기 자세 기준 확정
    def offer(self, rotation, captured_at, angles):
        raw = np.asarray(angles(rotation, np.eye(3)), dtype=float)
        # Refuse sideways/downward/rolled startup; do not label any first face FRONT.
        if raw.shape != (3,) or not np.isfinite(raw).all() or np.any(np.abs(raw) > [20, 18, 12]):
            self.reset()
            return False
        if self.anchor is not None:
            drift = np.asarray(angles(rotation, self.anchor), dtype=float)
            if (
                self.last is None
                or not 0 < captured_at - self.last <= 1.5
                or not np.isfinite(drift).all()
                or np.max(np.abs(drift)) > 4
            ):
                self.reset()
        if self.anchor is None:
            self.anchor = rotation.copy()
            self.since = captured_at
        self.count += 1
        self.last = captured_at
        return self.count >= 3 and captured_at - self.since >= 0.8
