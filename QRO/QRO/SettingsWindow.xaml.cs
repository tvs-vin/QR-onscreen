using System.Windows;

namespace QRO
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
            InitializeThemeSelection();
            InitializeQRSettings();
        }

        private void InitializeThemeSelection()
        {
            // Set the appropriate radio button based on current theme
            switch (ThemeManager.CurrentTheme)
            {
                case Theme.Dark:
                    DarkThemeRadio.IsChecked = true;
                    break;
                case Theme.DarkPurple:
                    DarkPurpleThemeRadio.IsChecked = true;
                    break;
                case Theme.Light:
                default:
                    LightThemeRadio.IsChecked = true;
                    break;
            }
        }

        private void InitializeQRSettings()
        {
            AutoCopyCheckBox.IsChecked = SettingsManager.IsAutoCopyEnabled;
            LeftClickQRCheckBox.IsChecked = SettingsManager.IsLeftClickQRDetectEnabled;
        }

        private void LightTheme_Checked(object sender, RoutedEventArgs e)
        {
            ThemeManager.ApplyTheme(Theme.Light);
        }

        private void DarkTheme_Checked(object sender, RoutedEventArgs e)
        {
            ThemeManager.ApplyTheme(Theme.Dark);
        }

        private void DarkPurpleTheme_Checked(object sender, RoutedEventArgs e)
        {
            ThemeManager.ApplyTheme(Theme.DarkPurple);
        }

        private void AutoCopyCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            SettingsManager.IsAutoCopyEnabled = AutoCopyCheckBox.IsChecked ?? false;
        }

        private void LeftClickQRCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            SettingsManager.IsLeftClickQRDetectEnabled = LeftClickQRCheckBox.IsChecked ?? false;
        }

        private void OKButton_Click(object sender, RoutedEventArgs e)
        {
            SettingsManager.SaveSettings();
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
