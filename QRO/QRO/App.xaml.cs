using System.Configuration;
using System.Data;
using System.Windows;
using Hardcodet.Wpf.TaskbarNotification;

namespace QRO
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Set default theme to Dark Purple
            ThemeManager.ApplyTheme(Theme.DarkPurple);

            // Get the TaskbarIcon from resources
            var notifyIcon = (TaskbarIcon)FindResource("NotifyIcon");
            if (notifyIcon != null)
            {
                notifyIcon.Visibility = Visibility.Visible;
            }
        }

        public void MenuItem_ScanCode(object sender, RoutedEventArgs e)
        {
            OpenSnippingTool();
        }

        public void MenuItem_QuickScan(object sender, RoutedEventArgs e)
        {
            OpenSnippingTool();
        }

        public void MenuItem_Settings(object sender, RoutedEventArgs e)
        {
            SettingsWindow settingsWindow = new SettingsWindow();
            settingsWindow.Show();
        }

        public void MenuItem_About(object sender, RoutedEventArgs e)
        {
            AboutWindow aboutWindow = new AboutWindow();
            aboutWindow.Show();
        }

        public void MenuItem_QRScanner(object sender, RoutedEventArgs e)
        {
            try
            {
                QRScannerWindow qrScannerWindow = new QRScannerWindow();
                qrScannerWindow.Show();

                // Open snipping tool for QR scanning
                SnippingToolWindow snippingTool = new SnippingToolWindow(handleQRScan: true);
                snippingTool.SetQRScannerWindow(qrScannerWindow);
                snippingTool.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening QR Scanner: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void TaskbarIcon_LeftClick(object sender, RoutedEventArgs e)
        {
            if (SettingsManager.IsLeftClickQRDetectEnabled)
            {
                // Open QR scanner in silent mode
                QRScannerWindow qrScannerWindow = new QRScannerWindow();
                qrScannerWindow.Show();

                // Open snipping tool for QR detection
                SnippingToolWindow snippingTool = new SnippingToolWindow(handleQRScan: true);
                snippingTool.SetQRScannerWindow(qrScannerWindow);
                snippingTool.Show();
            }
            else
            {
                OpenSnippingTool();
            }
        }

        private void OpenSnippingTool()
        {
            SnippingToolWindow snippingTool = new SnippingToolWindow();
            // Don't set Owner so the window is independent from the application's main window
            snippingTool.Show();
        }

        public void MenuItem_Exit(object sender, RoutedEventArgs e)
        {
            Shutdown();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);

            // Clean up taskbar icon
            var notifyIcon = (TaskbarIcon)FindResource("NotifyIcon");
            if (notifyIcon != null)
            {
                notifyIcon.Dispose();
            }
        }
    }

}

