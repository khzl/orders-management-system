using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OrderManagementSystem.Wpf.Components
{
    /// <summary>
    /// Interaction logic for SidebarComponent.xaml
    /// </summary>
    public partial class SidebarComponent : UserControl
    {
        // ----------- Add Dependency Properties ----------------------------

        public static readonly DependencyProperty DashboardCommandProperty 
            =
        
            DependencyProperty.Register(
                nameof(DashboardCommand),
                typeof(ICommand),
                typeof(SidebarComponent),
                new PropertyMetadata(null));

        public static readonly DependencyProperty CustomersCommandProperty 
            =
            
            DependencyProperty.Register(
                nameof(CustomersCommand),
                typeof(ICommand),
                typeof(SidebarComponent),
                new PropertyMetadata(null));

        public static readonly DependencyProperty OrdersCommandProperty 
            =
            
            DependencyProperty.Register(
                nameof(OrdersCommand),
                typeof(ICommand),
                typeof(SidebarComponent),
                new PropertyMetadata(null));

        public static readonly DependencyProperty ProductsCommandProperty 
            =
            
            DependencyProperty.Register(
                nameof(ProductsCommand),
                typeof(ICommand),
                typeof(SidebarComponent),
                new PropertyMetadata(null));

        public static readonly DependencyProperty ReportsCommandProperty 
            =
            
            DependencyProperty.Register(
                nameof(ReportsCommand),
                typeof(ICommand),
                typeof(SidebarComponent),
                new PropertyMetadata(null));

        public static readonly DependencyProperty SettingsCommandProperty 
            =
            
            DependencyProperty.Register(
                nameof(SettingsCommand),
                typeof(ICommand),
                typeof(SidebarComponent),
                new PropertyMetadata(null));

        public static readonly DependencyProperty LogoutCommandProperty
            =

            DependencyProperty.Register(
                nameof(LogoutCommand),
                typeof(ICommand),
                typeof(SidebarComponent),
                new PropertyMetadata(null));

        // --------------------- SelectedPage DP ---------------------------
        public static readonly DependencyProperty SelectedPageProperty
            =

            DependencyProperty.Register(
                nameof(SelectedPage),
                typeof(string),
                typeof(SidebarComponent),
                new PropertyMetadata(string.Empty));


        // --------------------- CLR wrappers -----------------------------------
        public ICommand DashboardCommand
        {
            get => (ICommand)GetValue(DashboardCommandProperty);
            set => SetValue(DashboardCommandProperty, value);
        }
        public ICommand CustomersCommand
        {
            get => (ICommand)GetValue(CustomersCommandProperty);
            set => SetValue(CustomersCommandProperty, value);
        }
        public ICommand OrdersCommand
        {
            get => (ICommand)GetValue(OrdersCommandProperty);
            set => SetValue(OrdersCommandProperty, value);
        }
        public ICommand ProductsCommand
        {
            get => (ICommand)GetValue(ProductsCommandProperty);
            set => SetValue(ProductsCommandProperty, value);
        }
        public ICommand ReportsCommand
        {
            get => (ICommand)GetValue(ReportsCommandProperty);
            set => SetValue(ReportsCommandProperty, value);
        }
        public ICommand SettingsCommand
        {
            get => (ICommand)GetValue(SettingsCommandProperty);
            set => SetValue(SettingsCommandProperty, value);
        }
        public ICommand LogoutCommand
        {
            get => (ICommand)GetValue(LogoutCommandProperty);
            set => SetValue(LogoutCommandProperty, value);
        }
        public string SelectedPage
        {
            get => (string)GetValue(SelectedPageProperty);
            set => SetValue(SelectedPageProperty, value);
        }

        // ------------- Constructor -----------------------------

        public SidebarComponent() => InitializeComponent();

        // ------------------------------------------------------------
        [ValueConversion(typeof(string), typeof(bool))]
        public sealed class StringEqualConverter : IValueConverter
        {
            public object Convert(
                object? value, 
                Type targetType, 
                object? parameter,
                CultureInfo culture)
            {
                if (value is string page && parameter is string target)
                    return string.Equals(
                        page,
                        target,
                        StringComparison.OrdinalIgnoreCase);

                return DependencyProperty.UnsetValue;
            }

            // One-way only — write-back is not needed; Command handles navigation.
            public object ConvertBack(
                object? value,
                Type targetType,
                object? parameter,
                CultureInfo culture)
                => Binding.DoNothing;
        }

    }
}
