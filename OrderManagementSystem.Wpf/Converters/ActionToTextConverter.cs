using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace OrderManagementSystem.Wpf.Converters
{
    // ── ActionToTextConverter ─────────────────────────────────────────────────

    /// <summary>
    /// Maps <c>bool IsConfirmation</c> to a human-readable button label.
    ///   <c>true</c>  → "Confirm Action"
    ///   <c>false</c> → "Got it!"
    ///   other        → "OK"
    /// Used by the dialog overlay template in MainWindow.xaml.
    /// </summary>
    [ValueConversion(typeof(bool), typeof(string))]
    public sealed class ActionToTextConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isConfirmation)
                return isConfirmation ? "Confirm Action" : "Got it!";

            // FIX: was returning "OK" for any unrecognised type — use UnsetValue
            // so the binding's FallbackValue is used instead of a silent wrong label.
            return DependencyProperty.UnsetValue;
        }

        // FIX: was throw new NotImplementedException() — see convention #2.
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}
