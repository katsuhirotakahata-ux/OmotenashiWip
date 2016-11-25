using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 家族の誕生日
    /// </summary>
    public class FamilyBirthdayDTO
    {
        /// <summary>
        /// 姓名
        /// </summary>
        [Column("KJ_SEIMEI")]
        public string KjSeimei { get; set; }

        /// <summary>
        /// 生年月日（8桁: yyyyMMdd）
        /// </summary>
        [Column("DD_SEINEN")]
        public string DdSeinen { get; set; }

        /// <summary>
        /// 続柄名称
        /// </summary>
        [Column("MJ_ZOKUGARA")]
        public string MjZokugara { get; set; }
    }
}
