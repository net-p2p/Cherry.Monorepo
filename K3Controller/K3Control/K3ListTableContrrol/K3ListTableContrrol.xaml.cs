using DevExpress.Xpf.Grid;
using DevExpress.Xpf.LayoutControl;
using System.Windows;
using System.Windows.Controls;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.K3ListContrrol
{
    public partial class K3ListTableContrrol
    {
        public K3ListTableContrrol()
        {
            InitializeComponent();
        }
        public static readonly DependencyProperty TableProperty =
            DependencyProperty.Register(nameof(Table), typeof(GridControl), typeof(K3ListTableContrrol),
                new PropertyMetadata(null, OnTableChanged));

        public GridControl Table
        {
            get => (GridControl)GetValue(TableProperty);
            set => SetValue(TableProperty, value);
        }
        private static void OnTableChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not K3ListTableContrrol control) return;
            var verticalGroup = control.FindName("LayoutGridGroup") as LayoutGroup;
            if (verticalGroup == null)  return;
            if (e.NewValue is DevExpress.Xpf.Grid.GridControl grid)
            {
                verticalGroup.Children.Clear();
                var contentGroup = new LayoutGroup { Padding = new Thickness(0), Margin = new Thickness(0) };
                contentGroup.Children.Add(new ContentPresenter { Content = grid });
                verticalGroup.Children.Add(contentGroup);
            }
        }

    }
}
