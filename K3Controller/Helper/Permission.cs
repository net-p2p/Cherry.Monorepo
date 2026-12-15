using HKR.MIS.Core.Models;
using System.ComponentModel.DataAnnotations;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.Helper
{
    public class Permission : Entity
    {
        /// <summary>
        /// 权限名
        /// </summary>
        [StringLength(36)]
        public string PerName { get; set; }

        /// <summary>
        /// 权限类型
        /// </summary>
        public PerType PerType { get; set; }

        /// <summary>
        /// 完全限定名(命名空间+类名)
        /// </summary>
        [StringLength(300)]
        public string FullName { get; set; }

        /// <summary>
        /// 方法名
        /// </summary>
        [StringLength(50)]
        public string MethodName { get; set; }

        /// <summary>
        /// 父Id
        /// </summary>
        [StringLength(36)]
        public string ParentId { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sorting { get; set; }

        /// <summary>
        /// 其他参数
        /// </summary>
        public string Args { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

        public override string ToString()
        {
            return $"{PerName} - {FullName} - {MethodName}";
        }
    }
}
