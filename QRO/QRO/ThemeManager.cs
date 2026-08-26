using System;
using System.Windows;
using System.Windows.Media;

namespace QRO
{
    public enum Theme
    {
        Light,
        Dark,
        DarkPurple
    }

    public static class ThemeManager
    {
        private static Theme currentTheme = Theme.Light;

        public static Theme CurrentTheme
        {
            get { return currentTheme; }
            set
            {
                currentTheme = value;
                ApplyTheme(value);
            }
        }

        public static void ApplyTheme(Theme theme)
        {
            var resourceDictionary = new ResourceDictionary();

            switch (theme)
            {
                case Theme.Dark:
                    ApplyDarkTheme();
                    break;
                case Theme.DarkPurple:
                    ApplyDarkPurpleTheme();
                    break;
                case Theme.Light:
                default:
                    ApplyLightTheme();
                    break;
            }

            currentTheme = theme;
        }

        private static void ApplyLightTheme()
        {
            Application.Current.Resources["WindowBackground"] = new SolidColorBrush(Colors.White);
            Application.Current.Resources["TextForeground"] = new SolidColorBrush(Colors.Black);
            Application.Current.Resources["ButtonBackground"] = new SolidColorBrush(Color.FromRgb(0, 120, 212));
            Application.Current.Resources["ButtonForeground"] = new SolidColorBrush(Colors.White);
            Application.Current.Resources["GridBackground"] = new SolidColorBrush(Color.FromRgb(240, 240, 240));
        }

        private static void ApplyDarkTheme()
        {
            Application.Current.Resources["WindowBackground"] = new SolidColorBrush(Color.FromRgb(30, 30, 30));
            Application.Current.Resources["TextForeground"] = new SolidColorBrush(Colors.White);
            Application.Current.Resources["ButtonBackground"] = new SolidColorBrush(Color.FromRgb(0, 120, 212));
            Application.Current.Resources["ButtonForeground"] = new SolidColorBrush(Colors.White);
            Application.Current.Resources["GridBackground"] = new SolidColorBrush(Color.FromRgb(45, 45, 45));
        }

        private static void ApplyDarkPurpleTheme()
        {
            Application.Current.Resources["WindowBackground"] = new SolidColorBrush(Color.FromRgb(20, 12, 28));
            Application.Current.Resources["TextForeground"] = new SolidColorBrush(Color.FromRgb(230, 220, 240));
            Application.Current.Resources["ButtonBackground"] = new SolidColorBrush(Color.FromRgb(120, 60, 180));
            Application.Current.Resources["ButtonForeground"] = new SolidColorBrush(Colors.White);
            Application.Current.Resources["GridBackground"] = new SolidColorBrush(Color.FromRgb(30, 18, 40));
        }
    }
}
