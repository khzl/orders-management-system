using OrderManagementSystem.Wpf.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    /// Interaction logic for PaginationComponent.xaml
    /// </summary>
    public partial class PaginationComponent : UserControl
    {
        // Helper Class To Represent Each Page Number In UI
        // PageItem Model 
        public sealed class PageItem
        {
            public string DisplayText { get; set; } = string.Empty;
            public int Number { get; set; }
            public bool IsActive { get; set; }
            public bool IsEllipsis { get; set; }
        }

        // Group Number will be Showed In UI , For Example: 1,2,3,4,5
        // ------------------ Observable Collection For ItemControl ----------------
        public ObservableCollection<PageItem> VisiblePages { get; } = new(); // ReadOnly Collection To Bind With UI

        // 1. خاصية الصفحة الحالية - تدعم الربط ثنائي الاتجاه افتراضياً لتبادل التحديثات
        // ------------------------- Dependency Properties ---------------------------
        public static readonly DependencyProperty CurrentPageProperty =
           DependencyProperty.Register(
               nameof(CurrentPage),
               typeof(int), 
               typeof(PaginationComponent),
           new FrameworkPropertyMetadata(
               defaultValue: 1,
               flags: FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
               propertyChangedCallback: OnPageDataChanged));

        // 2. خاصية إجمالي الصفحات
        public static readonly DependencyProperty TotalPagesProperty =
           DependencyProperty.Register(
               nameof(TotalPages),
               typeof(int),
               typeof(PaginationComponent),
           new PropertyMetadata(
               defaultValue: 1,
               propertyChangedCallback: OnPageDataChanged));


        public int CurrentPage
        {
            get => (int)GetValue(CurrentPageProperty);
            set => SetValue(CurrentPageProperty, value);
        }

        public int TotalPages
        {
            get => (int)GetValue(TotalPagesProperty);
            set => SetValue(TotalPagesProperty, value);
        }

        // Internal Commands to Binding in XAML
        // ReadOnly Properties 
        // -------------- Commands -------------------------
        public ICommand? PrevCommand { get; }
        public ICommand? NextCommand { get; }
        public ICommand? SelectPageCommand { get; }

        // ------------ Constructor -------------------
        public PaginationComponent()
        {
            // initialize Commands with Conditional Enables them
            // 1. نجهز الأوامر أولاً في الذاكرة قبل أن تقرأها الواجهة
            PrevCommand = new RelayCommand(
                _ => CurrentPage--,
                _ => CurrentPage > 1);

            NextCommand = new RelayCommand(
                _ => CurrentPage++,
                _ => CurrentPage < TotalPages);


            SelectPageCommand = new RelayCommand(
                parameter => SelectPage(parameter),
                parameter => parameter is PageItem {  IsEllipsis: false });

            // 2. الآن نقوم ببناء الواجهة والـ Binding ليلتقط الأوامر الجاهزة فوراً
            InitializeComponent();

            this.Loaded += (_ , _) => UpdateVisiblePages(); // تحديث الأرقام عند إنشاء المكون
        }


        // استدعاء التحديث فور تغير الصفحة الحالية أو الإجمالي
        private static void OnPageDataChanged(
            DependencyObject d,
            DependencyPropertyChangedEventArgs e)
        {
            if (d is not PaginationComponent control)
                return;

            // callback complete the update with the vaild value.
            if (control.TotalPages > 0 && control.CurrentPage > control.TotalPages)
            {
                control.CurrentPage = control.TotalPages;
                return;
            }

            control.UpdateVisiblePages();
            CommandManager.InvalidateRequerySuggested();
        }

        // ------------ Navigation --------------------------------
        private void SelectPage(object? parameter)
        {
            if (parameter is PageItem { IsEllipsis: false } page && 
                page.Number != CurrentPage)
            {
                CurrentPage = page.Number;
            }
        }

        // توليد الصفحات ديناميكيا بحسب موضع الصفحة الحالية
        // ------------------ Page List Generation ---------------------------
        private void UpdateVisiblePages()
        {
            VisiblePages.Clear();

            if (TotalPages <= 0 || CurrentPage <= 0) 
                return;

            // Case 1: 7 pages or fewer — show all numbers sequentially
            if (TotalPages <= 7)
            {
                for (int i = 1; i <= TotalPages; i++)
                    VisiblePages.Add(MakePage(i));
                return;
            }

            // Case 2: near the start → 1 2 3 4 5 … N
            if (CurrentPage <= 4)
            {
                for (int i = 1; i <= 5; i++)
                    VisiblePages.Add(MakePage(i));
                VisiblePages.Add(MakeEllipsis());
                VisiblePages.Add(MakePage(TotalPages));
                return;
            }

            // Case 3: near the end → 1 … N-4 N-3 N-2 N-1 N
            if (CurrentPage >= TotalPages - 3)
            {
                VisiblePages.Add(MakePage(1));
                VisiblePages.Add(MakeEllipsis());
                for (int i = TotalPages - 4; i <= TotalPages; i++)
                    VisiblePages.Add(MakePage(i));
                return;
            }

            // Case 4: middle → 1 … Cur-1 Cur Cur+1 … N
            VisiblePages.Add(MakePage(1));
            VisiblePages.Add(MakeEllipsis());
            VisiblePages.Add(MakePage(CurrentPage - 1));
            VisiblePages.Add(MakePage(CurrentPage));
            VisiblePages.Add(MakePage(CurrentPage + 1));
            VisiblePages.Add(MakeEllipsis());
            VisiblePages.Add(MakePage(TotalPages));
        }


        // --------------- Helpers --------------------------------

        private PageItem MakePage(int number) => new()
        {
            DisplayText = number.ToString(),
            Number = number,
            IsActive = number == CurrentPage,
            IsEllipsis = false
        };

        private static PageItem MakeEllipsis() => new()
        {
            DisplayText = "...",
            Number = 0,
            IsActive = false,
            IsEllipsis = true
        };

    }
}
