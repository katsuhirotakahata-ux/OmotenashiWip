using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 顧客車両DTO
    /// </summary>
    public class CustomerCarDTO
    {

        /// <summary>
        /// 基幹顧客ID
        /// </summary>
        [Column("CD_DCSTMR")]
        public string CdDcstmr { get; set; }
        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal? CdCstmr { get; set; }
        /// <summary>
        /// 登録ＮＯ陸支コード
        /// </summary>
        [Column("CD_NORIKUSI")]
        public string CdNoRikusi { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbNoSyasyu { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNoGyotai { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoSeiri { get; set; }
    }
}
