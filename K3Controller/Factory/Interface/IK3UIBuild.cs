using DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.View;
using DiyDevExpress.Xpf.BarisControl.K3Controller.Model;
using System.Windows.Threading;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.Factory.Interface
{
    public interface IK3UIBuild : IDisposable
    {
        public Dispatcher Dispatcher { get; }

        public K3ViewEnum ViewEnum { get; }

        public K3UserControl K3View { get; }

        public Task<K3ViewBase> InitializeData(Dictionary<string, object> Parameters);

        public K3UserControl InitializeView();
    }
}
