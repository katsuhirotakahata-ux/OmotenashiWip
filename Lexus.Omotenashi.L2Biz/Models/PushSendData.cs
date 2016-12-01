using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// Push送信用のデータクラス
    /// </summary>
    public class PushSendData
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public PushSendData()
        {

        }
        #endregion

        #region 公開プロパティ

        /// <summary>
        /// 会社コード
        /// </summary>
        public string KaisyaCode { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string TenpoCode { get; set; }

        /// <summary>
        /// 通知ID
        /// </summary>
        public string TutiId { get; set; }

        /// <summary>
        /// Push時のパラメータ
        /// </summary>
        public Dictionary<string, string> PushParameter { get; set; }
        #endregion
    }
}
