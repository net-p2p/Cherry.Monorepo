using DiyDevExpress.Xpf.BarisControl.K3Controller.Factory.Interface;
using DiyDevExpress.Xpf.BarisControl.K3Controller.Helper;
using DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.View;
using DiyDevExpress.Xpf.BarisControl.K3Controller.Model;
using System.Windows.Threading;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.Factory
{
    public enum K3ViewEnum : byte
    {
        None = 0,
        K3List = 1,
        K3Tabs = 2
    }

    public abstract class K3ViewFactory : IK3UIBuild
    {
        public K3ViewEnum ViewEnum { get; private set; }
        public K3UserControl K3View { get; private set; }
        public Func<string,ILoadingWait> Wait { get; set; }
        public Func<object, Task<bool>> AddXtraFormPage { get; set; }
        public Dictionary<string, object> Parameters { get; set; }
        public System.Windows.Window Owner => System.Windows.Window.GetWindow(K3View);
        public Dispatcher Dispatcher => K3View.Dispatcher;

        public async Task CreateAsync()
        {
            var Data = await InitializeData(Parameters) ?? throw new Exception("没有构建数据结构！");
            ViewEnum = Data.ViewEnum;
            var view = InitializeView() ?? throw new Exception("没有定义界面视图！");
            view.DataContext = new K3ViewModel() { Data = Data };
            view.Wait = Wait;
            view.AddXtraFormPage = AddXtraFormPage;
            view.Parameters = Parameters;
            K3View = view;
        }
        public abstract Task<K3ViewBase> InitializeData(Dictionary<string, object> Parameters);

        public virtual K3UserControl InitializeView()
        {
            return ViewEnum switch
            {
                K3ViewEnum.None => new K3EmptyView(),
                K3ViewEnum.K3List => new K3ListView(),
                K3ViewEnum.K3Tabs => new K3TabsView(),
                _ => throw new Exception("当前视图没有配置枚举！"),
            };
        }

        #region 其他函数
        public virtual void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public void Invoke(Action action) => Dispatcher.Invoke(action);

        public T Invoke<T>(Func<T> func) => Dispatcher.Invoke(func);

        public async Task InvokeAsync(Action action) => await Dispatcher.InvokeAsync(action);

        public async Task<T> InvokeAsync<T>(Func<T> func) => await Dispatcher.InvokeAsync(func);

        public async Task InvokeAsync(Func<Task> func) => await await Dispatcher.InvokeAsync(func);

        public async Task<T> InvokeAsync<T>(Func<Task<T>> func) => await await Dispatcher.InvokeAsync(func);
        #endregion
    }
}
