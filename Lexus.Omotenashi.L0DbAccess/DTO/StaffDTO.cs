using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 担当者DTO
    /// </summary>
    public class StaffDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 社員コード
        /// </summary>
        [Column("CD_SYAIN")]
        public string CdSyain { get; set; }

        /// <summary>
        /// 社員名
        /// </summary>
        [Column("KJ_SYAINMEI")]
        public string KjSyainmei { get; set; }

        /// <summary>
        /// 所属店舗
        /// </summary>
        [Column("CD_SYOZOTEN")]
        public string CdSyozoten { get; set; }

        /// <summary>
        /// ペア社員コード
        /// </summary>
        [Column("CD_PEASYAIN")]
        public string CdPeaSyain { get; set; }

        /// <summary>
        /// ペア社員名
        /// </summary>
        [Column("KJ_PEASYAINMEI")]
        public string KjPeaSyainmei { get; set; }
    }
}
