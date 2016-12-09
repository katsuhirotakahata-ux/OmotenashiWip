using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// 非通知設定管理(顔認証)画面明細部を保持するデータクラス
    /// </summary>
    public class SC9L20145Detail
    {
        /// <summary>
        /// 顔通知ID
        /// </summary>
        [Column("CD_KAOTUTI")]
        public decimal CdKaotuti { get; set; }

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
        /// 顔通知日時
        /// </summary>
        [Column("DT_KAOTUTI")]
        public DateTime DtKaotuti { get; set; }

        /// <summary>
        /// 顔登録ID
        /// </summary>
        [Column("CD_KAOTOROKU")]
        public decimal CdKaotoroku { get; set; }

        /// <summary>
        /// 顔画像(S)パス
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string MjSkaoimg { get; set; }

        /// <summary>
        /// 顔画像(L)パス
        /// </summary>
        [Column("MJ_LKAOIMG")]
        public string MjLkaoimg { get; set; }

        /// <summary>
        /// 状態区分
        /// </summary>
        [Column("KB_ZYOUTAI")]
        public string KbZyoutai { get; set; }

        /// <summary>
        /// 顔認証非通知ID
        /// </summary>
        [Column("CD_KAOHTT")]
        public string CdKaohtt { get; set; }

        ///// <summary>
        ///// 顔検知カメラコード
        ///// </summary>
        //[Column("CD_KCAMERA")]
        //public string CdKcamera { get; set; }

        ///// <summary>
        ///// 顔画像(SS)パス
        ///// </summary>
        //[Column("MJ_SKAOIMG")]
        //public string MjSkaoimg { get; set; }

    }
}
