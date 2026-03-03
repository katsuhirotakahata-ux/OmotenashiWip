using Lexus.Omotenashi.BC9P10103Biz.Service;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;
using Lexus.Omotenashi.Common.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;

namespace Lexus.Omotenashi.P1Batch
{
    class NoticeDeleteBatch
    {
        private const string FUNC_ID = "BC9P10103";

        //サービスコンテキスト生成
        static BC9P10103ServiceContext ServiceContext = new BC9P10103ServiceContext(FUNC_ID);

        static void Main(string[] args)
        {
            //バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch BC9P10103", DateTime.Now);

            //バッチ処理開始時間をログ出力
            Log.Info(string.Format("NoticeDeleteBatchStart. "));

            try
            {
                // 経過日数の保持
                string daysKeepNotice = ConfigurationManager.AppSettings["DaysKeepNotice"];
                // 添付ファイルのルートパス
                string attachmentPath = ConfigurationManager.AppSettings["AttachmentPath"];

                // 削除対象取得
                List<string> tutiList = ServiceContext.NoticeDeleteService.GetCdTuti(daysKeepNotice);

                if (tutiList == null || tutiList.Count == 0)
                {
                    Log.Info("お知らせの削除対象がないため処理を終了します。");
                }
                else
                {
                    // 対象通知コード分処理を繰り返す
                    for (int i = 0; i < tutiList.Count; i++)
                    {
                        NoticeDelete(tutiList[i], daysKeepNotice, attachmentPath);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }

            //バッチ処理で発生したSQLログを同期書き込み
            LogManager.GetInstance().LogsWriteSync();

            //バッチ処理終了時間をログ出力
            Log.Info(string.Format("NoticeDeleteBatchEnd. "));

            //バッチ処理終了メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch BC9P10103", DateTime.Now);

        }

        /// <summary>
        /// データと添付ファイル削除
        /// </summary>
        /// <param name="cdTuti">通知コード</param>
        /// <param name="days">経過日数</param>
        /// <param name="attachmentPath">添付ファイルのルートパス</param>
        private static void NoticeDelete(string cdTuti, string days, string attachmentPath)
        {
            // 削除対象
            string sourceDir = Path.Combine(attachmentPath, cdTuti);

            string tempRoot = Path.Combine(Path.GetDirectoryName(attachmentPath), "temp");
            string destDir = Path.Combine(tempRoot, cdTuti);

            bool moved = false;

            try
            {
                // tempフォルダ作成
                Directory.CreateDirectory(tempRoot);

                // 存在チェック
                if (Directory.Exists(sourceDir))
                {
                    // 削除対象フォルダをtempフォルダに移動
                    Directory.Move(sourceDir, destDir);
                    moved = true;
                }

                // DB削除
                ServiceContext.NoticeDeleteService.DeleteTable(days);

                // 成功したらtempファイルを削除
                if (Directory.Exists(destDir))
                {
                    Directory.Delete(tempRoot, true);
                }
            }
            catch (Exception ex)
            {
                Log.Error("NoticeDelete 失敗: " + ex.Message);
                Log.Error(ex.StackTrace);

                // ロールバック
                if (moved && Directory.Exists(destDir))
                {
                    // 元のフォルダに移動
                    Directory.Move(destDir, sourceDir);
                    // tempフォルダ削除
                    Directory.Delete(tempRoot, true);
                }
            }
        }
    }
}
