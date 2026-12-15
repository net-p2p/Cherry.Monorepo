using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DiyDevExpress.Xpf.BarisControl.K3Controller.Helper;
using System.Windows;
using System.Windows.Controls;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.K3ToolbarControl
{
    public class K3ToolbarControl : ContentControl
    {
        static K3ToolbarControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(K3ToolbarControl),
                new FrameworkPropertyMetadata(typeof(K3ToolbarControl)));
        }

        // 原来的 Items，内部用
        public Dictionary<string, K3BarItem> Items
        {
            get => (Dictionary<string, K3BarItem>)GetValue(ItemsProperty);
            set => SetValue(ItemsProperty, value);
        }

        public static readonly DependencyProperty ItemsProperty =
            DependencyProperty.Register(nameof(Items), typeof(Dictionary<string, K3BarItem>), typeof(K3ToolbarControl),
                new PropertyMetadata(null, (d, e) => ((K3ToolbarControl)d).BuildToolbar()));


        private void BuildToolbar()
        {
            var toolbar = new ToolBarControl { UseWholeRow = true };
            if (Items != null)
            {
                foreach (var item in Items)
                    AddBarItem(toolbar,item.Value);
            }
            Content = toolbar;
        }

        private static void AddBarItem(ToolBarControl toolbar, K3BarItem item)
        {
            switch (item.ItemType)
            {
                case BarItemType.Button:
                    toolbar.Items.Add(new BarButtonItem { Content = item.Content, Command = item.Command, CommandParameter = item });
                    break;
                case BarItemType.Separator:
                    toolbar.Items.Add(new BarItemSeparator());
                    break;
                case BarItemType.SplitButton:
                    var split = new BarSplitButtonItem { Content = item.Content, Command = item.Command };
                    if (item.Children != null && item.Children.Count > 0)
                    {
                        var popup = new PopupControlContainer();
                        var panel = new StackPanel();
                        foreach (var child in item.Children)
                            panel.Children.Add(new SimpleButton { Content = child.Value.Content, Command = child.Value.Command });
                        popup.Content = panel;
                        split.PopupControl = popup;
                    }
                    toolbar.Items.Add(split);
                    break;
                case BarItemType.SubItem:
                    var sub = new BarSubItem { Content = item.Content };
                    if (item.Children != null)
                    {
                        foreach (var child in item.Children)
                            sub.Items.Add(new BarButtonItem { Content = child.Value.Content, Command = child.Value.Command });
                    }
                    toolbar.Items.Add(sub);
                    break;
            }
        }
    }

    public enum BarItemType { Button, Separator, SplitButton, SubItem }

    public class K3BarItem
    {
        public string Content { get; set; }
        public System.Windows.Input.ICommand Command { get; set; }
        public BarItemType ItemType { get; set; }
        public Dictionary<string, K3BarItem> Children { get; set; } = new Dictionary<string, K3BarItem>();
    }
}
