using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 複製バッチ処理対象店舗モデル
    /// </summary>
    public class CopyBatchTargetTenpoModel
    {
        /// <summary>
        /// 複製元会社コード
        /// </summary>
        public string CdFromKaisya { get; set; }

        /// <summary>
        /// 複製先会社コード
        /// </summary>
        public string CdToKaisya { get; set; }

        /// <summary>
        /// 複製元店舗コード
        /// </summary>
        public string CdFromTenpo { get; set; }

        /// <summary>
        /// 複製先店舗コード
        /// </summary>
        public string CdToTenpo { get; set; }

        /// <summary>
        /// 来店目的プレフィックス
        /// </summary>
        public string MjMokuPrefix { get; set; }

        /// <summary>
        /// 前回起動日時
        /// </summary>
        public DateTime DtLastUpdate { get; set; }

        /// <summary>
        /// 有効フラグ
        /// </summary>
        public string KbEnable { get; set; }

    }
}
