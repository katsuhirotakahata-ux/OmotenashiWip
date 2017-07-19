using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1Biz.Models
{
    /// <summary>
    /// SC9L10108 来店グラフ画面のモデルクラス
    /// </summary>
    public class SC9L10108Model
    {
        /// <summary>
        /// 表示対象日
        /// </summary>
        public string DtDisplay { get; set; }

        /// <summary>
        /// アンドン情報
        /// </summary>
        public SC9L10108Andon AndonData { get; set; }

        /// <summary>
        /// グラフ情報
        /// </summary>
        public SC9L10108Graph GraphData { get; set; }
    }
}
