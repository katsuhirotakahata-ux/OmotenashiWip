using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1Biz.Models
{
    public class GraphItemModel
    {
        /// <summary>
        /// 予約時間
        /// </summary>
        public string YoyakuTime { get; set; }

        /// <summary>
        /// サービスの件数
        /// </summary>
        public int ServiceCount { get; set; }

        /// <summary>
        /// 洗車の件数
        /// </summary>
        public int SensyaCount { get; set; }

        /// <summary>
        /// 商談の件数
        /// </summary>
        public int SyodanCount { get; set; }

        /// <summary>
        /// その他の件数
        /// </summary>
        public int SonotaCount { get; set; }
    }
}
