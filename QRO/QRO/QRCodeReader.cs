using System;
using System.Drawing;
using System.IO;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using ZXing.ImageSharp;

namespace QRO
{
    public static class QRCodeReader
    {
        /// <summary>
        /// Attempts to read a QR code from a bitmap image
        /// </summary>
        /// <param name="bitmap">The bitmap to scan for QR codes</param>
        /// <returns>The QR code content if found, null otherwise</returns>
        public static string? ReadQRCode(Bitmap bitmap)
        {
            try
            {
                // Convert Bitmap to ImageSharp Image<Rgba32>
                using (var memoryStream = new MemoryStream())
                {
                    bitmap.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Png);
                    memoryStream.Position = 0;

                    // Load the image using ImageSharp (AOT & .NET 10 ready)
                    using (var image = SixLabors.ImageSharp.Image.Load<Rgba32>(memoryStream))
                    {
                        // Initialize the ZXing BarcodeReader with the ImageSharp engine
                        var reader = new ZXing.ImageSharp.BarcodeReader<Rgba32>
                        {
                            AutoRotate = true,
                            Options = new ZXing.Common.DecodingOptions
                            {
                                PossibleFormats = new[] { ZXing.BarcodeFormat.QR_CODE },
                                TryHarder = true // Thoroughly scans noisy/low-quality inputs
                            }
                        };

                        // Decode the image data
                        var result = reader.Decode(image);

                        if (result != null)
                        {
                            System.Diagnostics.Debug.WriteLine($"QR Code found: {result.Text}");
                            return result.Text;
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine("No QR code found in the image");
                            return null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"QR Code reading error: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Attempts to read a QR code from an image file
        /// </summary>
        /// <param name="filePath">Path to the image file</param>
        /// <returns>The QR code content if found, null otherwise</returns>
        public static string? ReadQRCodeFromFile(string filePath)
        {
            try
            {
                using (var stream = File.OpenRead(filePath))
                {
                    // Load the image using ImageSharp (AOT & .NET 10 ready)
                    using (var image = SixLabors.ImageSharp.Image.Load<Rgba32>(stream))
                    {
                        // Initialize the ZXing BarcodeReader with the ImageSharp engine
                        var reader = new ZXing.ImageSharp.BarcodeReader<Rgba32>
                        {
                            AutoRotate = true,
                            Options = new ZXing.Common.DecodingOptions
                            {
                                PossibleFormats = new[] { ZXing.BarcodeFormat.QR_CODE },
                                TryHarder = true // Thoroughly scans noisy/low-quality inputs
                            }
                        };

                        // Decode the image data
                        var result = reader.Decode(image);

                        if (result != null)
                        {
                            System.Diagnostics.Debug.WriteLine($"QR Code found: {result.Text}");
                            return result.Text;
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine("No QR code found in the image");
                            return null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"QR Code file reading error: {ex.Message}");
                return null;
            }
        }
    }
}
