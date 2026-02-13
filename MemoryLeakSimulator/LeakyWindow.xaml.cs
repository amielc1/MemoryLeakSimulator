using System.Windows.Media.Imaging;
using System.Windows;

namespace MemoryLeakSimulator
{
    public partial class LeakyWindow : Window
    {
        // PAYLOAD: 10MB byte array to make the memory leak visible in graphs.
        private readonly byte[] _heavyPayload;

        public LeakyWindow()
        {
            InitializeComponent();

            // Allocation of 10MB (Large Object Heap candidate)
            _heavyPayload = new byte[10 * 1024 * 1024]; 

            // --- TRAP #1: Event Handler Leak ---
            // We subscribe to a global singleton event.
            // BAD PRACTICE: We are NOT unsubscribing in 'Closed' or 'Unloaded'.
            // The SensorService now holds a reference to this Window instance.
            SensorService.Instance.ImageReceived += OnSensorImageReceived;
                
            // this.Closed += (s, e) => 
            // {
            //      SensorService.Instance.ImageReceived -= OnSensorImageReceived;
            // };
            
            // ○ GC Root (Static Variable) ::LeakyWindow 
            //     └── ● MemoryLeakSimulator.SensorService.Instance
            //         └── ● System.Action<string> DataReceived
            //             └── ● System.Object[] (Invocation List)
            //                 └── ● MemoryLeakSimulator.LeakyWindow  <-- האובייקט ש"דלף"
            //                     └── ● System.Byte[] _heavyPayload  <-- כאן נמצא רוב הזיכרון (LOH)
                
            // --- TRAP #2: Static Reference Leak ---
            // We add our payload to a global static list (simulating a log or history).
            // BAD PRACTICE: We never remove it from this list.
            // The static list acts as a GC Root preventing collection.
            ImageBufferRepository.GlobalHistory.Add(_heavyPayload);
                
            // ○ GC Root (Static Variable) ::LeakyWindow
            //     └── ● MemoryLeakSimulator.ImageBufferRepository
            //         └── ● System.Collections.Generic.List<byte[]> GlobalHistory
            //             └── ● System.Byte[][] _items  (The internal backing array of the List)
            //                 └── ● System.Byte[]  <-- הזיכרון שדלף (ה-Payload של ה-10MB)
            
            // this.Closed += (s, e) => 
            // {
            //      ImageBufferRepository.GlobalHistory.Remove(_heavyPayload);
            // };
        }

        private void OnSensorImageReceived(BitmapSource image)
        {
            // Update the UI with the received data
            imgData.Source = image;
            txtData.Text = $"Image received at {System.DateTime.Now}";
        }
        
        // Finalizer for demonstration - logs when the object is actually collected
        ~LeakyWindow()
        {
            System.Diagnostics.Debug.WriteLine("[DEBUG_LOG] LeakyWindow Finalized!");
        }
        
        // NOTE: To fix Trap #1, we should have added:
        // protected override void OnClosed(System.EventArgs e)
        // {
        //     SensorService.Instance.ImageReceived -= OnSensorImageReceived;
        //     base.OnClosed(e);
        // }
    }
}