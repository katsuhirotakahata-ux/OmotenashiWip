using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9L30330_近辺エリア顧客情報一覧取得モデル
    /// </summary>
    public class IC9L30330Model
    {
        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string cdPArea { get; set; }

        /// <summary>
        /// 店内エリア名(AppleWatch)
        /// </summary>
        [Column("MJ_TANAMEA")]
        public string mjTanamea { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        [Column("CD_TABLENO")]
        public string cdTableNo { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public string cdRtt { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public string cdCstmr { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        [Column("NO_RCHIP")]
        public string NoRChip { get; set; }

        /// <summary>
        /// チップ区分
        /// </summary>
        [Column("KB_RCHIP")]
        public string KbRChip { get; set; }

        /// <summary>
        /// カナ姓
        /// </summary>
        [Column("SEI")]
        public string knOkyakuse { get; set; }

        /// <summary>
        /// カナ名
        /// </summary>
        [Column("MEI")]
        public string knOkyakume { get; set; }

        /// <summary>
        /// お客様名漢字
        /// </summary>
        [Column("SEIMEI")]
        public string kjOkyaku { get; set; }

        /// <summary>
        /// 顔画像(SS)パス
        /// </summary>
        [Column("MJ_SSKAOIMG")]
        public string mjSskaoimg { get; set; }

        /// <summary>
        /// 留意事項有無フラグ
        /// </summary>
        [Column("FG_RYUUI")]
        public string fgRyuui { get; set; }
    }
}
