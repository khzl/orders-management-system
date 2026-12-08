using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace OrderManagementSystem.Wpf.Converters
{
    // ── NumericToVisibilityConverter ──────────────────────────────────────────

    /// <summary>
    /// Converts a numeric count to <see cref="Visibility"/>.
    /// <para>
    ///   Default mode: count &gt; 0 → Visible, count == 0 → Collapsed.
    ///   Empty mode (ConverterParameter="Empty"): count == 0 → Visible, count &gt; 0 → Collapsed.
    /// </para>
    /// <para>
    ///   Handles <c>int</c>, <c>long</c>, <c>double</c>, and <c>float</c>.
    ///   Null input is treated as 0 (binding not yet resolved).
    /// </para>
    /// </summary>
    [ValueConversion(typeof(int), typeof(Visibility))]
    public sealed class NumericToVisibilityConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // FIX: only handled int. Added long/double/float.
            // FIX: null was falling through to Collapsed; treat it as 0 so a
            //      binding that hasn't resolved yet doesn't flash the wrong state.
            double count = value switch
            {
                int i => i,
                long l => l,
                double d => d,
                float f => f,
                null => 0,
                _ => -1   // sentinel: unrecognised type
            };

            if (count < 0) return DependencyProperty.UnsetValue;

            bool emptyMode = parameter is string s &&
                             s.Equals("Empty", StringComparison.OrdinalIgnoreCase);

            return emptyMode
                ? (count == 0 ? Visibility.Visible : Visibility.Collapsed)
                : (count > 0 ? Visibility.Visible : Visibility.Collapsed);
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}
