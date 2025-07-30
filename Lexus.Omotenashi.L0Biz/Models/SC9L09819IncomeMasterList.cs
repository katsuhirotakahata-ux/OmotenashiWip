using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class SC9L09819IncomeMasterList
    {
        /// <summary>
        /// インカム通知コード
        /// </summary>
        public string CdIncome { get; set; }

        /// <summary>
        /// インカム通知種別
        /// </summary>
        public string MjText { get; set; }

        /// <summary>
        /// 使用フラグ
        /// </summary>
        public string MjSiyo { get; set; }

        /// <summary>
        /// チャイム
        /// </summary>
        public string Chime { get; set; }

        /// <summary>
        /// LTCチャイム
        /// </summary>
        public string ChimeLtc { get; set; }

        /// <summary>
        /// 読上げテキスト
        /// </summary>
        public string NoticeText { get; set; }
    }
}
