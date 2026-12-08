using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;

namespace OrderManagementSystem.Wpf.Converters
{
    // ── BrushToTintConverter ──────────────────────────────────────────────────

    /// <summary>
    /// Produces a tinted (semi-transparent) version of an input brush or color.
    /// Useful for hover backgrounds, badge fills, and card accents.
    /// <para>
    ///   Input: <see cref="SolidColorBrush"/> or <see cref="Color"/>.
    ///   Output: a new <see cref="SolidColorBrush"/> with the same hue at a
    ///   reduced alpha.
    /// </para>
    /// <para>
    ///   <b>Alpha</b>: defaults to 40 (≈16% opacity). Pass a byte value as
    ///   <c>ConverterParameter</c> to override: <c>ConverterParameter="60"</c>.
    /// </para>
    /// </summary>
    /// <remarks>
    /// FIX: renamed from <c>ColorToLightBrushConverter</c> — the input is a
    /// <see cref="SolidColorBrush"/>, not a <see cref="Color"/>.
    /// FIX: result brush is frozen for performance — frozen brushes are
    /// cross-thread safe and skipped by the UI thread's change-tracking system.
    /// FIX: alpha is now configurable via <c>ConverterParameter</c>.
    /// FIX: also accepts <see cref="Color"/> input directly.
    /// </remarks>
    [ValueConversion(typeof(SolidColorBrush), typeof(SolidColorBrush))]
    public sealed class BrushToTintConverter : IValueConverter
    {
        private const byte DefaultAlpha = 40;

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            Color baseColor;

            if (value is SolidColorBrush brush)
                baseColor = brush.Color;
            else if (value is Color color)
                baseColor = color;
            else
                return Brushes.Transparent;

            byte alpha = DefaultAlpha;
            if (parameter is string s && byte.TryParse(s, out byte parsed))
                alpha = parsed;

            var tint = new SolidColorBrush(
                Color.FromArgb(alpha, baseColor.R, baseColor.G, baseColor.B));

            // FIX: freeze so the brush is immutable and cross-thread safe.
            // Frozen brushes bypass the UI thread's property-change tracking.
            tint.Freeze();
            return tint;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}
