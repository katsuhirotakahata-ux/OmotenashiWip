using System;

namespace Lexus.Omotenashi.BC9L09916Common.BatchException
{
    /// <summary>
    /// BC9L09916例外クラス
    /// </summary>
    public class BC9L09916Exception : Exception
    {

            public int ExitCode { get; private set; }

            public BC9L09916Exception(int exitCode, string message, Exception inner = null)
                : base(message, inner)
            {
                ExitCode = exitCode;
            }
    }
}
