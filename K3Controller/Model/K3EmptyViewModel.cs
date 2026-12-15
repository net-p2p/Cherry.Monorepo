using DiyDevExpress.Xpf.BarisControl.K3Controller.Factory;
using DiyDevExpress.Xpf.BarisControl.Models.Xmaker.Account.PermissionModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.Model
{
    public class K3EmptyViewModel : K3ViewBase
    {
        public override K3ViewEnum ViewEnum => K3ViewEnum.None;

        public System.Windows.Controls.Control Control { get; set; }
    }
}
