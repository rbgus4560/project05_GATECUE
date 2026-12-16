# 1. 목적
#    등록 직원 전체를 대상으로 얼굴 식별
#
# 2. 입력
#    직원별 얼굴 특징, 입력 얼굴 특징, 판정 임계값
#
# 3. 주요 기능
#    특징 목록 일괄 교체, 직원별 거리 비교, 모호한 결과 보류

"""Atomic employee gallery and bounded, vectorized 1:N cosine matching."""

import uuid
import numpy as np
from face_logic import validate_reference, unit_embedding

MAX_PEOPLE = 1000
AMBIGUITY_MARGIN = 0.05


class FaceGallery:
    # 인스턴스 초기 상태 및 의존성 설정
    def __init__(self):
        self.people = {}
        self.version = ""
        self.pending = None
        self.expected = 0
        self.pending_version = ""
        self.matrix = None
        self.ranges = []

    # 직원 목록의 갱신 진행 여부 확인
    @property
    def updating(self):
        return self.pending is not None

    # 직원 특징 목록의 일괄 수신 시작
    def begin(self, value):
        version = str(uuid.UUID(value["gallery_id"]))
        count = value["count"]
        if isinstance(count, bool) or not isinstance(count, int) or not 0 <= count <= MAX_PEOPLE:
            raise ValueError("Invalid employee count")
        self.pending, self.expected, self.pending_version = {}, count, version

    # 수신 중인 직원 목록에 특징 추가
    def add(self, value):
        if self.pending is None:
            raise ValueError("Gallery batch not started")
        person = str(uuid.UUID(value["person_id"]))
        if person in self.pending or len(self.pending) >= self.expected:
            raise ValueError("Duplicate or excess employee")
        reference = validate_reference(value["reference"])
        self.pending[person] = reference

    # 수신한 직원 수와 배치 ID가 일치할 때만 기존 검색 행렬을 교체
    # 수신을 마친 직원 목록의 검증 및 반영
    def commit(self, value):
        # 전송 도중 수신한 일부 직원 특징으로 판정하는 상황 방지
        if (
            self.pending is None
            or str(uuid.UUID(value["gallery_id"])) != self.pending_version
            or len(self.pending) != self.expected
        ):
            raise ValueError("Incomplete employee gallery")
        # Prepare everything before the atomic swap. Scores are grouped by person,
        # so two poses belonging to one employee do not create false ambiguity.
        vectors, ranges = [], []
        for person, features in self.pending.items():
            start = len(vectors)
            vectors.extend(features.values())
            ranges.append((person, list(features), start, len(vectors)))
        matrix = np.asarray(vectors, dtype=np.float64) if vectors else None
        self.people, self.version = self.pending, self.pending_version
        self.matrix, self.ranges, self.pending = matrix, ranges, None

    # 같은 직원의 자세별 샘플 중 가장 가까운 거리를 직원 점수로 사용
    # 직원별 얼굴 거리를 비교하고 식별 모호성 판정
    def compare(self, feature, threshold=0.45):
        if self.updating or self.matrix is None:
            return None
        feature = unit_embedding(feature)
        distances = np.clip(1 - self.matrix @ feature, 0, 2)
        ranked = []
        for person, poses, start, end in self.ranges:
            index = int(np.argmin(distances[start:end]))
            ranked.append((float(distances[start + index]), person, poses[index], end - start))
        ranked.sort(key=lambda row: (row[0], row[1]))
        best = ranked[0]
        runner_up = ranked[1][0] if len(ranked) > 1 else None
        ambiguous = (
            best[0] <= threshold
            and runner_up is not None
            and runner_up - best[0] < AMBIGUITY_MARGIN
        )
        return {
            "distance": best[0],
            "person_id": best[1],
            "pose": best[2].split("#")[0],
            "sample_count": best[3],
            "runner_up_distance": runner_up,
            "result": "AMBIGUOUS" if ambiguous else "MATCH" if best[0] <= threshold else "NO_MATCH",
        }
