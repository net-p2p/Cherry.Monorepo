using System;
using System.ComponentModel.DataAnnotations;

namespace HKR.MIS.Core.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class Entity
    {
        /// <summary>
        /// Id
        /// </summary>
        [StringLength(50)]
        public string Id { get; set; }

        /// <summary>
        /// 软删除
        /// </summary>
        public bool? IsDeleted { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? CreationTime { get; set; }
    }
}
