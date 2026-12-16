/*
 * 1. 목적
 *    출입 이벤트의 시각과 카메라를 검증해 재생할 녹화 구간을 찾습니다
 *
 * 2. 입력
 *    출입 이벤트 시각, 카메라 식별자, 녹화 구간 목록
 *
 * 3. 주요 기능
 *    출입 이벤트의 시각과 카메라를 검증해 재생할 녹화 구간을 찾습니다
 */

using AccessControl.Faces;
using Npgsql;

namespace AccessControlServer;

public sealed partial class FaceDatabase
{
    // 재생 이벤트 처리
    public async Task<EventPlaybackRequest> PlaybackEventAsync(
        Guid eventId,
        CancellationToken token
    )
    {
        await using var connection = await OpenAsync(token);
        await using var cmd = new NpgsqlCommand(
            """
            SELECT a.event_id,c.camera_code,a.event_time,a.result,a.reason_code,p.employee_no,p.name
            FROM access_control.access_events a JOIN access_control.cameras c ON c.camera_id=a.camera_id
            LEFT JOIN access_control.persons p ON p.person_id=a.person_id
            WHERE a.event_id=@id
            """,
            connection
        );
        cmd.Parameters.AddWithValue("id", eventId);
        await using var reader = await cmd.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token))
            throw new InvalidOperationException("DB에서 선택한 출입 기록을 찾을 수 없습니다.");
        if (reader.GetString(1) != "CAM-01")
            throw new InvalidOperationException("현재 재생은 CAM-01 녹화만 지원합니다.");
        string person = reader.IsDBNull(5)
            ? "미등록/불일치"
            : reader.GetString(5) + " · " + reader.GetString(6);
        string summary = $"출입 기록 · {person} · {reader.GetString(3)} / {reader.GetString(4)}";
        return new EventPlaybackRequest
        {
            EventId = reader.GetGuid(0),
            CameraCode = reader.GetString(1),
            EventTime = new DateTimeOffset(
                DateTime.SpecifyKind(reader.GetDateTime(2), DateTimeKind.Utc)
            ),
            Summary = summary.Length > 200 ? summary[..200] : summary
        };
    }
}
