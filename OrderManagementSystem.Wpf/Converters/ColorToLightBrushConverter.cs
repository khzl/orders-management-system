using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;

namespace OrderManagementSystem.Wpf.Converters
{
    /// <summary>
    /// Produces a semi-transparent (tinted) version of an input brush or color.
    /// Useful for hover backgrounds, badge fills, and card accents.
    ///
    /// Input:  <see cref="SolidColorBrush"/> or <see cref="Color"/>
    /// Output: a new frozen <see cref="SolidColorBrush"/> at reduced opacity.
    ///
    /// Alpha defaults to 40 (≈16% opacity).
    /// Override per binding: ConverterParameter="80"
    ///
    /// Registration (App.xaml):
    ///   &lt;converters:ColorToLightBrushConverter x:Key="ColorToLightBrushConverter"/&gt;
    ///
    /// XAML usage example:
    ///   Background="{Binding TrendBrush,
    ///       Converter={StaticResource ColorToLightBrushConverter}}"
    ///   Background="{Binding TrendBrush,
    ///       Converter={StaticResource ColorToLightBrushConverter},
    ///       ConverterParameter=60}"
    /// </summary>
    [ValueConversion(typeof(SolidColorBrush), typeof(SolidColorBrush))]
    public sealed class ColorToLightBrushConverter : IValueConverter
    {
        private const byte DefaultAlpha = 40;

        public object Convert(
            object? value,
            Type targetType,
            object? parameter,
            CultureInfo culture)
        {
            // Accept both SolidColorBrush and Color as input
            Color baseColor;

            if (value is SolidColorBrush brush)
                baseColor = brush.Color;
            else if (value is Color color)
                baseColor = color;
            else
                return Brushes.Transparent;

            // ConverterParameter overrides the default alpha (0–255)
            byte alpha = DefaultAlpha;
            if (parameter is string s && byte.TryParse(s, out byte parsed))
                alpha = parsed;

            var tint = new SolidColorBrush(
                Color.FromArgb(alpha, baseColor.R, baseColor.G, baseColor.B));

            // Freeze: immutable brush — cross-thread safe, skipped by
            // the UI thread's change-tracking system, lower memory overhead.
            tint.Freeze();
            return tint;
        }

        // One-way only — no write-back needed.
        public object ConvertBack(
            object? value,
            Type targetType,
            object? parameter,
            CultureInfo culture) => Binding.DoNothing;
    }
}
