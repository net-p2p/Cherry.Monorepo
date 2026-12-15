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

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.PageGridControl
{
    public partial class PageGridControl : System.Windows.Controls.UserControl
    {
        public PageGridControl()
        {
            InitializeComponent();
        }
        public static PageGridControl CreateControl(PageGridControl control, List<CardCreate> CardList)
        {
            control.Create(CardList);
            return control;
        }
        private void Create(List<CardCreate> CardList)
        {

        }
    }
}
