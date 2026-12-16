/*
 * 1. 목적
 *    얼굴 등록 중 사용자의 움직임 안내
 *
 * 2. 입력
 *    등록 단계, 방향 상태, 화면 크기
 *
 * 3. 주요 기능
 *    등록 진행 상태와 방향 안내 표시
 */

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace AccessControl.Ai;

// 영상 분석과 분리된 등록 진행 안내 표시
public sealed class EnrollmentMotionGuide : Border
{
    private readonly TextBlock arrow = new()
    {
        FontSize = 38, Foreground = Brushes.LightSkyBlue,
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
        RenderTransform = new TranslateTransform()
    };
    private string? stage;

    // 인스턴스 초기 상태 및 의존성 설정
    public EnrollmentMotionGuide()
    {
        Width = 76;
        Height = 64;
        Margin = new Thickness(0, 0, 16, 0);
        IsHitTestVisible = false;
        Child = arrow;
        Visibility = Visibility.Collapsed;
        Unloaded += (_, _) => ShowStage(null);
    }

    // 현재 시작 단계 표시
    public void ShowStage(string? value)
    {
        if (stage == value) return;
        stage = value;
        var transform = (TranslateTransform)arrow.RenderTransform;
        transform.BeginAnimation(TranslateTransform.XProperty, null);
        transform.BeginAnimation(TranslateTransform.YProperty, null);
        arrow.BeginAnimation(OpacityProperty, null);
        transform.X = transform.Y = 0;
        Visibility = value is null ? Visibility.Collapsed : Visibility.Visible;
        arrow.Text = value switch
        {
            "LEFT" => "←", "RIGHT" => "→", "UP" => "↑", "DOWN" => "↓", _ => "◎"
        };
        if (value is null) return;
        // 40ms 화면 갱신마다 다시 시작하지 않고 방향이 바뀔 때만 애니메이션을 갱신
        var animation = new DoubleAnimation(0, value is "LEFT" or "UP" ? -9 : 9,
            TimeSpan.FromSeconds(.75))
        {
            AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
        };
        if (value is "LEFT" or "RIGHT")
            transform.BeginAnimation(TranslateTransform.XProperty, animation);
        else if (value is "UP" or "DOWN")
            transform.BeginAnimation(TranslateTransform.YProperty, animation);
        else
            arrow.BeginAnimation(OpacityProperty, new DoubleAnimation(.45, 1, TimeSpan.FromSeconds(.75))
            { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever });
    }
}
