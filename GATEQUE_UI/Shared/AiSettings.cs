/*
 * 1. 목적
 *    앱 역할별 얼굴 AI 실행 설정 관리
 *
 * 2. 입력
 *    앱 역할, 저장된 JSON 설정, 설치 경로
 *
 * 3. 주요 기능
 *    Python·모델 캐시 경로 탐색, 카메라 설정 읽기 및 저장
 */

using System.IO;
using System.Text.Json;

namespace AccessControl.Ai;

public sealed class AiSettings
{
    public string Python { get; set; } =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "anaconda3",
            "envs",
            "access_face_ai",
            "python.exe"
        );
    public string AiDirectory { get; set; } = FindAiDirectory();
    public string ModelHome { get; set; } = FindModelHome();
    public string CameraDisplayName { get; set; } = "CAM-01 · 출입구";
    public int Camera { get; set; }
    public string Backend { get; set; } = "dshow";
    public bool ReverseYaw { get; set; }
    public bool ReversePitch { get; set; }

    // 현재 실행 위치에서 WPF 연동용 AI 폴더 탐색
    private static string FindAiDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            // 빌드 출력 폴더에서 상위 폴더를 순회하며 UI와 같은 위치의 AI 폴더 탐색
            var candidate = Path.Combine(directory.FullName, "GATEQUE_AI");
            if (File.Exists(Path.Combine(candidate, "wpf_bridge.py")))
                return candidate;
            directory = directory.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, "GATEQUE_AI");
    }

    // 기존 모델 캐시와 현재 프로젝트 캐시 위치 확인
    private static string FindModelHome()
    {
        var oldCache = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            "AccessControl_FaceAI_Python",
            "face_ai_python",
            "model_cache"
        );
        return Directory.Exists(oldCache)
            ? oldCache
            : Path.Combine(FindAiDirectory(), "model_cache");
    }

    // 앱 역할에 따른 AI 설정 JSON 경로 구성
    private static string SettingsPath(string role) =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AccessControlSystem",
            $"ai-{role}.json"
        );

    // 역할별 AI 설정 읽기 및 이전 AI 경로 보정
    public static AiSettings Load(string role)
    {
        try
        {
            var value = JsonSerializer.Deserialize<AiSettings>(
                File.ReadAllText(SettingsPath(role))
            );
            if (value is not null)
            {
                // 카메라 설정과 모델 캐시는 유지하고 이전 AI 경로만 교체
                var packageAi = FindAiDirectory();
                var savedDirectory = value.AiDirectory ?? string.Empty;
                var savedFolder = Path.GetFileName(Path.TrimEndingDirectorySeparator(savedDirectory));
                if (string.Equals(savedFolder, "FaceAI", StringComparison.OrdinalIgnoreCase)
                    || !File.Exists(Path.Combine(savedDirectory, "wpf_bridge.py")))
                    value.AiDirectory = packageAi;

                return value;
            }
        }
        catch { }

        return new AiSettings { Camera = 0 };
    }

    // 역할별 AI 설정을 JSON 파일로 저장
    public void Save(string role)
    {
        var path = SettingsPath(role);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(
            path,
            JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true })
        );
    }
}
