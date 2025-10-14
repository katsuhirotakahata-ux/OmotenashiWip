using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

/// <summary>
/// お客様行先管理画面(退店客リストタブ)
/// </summary>
namespace Lexus.Omotenashi.L3DbAccess.DTO.SC9L30342
{
    /// <summary>
    /// お客様検索結果リスト
    /// </summary>
    public class SC9L30342_DTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal cdRtt { get; set; }

        /// <summary>
        /// チップ番号
        /// </summary>
        [Column("NO_RCHIP")]
        public decimal noChip { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string mjUmokuteki { get; set; }

        /// <summary>
        /// お客様名漢字
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string kjOkyakum { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string cdTFloor { get; set; }

        /// <summary>
        /// エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string cdTArea { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        [Column("CD_TABLENO")]
        public string cdTableNo { get; set; }

        /// <summary>
        /// お客様の居場所
        /// </summary>
        [Column("NOW_AREA_NAME")]
        public string cstmrPosition { get; set; }

        /// <summary>
        /// ナンバープレート
        /// </summary>
        [Column("VE_NUMBER")]
        public string veNumber { get; set; }

        /// <summary>
        /// タブURL
        /// </summary>
        [Column("LINK_URL")]
        public string linkUrl { get; set; }

        /// <summary>
        /// レイアウトID
        /// </summary>
        [Column("CD_VLAYOUT")]
        public string LayoutId { get; set; }
    }
}
