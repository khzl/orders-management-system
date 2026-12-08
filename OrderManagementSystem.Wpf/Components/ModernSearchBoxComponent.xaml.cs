using OrderManagementSystem.Wpf.Commands;
using System;
using System.Collections.Generic;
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
    /// Interaction logic for ModernSearchBoxComponent.xaml
    /// </summary>
    public partial class ModernSearchBoxComponent : UserControl
    {
        // ---------- Dependency Properties ----------------------------
        
        public static readonly DependencyProperty SearchTextProperty =
            DependencyProperty.Register(
                nameof(SearchText), 
                typeof(string),
                typeof(ModernSearchBoxComponent),
                new FrameworkPropertyMetadata(
                    defaultValue: string.Empty,
                    flags: FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        
        public static readonly DependencyProperty PlaceholderProperty =
            DependencyProperty.Register(
                nameof(Placeholder), 
                typeof(string),
                typeof(ModernSearchBoxComponent),
                new PropertyMetadata("Type to search..."));


        public static readonly DependencyProperty SearchCommandProperty =
            DependencyProperty.Register(
                nameof(SearchCommand), 
                typeof(ICommand),
                typeof(ModernSearchBoxComponent),
                new PropertyMetadata(null));

        // ---------- CLR wrappers ------------------
        public string SearchText
        {
            get => (string)GetValue(SearchTextProperty);
            set => SetValue(SearchTextProperty, value);
        }

        public string Placeholder
        {
            get => (string)GetValue(PlaceholderProperty);
            set => SetValue(PlaceholderProperty, value);
        }

        public ICommand? SearchCommand
        {
            get => (ICommand?)GetValue(SearchCommandProperty);
            set => SetValue(SearchCommandProperty, value);
        }

        // ------------ Internal Commands -------------
        public ICommand ClearCommand { get; } // ReadOnly

        // ------- Constructor ---------------
        public ModernSearchBoxComponent()
        {
            ClearCommand = new RelayCommand(_ => SearchText = string.Empty);

            InitializeComponent();
        }

    }
}
