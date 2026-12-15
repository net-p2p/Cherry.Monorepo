using DevExpress.XtraSplashScreen;
using HKR.MIS.Core.Entitys;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.Helper
{
    public partial interface ILoadingWait : IDisposable
    {
        public string Message { get; }

        public bool NoClose { get; }

        public bool IsUserClose { get; }

        public Font Font { get; set; }

        public Color TextColor { get; set; }

        public Color BackgroundColor { get; set; }

        public bool IsVisibleClose { get; }

        public int TotalSeconds { get; }

        public bool Visible { get; set; }

        public bool IsDisposed { get; }

        /// <summary>
        /// 获取当前遮挡层的创建者
        /// </summary>
        public Control Owner { get; }

        public CancellationToken Token { get; }

        public IOverlaySplashScreenHandle Handle { get; }

        public void SetMsg(string message);

        public Task SetMsg(string message, int millisecondsTimeout);

        public void SetFixedMsg(string message);

        public Task SetFixedMsg(string message, int millisecondsTimeout);

        public IDisposable TempHide();

        public DialogResult MessageBoxShow(MessageBoxData message);

        public DialogResult MessageBoxShow(string text, string caption = "", MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.None, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1);

        public DialogResult CloseMessageBoxShow(MessageBoxData message);

        public DialogResult CloseMessageBoxShow(string text, string caption = "", MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.None, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1);

        public System.Windows.MessageBoxResult XpfMessageBoxShow(MessageBoxData message);

        public System.Windows.MessageBoxResult XpfMessageBoxShow(string title, string text = "", System.Windows.MessageBoxButton buttons = System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage icon = System.Windows.MessageBoxImage.None, System.Windows.MessageBoxResult defaultButton = System.Windows.MessageBoxResult.None);

        public System.Windows.MessageBoxResult CloseXpfMessageBoxShow(MessageBoxData message);

        public System.Windows.MessageBoxResult CloseXpfMessageBoxShow(string title, string text = "", System.Windows.MessageBoxButton buttons = System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage icon = System.Windows.MessageBoxImage.None, System.Windows.MessageBoxResult defaultButton = System.Windows.MessageBoxResult.None);

    }
}
