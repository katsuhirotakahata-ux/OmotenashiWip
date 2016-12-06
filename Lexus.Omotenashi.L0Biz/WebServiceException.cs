using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz
{
    /// <summary>
    /// WebServiceException
    /// </summary>
    public class WebServiceException : Exception
    {
        #region プロパティ

        /// <summary>
        /// 終了コード
        /// </summary>
        public string ResultCode { get; private set; }
        
        #endregion

        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public WebServiceException() { }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public WebServiceException(string resultCode, string message) : base(message) { ResultCode = resultCode; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public WebServiceException(string resultCode, string message, Exception inner) : base(message) { ResultCode = resultCode; }

        #endregion
    }
}
