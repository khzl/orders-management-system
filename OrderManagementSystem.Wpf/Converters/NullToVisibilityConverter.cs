using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace OrderManagementSystem.Wpf.Converters
{
    // ── NullToVisibilityConverter ─────────────────────────────────────────────
 
    /// <summary>
    /// Collapses the element when the bound value is null or whitespace.
    ///   null / whitespace → Collapsed (or Visible when <see cref="Inverse"/> is true)
    ///   non-null          → Visible  (or Collapsed when <see cref="Inverse"/> is true)
    /// <para>
    ///   <b>Note:</b> for pure string bindings, <see cref="StringToVisibilityConverter"/>
    ///   is functionally identical. This converter additionally handles non-string
    ///   types (any non-null object is treated as "has value").
    /// </para>
    /// <para>
    ///   <b>Inverse</b>: set <c>Inverse="True"</c> on the keyed resource instance
    ///   (each <c>x:Key</c> entry is its own object, so instances don't conflict).
    /// </para>
    /// </summary>
    [ValueConversion(typeof(object), typeof(Visibility))]
    public sealed class NullToVisibilityConverter : IValueConverter
    {
        /// <summary>When true, Visible ↔ Collapsed are swapped.</summary>
        public bool Inverse { get; set; }

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            bool isEmpty = value is null ||
                           (value is string s && string.IsNullOrWhiteSpace(s));

            // Inverse=true: show element when value IS empty, hide when it has a value
            return (isEmpty ^ Inverse) ? Visibility.Collapsed : Visibility.Visible;
        }

        // FIX: was throw new NotImplementedException() — see convention #2.
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}
