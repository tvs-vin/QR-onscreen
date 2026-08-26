using System;
using System.Drawing;
using System.IO;
using System.Windows;

namespace QRO
{
    public partial class QRScannerWindow : Window
    {
        private string tempFolderPath;
        private Bitmap? lastScannedBitmap;

        public QRScannerWindow()
        {
            InitializeComponent();
            tempFolderPath = Path.Combine(Path.GetTempPath(), ".temp");
            EnsureTempFolderExists();
        }

        private void EnsureTempFolderExists()
        {
            if (!Directory.Exists(tempFolderPath))
            {
                Directory.CreateDirectory(tempFolderPath);
            }
        }

        private void ScanButton_Click(object sender, RoutedEventArgs e)
        {
            // Open snipping tool for QR scanning
            SnippingToolWindow snippingTool = new SnippingToolWindow(handleQRScan: true);
            snippingTool.SetQRScannerWindow(this);
            snippingTool.Show();
        }

        public void ProcessScreenshot(Bitmap bitmap)
        {
            try
            {
                lastScannedBitmap = (Bitmap)bitmap.Clone();

                // Attempt to read QR code
                string? qrContent = QRCodeReader.ReadQRCode(bitmap);

                if (!string.IsNullOrEmpty(qrContent))
                {
                    ResultTextBox.Text = qrContent;
                    CopyButton.IsEnabled = true;

                    // Auto-copy if setting is enabled
                    if (SettingsManager.IsAutoCopyEnabled)
                    {
                        CopyToClipboard();
                    }
                }
                else
                {
                    ResultTextBox.Text = "No QR code found in the selected area. Please try again.";
                    CopyButton.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                ResultTextBox.Text = $"Error scanning QR code: {ex.Message}";
                CopyButton.IsEnabled = false;
            }
        }

        private void CopyButton_Click(object sender, RoutedEventArgs e)
        {
            CopyToClipboard();
        }

        private void CopyToClipboard()
        {
            try
            {
                if (!string.IsNullOrEmpty(ResultTextBox.Text) && ResultTextBox.Text != "No QR code found in the selected area. Please try again.")
                {
                    System.Windows.Forms.Clipboard.SetText(ResultTextBox.Text);
                    MessageBox.Show("QR code content copied to clipboard!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error copying to clipboard: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ResultTextBox.Text = "";
            CopyButton.IsEnabled = false;
            lastScannedBitmap?.Dispose();
            lastScannedBitmap = null;
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            lastScannedBitmap?.Dispose();
        }
    }
}
