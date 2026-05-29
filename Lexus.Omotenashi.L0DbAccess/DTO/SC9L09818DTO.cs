using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 来店目的マスタDTO
    /// </summary>
    public class SC9L09818_DTO
    {
        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string cdMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        [Column("MJ_MOKUTEKI")]
        public string mjMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称カナ（読み上げ文言）
        /// </summary>
        [Column("KN_MOKUTEKI")]
        public string knMokuteki { get; set; }

        /// <summary>
        /// 使用フラグ
        /// </summary>
        [Column("MJ_SIYO")]
        public string mjSiyo { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NO_DISPODR")]
        public string dispOrder { get; set; }

        /// <summary>
        /// メモ区分(1:表示、0:非表示)
        /// </summary>
        [Column("KB_MEMO")]
        public string kbMemo { get; set; }
    }

    /// <summary>
    /// TVWL221M 来店目的マスタ
    /// </summary>
    public class SC9L09818DTO_TVWL221M
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string cdTenpo { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string cdMokuteki { get; set; }

        /// <summary>
        /// 来店目的分類
        /// </summary>
        [Column("KB_MOKUTEKI")]
        public string kbMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        [Column("MJ_MOKUTEKI")]
        public string mjMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称カナ（読み上げ文言）
        /// </summary>
        [Column("KN_MOKUTEKI")]
        public string knMokuteki { get; set; }

        /// <summary>
        /// リスト使用フラグ
        /// </summary>
        [Column("MJ_RSIYO")]
        public string mjRsiyo { get; set; }

        /// <summary>
        /// リスト使用フラグ(ウォッチ用)
        /// </summary>
        [Column("MJ_WRSIYO")]
        public string mjWrsiyo { get; set; }

        /// <summary>
        /// 使用フラグ
        /// </summary>
        [Column("MJ_SIYO")]
        public string mjSiyo { get; set; }

        /// <summary>
        /// MJ_SRSIYO
        /// </summary>
        [Column("MJ_SRSIYO")]
        public string mjSrsiyo { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NO_DISPODR")]
        public string dispOrder { get; set; }

        /// <summary>
        /// メモ区分(1:表示、0:非表示)
        /// </summary>
        [Column("KB_MEMO")]
        public string kbMemo { get; set; }
    }
}
