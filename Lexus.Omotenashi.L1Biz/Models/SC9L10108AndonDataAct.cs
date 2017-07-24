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
    public class SC9L10108AndonDataAct : SC9L10108AndonDataBase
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
        /// グラフ振り分け用の基準時間を取得
        /// </summary>
        /// <returns>グラフ振り分け用の基準時間</returns>
        public override string GetTargetTime()
        {
            return DtUketsike.ToString("%Hmm");
        }
    }
}
