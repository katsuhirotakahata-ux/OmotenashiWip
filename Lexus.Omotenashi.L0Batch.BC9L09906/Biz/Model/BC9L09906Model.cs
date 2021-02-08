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
        /// ai21への接続結果(true:成功/false:失敗)
        /// </summary>
        public bool ConnectionResult { get; set; }
    }
}
