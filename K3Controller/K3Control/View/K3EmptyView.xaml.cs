using DevExpress.Xpf.LayoutControl;
using DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.K3ListContrrol;
using DiyDevExpress.Xpf.BarisControl.K3Controller.Model;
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

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.View
{
    /// <summary>
    /// Interaction logic for K3EmptyView.xaml
    /// </summary>
    public partial class K3EmptyView : K3UserControl
    {
        public K3EmptyView()
        {
            InitializeComponent();
            this.DataContextChanged += K3EmptyView_DataContextChanged;
        }
        private void K3EmptyView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is not K3EmptyView control) return;
            if (control.FindName("LayoutContainer") is not LayoutGroup verticalGroup) return;
            if (e.NewValue is K3ViewModel view && view.Data is K3EmptyViewModel empty && empty.Control is System.Windows.Controls.Control grid)
            {
                verticalGroup.Children.Clear();
                var contentGroup = new LayoutGroup { Padding = new Thickness(0), Margin = new Thickness(0) };
                contentGroup.Children.Add(new ContentPresenter { Content = grid });
                verticalGroup.Children.Add(contentGroup);
            }
        }
    }
}
