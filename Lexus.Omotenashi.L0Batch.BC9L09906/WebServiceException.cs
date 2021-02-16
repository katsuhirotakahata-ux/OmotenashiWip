using System;

namespace Lexus.Omotenashi.L0Batch.BC9L09906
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
