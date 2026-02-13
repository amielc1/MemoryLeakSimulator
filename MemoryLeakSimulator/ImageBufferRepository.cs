using System.Windows.Media.Imaging;

namespace MemoryLeakSimulator;

// SCENARIO 2: The Static Collection Leak
// This class simulates a global cache or history log.
public static class ImageBufferRepository
{
    // Static list acting as a GC Root.
    // Items added here will NEVER be collected unless manually removed.
    public static List<BitmapSource> GlobalHistory = [];
}