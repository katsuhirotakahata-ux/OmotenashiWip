using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// お客様表示名を格納するクラス
    /// </summary>
    public class CustomerDisplayNameModel
    {
        // 初期化処理
        public CustomerDisplayNameModel()
        {
            KnOkyakum = string.Empty;
            KjOkyakum = string.Empty;
        }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        public string KnOkyakum { get; set; }

        /// <summary>
        /// お客様漢字名
        /// </summary>
        public string KjOkyakum { get; set; }
    }
}
