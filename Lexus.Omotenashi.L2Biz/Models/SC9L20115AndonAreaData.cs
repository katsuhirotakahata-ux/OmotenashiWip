using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// SC9L20115のアンドン情報を保持するクラス
    /// </summary>
    public class SC9L20115AndonAreaData
    {
        /// <summary>
        /// 来店数
        /// </summary>
        public decimal VisitCount { get; set; }

        /// <summary>
        /// 洗車数
        /// </summary>
        public decimal CarWashCount { get; set; }

        /// <summary>
        /// サービス数
        /// </summary>
        public decimal ServiceCount { get; set; }

        /// <summary>
        /// 商談数
        /// </summary>
        public decimal NewCarCount { get; set; }

        /// <summary>
        /// その他数
        /// </summary>
        public decimal OtherCount { get; set; }
    }
}
