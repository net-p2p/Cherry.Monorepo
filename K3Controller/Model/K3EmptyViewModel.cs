using DiyDevExpress.Xpf.BarisControl.K3Controller.Factory;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.Model
{
    public class K3EmptyViewModel : K3ViewBase
    {
        public override K3ViewEnum ViewEnum => K3ViewEnum.None;

        public System.Windows.Controls.Control Control { get; set; }
    }
}
