using System.Windows.Media.Imaging;
using System.Windows;
using System.Windows.Threading;

namespace MemoryLeakSimulator
{
    public partial class LeakyWindow : Window
    {
        // PAYLOAD: 10MB byte array to make the memory leak visible in graphs.
        private readonly byte[] _heavyPayload;
        private BitmapSource? _currentImage;

        // SCENARIO 4: Timer Leak
        // A DispatcherTimer that is never stopped.
        private readonly DispatcherTimer _leakTimer;

        public LeakyWindow()
        {
            InitializeComponent();

            // Allocation of 10MB (Large Object Heap candidate)
            _heavyPayload = new byte[10 * 1024 * 1024]; 

            // --- TRAP #1: Event Handler Leak (ACTIVE) ---
            // We subscribe to a global singleton event.
            // ANTI-PATTERN: We DO NOT unsubscribe in 'OnClosed'.
            // This keeps 'this' window alive as long as SensorService.Instance is alive (forever).
            SensorService.Instance.ImageReceived += OnSensorImageReceived;
                
            // --- TRAP #2: Static Reference Leak (ACTIVE) ---
            // We add each arrived image to a global static list in 'OnSensorImageReceived'.
            // ANTI-PATTERN: We never remove it from this list.
            // The static list acts as a GC Root preventing collection.

            // --- TRAP #3: Custom Behavior Leak (ACTIVE) ---
            // See LeakyBehavior.cs. This window is added to a static list by the attached property
            // set in XAML, and never removed.

            // --- TRAP #4: Timer Leak (ACTIVE) ---
            // Start a timer that ticks frequently.
            // The timer is rooted in the Dispatcher loop. Its Tick handler captures 'this'.
            // Unless Stop() is called, the window cannot be collected.
            _leakTimer = new DispatcherTimer();
            _leakTimer.Interval = System.TimeSpan.FromMilliseconds(100);
            _leakTimer.Tick += OnTimerTick;
            _leakTimer.Start();
        }

        private void OnTimerTick(object? sender, System.EventArgs e)
        {
            // Do some work on the UI thread, capturing 'this'
            if (txtData != null)
            {
                // Just update a property to prove we are still attached
                // (Though txtData.Text is updated by the image handler too)
            }
        }

        private void OnSensorImageReceived(BitmapSource image)
        {
            // Update the UI with the received data
            imgData.Source = image; 
            _currentImage = image;
            txtData.Text = $"Image received at {System.DateTime.Now}";
            
            // Log the image to history (This causes a leak because we never remove from GlobalHistory)
            ImageBufferRepository.GlobalHistory.Add(_currentImage);
        }

        protected override void OnClosed(System.EventArgs e)
        {
            // ANTI-PATTERN: We deliberately skip unsubscribing to demonstrate the leak.
            // SensorService.Instance.ImageReceived -= OnSensorImageReceived; // LEAK IS HERE

            // ANTI-PATTERN: We deliberately skip stopping the timer.
            // _leakTimer.Stop(); // LEAK IS HERE

            base.OnClosed(e);
        }
        
        // Finalizer for demonstration - logs when the object is actually collected
        ~LeakyWindow()
        {
            System.Diagnostics.Debug.WriteLine("[DEBUG_LOG] LeakyWindow Finalized!");
        }
    }
}
