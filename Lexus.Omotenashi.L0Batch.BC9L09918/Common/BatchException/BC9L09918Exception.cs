using System;

namespace Lexus.Omotenashi.BC9L09918Common.BatchException
{
    /// <summary>
    /// BC9L09918例外クラス
    /// </summary>
    public class BC9L09918Exception : Exception
    {

            public int ExitCode { get; private set; }

            public BC9L09918Exception(int exitCode, string message, Exception inner = null)
                : base(message, inner)
            {
                ExitCode = exitCode;
            }
    }
}
