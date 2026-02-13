using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;
using LiveCharts;
using LiveCharts.Wpf;

namespace MemoryLeakSimulator
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer _timer;
        public SeriesCollection SeriesCollection { get; set; }
        public Func<double, string> Formatter { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            
            // Chart Setup
            SeriesCollection = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Memory Usage",
                    Values = new ChartValues<double>(),
                    PointGeometry = null, // Disable points for smoother line
                    LineSmoothness = 0, // Straight lines
                    StrokeThickness = 2,
                    Stroke = System.Windows.Media.Brushes.Cyan,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };

            Formatter = value => value.ToString("N");

            // Data Context for Binding
            DataContext = this;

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

            // Update Text
            if (txtMemory != null)
                txtMemory.Text = $"{megabytes:F2} MB";

            if (txtGCStats != null)
                txtGCStats.Text = $"{GC.CollectionCount(0)} / {GC.CollectionCount(1)} / {GC.CollectionCount(2)}";

            // Update Chart
            if (SeriesCollection != null && SeriesCollection.Count > 0)
            {
                var values = SeriesCollection[0].Values;
                values.Add(megabytes);

                // Keep only last 60 seconds
                if (values.Count > 60) values.RemoveAt(0);
            }
        }
    }
}
