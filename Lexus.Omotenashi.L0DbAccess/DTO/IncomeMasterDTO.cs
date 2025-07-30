using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class IncomeMasterDTO
    {
        /// <summary>
        /// 使用フラグ
        /// </summary>
        [Column("MJ_SIYO")]
        public string MjSiyo { get; set; }

        /// <summary>
        /// チャイム
        /// </summary>
        [Column("CHIME")]
        public string Chime { get; set; }

        /// <summary>
        /// LTCチャイム
        /// </summary>
        [Column("CHIME_LTC")]
        public string ChimeLtc { get; set; }

        /// <summary>
        /// 読上げ音声テキスト
        /// </summary>
        [Column("NOTICE_TEXT")]
        public string NoticeText { get; set; }
    }
}
