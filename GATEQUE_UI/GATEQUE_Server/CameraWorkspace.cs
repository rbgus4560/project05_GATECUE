/*
 * 1. 목적
 *    관제 화면의 카메라 배치 관리
 *
 * 2. 입력
 *    카메라 표시 순서, 관제 격자 배치, 로컬 JSON
 *
 * 3. 주요 기능
 *    카메라 배치 저장 및 복원
 */

using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AccessControlServer;

public sealed class CameraWorkspace
{
    public string?[] Slots { get; set; } = new string?[] { "CAM-01", null, null, null, null, null, null, null, null };
    private static string FilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AccessControlSystem", "server-camera-layout.json");
    // 저장 데이터 읽기
    public static CameraWorkspace Load()
    {
        try
        {
            var value = JsonSerializer.Deserialize<CameraWorkspace>(File.ReadAllText(FilePath));
            if (value?.Slots is { Length: 9 })
            {
                bool used = false;
                for (int i = 0; i < 9; i++)
                {
                    if (value.Slots[i] != "CAM-01" || used) value.Slots[i] = null;
                    else used = true;
                }
                return value;
            }
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
        return new();
    }
    // 현재 설정 저장
    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        string temporary = FilePath + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temporary, FilePath, true);
    }
}
