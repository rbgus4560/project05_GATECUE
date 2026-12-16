/*
 * 1. 목적
 *    직원별 인증 기준 조회 화면 배치
 *
 * 2. 입력
 *    직원 목록과 읽기 전용 얼굴 인증 기준
 *
 * 3. 주요 기능
 *    직원 목록 및 읽기 전용 기준 표시
 */

using System.Windows;
using System.Windows.Controls;
using AccessControl.Faces;

namespace FaceRecognition;

public partial class UsersWindow : Window
{
    private List<FaceEmployee> people = [];
    private readonly Action<FaceEmployee> select;
    private readonly CancellationTokenSource lifetime = new();
    private bool closing,
        busy;

    // 인스턴스 초기 상태 및 의존성 설정
    public UsersWindow(UIElement referenceControls, Action<FaceEmployee> selected)
    {
        InitializeComponent();
        ReferenceHost.Content = referenceControls;
        select = selected;
        Loaded += async (_, _) => await LoadAsync();
        Closed += (_, _) =>
        {
            closing = true;
            lifetime.Cancel();
            ReferenceHost.Content = null;
            lifetime.Dispose();
        };
    }

    // 조회 조건에 따라 항목 선별
    private void Filter(object sender, RoutedEventArgs e) => Refresh();

    // 갱신
    private void Refresh()
    {
        var q = Search.Text.Trim();
        Users.ItemsSource = people
            .Where(p =>
                p.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                || p.EmployeeNo.Contains(q, StringComparison.OrdinalIgnoreCase)
            )
            .ToList();
    }

    // 현재 조건으로 목록 다시 조회
    private async void Reload(object sender, RoutedEventArgs e) => await LoadAsync();

    // 저장 데이터 읽기
    private async Task LoadAsync()
    {
        if (busy)
            return;
        busy = true;
        ReloadButton.IsEnabled = false;
        try
        {
            var reply = await FaceApi.CallAsync(new FaceRequest(), lifetime.Token);
            if (closing)
                return;
            people = reply.Employees ?? [];
            Refresh();
            Status.Text =
                $"DB 직원 {people.Count}명 · 직원 정보/권한 수정 후 목록을 새로고침하세요.";
        }
        catch (Exception ex)
        {
            if (!closing)
                Status.Text = "조회 실패: " + ex.Message;
        }
        finally
        {
            busy = false;
            if (!closing)
                ReloadButton.IsEnabled = true;
        }
    }

    // 직원 선택
    private void SelectEmployee(object sender, SelectionChangedEventArgs e)
    {
        if (Users.SelectedItem is FaceEmployee person)
            select(person);
    }
}
