using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace OrderManagementSystem.Wpf.Converters
{
    // ── StringToVisibilityConverter ───────────────────────────────────────────

    /// <summary>
    /// Collapses the element when the bound string is null or whitespace.
    ///   null / whitespace → Collapsed
    ///   non-empty string  → Visible
    /// <para>
    ///   For non-string bindings (null-check only), prefer
    ///   <see cref="NullToVisibilityConverter"/>.
    /// </para>
    /// </summary>
    [ValueConversion(typeof(string), typeof(Visibility))]
    public sealed class StringToVisibilityConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => string.IsNullOrWhiteSpace(value as string)
                ? Visibility.Collapsed
                : Visibility.Visible;

        // FIX: was throw new NotImplementedException() — see convention #2.
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}
