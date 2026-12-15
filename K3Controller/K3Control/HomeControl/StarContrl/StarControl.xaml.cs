using DevExpress.Mvvm;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.LayoutControl;
using DiyDevExpress.Xpf.BarisControl.Models.Xmaker.Account.PermissionModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Brushes = System.Windows.Media.Brushes;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.HomeControl.StarContrl
{
    public partial class StarControl : System.Windows.Controls.UserControl
    {
        private readonly string[] ImageUrls = new[]
        {
            "https://hkr1985.ik3cloud.com/k3cloud/images/biz/default/MainConsole/H5CardLayout/CommFuncCard/SmartCommFuncCard/Common_Other.png",
            "https://hkr1985.ik3cloud.com/k3cloud/images/biz/default/MainConsole/H5CardLayout/CommFuncCard/SmartCommFuncCard/Common_List.png",
            "https://hkr1985.ik3cloud.com/k3cloud/images/biz/default/MainConsole/H5CardLayout/CommFuncCard/SmartCommFuncCard/Common_Report.png",
            "https://hkr1985.ik3cloud.com/k3cloud/images/biz/default/MainConsole/H5CardLayout/CommFuncCard/SmartCommFuncCard/Common_Business.png"
        };
        private readonly string ImageAdd = "https://hkr1985.ik3cloud.com/k3cloud/images/biz/default/MainConsole/H5CardLayout/add.png";
        public StarControl()
        {
            InitializeComponent();
        }
        public static StarControl CreateControl(StarControl control, List<Permission> StarList,ICommand ClickCommand, ICommand ClearCommand, ICommand RefreshCommand)
        {
            control.Create(StarList, ClickCommand, ClearCommand, RefreshCommand);
            return control;
        }
        private void Create(List<Permission> StarList, ICommand ClickCommand, ICommand ClearCommand, ICommand RefreshCommand)
        {
            LayoutContainer.Children.Clear();
            var contentGroup = new LayoutGroup { Padding = new Thickness(0), Margin = new Thickness(0) };
            var scrollViewer = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Padding = new Thickness(5)
            };
            var wrapPanel = new WrapPanel
            {
                HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0)
            };
            if (StarList is null) { return; }
            foreach (var item in StarList)
            {
                var addBtn = new SimpleButton
                {
                    Content = string.IsNullOrWhiteSpace(item.MethodName) ? item.PerName : $"{item.PerName}-{item.MethodName}",
                    Foreground = Brushes.Black,
                    FontSize = 12,
                    FontFamily = new System.Windows.Media.FontFamily("Microsoft YaHei"),
                    Cursor = System.Windows.Input.Cursors.Hand,
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Margin = new Thickness(0),
                    Padding = new Thickness(5, 0, 5, 5),
                    GlyphAlignment = System.Windows.Controls.Dock.Top,
                    GlyphToContentOffset = 5,
                    Width =120,
                    Height=120
                };
                RefreshGlyph(addBtn, item, ClickCommand, ClearCommand, RefreshCommand);
                wrapPanel.Children.Add(addBtn);
            }
            scrollViewer.Content = wrapPanel;
            contentGroup.Children.Add(new ContentPresenter { Content = scrollViewer });
            LayoutContainer.Children.Add(contentGroup);
        }
        private void RefreshGlyph(SimpleButton button, Permission permission, ICommand ClickCommand, ICommand ClearCommand, ICommand RefreshCommand)
        {
            if (button.Content.ToString() == "点击添加")
            {
                var image = new System.Windows.Controls.Image
                {
                    Source = new BitmapImage(new Uri(ImageAdd)),
                    Width = 48,
                    Height = 48,
                    Stretch = Stretch.Uniform,
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center
                };
                var border = new Border
                {
                    Child = image,
                    BorderBrush = Brushes.LightGray,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(4),
                    Background = Brushes.Transparent,
                    Padding = new Thickness(0),
                };
                var text = new TextBlock
                {
                    Text = button.Content.ToString(),
                    FontSize = 12,
                    Margin = new Thickness(0, 4, 0, 0),
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                    TextAlignment = TextAlignment.Center
                };
                var panel = new StackPanel
                {
                    Orientation = System.Windows.Controls.Orientation.Vertical,
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center
                };
                panel.Children.Add(border);
                panel.Children.Add(text);
                button.Content = panel;
                button.Click += (s, e) => ThemedMessageBox.Show("消息提示", "菜单明细界面,点击指定功能右侧的🌟收藏,即可添加到常用功能！", MessageBoxButton.OK);
                return;
            }
            var random = new Random();
            int index = random.Next(0, ImageUrls.Length);
            string selectedUrl = ImageUrls[index];
            button.Glyph = new BitmapImage(new Uri(selectedUrl));
            button.GlyphWidth = 48;
            button.GlyphHeight = 48;
            if (button.Content.ToString() == "清空所有") { button.Click += (s, e) => ClearCommand?.Execute(null); return; }
            if (button.Content.ToString() == "刷新数据") { button.Click += (s, e) => RefreshCommand?.Execute(null); return; }
            button.Click += (s, e) => ClickCommand?.Execute(permission);

        }
    }
}
