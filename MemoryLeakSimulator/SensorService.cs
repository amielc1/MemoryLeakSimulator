using System;
using System.Collections.Generic;

namespace MemoryLeakSimulator
{
    // SCENARIO 1: The Singleton Event Leak
    // This service lives for the entire application lifetime.
    public class SensorService
    {
        // Singleton instance
        public static readonly SensorService Instance = new SensorService();

        // The event that causes the leak if subscribers don't unsubscribe
        public event Action<string> DataReceived;

        private SensorService() { }

        public void SimulateIncomingData()
        {
            DataReceived?.Invoke($"Data packet at {DateTime.Now}");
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