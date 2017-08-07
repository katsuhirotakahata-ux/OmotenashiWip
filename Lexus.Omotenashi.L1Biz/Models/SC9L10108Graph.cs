using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1Biz.Models
{
    /// <summary>
    /// SC9L10108 来店グラフ画面のグラフ情報を保持するモデルクラス
    /// </summary>
    public class SC9L10108Graph
    {
        /// <summary>
        /// グラフ開始時間
        /// </summary>
        public int GraphStartTime { get; set; }

        /// <summary>
        /// グラフ終了時間
        /// </summary>
        public int GraphEndTime { get; set; }

        /// <summary>
        /// グラフ間隔
        /// </summary>
        public int GraphIntervalTime { get; set; }

        /// <summary>
        /// ラベル情報
        /// </summary>
        public List<string> Labels { get; set; }

        /// <summary>
        /// グラフ情報(予定)
        /// </summary>
        public SC9L10108GraphData Plan { get; set; }

        /// <summary>
        /// グラフ情報(実績)
        /// </summary>
        public SC9L10108GraphData Actual { get; set; }
    }
}
