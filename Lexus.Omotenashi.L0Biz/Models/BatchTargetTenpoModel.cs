using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// バッチ処理対象店舗モデル
    /// </summary>
    public class BatchTargetTenpoModel
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// プログラムID
        /// </summary>
        public string CdProgram { get; set; }

        /// <summary>
        /// 有効フラグ
        /// </summary>
        public string KbEnable { get; set; }
    }
}
