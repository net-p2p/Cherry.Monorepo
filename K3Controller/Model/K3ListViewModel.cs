using DiyDevExpress.Xpf.BarisControl.K3Controller.Factory;
using DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.K3ToolbarControl;
using DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.SearchEditControl;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.Model
{
    public class K3ListViewModel : K3ViewBase
    {
        public override K3ViewEnum ViewEnum => K3ViewEnum.K3List;

        public Dictionary<string, K3BarItem> ToolbarItems { get; set; }
        public ObservableCollection<SearchEditOption> TypeItems { get; set; }
        public Dictionary<string, ObservableCollection<SearchEditOption>> ConditionMap { get; set; }
        public Dictionary<string, SearchEditOption> InputMap { get; set; }
        public ObservableCollection<SearchEditItemViewModel> Items { get; set; }

        public DevExpress.Xpf.Grid.GridControl Table { get; set; }
        public ICommand SearchCommand { get; set; }
        public ICommand SaveCommand { get; set; }
        public ICommand ResetCommand { get; set; }
    }
}