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
    public enum  AlertType
    {
        Error,
        Warning,
        Success,
        Info
    }

    /// <summary>
    /// Interaction logic for AlertNotificationComponent.xaml
    /// </summary>
    public partial class AlertNotificationComponent : UserControl
    {
        private bool _isDismissed;

        // --------- Dependency Properties -----------
        public static readonly DependencyProperty MessageProperty =
            DependencyProperty.Register(
                nameof(Message),
                typeof(string),
                typeof(AlertNotificationComponent),
                new PropertyMetadata(string.Empty, OnMessageChanged));

        public static readonly DependencyProperty AlertTypeProperty =
            DependencyProperty.Register(
                nameof(AlertType),
                typeof(AlertType),
                typeof(AlertNotificationComponent),
                new PropertyMetadata(AlertType.Error));

        public static readonly DependencyProperty IsDismissibleProperty =
            DependencyProperty.Register(
                nameof(IsDismissible),
                typeof(bool),
                typeof(AlertNotificationComponent),
                new PropertyMetadata(false));

        public static readonly DependencyProperty DismissCommandProperty =
            DependencyProperty.Register(
                nameof(DismissCommand),
                typeof(ICommand),
                typeof(AlertNotificationComponent),
                new PropertyMetadata(null));

        private static readonly DependencyPropertyKey HasAlertContentPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasAlertContent),
                typeof(bool),
                typeof(AlertNotificationComponent),
                new PropertyMetadata(false));

        public static readonly DependencyProperty HasAlertContentProperty =
            HasAlertContentPropertyKey.DependencyProperty;


        // ----------- Routed Event --------------
        public static readonly RoutedEvent DismissedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(Dismissed),
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),
                typeof(AlertNotificationComponent));

        public event RoutedEventHandler Dismissed
        {
            add => AddHandler(DismissedEvent, value);
            remove => RemoveHandler(DismissedEvent, value);
        }

        // ----------- Constructor ---------------
        public AlertNotificationComponent()
        {
            InitializeComponent();
        }

        // ----------- Properties Binding ------------------
        public string Message
        {
            get => (string)GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }

        public AlertType AlertType
        {
            get => (AlertType)GetValue(AlertTypeProperty);
            set => SetValue(AlertTypeProperty, value);
        }

        public bool IsDismissible
        {
            get => (bool)GetValue(IsDismissibleProperty);
            set => SetValue(IsDismissibleProperty, value);
        }

        public ICommand? DismissCommand
        {
            get => (ICommand?)GetValue(DismissCommandProperty);
            set => SetValue(DismissCommandProperty, value);
        }

        public bool HasAlertContent => (bool)GetValue(HasAlertContentProperty);

        // ----------- Event Handlers ------------------
        private static void OnMessageChanged(DependencyObject d,DependencyPropertyChangedEventArgs e)
        {
            var control = (AlertNotificationComponent)d;

            control._isDismissed = false;
            control.UpdateHasContent();
        }

        private void UpdateHasContent()
        {
            SetValue(HasAlertContentPropertyKey, !_isDismissed && !string.IsNullOrWhiteSpace(Message));
        }

        private void OnDismissClick(object sender, RoutedEventArgs e)
        {
            _isDismissed = true;
            UpdateHasContent();

            RaiseEvent(new RoutedEventArgs(DismissedEvent, this));

            if (DismissCommand?.CanExecute(null) == true)
            {
                DismissCommand.Execute(null);
            }
        }


    }
}
