using System;
using System.Drawing;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Controls;
using System.Windows.Threading;

namespace QRO
{
    public partial class SnippingToolWindow : Window
    {
        private System.Windows.Point startPoint;
        private System.Windows.Point currentPoint;
        private bool isDrawing = false;
        private System.Windows.Shapes.Rectangle selectionRectangle;
        private string tempFolderPath;
        private bool handleQRScan = false;
        private QRScannerWindow? qrScannerWindow;

        public SnippingToolWindow(bool handleQRScan = false)
        {
            InitializeComponent();
            this.handleQRScan = handleQRScan;
            SetupWindow();
            tempFolderPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), ".temp");
            EnsureTempFolderExists();
        }

        public void SetQRScannerWindow(QRScannerWindow scanner)
        {
            qrScannerWindow = scanner;
        }

        private void SetupWindow()
        {
            // Cover all monitors
            double minLeft = double.MaxValue;
            double minTop = double.MaxValue;
            double maxRight = double.MinValue;
            double maxBottom = double.MinValue;

            // Get all screen bounds
            foreach (var screen in System.Windows.Forms.Screen.AllScreens)
            {
                minLeft = Math.Min(minLeft, screen.Bounds.Left);
                minTop = Math.Min(minTop, screen.Bounds.Top);
                maxRight = Math.Max(maxRight, screen.Bounds.Right);
                maxBottom = Math.Max(maxBottom, screen.Bounds.Bottom);
            }

            Left = minLeft;
            Top = minTop;
            Width = maxRight - minLeft;
            Height = maxBottom - minTop;
        }

        private void EnsureTempFolderExists()
        {
            if (!Directory.Exists(tempFolderPath))
            {
                Directory.CreateDirectory(tempFolderPath);
            }
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            isDrawing = true;
            startPoint = e.GetPosition(SelectionCanvas);
            currentPoint = startPoint;

            // Clear previous selection
            SelectionCanvas.Children.Clear();

            // Create new rectangle
            selectionRectangle = new System.Windows.Shapes.Rectangle
            {
                Stroke = new SolidColorBrush(Colors.White),
                StrokeThickness = 2,
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(30, 0, 120, 215)),
                StrokeDashArray = new DoubleCollection { 5, 5 }
            };

            System.Windows.Controls.Canvas.SetLeft(selectionRectangle, startPoint.X);
            System.Windows.Controls.Canvas.SetTop(selectionRectangle, startPoint.Y);
            SelectionCanvas.Children.Add(selectionRectangle);
        }

        private void Window_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                currentPoint = e.GetPosition(SelectionCanvas);

                double x = Math.Min(startPoint.X, currentPoint.X);
                double y = Math.Min(startPoint.Y, currentPoint.Y);
                double width = Math.Abs(currentPoint.X - startPoint.X);
                double height = Math.Abs(currentPoint.Y - startPoint.Y);

                System.Windows.Controls.Canvas.SetLeft(selectionRectangle, x);
                System.Windows.Controls.Canvas.SetTop(selectionRectangle, y);
                selectionRectangle.Width = width;
                selectionRectangle.Height = height;

                CoordinatesText.Text = $"X: {(int)x}, Y: {(int)y}, W: {(int)width}, H: {(int)height}";
            }
        }

        private void Window_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (isDrawing && selectionRectangle != null && selectionRectangle.Width > 0 && selectionRectangle.Height > 0)
            {
                isDrawing = false;
                CaptureScreenshot();
            }
            else if (isDrawing)
            {
                isDrawing = false;
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                isDrawing = false;
                Visibility = Visibility.Hidden;
                Close();
            }
        }

        private void CaptureScreenshot()
        {
            try
            {
                double x = System.Windows.Controls.Canvas.GetLeft(selectionRectangle);
                double y = System.Windows.Controls.Canvas.GetTop(selectionRectangle);
                double width = selectionRectangle.Width;
                double height = selectionRectangle.Height;

                // Convert window-relative DIP coordinates to absolute physical screen pixels,
                // taking the current DPI scale factor into account so the captured region
                // matches the selection exactly regardless of display scaling.
                var dpi = VisualTreeHelper.GetDpi(this);
                int screenX = (int)Math.Round((Left + x) * dpi.DpiScaleX);
                int screenY = (int)Math.Round((Top + y) * dpi.DpiScaleY);
                int screenWidth = (int)Math.Round(width * dpi.DpiScaleX);
                int screenHeight = (int)Math.Round(height * dpi.DpiScaleY);

                if (screenWidth <= 0 || screenHeight <= 0)
                {
                    Visibility = Visibility.Hidden;
                    Close();
                    return;
                }

                // Hide the overlay (and let it actually redraw) BEFORE capturing the screen,
                // otherwise the darkened overlay ends up baked into the screenshot.
                Visibility = Visibility.Hidden;
                Hide();
                UpdateLayout();

                // Force a render pass and give the OS compositor time to redraw the desktop
                // without the overlay before we grab the pixels.
                Dispatcher.Invoke(DispatcherPriority.Render, new Action(() => { }));
                System.Threading.Thread.Sleep(150);

                // Capture the selected region using physical pixel coordinates
                var bitmap = new Bitmap(screenWidth, screenHeight);
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.CopyFromScreen(screenX, screenY, 0, 0, new System.Drawing.Size(screenWidth, screenHeight));
                }

                // Handle QR scan mode
                if (handleQRScan)
                {
                    Close();
                    if (qrScannerWindow != null)
                    {
                        qrScannerWindow.ProcessScreenshot(bitmap);
                    }
                    bitmap.Dispose();
                    return;
                }

                // Save the image
                string fileName = $"screenshot_{DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}.png";
                string filePath = System.IO.Path.Combine(tempFolderPath, fileName);
                bitmap.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);

                // Close the snipping tool window and open the viewer
                Close();

                // Open the screenshot viewer window (viewer owns the bitmap now)
                ScreenshotViewerWindow viewer = new ScreenshotViewerWindow(bitmap, filePath);
                viewer.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error capturing screenshot: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Visibility = Visibility.Hidden;
                Close();
            }
        }
    }
}
