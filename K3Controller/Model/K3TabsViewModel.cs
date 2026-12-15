using DiyDevExpress.Xpf.BarisControl.K3Controller.Factory;
using DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.K3ToolbarControl;
using System.Collections.ObjectModel;
using static DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.K3TabsControl.K3TabsControl;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.Model
{
    public partial class K3TabsViewModel : K3ViewBase
    {
        public override K3ViewEnum ViewEnum => K3ViewEnum.K3Tabs;

        public Dictionary<string, K3BarItem> ToolbarItems { get; set; }
        public Dictionary<string, TabItemViewModel> TopTabs { get; set; }
        public Dictionary<string, TabItemViewModel> BottomTabs { get; set; }
    }
}
