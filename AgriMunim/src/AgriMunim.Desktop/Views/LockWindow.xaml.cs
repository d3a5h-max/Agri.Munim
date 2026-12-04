using System.Windows;
using System.Windows.Input;
using AgriMunim.Desktop.Services;

namespace AgriMunim.Desktop.Views;

public partial class LockWindow : Window
{
    private readonly AppSession _session;

    public LockWindow(AppSession session)
    {
        InitializeComponent();
        _session = session;
        LockTitle.Text = _session.T("lock.title");
        LockPrompt.Text = _session.T("lock.prompt");
        UnlockButton.Content = _session.T("lock.unlock");
        PinBox.Focus();
    }

    private void OnPinKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) OnUnlock(sender, e);
    }

    private void OnUnlock(object sender, RoutedEventArgs e)
    {
        if (_session.VerifyPin(PinBox.Password))
        {
            DialogResult = true;
            return;
        }

        ErrorText.Text = _session.T("lock.wrong");
        ErrorText.Visibility = Visibility.Visible;
        PinBox.Clear();
        PinBox.Focus();
    }
}
