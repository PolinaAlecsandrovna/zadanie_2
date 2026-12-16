using System.Windows;
using System.Windows.Threading;

namespace ProdLogMinimal;

public partial class App : Application
{
    public App()
    {
        DispatcherUnhandledException += App_DispatcherUnhandledException;
    }

    private static void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        e.Handled = true;
        ErrorLog.Write(e.Exception);
        MessageBox.Show(ErrorText.Describe(e.Exception), "Ошибка",
            MessageBoxButton.OK, MessageBoxImage.Error);
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var login = new LoginWindow();
        if (login.ShowDialog() != true)
        {
            Shutdown();
            return;
        }

        var main = new MainWindow(login.AuthenticatedUser!, login.AuthenticatedRoles);
        MainWindow = main;
        main.Closed += (_, _) => Shutdown();
        main.Show();
    }
}
