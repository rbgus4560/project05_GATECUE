/*
 * 1. 목적
 *    인증 클라이언트 설정 화면 배치
 *
 * 2. 입력
 *    서버·카메라·녹화 설정 패널과 선택된 설정 분류
 *
 * 3. 주요 기능
 *    서버·카메라·녹화 설정 영역 배치
 */

using System.Windows;

namespace FaceRecognition;

public partial class SettingsWindow : Window
{
    // 기어 메뉴에서 선택한 설정 항목만 표시
    // 표시할 설정 분류 선택
    public void SelectSection(int index)
    {
        index = Math.Clamp(index, 0, 2);
        Section0.Visibility = index == 0 ? Visibility.Visible : Visibility.Collapsed;
        Section1.Visibility = index == 1 ? Visibility.Visible : Visibility.Collapsed;
        Section2.Visibility = index == 2 ? Visibility.Visible : Visibility.Collapsed;
        SectionTitle.Text = new[] { "서버 연결", "카메라·AI", "녹화·보관" }[index];
        Title = "GATEQUE · 클라이언트 설정 · " + SectionTitle.Text;
    }

    // 인스턴스 초기 상태 및 의존성 설정
    public SettingsWindow(UIElement connection, UIElement camera, UIElement recording)
    {
        InitializeComponent();
        SelectSection(0);
        ConnectionHost.Content = connection;
        CameraHost.Content = camera;
        RecordingHost.Content = recording;
        Closed += (_, _) =>
        {
            ConnectionHost.Content = null;
            CameraHost.Content = null;
            RecordingHost.Content = null;
        };
    }
}
