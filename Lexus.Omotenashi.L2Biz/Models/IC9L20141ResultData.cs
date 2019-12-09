using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Util;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// 来店目的登録IF(IC9L20141)の処理終了内容のデータクラス
    /// </summary>
    public class IC9L20141ResultData
    {
        /// <summary>
        /// 処理終了コード
        /// </summary>
        private string outresultCode;

        /// <summary>
        /// 処理終了メッセージ
        /// </summary>
        private string outresultMessage;

        /// <summary>
        /// 処理終了コードのプロパティ
        /// </summary>
        public string resultCode
        {
            get { return outresultCode; }
            set { outresultCode = value; }
        }

        /// <summary>
        /// 処理終了メッセージのプロパティ
        /// </summary>
        public string resultMessage
        {
            get { return outresultMessage; }
            set { outresultMessage = value; }
        }
    }
}
