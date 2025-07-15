using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class SC9L09819Model : BaseModel
    {
        /// <summary>
        /// LTCフラグ
        /// </summary>
        public string LtcFlg { get; set; }

        /// <summary>
        /// インカムマスタリスト
        /// </summary>
        public List<SC9L09819IncomeMasterList> IncomeMasterList { get; set; }

        /// <summary>
        /// 文字数超過時のエラーメッセージ
        /// </summary>
        public string ErrExChar { get; set; }

        /// <summary>
        /// 非対応の通知可能項目が入力されている時のエラーメッセージ
        /// </summary>
        public string ErrNoRef { get; set; }

        /// <summary>
        /// 更新失敗時のエラーメッセージ
        /// </summary>
        public string ErrUpdate { get; set; }

        /// <summary>
        /// デフォルトの通知可能項目
        /// </summary>
        public string[] NoticeMasterList { get; set; }
    }
}
