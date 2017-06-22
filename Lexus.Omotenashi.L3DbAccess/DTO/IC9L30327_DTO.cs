using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{

    /// <summary>
    /// 店内エリア内顧客情報一覧を保持するデータクラス
    /// </summary>
    public class IC9L30327_DTO
    {
        /// <summary>
        /// 来店通知コード
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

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
        /// お客様カナ姓
        /// </summary>
        [Column("SEI")]
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        [Column("MEI")]
        public string KnOkyakume { get; set; }

        /// <summary>
        /// お客様名漢字
        /// </summary>
        [Column("SEIMEI")]
        public string KjOkyaku { get; set; }

        /// <summary>
        /// 顔画像URL
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string ImageUrl { get; set; }

        /// <summary>
        /// 留意事項フラグ (0:留意事項が存在しない 1:留意事項が存在する)
        /// </summary>
        [Column("FG_RYUUI")]
        public string RyuuiFlag { get; set; }

        /// <summary>
        /// 申し送りフラグ (0:申し送りが存在しない 1:申し送りが存在する)
        /// </summary>
        [Column("FG_MOUSI")]
        public string MousiFlag { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTArea { get; set; }

        /// <summary>
        /// 店内エリア名(AW)
        /// </summary>
        [Column("MJ_TANAMEA")]
        public string MjTANameA { get; set; }

        /// <summary>
        /// テーブルNO
        /// </summary>
        [Column("CD_TABLENO")]
        public string CdTableNo { get; set; }

        /// <summary>
        /// テーブル名称
        /// </summary>
        [Column("MJ_TABLENO")]
        public string MjTableNo { get; set; }
    }
}
