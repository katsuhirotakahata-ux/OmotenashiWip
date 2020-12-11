using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class BC9L09909Model
    {
        /// <summary>
        /// 代表会社コード
        /// </summary>
        public string CdKaisyaTop { get; set; }

        /// <summary>
        /// ai21稼働開始時間
        /// </summary>
        public string Ai21StartTime { get; set; }

        /// <summary>
        /// バッチPG名
        /// </summary>
        public string BatchName { get; set; }

        /// <summary>
        /// バッチPGの相対パス
        /// </summary>
        public string BatchPath { get; set; }
    }
}
