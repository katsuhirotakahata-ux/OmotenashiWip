using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1Biz.Models
{
    public class GraphModel
    {
        /// <summary>
        /// 予約時間
        /// </summary>
        public int yoyakuTime { get; set; }

        /// <summary>
        /// サービスの件数
        /// </summary>
        public int serviceCount { get; set; }

        /// <summary>
        /// 洗車の件数
        /// </summary>
        public int sensyaCount { get; set; }

        /// <summary>
        /// 商談の件数
        /// </summary>
        public int syodanCount { get; set; }

        /// <summary>
        /// その他の件数
        /// </summary>
        public int sonotaCount { get; set; }
    }
}
