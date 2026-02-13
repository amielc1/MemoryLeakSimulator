using System;
using System.Collections.Generic;

using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MemoryLeakSimulator
{
    // SCENARIO 1: The Singleton Event Leak
    // This service lives for the entire application lifetime.
    public class SensorService
    {
        // Singleton instance
        public static readonly SensorService Instance = new SensorService();

        // The event that causes the leak if subscribers don't unsubscribe
        public event Action<BitmapSource> ImageReceived;

        private int _imageCounter = 0;

        private SensorService() { }

        public void SimulateIncomingData()
        {
            var image = CreateDummyImage(_imageCounter++);
            ImageReceived?.Invoke(image);
        }

        private BitmapSource CreateDummyImage(int counter)
        {
            // Simulate an NDT (Non-Destructive Testing) image - e.g., an X-ray of a material
            int width = 400;
            int height = 300;
            PixelFormat pf = PixelFormats.Gray8;
            int rawStride = width;
            byte[] rawImage = new byte[rawStride * height];

            Random rnd = new Random(counter);

            // 1. Generate a base "material" texture (mostly uniform with some noise)
            byte baseGray = (byte)rnd.Next(160, 190);
            for (int i = 0; i < rawImage.Length; i++)
            {
                // Add slight grain/noise to the material
                rawImage[i] = (byte)Math.Clamp(baseGray + rnd.Next(-5, 5), 0, 255);
            }

            // 2. Add some "material structure" (darker/lighter areas simulating density variations)
            int structures = rnd.Next(2, 5);
            for (int s = 0; s < structures; s++)
            {
                int centerX = rnd.Next(width);
                int centerY = rnd.Next(height);
                int radius = rnd.Next(30, 80);
                int intensity = rnd.Next(-20, 20);

                for (int y = Math.Max(0, centerY - radius); y < Math.Min(height, centerY + radius); y++)
                {
                    for (int x = Math.Max(0, centerX - radius); x < Math.Min(width, centerX + radius); x++)
                    {
                        double dist = Math.Sqrt(Math.Pow(x - centerX, 2) + Math.Pow(y - centerY, 2));
                        if (dist < radius)
                        {
                            double factor = 1.0 - (dist / radius);
                            int index = y * rawStride + x;
                            rawImage[index] = (byte)Math.Clamp(rawImage[index] + (intensity * factor), 0, 255);
                        }
                    }
                }
            }

            // 3. Draw "Cracks" or "Defects" (dark, irregular lines)
            int defectCount = rnd.Next(1, 4);
            for (int d = 0; d < defectCount; d++)
            {
                double currX = rnd.Next(width);
                double currY = rnd.Next(height);
                int segments = rnd.Next(10, 30);
                
                for (int i = 0; i < segments; i++)
                {
                    double nextX = currX + rnd.Next(-10, 10);
                    double nextY = currY + rnd.Next(-10, 10);
                    
                    // Simple line drawing (Bresenham-ish) for the crack segment
                    DrawCrackLine(rawImage, width, height, rawStride, (int)currX, (int)currY, (int)nextX, (int)nextY, rnd);
                    
                    currX = nextX;
                    currY = nextY;
                }
            }

            return BitmapSource.Create(width, height, 96, 96, pf, null, rawImage, rawStride);
        }

        private void DrawCrackLine(byte[] data, int width, int height, int stride, int x0, int y0, int x1, int y1, Random rnd)
        {
            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                if (x0 >= 0 && x0 < width && y0 >= 0 && y0 < height)
                {
                    // The crack is very dark
                    data[y0 * stride + x0] = (byte)rnd.Next(20, 60);
                    
                    // Add some "jaggedness" or width to the crack
                    if (x0 + 1 < width) data[y0 * stride + (x0 + 1)] = (byte)rnd.Next(40, 80);
                    if (y0 + 1 < height) data[(y0 + 1) * stride + x0] = (byte)rnd.Next(40, 80);
                }

                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 > -dy) { err -= dy; x0 += sx; }
                if (e2 < dx) { err += dx; y0 += sy; }
            }
        }
    }

    // SCENARIO 2: The Static Collection Leak
    // This class simulates a global cache or history log.
    public static class ImageBufferRepository
    {
        // Static list acting as a GC Root.
        // Items added here will NEVER be collected unless manually removed.
        public static List<byte[]> GlobalHistory = new List<byte[]>();
    }
}