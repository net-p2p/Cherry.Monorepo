using System.ComponentModel;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.Helper
{
    /// <summary>
    /// 权限类型
    /// </summary>
    public enum PerType
    {
        /// <summary>
        /// 文件夹
        /// </summary>
        [Description("文件夹")]
        Folder = 1,

        /// <summary>
        /// 窗体
        /// </summary>
        [Description("窗体")]
        Form = 2,

        /// <summary>
        /// 方法
        /// </summary>
        [Description("方法")]
        Method = 3,

        /// <summary>
        /// 链接
        /// </summary>
        [Description("链接")]
        Link = 4,
    }
}
