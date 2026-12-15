using System.Collections;
using System.Windows;
using System.Windows.Input;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.SchemeTabControl
{
    public class SchemeTabControl : System.Windows.Controls.Control
    {
        static SchemeTabControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SchemeTabControl),
                new FrameworkPropertyMetadata(typeof(SchemeTabControl)));
        }
    }
}
