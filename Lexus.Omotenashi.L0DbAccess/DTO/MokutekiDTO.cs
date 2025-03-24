using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 来店目的マスタDTO
    /// </summary>
    public class MokutekiDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// 来店目的分類
        /// </summary>
        [Column("KB_MOKUTEKI")]
        public string KbMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        [Column("MJ_MOKUTEKI")]
        public string MjMokuteki { get; set; }

        /// <summary>
        /// リスト使用フラグ
        /// </summary>
        [Column("MJ_RSIYO")]
        public string MjRsiyo { get; set; }

        /// <summary>
        /// 使用フラグ
        /// </summary>
        [Column("MJ_SIYO")]
        public string MjSiyo { get; set; }

        /// <summary>
        /// メモ区分
        /// </summary>
        [Column("KB_MEMO")]
        public string KbMemo { get; set; }
    }
}
