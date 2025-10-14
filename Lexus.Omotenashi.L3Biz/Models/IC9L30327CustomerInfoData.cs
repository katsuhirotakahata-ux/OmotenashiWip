using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;


namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 店内エリア内顧客情報一覧を保持するデータクラス
    /// </summary>
    public class _IC9L30327CustomerInfoData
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
        /// お客様カナ姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KnOkyakume { get; set; }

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
    }
}
