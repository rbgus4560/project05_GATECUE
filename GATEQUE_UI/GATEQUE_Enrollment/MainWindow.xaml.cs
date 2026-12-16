/*
 * 1. 목적
 *    직원 선택부터 얼굴 등록 저장까지 진행
 *
 * 2. 입력
 *    직원 목록, 등록 샘플, 저장 요청
 *
 * 3. 주요 기능
 *    직원 선택, 방향별 얼굴 등록, DB 저장 요청
 */

using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using AccessControl.Ai;
using AccessControl.Faces;

namespace FaceEnrollment;

public partial class MainWindow : Window
{
    private readonly FaceAiPanel panel = new("enrollment");
    private readonly CancellationTokenSource lifetime = new();
    private bool closing,
        busy;
    private EnrollmentSettingsWindow? settingsWindow;

    // 인스턴스 초기 상태 및 의존성 설정
    public MainWindow()
    {
        InitializeComponent();
        AiHost.Content = panel;
        Loaded += (_, _) => AccessControl.Preview.UiPreviewCapture.Queue(this);
        EnrollmentControlsHost.Content = panel.EnrollmentControls;
        panel.StateUpdated += (state, fresh) =>
        {
            bool ready = fresh && state.ReferenceCount is 5 or 9 && !state.Enrolling && !busy;
            SaveFace.IsEnabled =
                ready && FaceEmployees.SelectedItem is FaceEmployee { Active: true };
        };
    }

    // 설정 표시
    private void ShowSettings(object sender, RoutedEventArgs e)
    {
        if (settingsWindow is not null)
        {
            if (settingsWindow.WindowState == WindowState.Minimized)
                settingsWindow.WindowState = WindowState.Normal;
            settingsWindow.Activate();
            return;
        }

        settingsWindow = new EnrollmentSettingsWindow(panel.OperationsView) { Owner = this };
        settingsWindow.Closed += (_, _) => settingsWindow = null;
        settingsWindow.Show();
    }

    // 직원 선택
    private void SelectEmployee(object sender, SelectionChangedEventArgs e)
    {
        Employee.IsReadOnly = PersonName.IsReadOnly = true;
        if (FaceEmployees.SelectedItem is not FaceEmployee)
        {
            Employee.Clear();
            PersonName.Clear();
        }

        if (FaceEmployees.SelectedItem is FaceEmployee person)
        {
            Employee.Text = person.EmployeeNo;
            PersonName.Text = person.Name;
        }
    }

    // 작업 상태에 따른 입력 가능 여부 설정
    private void SetBusy(bool value)
    {
        busy = value;
        Employee.IsEnabled =
            PersonName.IsEnabled =
            FaceEmployees.IsEnabled =
            RefreshEmployees.IsEnabled =
                !value;
        SaveFace.IsEnabled = false;
    }

    // 직원 읽기
    private async void LoadEmployees(object sender, RoutedEventArgs e)
    {
        if (busy)
            return;
        SetBusy(true);
        try
        {
            var reply = await FaceApi.CallAsync(new FaceRequest(), lifetime.Token);
            if (closing)
                return;
            FaceEmployees.ItemsSource = reply.Employees;
            FaceEmployees.SelectedIndex = -1;
            Status.Text =
                $"DB 직원 {reply.Employees?.Count ?? 0}명 조회 · 얼굴을 등록할 직원을 선택하세요.";
        }
        catch (Exception ex)
        {
            if (!closing)
                Status.Text = "직원 조회 실패: " + ex.Message;
        }
        finally
        {
            if (!closing)
                SetBusy(false);
        }
    }

    // 수집한 얼굴 샘플의 DB 저장 요청
    private async void SaveDatabase(object sender, RoutedEventArgs e)
    {
        if (busy || FaceEmployees.SelectedItem is not FaceEmployee person)
            return;
        if (
            person.EnrollmentId is not null
            && MessageBox.Show(
                "이 직원의 기존 얼굴 등록을 새 자동 선택 샘플로 교체합니다. 기존 등록 이력은 보존됩니다.",
                "얼굴 재등록",
                MessageBoxButton.YesNo
            ) != MessageBoxResult.Yes
        )
            return;
        SetBusy(true);
        try
        {
            Status.Text = "자동 선택한 특징 준비 및 DB 저장 중…";
            var reference = await panel.ExportReferenceAsync(lifetime.Token);
            var reply = await FaceApi.CallAsync(
                new FaceRequest
                {
                    Operation = "save",
                    PersonId = person.PersonId,
                    ExpectedEnrollmentId = person.EnrollmentId,
                    Reference = reference
                },
                lifetime.Token
            );
            if (closing)
                return;
            var face =
                reply.Face ?? throw new InvalidOperationException("서버 저장 응답이 없습니다.");
            if (face.PersonId != person.PersonId || face.EnrollmentId == Guid.Empty)
                throw new InvalidOperationException("저장된 직원 응답이 일치하지 않습니다.");
            FaceEmployees.ItemsSource = new[] { person with { EnrollmentId = face.EnrollmentId } };
            FaceEmployees.SelectedIndex = 0;
            Status.Text =
                $"DB 저장 완료 · {face.EmployeeNo} · {face.Name} · {FaceApi.ReferencePoses(face.Reference).Length}/{FaceApi.ReferencePoses(face.Reference).Length}. 클라이언트에 새 얼굴 기준이 자동 동기화됩니다.";
        }
        catch (Exception ex)
        {
            if (!closing)
                Status.Text = "DB 저장 실패: " + ex.Message;
        }
        finally
        {
            if (!closing)
                SetBusy(false);
        }
    }

    // 창 종료 시 사용 중인 연결·작업 정리
    private async void WindowClosing(object? sender, CancelEventArgs e)
    {
        if (closing)
            return;
        e.Cancel = true;
        closing = true;
        lifetime.Cancel();
        settingsWindow?.Close();
        await panel.DisposeAsync();
        lifetime.Dispose();
        // DisposeAsync가 즉시 끝나도 Closing 이벤트가 반환된 뒤 창을 닫아 재진입을 피
        _ = Dispatcher.BeginInvoke(new Action(Close));
    }
}
