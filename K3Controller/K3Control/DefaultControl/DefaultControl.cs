using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.DefaultControl
{
    public class DefaultControl : ContentControl
    {
        public DefaultControl()
        {
            var grid = new Grid
            {
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(20)
            };
            grid.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
            grid.VerticalAlignment = VerticalAlignment.Center;
            grid.Margin = new Thickness(20);

            var stackPanel = new StackPanel
            {
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Orientation = System.Windows.Controls.Orientation.Vertical
            };

            var image = new System.Windows.Controls.Image
            {
                Source = new BitmapImage(new Uri("https://hkr1985.ik3cloud.com/k3cloud/images/biz/default/MainConsole/H5CardLayout/icon_task_NoData.png")),
                Width = 203,
                Height = 127,
                Stretch = Stretch.Uniform,
                Margin = new Thickness(0, 0, 0, 32)
            };

            var textBlock = new TextBlock
            {
                Text = "很抱歉，暂时没有相关数据~",
                FontSize = 13,
                Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(136, 136, 136)),
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                MaxWidth = 400
            };

            stackPanel.Children.Add(image);
            stackPanel.Children.Add(textBlock);
            grid.Children.Add(stackPanel);
            this.Content = grid;
        }
    }
}