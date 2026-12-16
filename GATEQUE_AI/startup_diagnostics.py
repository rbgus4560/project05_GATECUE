# 1. 목적
#    얼굴 AI 초기화 지연 진단
#
# 2. 입력
#    작업 스레드, 시작 상태, 제한 시간
#
# 3. 주요 기능
#    작업 스택 조회, 시작 단계 및 지연 상태 기록

"""Bounded, value-free stack snapshots for a stalled AI startup thread."""

import sys
import traceback
import contextlib
import threading
import time


# 작업 스레드의 현재 호출 스택 조회
def worker_stack(worker, elapsed, stream=None):
    """Log code locations only: never frames, feature values, or frame locals."""
    stream = sys.stderr if stream is None else stream
    ident = getattr(worker, "ident", None)
    frame = sys._current_frames().get(ident) if ident is not None else None
    print(f"[startup diagnostic 6.2] AI waiting {elapsed:.0f}s", file=stream, flush=True)
    if frame is None:
        print(
            "[startup diagnostic 6.2] No in-process worker frame available", file=stream, flush=True
        )
        return False
    try:
        # The innermost calls identify the active import, lock or native call.
        for line in traceback.format_stack(frame, limit=10):
            print(line.rstrip(), file=stream, flush=True)
        print("[startup diagnostic 6.2] End of AI worker stack", file=stream, flush=True)
    finally:
        del frame
    return True


# AI 시작 완료 여부와 지연 시간 감시
@contextlib.contextmanager
def watch_startup(label, interval=45, stream=None):
    """Monitor the thread doing native imports, even before the camera opens."""
    output = sys.stderr if stream is None else stream
    owner = threading.current_thread()
    finished = threading.Event()
    started = time.monotonic()

    # 초기화 대기 중 작업 스택과 시작 상태 기록
    def monitor():
        while not finished.wait(interval):
            print("[startup 6.3] Still preparing: " + label, file=output, flush=True)
            worker_stack(owner, time.monotonic() - started, output)

    watcher = threading.Thread(target=monitor, name="StartupDiagnostic", daemon=True)
    watcher.start()
    try:
        yield
    finally:
        finished.set()
        watcher.join(1)
