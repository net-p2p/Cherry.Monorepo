using DevExpress.Xpf.LayoutControl;
using DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.EditControl;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using Brushes = System.Windows.Media.Brushes;
using Color = System.Windows.Media.Color;
using ColorConverter = System.Windows.Media.ColorConverter;
using Control = System.Windows.Controls.Control;
using Image = System.Windows.Controls.Image;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.HomeControl.CardControl
{
    public partial class CardControl : System.Windows.Controls.UserControl
    {
        public CardControl()
        {
            InitializeComponent();
        }
        public static CardControl CreateControl(CardControl control, CardCreate card)
        {
            control.Create(card);
            return control;
        }
        private void Create(CardCreate card)
        {
            LayoutContainer.Children.Clear();
            var contentGroup = new LayoutGroup { Padding = new Thickness(0), Margin = new Thickness(0) };
            var cardBorder = new Border
            {
                Background = Brushes.White,
                CornerRadius = new CornerRadius(12),
                Width = card.Width,
                Padding = new Thickness(24),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E0E0E0")),
                Effect = new DropShadowEffect
                {
                    Color = Colors.Black,
                    Opacity = 0.05,
                    BlurRadius = 20,
                    ShadowDepth = 5
                }
            };
            var stackPanel = new StackPanel();
            var headerGrid = new Grid { Margin = new Thickness(0, 0, 0, 16) };
            var titleText = new TextBlock
            {
                Text = card.TitleText,
                FontSize = 18,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#333333")),
                HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center
            };
            headerGrid.Children.Add(titleText);
            var divider = new Border
            {
                Height = 1,
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E8E8E8")),
                Margin = new Thickness(0, 0, 0, 0),
                HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch
            };
            stackPanel.Children.Add(headerGrid);
            stackPanel.Children.Add(divider);
            stackPanel.Children.Add(card.Content);
            cardBorder.Child = stackPanel;
            contentGroup.Children.Add(new ContentPresenter { Content = cardBorder });
            LayoutContainer.Children.Add(contentGroup);
        }
        public class CardCreate
        {
            public string TitleText { get; set; }
            public double Width { get; set; } = 500;
            public Control Content { get; set; } = new DefaultControl.DefaultControl();
        }
    }
}
