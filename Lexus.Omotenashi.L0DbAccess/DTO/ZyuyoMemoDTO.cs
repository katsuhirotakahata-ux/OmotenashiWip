using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 重要メモDTO
    /// </summary>
    public class ZyuyoMemoDTO
    {
        /// <summary>
        /// 重要メモID
        /// </summary>
        [Column("CD_ZYUYOMEM")]
        public decimal CdZyuyoMem { get; set; }

        /// <summary>
        /// 重要メモ内容
        /// </summary>
        [Column("MJ_ZYUYOMEM")]
        public string MjZyuyoMem { get; set; }

        /// <summary>
        /// 重要メモ登録年月日
        /// </summary>
        [Column("DD_JYMTKYMD")]
        public string JymtkyMd { get; set; }

        /// <summary>
        /// 基幹顧客ID
        /// </summary>
        [Column("CD_OKYAKU")]
        public string CdDcstmr { get; set; }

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
