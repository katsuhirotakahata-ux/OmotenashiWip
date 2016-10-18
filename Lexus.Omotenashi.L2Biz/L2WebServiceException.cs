using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz
{
    /// <summary>
    /// L2WebServiceException
    /// </summary>
    public class L2WebServiceException : Exception
    {
        #region プロパティ

        /// <summary>
        /// 終了コード
        /// </summary>
        public string ResultCode { get; private set; }
        
        #endregion

        #region コンストラクタ
        
        public L2WebServiceException() { }

        public L2WebServiceException(string resultCode, string message) : base(message) { ResultCode = resultCode; }

        public L2WebServiceException(string resultCode, string message, Exception inner) : base(message) { ResultCode = resultCode; }

        #endregion
    }
}
