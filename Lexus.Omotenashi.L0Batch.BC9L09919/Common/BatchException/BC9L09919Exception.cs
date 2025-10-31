using System;

namespace Lexus.Omotenashi.BC9L09919Common.BatchException
{
    /// <summary>
    /// BC9L09919例外クラス
    /// </summary>
    public class BC9L09919Exception : Exception
    {

            public int ExitCode { get; private set; }

            public BC9L09919Exception(int exitCode, string message, Exception inner = null)
                : base(message, inner)
            {
                ExitCode = exitCode;
            }
    }
}
