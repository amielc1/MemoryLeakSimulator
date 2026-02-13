using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;

namespace MemoryLeakSimulator
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer _timer;

        public MainWindow()
        {
            InitializeComponent();
            
            // Timer to update memory usage display every second
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (s, e) => UpdateMemoryDisplay();
            _timer.Start();
        }

        private void BtnOpenWindow_Click(object sender, RoutedEventArgs e)
        {
            var win = new LeakyWindow();
            win.Show();
        }

        private void BtnSimulateData_Click(object sender, RoutedEventArgs e)
        {
            SensorService.Instance.SimulateIncomingData();
        }

        private void BtnGC_Click(object sender, RoutedEventArgs e)
        {
            // Force aggressive Garbage Collection to prove the leak is real.
            // In a real app, never do this. This is for demonstration only.
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            
            UpdateMemoryDisplay();
        }

        private void UpdateMemoryDisplay()
        {
            long bytes = GC.GetTotalMemory(false);
            double megabytes = bytes / (1024.0 * 1024.0);
            txtMemory.Text = $"Current Memory (Managed): {megabytes:F2} MB";
        }
    }
}