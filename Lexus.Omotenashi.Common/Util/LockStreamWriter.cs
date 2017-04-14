using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using System.Configuration;

namespace Lexus.Omotenashi.Common.Util
{
    /// <summary>
    /// 排他制御機能付きのStreamWriter。
    /// 他スレッドが使用中の場合は、開放されるまで待機する。
    /// </summary>
    public class LockStreamWriter : IDisposable
    {
        StreamWriter writer;
        Mutex mutex;
        /// <summary>
        /// ファイルログ排他制御時間
        /// </summary>
        private static readonly int LogFileLogMaxWaitingTime = int.Parse(ConfigurationManager.AppSettings["Lexus.Omotenashi.Common.FileLog.MaxWaitingTime"]);

        /// <summary>
        /// マルチスレッド環境下で排他制御を行うStreamWriter。
        /// StreamWriterがnewされてからDisposeされるまで、
        /// 同一のパス名のログファイルについてロックし、
        /// 後続のLockStreamWriterは待機する。
        /// 必ずusingを用い、確実にDispose()が実行されるようにすること。
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="append"></param>
        /// <param name="encoding"></param>
        public LockStreamWriter(string filePath, bool append, Encoding encoding)
        {
            string mutexName = filePath.Replace("\\", "_");
            this.mutex = new Mutex(false, mutexName);
            try
            {
                if (!mutex.WaitOne(LogFileLogMaxWaitingTime))
                {
                    return;
                }
            }
            catch (AbandonedMutexException)
            {
            }
            this.writer = new StreamWriter(filePath, append, encoding);
        }

        /// <summary>
        /// LockStreamWriterコンストラクタのオーバーロード版
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="append"></param>
        public LockStreamWriter(string filePath, bool append)
            : this(filePath, append, Encoding.UTF8)
        {
        }

        /// <summary>
        /// LockStreamWriterコンストラクタのオーバーロード版
        /// </summary>
        /// <param name="filePath"></param>
        public LockStreamWriter(string filePath)
            : this(filePath, false, Encoding.UTF8)
        {
        }

        public void Write(string value)
        {
            this.writer.Write(value);
        }

        public void WriteLine(string value)
        {
            this.writer.WriteLine(value);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (writer != null)
                {
                    writer.Dispose();
                }
            }
            mutex.ReleaseMutex();
        }

    }
}
