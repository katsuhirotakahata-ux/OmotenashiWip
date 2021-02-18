using Lexus.Omotenashi.L0Batch.BC9L09906;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml.Linq;

namespace Lexus.Omotenashi.BC9L09906Common.Util
{
    /// <summary>
    /// 入力/応答XMLを構築・解析する場合に使用するユーティリティクラス
    /// </summary>
    public static class WebServiceUtil
    {
        #region 公開関数

        #region エビデンス関連

        /// <summary>
        /// エビデンス出力
        /// </summary>
        /// <param name="appId">プログラムID</param>
        /// <param name="rcvDate">受信日時</param>
        /// <param name="fileType">ファイルタイプ(true:IN false:OUT)</param>
        /// <param name="content">出力文字列</param>
        public static void OutputEvidencdLog(string appId, DateTime rcvDate, bool fileType, string content)
        {
            try
            {
                // 出力フォルダ
                var folderPath = ConfigurationManager.AppSettings["Lexus.Omotenashi.Common.EvidenceLog.Path"];
                if (folderPath == null || folderPath.Equals(""))  
                {
                    return;
                }

                //出力対象アプリID
                string targetAppIdStr = ConfigurationManager.AppSettings["Lexus.Omotenashi.Common.EvidenceLog.appIds"];

                if (string.IsNullOrEmpty(targetAppIdStr))
                {
                    return;
                }
                
                string[] targetAppIds = targetAppIdStr.Split(',');

                // web.configに定義されたIDでないと出力しない
                if (-1 == Array.IndexOf(targetAppIds, appId))
                    return;

                folderPath = Path.Combine(folderPath, rcvDate.ToString("yyyyMMdd"), appId);

                // フォルダがない場合は作成する
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(@folderPath);
                }

                // ファイル名
                var inOut = fileType ? "IN" : "OUT";
                var id = Thread.CurrentThread.ManagedThreadId;
                var fileName = string.Format("{0:yyyyMMddHHmmssffff}_{1}_{2}.txt", rcvDate, inOut, id);

                var filePath = Path.Combine(folderPath, fileName);
                using (var evidence = new StreamWriter(filePath))
                {
                    evidence.Write(content);
                }
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("メッセージ:{0}, スタックトレース:{1}", ex.Message, ex.StackTrace));
            }
        }
        
        #endregion

        #endregion
    }
}
