using DevExpress.Xpf.Bars;
using DevExpress.Xpf.LayoutControl;
using System;
using System.Collections.Generic;
using System.Linq;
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
using static DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.HomeControl.CardControl.CardControl;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.HomeControl
{
    public partial class HomeControl : System.Windows.Controls.UserControl
    {
        public HomeControl()
        {
            InitializeComponent();
        }
        public static HomeControl CreateControl(HomeControl control, List<CardCreate> CardList)
        {
            control.Create(CardList);
            return control;
        }
        private void Create(List<CardCreate> CardList)
        {
            LayoutContainer.Children.Clear();
            var contentGroup = new LayoutGroup { Padding = new Thickness(0), Margin = new Thickness(0) };
            var scrollViewer = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Padding = new Thickness(15)
            };
            var wrapPanel = new WrapPanel
            {
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0)
            };
            foreach (var item in CardList)
            {
                var card = new CardControl.CardControl
                {
                    Margin = new Thickness(3)
                };
                CardControl.CardControl.CreateControl(card,item);
                wrapPanel.Children.Add(card);
            }
            scrollViewer.Content = wrapPanel;
            contentGroup.Children.Add(new ContentPresenter { Content = scrollViewer });
            LayoutContainer.Children.Add(contentGroup);
        }
    }
}
