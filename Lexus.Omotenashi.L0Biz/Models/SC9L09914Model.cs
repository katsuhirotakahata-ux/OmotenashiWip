
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class SC9L09914Model
    {
        /// <summary>
        /// SC9L09943_通知一覧画面モデル
        /// </summary>
        public List<SC9L09914NotificationHistory> NotificationHistory {  get; set; }

        /// <summary>
        /// ログアウトメッセージ
        /// </summary>
        public string LogOutMessage { get; set; }

        /// <summary>
        /// クッキー情報
        /// </summary>
        public string Cookies { get; set; }
    }
}
