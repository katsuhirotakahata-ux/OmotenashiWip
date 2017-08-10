using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1Biz.Models
{
    /// <summary>
    /// SC9L10108 来店グラフ画面のアンドン情報を保持するモデルクラス
    /// </summary>
    public class SC9L10108Andon
    {
        /// <summary>
        /// アンドン情報(予定)
        /// </summary>
        public SC9L10108AndonData Plan { get; set; }

        /// <summary>
        /// アンドン情報(実績)
        /// </summary>
        public SC9L10108AndonData Actual { get; set; }
    }
}
