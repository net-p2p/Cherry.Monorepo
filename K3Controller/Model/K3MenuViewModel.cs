using DiyDevExpress.Xpf.BarisControl.K3Controller.Helper;
using System.Windows.Input;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.Model
{
    public class K3MenuViewModel : K3EmptyViewModel
    {
        public string ParentId { get; set; }

        public List<Permission> Permission { get; set; }

        public ICommand ClickCommand { get; set; }

        public List<string> StarList { get; set; }
        public ICommand StarCommand { get; set; }
    }
}
