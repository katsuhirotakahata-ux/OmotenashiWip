using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// インカム通知設定DTO
    /// </summary>
    public class SC9L09819DTO
    {
        /// <summary>
        /// インカム通知コード
        /// </summary>
        [Column("CD_INCOME")]
        public string cdIncome { get; set; }

        /// <summary>
        /// インカム通知種別
        /// </summary>
        [Column("MJ_TEXT")]
        public string mjText { get; set; }

        /// <summary>
        /// 使用フラグ
        /// </summary>
        [Column("MJ_SIYO")]
        public string mjSiyo { get; set; }

        /// <summary>
        /// チャイム
        /// </summary>
        [Column("CHIME")]
        public string chime { get; set; }

        /// <summary>
        /// LTCチャイム
        /// </summary>
        [Column("CHIME_LTC")]
        public string chimeLtc { get; set; }

        /// <summary>
        /// 読上げテキスト
        /// </summary>
        [Column("NOTICE_TEXT")]
        public string noticeText { get; set; }
    }
}
