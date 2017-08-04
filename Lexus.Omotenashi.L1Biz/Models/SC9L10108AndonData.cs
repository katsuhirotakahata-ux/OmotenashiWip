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
    public class SC9L10108AndonData
    {
        /// <summary>
        /// 来店数
        /// </summary>
        public int VisitCount { get; set; }

        /// <summary>
        /// サービス数
        /// </summary>
        public int ServiceCount { get; set; }

        /// <summary>
        /// 洗車数
        /// </summary>
        public int CarWashCount { get; set; }

        /// <summary>
        /// 商談数
        /// </summary>
        public int OpportunityCount { get; set; }

        /// <summary>
        /// その他数
        /// </summary>
        public int OtherCount { get; set; }
    }
}
