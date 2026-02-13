using System.Windows.Media.Imaging;
using System.Windows;

namespace MemoryLeakSimulator
{
    public partial class LeakyWindow : Window
    {
        // PAYLOAD: 10MB byte array to make the memory leak visible in graphs.
        private readonly byte[] _heavyPayload;
        private BitmapSource _currentImage; 
        public LeakyWindow()
        {
            InitializeComponent();

            // Allocation of 10MB (Large Object Heap candidate)
            _heavyPayload = new byte[10 * 1024 * 1024]; 

            // --- TRAP #1: Event Handler Leak (FIXED) ---
            // We subscribe to a global singleton event.
            // We MUST unsubscribe in 'OnClosed'.
            SensorService.Instance.ImageReceived += OnSensorImageReceived;
                
            // --- TRAP #2: Static Reference Leak ---
            // We add each arrived image to a global static list in 'OnSensorImageReceived'.
            // BAD PRACTICE: We never remove it from this list.
            // The static list acts as a GC Root preventing collection.
                
            // ○ GC Root (Static Variable) ::LeakyWindow 
            //     └── ● MemoryLeakSimulator.SensorService.Instance
            //         └── ● System.Action<string> DataReceived
            //             └── ● System.Object[] (Invocation List)
            //                 └── ● MemoryLeakSimulator.LeakyWindow  <-- האובייקט ש"דלף"
            //                     └── ● System.Byte[] _heavyPayload  <-- כאן נמצא רוב הזיכרון (LOH)
            
            // Note: The addition to GlobalHistory is now handled in OnSensorImageReceived.
                
            // ○ GC Root (Static Variable) ::LeakyWindow
            //     └── ● MemoryLeakSimulator.ImageBufferRepository
            //         └── ● System.Collections.Generic.List<BitmapSource> GlobalHistory
            //             └── ● System.Windows.Media.Imaging.BitmapSource[] _items  (The internal backing array of the List)
            //                 └── ● System.Windows.Media.Imaging.BitmapSource  <-- הזיכרון שדלף (כל תמונה שהגיעה)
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
            // Fix Trap #1: Unsubscribe from the global event when the window is closed
            SensorService.Instance.ImageReceived -= OnSensorImageReceived;
            base.OnClosed(e);
        }
        
        // Finalizer for demonstration - logs when the object is actually collected
        ~LeakyWindow()
        {
            System.Diagnostics.Debug.WriteLine("[DEBUG_LOG] LeakyWindow Finalized!");
        }
    }
}