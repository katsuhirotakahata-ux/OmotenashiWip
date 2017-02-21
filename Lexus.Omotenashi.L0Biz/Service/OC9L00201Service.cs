using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class OC9L00201Service
    {
        /// <summary>
        /// エビデンス出力
        /// </summary>
        public static void WebSocket(string content)
        {
            // 出力フォルダ
            string folderPath =
                ConfigurationManager.AppSettings["Lexus.Omotenashi.Common.EvidenceLog.Path"] + "OC9L00201";

            // フォルダがない場合は作成する
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(@folderPath);
            }

            try
            {
                // ファイル名
                string fileName = folderPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + ".log";

                using (StreamWriter evidence = new StreamWriter(fileName, true))
                {
                    evidence.Write(content);
                }
            }
            catch (Exception)
            {
                // ログファイルが排他的に開かれている
            }
        }
    }
}
