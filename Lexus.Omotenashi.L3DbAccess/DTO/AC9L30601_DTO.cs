using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// 回送応対APIのDTO
    /// </summary>
    public class AC9L30601_DTO
    {
        /// <summary>
        /// 回送指示区分
        /// </summary>
        [Column("KB_KAISOST")]
        public string kbKaisoSiji { get; set; }

        /// <summary>
        /// 回送指示日時
        /// </summary>
        [Column("DT_KSIJI")]
        public DateTime? dtKaisoSiji { get; set; }

        /// <summary>
        /// 回送元駐車場エリアコード
        /// </summary>
        [Column("CD_ORGPAREA")]
        public string cdOrgParking { get; set; }

        /// <summary>
        /// 回送先駐車場エリアコード
        /// </summary>
        [Column("CD_DSTPAREA")]
        public string cdDstParking { get; set; }

        /// <summary>
        /// 応対社員コード
        /// </summary>
        [Column("CD_KASYAIN")]
        public string cdKaisoSyain { get; set; }

    }
}
