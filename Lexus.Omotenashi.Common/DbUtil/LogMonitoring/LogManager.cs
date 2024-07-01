using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using Lexus.Omotenashi.Common.Util;


namespace Lexus.Omotenashi.Common.DbUtil.LogMonitoring
{
    public class LogManager : IDisposable
    {
        private static LogManager Log = new LogManager();

        /// <summary>インスタンス取得</summary>
        public static LogManager GetInstance()
        {
            return Log;
        }

        readonly ConcurrentQueue<IInputLog> Que;
        readonly EventWaitHandle Evt;
        readonly Thread Th;

        volatile bool endlflag;

        /// <summary>タイムアウト時間(ミリ秒)</summary>
        readonly int Timeout;

        /// <summary>閾値</summary>
        readonly int Threshold;

        /// <summary>タイムアウト時間初期値(ミリ秒)</summary>
        private const int DefaultTimeOut = 30000;

        /// <summary>閾値初期値</summary>
        private const int DefaultThreshold = 200;


        /// <summary>
        /// コンストラクタ
        /// </summary>
        private LogManager()
        {
            this.Que = new ConcurrentQueue<IInputLog>();
            this.Evt = new EventWaitHandle(false, EventResetMode.AutoReset);
            this.endlflag = false;

            this.Th = new Thread(new ThreadStart(this.Logthread));
            this.Th.IsBackground = true;
            this.Th.Start();

            // タイムアウト時間と閾値を設定
            if(int.TryParse(ConfigurationManager.AppSettings["LogMonitoring.Timeout"] ?? "",out Timeout) == false)
            {
                Timeout = DefaultTimeOut;
            }
            if (int.TryParse(ConfigurationManager.AppSettings["LogMonitoring.Threshold"] ?? "", out Threshold) == false)
            {
                Threshold = DefaultThreshold;
            }
        }

        ~LogManager()
        {
            this.Dispose();
        }

        public void Dispose()
        {
            this.endlflag = true;
            this.Evt.Set();
            this.Th.Join();
        }

        /// <summary>
        /// バッファにログを追加(非同期)
        /// </summary>
        /// <param name="log">追加対象ログ</param>
        public void AddLog(IInputLog log)
        {
            if (log == null) return;

            this.Que.Enqueue(log);  // キューにログを追加
            this.Evt.Set();         // 内部イベント発生させる
        }

        /// <summary>
        /// ログスレッド
        /// 内部イベント発生かタイムアウトを待ち、ログをDBに登録する
        /// </summary>
        private void Logthread()
        {
            int timer = Timeout;
            DateTime? previousEventTime = null;

            while (true)
            {
                bool ret = this.Evt.WaitOne(timer);       // 内部イベント発生 か タイムアウトまで待つ
                if (ret)
                {
                    // 内部イベント発生

                    if (this.Que.Count >= Threshold)
                    {
                        // キューに閾値以上のログがある場合
                        // キューから閾値分のログを抽出
                        var logs = new List<IInputLog>();
                        while (logs.Count < Threshold && this.Que.TryDequeue(out IInputLog loginfo))
                        {
                            logs.Add(loginfo);
                        }

                        // ログをDBへ書き込み
                        LogsWrite(logs);

                        if (Que.Count >= Threshold)
                        {
                            // キューに閾値以上未書き込みのログが溜まっているので
                            // タイマに0をセットし、即時 次の書き込みを行う
                            timer = 0;
                        }
                        else
                        {
                            // タイマリセット
                            timer = Timeout;
                        }
                        previousEventTime = null;
                    }
                    else
                    {
                        // 次の待ち時間を設定
                        if (previousEventTime == null)
                        {
                            previousEventTime = DateTime.Now;
                        }
                        var nextTimer = Timeout - (int)(DateTime.Now - (DateTime)previousEventTime).TotalMilliseconds;
                        if (nextTimer < 0)
                        {
                            // 次の待ち時間が0以下となった場合 0に設定
                            nextTimer = 0;
                        }
                        timer = nextTimer;
                    }
                }
                else
                {
                    // タイムアウト

                    // キューから閾値分のログを抽出
                    var logs = new List<IInputLog>();
                    while (logs.Count < Threshold && this.Que.TryDequeue(out IInputLog loginfo))
                    {
                        logs.Add(loginfo);
                    }

                    if (logs.Count > 0)
                    {
                        // キューから抽出したログあり

                        // ログをDBへ書き込み
                        LogsWrite(logs);
                    }

                    if (Que.Count >= Threshold)
                    {
                        // キューに閾値以上未書き込みのログが溜まっているので
                        // タイマに0をセットし、即時 次の書き込みを行う
                        timer = 0;
                    }
                    else
                    {
                        // タイマリセット
                        timer = Timeout;
                    }
                    previousEventTime = null;
                }

                if (this.endlflag)
                {
                    break;
                }
            }
        }

        /// <summary>
        /// ログをDBへ書き込み
        /// </summary>
        /// <param name="logs">ログ</param>
        private void LogsWrite(List<IInputLog>logs)
        {
            try
            {
                // ログをDBへ書き込み
                var logsWriter = new LogsWriter(logs);
                logsWriter.Write();
            }
            catch
            {
                // DB登録失敗時はCSVファイルに出力
                var logsCsvWriter = new LogsCsvFileWriter(logs);
                //logsCsvWriter.WriteToFile();
            }
        }

        /// <summary>
        /// ログをDBへ同期書き込み
        /// バッチ処理の終了時などから呼ばれることを想定
        /// </summary>
        public void LogsWriteSync()
        {
            while(Que.Count > 0) 
            {
                // キューから閾値分のログを抽出
                var logs = new List<IInputLog>();
                while (logs.Count < Threshold && this.Que.TryDequeue(out IInputLog loginfo))
                {
                    logs.Add(loginfo);
                }

                // ログをDBへ書き込み
                LogsWrite(logs);
            }
        }
    }
}