using System;
using System.Drawing;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace QRO
{
    public partial class ScreenshotViewerWindow : Window
    {
        private Bitmap screenshotBitmap;
        private string screenshotFilePath;

        public ScreenshotViewerWindow(Bitmap bitmap, string filePath)
        {
            InitializeComponent();
            screenshotBitmap = bitmap;
            screenshotFilePath = filePath;
            DisplayScreenshot();
        }

        private void DisplayScreenshot()
        {
            try
            {
                // Convert Bitmap to BitmapImage
                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.StreamSource = new MemoryStream(GetImageBytes(screenshotBitmap));
                bitmapImage.EndInit();

                ScreenshotImage.Source = bitmapImage;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error displaying screenshot: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private byte[] GetImageBytes(Bitmap bitmap)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                screenshotBitmap.Save(screenshotFilePath, System.Drawing.Imaging.ImageFormat.Png);
                MessageBox.Show($"Screenshot saved to:\n{screenshotFilePath}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving screenshot: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CopyButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Windows.Forms.Clipboard.SetImage(screenshotBitmap);
                MessageBox.Show("Screenshot copied to clipboard!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error copying to clipboard: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void RetakeButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
            SnippingToolWindow snippingTool = new SnippingToolWindow();
            snippingTool.Show();
        }

        private void CropButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // For now, open snipping tool to select crop area, but instead of taking a screenshot,
                // we'll allow the user to see the area and then save it
                MessageBox.Show("Crop Mode: Please use the Retake button to select a specific area, or use an external image editor to crop the saved screenshot file.", "Crop Instructions", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error with crop tool: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ScanQRButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (screenshotBitmap == null)
                {
                    MessageBox.Show("No screenshot to scan.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Scan the current screenshot for QR codes
                string? qrContent = QRCodeReader.ReadQRCode(screenshotBitmap);

                if (!string.IsNullOrEmpty(qrContent))
                {
                    // Show result in a message box
                    MessageBox.Show($"QR Code Found:\n\n{qrContent}", "QR Code Detected", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Auto-copy if setting is enabled
                    if (SettingsManager.IsAutoCopyEnabled)
                    {
                        try
                        {
                            System.Windows.Forms.Clipboard.SetText(qrContent);
                            MessageBox.Show("QR code content copied to clipboard!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        catch (Exception clipEx)
                        {
                            MessageBox.Show($"Error copying to clipboard: {clipEx.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No QR code found in this screenshot.", "Not Found", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error scanning for QR code: {ex.Message}\n\nInner Exception: {ex.InnerException?.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            screenshotBitmap?.Dispose();
        }
    }
}
