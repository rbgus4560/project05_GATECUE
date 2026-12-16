/*
 * 1. 목적
 *    관리 서버의 목록·설정 패널을 별도 창으로 옮겼다가 닫을 때 돌려주는 공통 창
 *
 * 2. 입력
 *    서버 도구 영역, 창 제목, 원래 화면의 컨테이너
 *
 * 3. 주요 기능
 *    관리 서버의 목록·설정 패널을 별도 창으로 옮겼다가 닫을 때 돌려주는 공통 창
 */

using System.Windows;
using System.Windows.Controls;

namespace AccessControlServer;

// Owns a view while open, then releases it so the same live controls can be reopened safely.
public sealed class ServerToolWindow : Window
{
    // 인스턴스 초기 상태 및 의존성 설정
    public ServerToolWindow(string title, string description, UIElement view)
    {
        Title = title;
        Width = 1100;
        Height = 780;
        MinWidth = 850;
        MinHeight = 600;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        SetResourceReference(BackgroundProperty, "StudioBackground");
        var root = new DockPanel { Margin = new Thickness(22) };
        Content = root;
        var header = new StackPanel { Margin = new Thickness(0, 0, 0, 18) };
        header.Children.Add(
            new TextBlock
            {
                Text = title,
                FontSize = 25,
                FontWeight = FontWeights.Bold
            }
        );
        var caption = new TextBlock
        {
            Text = description,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 6, 0, 0)
        };
        caption.SetResourceReference(TextBlock.ForegroundProperty, "StudioMuted");
        if (!string.IsNullOrWhiteSpace(description)) header.Children.Add(caption);
        DockPanel.SetDock(header, Dock.Top);
        root.Children.Add(header);
        var host = new ContentControl { Content = view };
        root.Children.Add(host);
        Closed += (_, _) => host.Content = null;
    }
}
