/*
 * 1. 목적
 *    등록용 카메라 설정·AI 진단 패널을 별도 창에 표시
 *
 * 2. 입력
 *    등록 카메라 설정값과 AI 진단 상태
 *
 * 3. 주요 기능
 *    등록용 카메라 설정·AI 진단 패널을 별도 창에 표시
 */

using System.Windows;
using System.Windows.Controls;

namespace FaceEnrollment;

public sealed class EnrollmentSettingsWindow : Window
{
    // 인스턴스 초기 상태 및 의존성 설정
    public EnrollmentSettingsWindow(UIElement view)
    {
        Title = "등록 카메라 설정·진단";
        Width = 900;
        Height = 760;
        MinWidth = 700;
        MinHeight = 500;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var root = new DockPanel { Margin = new Thickness(22) };
        Content = root;
        var heading = new TextBlock
        {
            Text = "카메라 설정·분석 상세",
            FontSize = 24,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 0, 0, 18)
        };
        DockPanel.SetDock(heading, Dock.Top);
        root.Children.Add(heading);
        var host = new ContentControl { Content = view };
        root.Children.Add(
            new ScrollViewer
            {
                Content = host,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            }
        );
        Closed += (_, _) => host.Content = null;
    }
}
