using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L1Biz.Models
{
    /// <summary>
    /// SC9L10108 来店グラフ画面の実績アンドンデータを保持するモデルクラス
    /// </summary>
    public class SC9L10108AndonDataAct
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        [Column("DT_UKETSIKE")]
        public DateTime DtUketsike { get; set; }

        /// <summary>
        /// 来店目的数：サービス
        /// </summary>
        [Column("NO_CNTSVC")]
        public int NoCntSvc { get; set; }

        /// <summary>
        /// 来店目的数：洗車
        /// </summary>
        [Column("NO_CNTCW")]
        public int NoCntCw { get; set; }

        /// <summary>
        /// 来店目的数：商談
        /// </summary>
        [Column("NO_CNTNEW")]
        public int NoCntNew { get; set; }

        /// <summary>
        /// 来店目的数：その他
        /// </summary>
        [Column("NO_CNTOTH")]
        public int NoCntOth { get; set; }
    }
}
