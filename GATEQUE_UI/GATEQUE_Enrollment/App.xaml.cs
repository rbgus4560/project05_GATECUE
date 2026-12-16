/*
 * 1. 목적
 *    직원 등록 앱 시작 처리
 *
 * 2. 입력
 *    애플리케이션 시작 이벤트
 *
 * 3. 주요 기능
 *    메인 창 초기화와 앱 종료 흐름 연결
 */

using System.IO;
using System.Windows;

namespace FaceEnrollment;

public partial class App : Application
{
    // 앱 시작 시 메인 창 준비
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        try
        {
            var window = new MainWindow();
            MainWindow = window;
            window.Show();
            ShutdownMode = ShutdownMode.OnMainWindowClose;
        }
        catch (Exception ex)
        {
            string log = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AccessControlSystem",
                "enrollment-startup.log"
            );
            // 오류 창을 띄우기 전에 원인을 기록해 시작 실패를 나중에 확인할 수 있게
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(log)!);
                File.WriteAllText(log, DateTimeOffset.Now + Environment.NewLine + ex);
            }
            catch (Exception) { }

            MessageBox.Show(
                "얼굴 등록 창 초기화 실패\n"
                    + ex.GetBaseException().Message
                    + "\n\n오류 기록: "
                    + log,
                "얼굴 등록 시작 오류",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
            Shutdown(1);
        }
    }
}
