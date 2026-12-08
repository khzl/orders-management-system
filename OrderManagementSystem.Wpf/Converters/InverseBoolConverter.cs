using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace OrderManagementSystem.Wpf.Converters
{
    // ── InverseBoolConverter ──────────────────────────────────────────────────

    /// <summary>
    /// Inverts a <c>bool</c> value.
    ///   <c>true</c>  → <c>false</c>
    ///   <c>false</c> → <c>true</c>
    /// Typically used for <c>IsEnabled="{Binding IsLoading, Converter=...}"</c>.
    /// </summary>
    [ValueConversion(typeof(bool), typeof(bool))]
    public sealed class InverseBoolConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool b) return !b;

            // FIX: was returning 'true' for non-bool input — that silently enables
            // controls that should be disabled. UnsetValue uses the FallbackValue
            // instead (usually 'false' for bool DPs, which keeps controls disabled).
            return DependencyProperty.UnsetValue;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool b) return !b;

            // FIX: was returning 'false' — inconsistent with Convert's UnsetValue.
            return Binding.DoNothing;
        }
    }
}
