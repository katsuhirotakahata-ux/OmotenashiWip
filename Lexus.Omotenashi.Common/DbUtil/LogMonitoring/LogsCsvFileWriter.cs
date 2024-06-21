using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.Common.DbUtil.LogMonitoring
{
    public class LogsCsvFileWriter
    {
        /// <summary>出力対象ログ</summary>
        private List<IInputLog> Logs;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public LogsCsvFileWriter(List<IInputLog> logs)
        {
            Logs = logs;
        }


        /// <summary>
        /// ログのファイル書き込み
        /// </summary>
        public void WriteToFile()
        {
            // 出力先の作成
            // ログファイルの出力先を取得
            var logOutputPath = ConfigurationManager.AppSettings["LogMonitoring.LogOutputPath"];

            // フォルダがない場合は作成する
            if (!Directory.Exists(logOutputPath))
            {
                Directory.CreateDirectory(logOutputPath);
            }

            //CSV出力
            foreach (var logGroup in Logs.GroupBy(x => x.LogKindInfo.KindName))
            {
                var filePath = Path.Combine(logOutputPath, (logGroup.Key + ".Log"));

                var sb = new StringBuilder();
                foreach (var log in logGroup)
                {
                    sb.AppendLine(log.ToCsvRecord());
                }

                using (StreamWriter file = new StreamWriter(filePath, true, Encoding.GetEncoding("Shift_JIS")))
                {
                    file.WriteLine(sb);
                    file.Close();
                }
            }

        }
    }
}
