using System.IO;
using System.Windows;
using System.Windows.Threading;
using AgriMunim.Data;
using AgriMunim.Desktop.Services;
using AgriMunim.Desktop.Views;

namespace AgriMunim.Desktop;

public partial class App : Application
{
    public static AppSession Session { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        try
        {
            var dataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AgriMunim");
            Directory.CreateDirectory(dataFolder);

            var database = new AppDatabase(Path.Combine(dataFolder, "agrimunim.db"));
            database.Migrate();

            Session = new AppSession(database, new AppLogger(Path.Combine(dataFolder, "logs")));
            Session.Logger.Info("App", $"Started, schema version applied");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"AgriMunim could not open its local database.\n\n{ex.Message}\n\nNothing was changed.",
                "AgriMunim",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        DispatcherUnhandledException += OnUnhandled;

        if (!Session.Business.HasProfile())
        {
            var setup = new SetupWindow(Session);
            if (setup.ShowDialog() != true)
            {
                Shutdown(0);
                return;
            }
        }

        Session.Reload();

        if (Session.PinRequired && !TryUnlock())
        {
            Shutdown(0);
            return;
        }

        var main = new MainWindow(Session);
        MainWindow = main;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        main.Show();
    }

    private static bool TryUnlock()
    {
        var lockWindow = new LockWindow(Session);
        return lockWindow.ShowDialog() == true;
    }

    private void OnUnhandled(object sender, DispatcherUnhandledExceptionEventArgs args)
    {
        Session?.Logger.Error("Unhandled", args.Exception.ToString());
        MessageBox.Show(
            $"Something went wrong and the last action was not completed.\n\nThe problem was written to the error log:\n{Session?.Logger.Folder}",
            "AgriMunim",
            MessageBoxButton.OK,
            MessageBoxImage.Warning);
        args.Handled = true;
    }
}
