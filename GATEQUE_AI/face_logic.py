# 1. 목적
#    얼굴 특징 비교와 자세 분류의 공통 규칙 제공
#
# 2. 입력
#    얼굴 특징 벡터, 등록 기준, 자세 각도
#
# 3. 주요 기능
#    벡터 정규화, 코사인 거리 계산, 등록 방향 판정

"""Pure numerical logic; no camera, model download, or database access."""

from dataclasses import dataclass, field
import numpy as np

POSES = ("FRONT", "UP", "DOWN", "LEFT", "RIGHT")
NINE_POSES = (
    "FRONT",
    "UP",
    "UP_RIGHT",
    "RIGHT",
    "DOWN_RIGHT",
    "DOWN",
    "DOWN_LEFT",
    "LEFT",
    "UP_LEFT",
)
GUIDED_POSES = ("FRONT", "LEFT", "LEFT#2", "RIGHT", "RIGHT#2", "UP", "UP#2", "DOWN", "DOWN#2")
PIPELINE_ID = "arcface512_df093_dlibfast480_eyealign_v1"


# 등록에 필요한 얼굴 기준 수집 완료 여부 확인
def complete_reference(features):
    return isinstance(features, dict) and set(features) in (
        set(POSES),
        set(NINE_POSES),
        set(GUIDED_POSES),
    )


# 등록 얼굴 기준의 구조와 특징 벡터 검증
def validate_reference(reference):
    if not isinstance(reference, dict) or reference.get("pipeline") != PIPELINE_ID:
        raise ValueError("Incompatible face preprocessing/model version")
    features = reference.get("features")
    if not complete_reference(features):
        raise ValueError("Complete legacy five, nine directions, or guided nine samples required")
    return {pose: unit_embedding(value).copy() for pose, value in features.items()}


# 얼굴 특징의 길이 정규화
def unit_embedding(value):
    a = np.asarray(value, dtype=np.float64)
    if a.shape != (512,) or not np.isfinite(a).all():
        raise ValueError("Expected 512 finite ArcFace values")
    norm = np.linalg.norm(a)
    if not np.isfinite(norm) or norm <= 1e-12:
        raise ValueError("Invalid embedding norm")
    return a / norm


# 두 특징 벡터 사이의 코사인 거리 계산
def cosine_distance(a, b):
    return float(np.clip(1.0 - np.dot(unit_embedding(a), unit_embedding(b)), 0, 2))


# 입력 얼굴과 등록 기준 간 거리 계산
def reference_distances(feature, references):
    """하나의 입력 특징을 정규화한 뒤 각 등록 샘플과의 거리를 반환합니다."""
    # 동일 입력을 샘플마다 다시 정규화하지 않습니다 / 등록 샘플의 검증과
    # 딕셔너리 순서는 유지해 잘못된 특징 거부와 동점 선택 규칙을 보존
    query = unit_embedding(feature)
    return {
        pose: float(np.clip(1.0 - np.dot(query, unit_embedding(value)), 0, 2))
        for pose, value in references.items()
    }


# 자세 각도를 기준으로 얼굴 방향 분류
def classify_pose(pitch, yaw, roll, pitch_sign=1, yaw_sign=1):
    if not np.isfinite([pitch, yaw, roll]).all():
        return "UNKNOWN"
    p, y = pitch * pitch_sign, yaw * yaw_sign
    if abs(roll) > 12:
        return "UNKNOWN"
    if abs(p) <= 12 and abs(y) <= 12:
        return "FRONT"
    if abs(y) <= 12 and 18 <= abs(p) <= 35:
        return "UP" if p < 0 else "DOWN"
    if abs(p) <= 12 and 18 <= abs(y) <= 40:
        return "LEFT" if y < 0 else "RIGHT"
    return "UNKNOWN"


# 등록 가능한 자세 범위와 방향 분류
def classify_coverage_pose(pitch, yaw, roll, pitch_sign=1, yaw_sign=1):
    """3x3 angle coverage with neutral bands; never force excessive rotation."""
    if not np.isfinite([pitch, yaw, roll]).all() or abs(roll) > 12:
        return "UNKNOWN"
    p, y = pitch * pitch_sign, yaw * yaw_sign
    row = "" if abs(p) <= 10 else ("UP" if p < 0 else "DOWN") if 12 <= abs(p) <= 30 else None
    column = "" if abs(y) <= 10 else ("LEFT" if y < 0 else "RIGHT") if 15 <= abs(y) <= 35 else None
    if row is None or column is None:
        return "UNKNOWN"
    return "_".join(value for value in (row, column) if value) or "FRONT"


@dataclass
class Enrollment:
    active: dict = field(default_factory=dict)
    pending: dict | None = None

    # 현재 단계에서 요구되는 등록 방향 확인
    @property
    def expected(self):
        return POSES[len(self.pending)] if self.pending is not None else None

    # 작업 시작
    def start(self):
        self.pending = {}

    # 취소
    def cancel(self):
        self.pending = None

    # 현재 방향의 얼굴 샘플 수집
    def capture(self, pose, feature):
        if self.pending is None or pose != self.expected:
            raise ValueError("Wrong registration direction")
        vector = unit_embedding(feature)
        self.pending[pose] = vector.copy()
        if len(self.pending) == len(POSES):
            self.active = {k: v.copy() for k, v in self.pending.items()}
            self.pending = None
            return True
        return False

    # 입력 얼굴 특징을 등록 기준과 비교
    def compare(self, feature, threshold):
        if not complete_reference(self.active):
            raise ValueError("Complete reference required")
        if not np.isfinite(threshold) or not 0 < threshold < 2:
            raise ValueError("Invalid cosine distance threshold")
        distances = reference_distances(feature, self.active)
        nearest = min(distances, key=distances.get)
        distance = distances[nearest]
        return distance, nearest.split("#")[0], distance <= threshold


@dataclass
class ContinuousEnrollment(Enrollment):
    """Front anchor first, then eight sectors in any order; commit only all nine."""

    # 현재 단계에서 요구되는 등록 방향 확인
    @property
    def expected(self):
        if self.pending is None:
            return None
        return next((pose for pose in NINE_POSES if pose not in self.pending), None)

    # 현재 방향의 얼굴 샘플 수집
    def capture(self, pose, feature):
        if self.pending is None or pose not in NINE_POSES or pose in self.pending:
            raise ValueError("Direction missing or already collected")
        if not self.pending and pose != "FRONT":
            raise ValueError("Look FRONT first")
        vector = unit_embedding(feature)
        front = self.pending.get("FRONT")
        if front is not None and cosine_distance(front, vector) > 0.60:
            raise ValueError("Face differs from initial FRONT; improve pose/light")
        self.pending[pose] = vector.copy()
        if set(self.pending) == set(NINE_POSES):
            self.active = {k: v.copy() for k, v in self.pending.items()}
            self.pending = None
            return True
        return False
