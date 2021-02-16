using System;
using System.Collections.Generic;
namespace Lexus.Omotenashi.BC9L09906Biz.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class BC9L09906Model
    {
        /// <summary>
        /// ログ出力しないエラーメッセージリスト
        /// </summary>
        public List<string> NoLogErrMsgList { get; set; }

        /// <summary>
        /// ai21運用情報連携登録IFのURL
        /// </summary>
        public string WebApiUrlAi21UnyoRenkei { get; set; }

        /// <summary>
        /// ai21への接続結果(true:成功/false:失敗)
        /// </summary>
        public bool ConnectionResult { get; set; }

        /// <summary>
        /// IC9L09911の連携データ
        /// </summary>
        public Ai21UnyoRenkeiModel ai21UnyoRenkei { get; set; }
    }

    /// <summary>
    /// IC9L09911の連携データ
    /// </summary>
    public class Ai21UnyoRenkeiModel
    {
        /// <summary>
        /// 接続状態
        /// </summary>
        public string ConnectionStatus { get; set; }

        /// <summary>
        /// 結果更新時間
        /// </summary>
        public DateTime UpdateDate { get; set; }
    }
}
