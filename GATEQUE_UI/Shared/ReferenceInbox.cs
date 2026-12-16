/*
 * 1. 목적
 *    이전 단일 기준 전달 경로의 메모리 보관함
 *
 * 2. 입력
 *    수신한 단일 얼굴 기준과 적용 대기 상태
 *
 * 3. 주요 기능
 *    AI 준비·재연결 시 적용 대기 상태를 관리
 */

using System.IO;
using System.Text.Json;

namespace AccessControl.Ai;

public sealed record ReferenceSnapshot(JsonElement Reference, string Label);

// Accessed only on the UI thread. Keeps one validated handoff in memory until
// AI is ready; reconnecting the camera requeues it without writing features.
public sealed class ReferenceInbox
{
    private ReferenceSnapshot? current;
    private bool pending;
    public int Count => current?.Reference.GetProperty("features").EnumerateObject().Count() ?? 0;
    public bool HasReference => current is not null;
    public bool HasPending => current is not null && pending;
    public string Label => current?.Label ?? "";

    // 수신
    public void Receive(JsonElement reference, string label)
    {
        ReferencePipe.Validate(reference);
        if (label.Length > 180)
            throw new InvalidDataException("표시 정보 길이 초과");
        var accepted = new ReferenceSnapshot(reference.Clone(), label);
        current = accepted;
        pending = true;
    }

    // 적용 대기 중인 기준 인출
    public bool TryTakePending(out ReferenceSnapshot? value)
    {
        value = HasPending ? current : null;
        if (value is null)
            return false;
        pending = false;
        return true;
    }

    // 완료하지 않은 작업을 다음 시도 대상으로 등록
    public void Requeue() => pending = current is not null;

    // 초기화
    public void Clear()
    {
        current = null;
        pending = false;
    }
}
