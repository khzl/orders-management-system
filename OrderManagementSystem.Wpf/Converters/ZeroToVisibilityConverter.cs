using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace OrderManagementSystem.Wpf.Converters
{
    // ── ZeroToVisibilityConverter ─────────────────────────────────────────────

    /// <summary>
    /// Shows the element when the bound count is exactly zero (empty-state pattern).
    ///   0     → Visible   (show empty-state placeholder)
    ///   &gt;0 → Collapsed (hide when there is content)
    /// <para>
    ///   <b>Note:</b> functionally equivalent to
    ///   <see cref="NumericToVisibilityConverter"/> with
    ///   <c>ConverterParameter="Empty"</c>. Both exist in this codebase for
    ///   readability — the explicit name makes the intent clearer at the binding site.
    /// </para>
    /// </summary>
    [ValueConversion(typeof(int), typeof(Visibility))]
    public sealed class ZeroToVisibilityConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // FIX: only handled int. Added long/double/float.
            // FIX: null treated as 0 (empty state) — consistent with NumericToVisibilityConverter.
            double count = value switch
            {
                int i => i,
                long l => l,
                double d => d,
                float f => f,
                null => 0,
                _ => -1
            };

            if (count < 0) return DependencyProperty.UnsetValue;

            return count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}
