using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace OrderManagementSystem.Wpf.Converters
{
    /// <summary>
    /// Returns <c>true</c> when the bound string value equals
    /// <c>ConverterParameter</c> (case-insensitive); otherwise <c>false</c>.
    ///
    /// Primary use: drive the sidebar RadioButton IsChecked state so the
    /// correct nav item is highlighted after programmatic navigation.
    ///
    /// Binding example (in SidebarComponent.xaml):
    ///   IsChecked="{Binding SelectedPage,
    ///       RelativeSource={RelativeSource AncestorType=UserControl},
    ///       Converter={StaticResource StringEqualConverter},
    ///       ConverterParameter=Customers,
    ///       Mode=OneWay}"
    ///
    /// Registration (App.xaml Application.Resources):
    ///   &lt;converters:StringEqualConverter x:Key="StringEqualConverter"/&gt;
    /// </summary>
    [ValueConversion(typeof(string), typeof(bool))]
    public sealed class StringEqualConverter : IValueConverter
    {
        /// <param name="value">The current page name from NavigationService.</param>
        /// <param name="parameter">The page name this RadioButton represents.</param>
        public object Convert(
            object? value,
            Type targetType,
            object? parameter,
            CultureInfo culture)
        {
            if (value is string page && parameter is string target)
                return string.Equals(page, target, 
                    StringComparison.OrdinalIgnoreCase);

            // Value or parameter not yet resolved — leave the property unchanged.
            return DependencyProperty.UnsetValue;
        }

        /// <summary>
        /// One-way only.
        /// The Command on each RadioButton drives navigation;
        /// NavigationService then updates CurrentPageName which flows back
        /// through SelectedPage and re-checks the correct item.
        /// Write-back is never needed.
        /// </summary>
        public object ConvertBack(
            object? value,
            Type targetType,
            object? parameter,
            CultureInfo culture) => Binding.DoNothing;
    }
}
