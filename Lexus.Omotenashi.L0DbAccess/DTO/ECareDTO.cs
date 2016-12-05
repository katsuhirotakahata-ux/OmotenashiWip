using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// eケア情報
    /// </summary>
    public class ECareDTO
    {
        /// <summary>
        /// WNG発生日時
        /// </summary>
        [Column("DT_WNGHASEI")]
        public DateTime DtWngHasei { get; set; }

        /// <summary>
        /// WNG内容
        /// </summary>
        [Column("MJ_WNGNAIYO")]
        public string MjWngNaiyo { get; set; }

        /// <summary>
        /// 詳細URL
        /// </summary>
        [Column("MJ_SYSURL")]
        public string MjSysUrl { get; set; }

        /// <summary>
        /// 一覧URL
        /// </summary>
        [Column("MJ_ITRURL")]
        public string MjItrUrl { get; set; }
    }
}
