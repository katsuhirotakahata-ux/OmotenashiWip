using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.BC9L09909Common.InException
{
    /// <summary>
    /// OmtnsScheduleException
    /// </summary>
    public class OmtnsScheduleException : Exception
    {

        #region コンストラクタ

        /// <summary>
        /// 終了コード
        /// </summary>
        public int ExitCode;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OmtnsScheduleException() { initialize(); }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OmtnsScheduleException(string message) : base(message) { initialize(); }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OmtnsScheduleException(Int32 exitcode, string message) : base(message) { initialize(exitcode); }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OmtnsScheduleException(Int32 exitcode, string message, Exception inner) : base(message) { initialize(exitcode); }

        /// <summary>
        /// イニシャライズ
        /// </summary>
        /// <param name="code"></param>
        private void initialize(Int32 code = 0)
        {
            ExitCode = code;
        }


        #endregion
    }
}
