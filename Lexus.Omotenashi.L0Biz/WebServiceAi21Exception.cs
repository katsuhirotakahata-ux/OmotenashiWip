using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz
{
    /// <summary>
    /// ai21用WebServiceException
    /// </summary>
    public class WebServiceAi21Exception : WebServiceException
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public WebServiceAi21Exception() : base() { }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="resultCode">結果コード</param>
        /// <param name="message">メッセージ</param>
        public WebServiceAi21Exception(string resultCode, string message) : base(resultCode, message) { }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="resultCode">結果コード</param>
        /// <param name="message">メッセージ</param>
        /// <param name="inner">内包するException</param>
        public WebServiceAi21Exception(string resultCode, string message, Exception inner) : base(resultCode, message, inner) { }

        #endregion
    }
}
