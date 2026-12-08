using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace OrderManagementSystem.Wpf.Converters
{
    // ── BoolToVisibilityConverter ─────────────────────────────────────────────

    /// <summary>
    /// Converts <c>bool</c> → <see cref="Visibility"/>.
    ///   <c>true</c>  → Visible
    ///   <c>false</c> → Collapsed
    /// <para>
    ///   <b>Inverse mode</b>: pass <c>ConverterParameter="Inverse"</c> to flip
    ///   the result without needing a separate <see cref="InverseBoolConverter"/>
    ///   in front of this one.
    /// </para>
    /// </summary>
    [ValueConversion(typeof(bool), typeof(Visibility))]
    public sealed class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not bool state)
                return DependencyProperty.UnsetValue;

            // FIX ADDED: ConverterParameter="Inverse" flips the result so callers
            // don't need to chain InverseBoolConverter + BoolToVisibilityConverter.
            bool inverse = parameter is string s &&
                           s.Equals("Inverse", StringComparison.OrdinalIgnoreCase);

            // XOR with inverse: (true ^ false) = Visible, (true ^ true) = Collapsed
            return (state ^ inverse) ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Visibility v)
                return v == Visibility.Visible;

            return Binding.DoNothing;
        }
    }
}
