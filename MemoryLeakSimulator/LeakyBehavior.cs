using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;

namespace MemoryLeakSimulator
{
    // SCENARIO 3: The Binding / Behavior Leak
    // This behavior registers the attached object to a static list and NEVER removes it.
    public static class LeakyBehavior
    {
        // Static registry acting as a GC Root.
        public static readonly List<DependencyObject> TrackedObjects = new();

        public static readonly DependencyProperty IsTrackingEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsTrackingEnabled",
                typeof(bool),
                typeof(LeakyBehavior),
                new PropertyMetadata(false, OnIsTrackingEnabledChanged));

        public static bool GetIsTrackingEnabled(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsTrackingEnabledProperty);
        }

        public static void SetIsTrackingEnabled(DependencyObject obj, bool value)
        {
            obj.SetValue(IsTrackingEnabledProperty, value);
        }

        private static void OnIsTrackingEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if ((bool)e.NewValue)
            {
                // ANTI-PATTERN: Adding to a static collection without providing a mechanism to remove it.
                // The 'd' (which is the LeakyWindow or an element inside it) is now rooted by 'TrackedObjects'.
                TrackedObjects.Add(d);

                System.Diagnostics.Debug.WriteLine($"[MemoryLeak] Object {d.GetType().Name} added to static tracking list.");
            }
            // MISSING: Handling e.NewValue == false or Unloaded event to remove from the list.
        }
    }
}
