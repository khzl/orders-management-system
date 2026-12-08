using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OrderManagementSystem.Wpf.Components
{
    /// <summary>
    /// Interaction logic for LoadingOverlayComponent.xaml
    /// </summary>
    public partial class LoadingOverlayComponent : UserControl
    {
        // --------- Dependency Properties -----------
        public static readonly DependencyProperty IsLoadingProperty =
            DependencyProperty.Register(
                nameof(IsLoading),
                typeof(bool),
                typeof(LoadingOverlayComponent),
                new PropertyMetadata(true));

        public static readonly DependencyProperty MessageProperty =
            DependencyProperty.Register(
                nameof(Message),
                typeof(string),
                typeof(LoadingOverlayComponent),
                new PropertyMetadata("Loading....."));

        private Storyboard? _spinStoryboard;
        private bool _isSpinning;

        // -------- Constructors and Initialization ---------
        public LoadingOverlayComponent()
        {
            InitializeComponent();
            Unloaded += (_, _) => StopSpinner();
        }

        // --------- properties Binding to Dependency properties -----------
        public bool IsLoading
        {
            get => (bool)GetValue(IsLoadingProperty);
            set => SetValue(IsLoadingProperty, value);
        }

        public string Message
        {
            get => (string)GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }

        // --------- Methods For Spinner Animation -----------
        private void OnSpinnerVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if ((bool)e.NewValue)
                StartSpinner();
            else
                StopSpinner();
        }

        private void StartSpinner()
        {
            if (_isSpinning)
                return;
            _spinStoryboard ??= (Storyboard)Resources["SpinStoryboard"];
            _spinStoryboard.Begin(this, true);
            _isSpinning = true;
        }

        private void StopSpinner()
        {
            if (!_isSpinning || _spinStoryboard is null)
                return;
            _spinStoryboard.Stop(this);
            _isSpinning = false;
        }

    }
}
