using DevExpress.Xpf.LayoutControl;
using DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.K3ToolbarControl;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.K3TabsControl
{
    public class K3TabsControl : ContentControl
    {
        static K3TabsControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(K3TabsControl),
                new FrameworkPropertyMetadata(typeof(K3TabsControl)));
        }

        public Dictionary<string, TabItemViewModel> Tabs
        {
            get => (Dictionary<string, TabItemViewModel>)GetValue(TabsProperty);
            set => SetValue(TabsProperty, value);
        }

        public static readonly DependencyProperty TabsProperty =
            DependencyProperty.Register(nameof(Tabs), typeof(Dictionary<string, TabItemViewModel>), typeof(K3TabsControl),
                new PropertyMetadata(null, OnTabsChanged));

        private static void OnTabsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is K3TabsControl ctrl)
                ctrl.GenerateTabs();
        }

        private LayoutGroup _tabsGroup;

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _tabsGroup = GetTemplateChild("K3TabsGroup") as LayoutGroup;
            GenerateTabs();
        }

        private void GenerateTabs()
        {
            if (_tabsGroup == null || Tabs == null)
                return;

            _tabsGroup.Children.Clear();

            foreach (var tab in Tabs)
            {
                var textBlockFactory = new FrameworkElementFactory(typeof(TextBlock));
                textBlockFactory.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding());
                textBlockFactory.SetValue(TextBlock.FontFamilyProperty, new System.Windows.Media.FontFamily("Microsoft YaHei"));

                var lg = new LayoutGroup
                {
                    Header = tab.Value.Header,
                    Padding = new Thickness(0),
                    Margin = new Thickness(0),
                    HeaderTemplate = new DataTemplate { VisualTree = textBlockFactory }
                };

                // 内层垂直 LayoutGroup
                var verticalGroup = new LayoutGroup
                {
                    Orientation = System.Windows.Controls.Orientation.Vertical,
                    Padding = new Thickness(0),
                    Margin = new Thickness(0)
                };

                // Toolbar
                if (tab.Value.ToolbarItems != null && tab.Value.ToolbarItems.Count > 0)
                {
                    var toolbarGroup = new LayoutGroup { Height = double.NaN, Padding = new Thickness(0), Margin = new Thickness(0), VerticalAlignment = VerticalAlignment.Top };
                    var toolbar = new K3ToolbarControl.K3ToolbarControl() { Items = tab.Value.ToolbarItems };
                    toolbarGroup.Children.Add(toolbar);
                    verticalGroup.Children.Add(toolbarGroup);
                }

                // Content
                var contentGroup = new LayoutGroup { Padding = new Thickness(0), Margin = new Thickness(0) };
                contentGroup.Children.Add(new ContentPresenter { Content = tab.Value.Content });
                verticalGroup.Children.Add(contentGroup);

                lg.Children.Add(verticalGroup);
                _tabsGroup.Children.Add(lg);
            }
        }

        public class TabItemViewModel
        {
            public string Header { get; set; }
            public object Content { get; set; }
            public Dictionary<string, K3BarItem> ToolbarItems { get; set; } = new();
        }
    }
}
