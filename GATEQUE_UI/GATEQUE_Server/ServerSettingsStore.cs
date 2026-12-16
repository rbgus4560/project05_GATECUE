/*
 * 1. 목적
 *    서버 DB 연결 설정 보관 및 복원
 *
 * 2. 입력
 *    DB 접속 정보, TCP 포트, Windows 사용자 설정 경로
 *
 * 3. 주요 기능
 *    설정 직렬화, 자격 증명 보호, 설정 조회
 */

using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("StartupChecks")]

namespace AccessControlServer;

// 사용자가 자동 연결을 선택한 경우에만 암호화된 DB 접속 정보 저장
internal sealed record ServerStartupSettings(DatabaseEndpoint Endpoint, string Password, int TcpPort);

internal sealed class ServerSettingsStore
{
    private string PathName { get; }
    // 인스턴스 초기 상태 및 의존성 설정
    public ServerSettingsStore(string? directory = null) => PathName = Path.Combine(
        directory ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AccessControlSystem"),
        "server-startup.bin");
    private static readonly byte[] Purpose = Encoding.UTF8.GetBytes("AccessControl.ServerStartup.v1");

    // 저장 데이터 읽기
    public ServerStartupSettings? Load()
    {
        if (!File.Exists(PathName)) return null;
        var bytes = ProtectedData.Unprotect(File.ReadAllBytes(PathName), Purpose, DataProtectionScope.CurrentUser);
        return JsonSerializer.Deserialize<ServerStartupSettings>(bytes)
            ?? throw new InvalidDataException("서버 시작 설정을 읽을 수 없습니다.");
    }

    // 현재 설정 저장
    public void Save(ServerStartupSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(PathName)!);
        var encrypted = ProtectedData.Protect(JsonSerializer.SerializeToUtf8Bytes(settings), Purpose, DataProtectionScope.CurrentUser);
        File.WriteAllBytes(PathName + ".tmp", encrypted);
        File.Move(PathName + ".tmp", PathName, true);
    }

    // 저장된 연결 정보 제거
    public void Forget()
    {
        if (File.Exists(PathName)) File.Delete(PathName);
    }
}
