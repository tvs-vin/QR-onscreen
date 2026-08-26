using System;
using System.IO;
using System.Text.Json;

namespace QRO
{
    public static class SettingsManager
    {
        private static readonly string settingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "QRO",
            "settings.json"
        );

        private static Settings currentSettings = new Settings();

        static SettingsManager()
        {
            LoadSettings();
        }

        public static bool IsAutoCopyEnabled
        {
            get { return currentSettings.AutoCopyQRCode; }
            set { currentSettings.AutoCopyQRCode = value; }
        }

        public static bool IsLeftClickQRDetectEnabled
        {
            get { return currentSettings.LeftClickQRDetect; }
            set { currentSettings.LeftClickQRDetect = value; }
        }

        public static void LoadSettings()
        {
            try
            {
                if (File.Exists(settingsPath))
                {
                    string json = File.ReadAllText(settingsPath);
                    var settings = JsonSerializer.Deserialize<Settings>(json);
                    if (settings != null)
                    {
                        currentSettings = settings;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading settings: {ex.Message}");
            }
        }

        public static void SaveSettings()
        {
            try
            {
                string directory = Path.GetDirectoryName(settingsPath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory!);
                }

                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(currentSettings, options);
                File.WriteAllText(settingsPath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving settings: {ex.Message}");
            }
        }

        private class Settings
        {
            public bool AutoCopyQRCode { get; set; } = false;
            public bool LeftClickQRDetect { get; set; } = false;
        }
    }
}
