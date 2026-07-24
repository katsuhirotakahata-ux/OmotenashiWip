using System;
using System.Collections.Generic;
using System.Linq;
using System.Configuration;
using System.IO;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Service;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;
namespace Lexus.Omotenashi.L2Batch
{
    /// <summary>
    /// 未使用顔画像削除バッチ
    /// </summary>
    class DelUnusedFaceImgBatch
    {
        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "BC9L20160";
        /// <summary>
        /// 未使用画像削除バッチ動作モード 0 : 確認モード
        /// </summary>
        private const string MODE_CHECK = "0";
        /// <summary>
        /// 未使用画像削除バッチ動作モード 1 : 通常モード
        /// </summary>
        private const string MODE_NORMAL = "1";

        #endregion

        #region 公開関数

        /// <summary>
        /// メイン処理
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            // バッチ処理開始をログ出力
            Log.Info(string.Format("Delete Unused Face Image Batch Start. "));

            try
            {
                // 設定項目 顔画像のルートパス
                string imageRoot = ConfigurationManager.AppSettings["ImageRoot"];
                // 設定項目 未使用画像削除バッチ動作モード
                string processMode = ConfigurationManager.AppSettings["UnusedFaceImageMode"];

                if (string.IsNullOrWhiteSpace(imageRoot))
                {
                    throw new Exception("画像のパス設定は必須です");
                }
                if (!Directory.Exists(imageRoot))
                {
                    throw new Exception("画像パスが存在しません");
                }
                if (string.IsNullOrWhiteSpace(processMode))
                {
                    throw new Exception("動作モードの設定は必須です");
                }
                if (processMode != MODE_CHECK && processMode != MODE_NORMAL)
                {
                    throw new Exception("動作モードの設定値が不正です");
                }

                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID);

                // 販売店コード存在チェック
                var hanbaitenCd = l0ServiceContext.HanbaitenCheckerService.CheckHanbaitenCode(args);

                // コンテキストに販売店コードを設定
                l0ServiceContext.SetCdHanbaitenFunc(() => hanbaitenCd);

                // 処理対象の会社コード、店鋪コードのリストを取得
                List<BatchTargetTenpoModel> batchTargetList = l0ServiceContext.GetBatchTargetTenpoService.GetBatchTargetTenpo(FUNC_ID);

                batchTargetList = batchTargetList
                                    .OrderBy(x => x.CdKaisya)
                                    .ToList();

                if (batchTargetList == null || !batchTargetList.Any())
                {
                    // 処理対象が存在しない場合は処理終了
                    Log.Info(string.Format("Delete Unused Face Image Batch End. No Processing Target"));
                    return;
                }

                L2ServiceContext l2ServiceContext = new L2ServiceContext(FUNC_ID, hanbaitenCd);

                // TVWL010Tは会社単位管理のため
                // 同一会社内の全店舗で使い回す
                HashSet<string> registeredFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                string tempKaisyaCd = batchTargetList.First().CdKaisya;

                registeredFiles = l2ServiceContext.BC9L20160Service.GetFilesFromTVWL010T(tempKaisyaCd, imageRoot);

                foreach (var target in batchTargetList)
                {

                    string kaisyaCd = target.CdKaisya;
                    string tenpoCd = target.CdTenpo;
                    try
                    {
                        Log.Info(string.Format("Delete Unused Face Image Start<HanbaitenCode:{0}, KaisyaCode:{1}, TenpoCode:{2}>", hanbaitenCd, kaisyaCd, tenpoCd));

                        if (kaisyaCd != tempKaisyaCd)
                        {
                            registeredFiles = l2ServiceContext.BC9L20160Service.GetFilesFromTVWL010T(kaisyaCd, imageRoot);
                            tempKaisyaCd = kaisyaCd;
                        }

                        l2ServiceContext.BC9L20160Service.CleanUnusedImages(
                            kaisyaCd,
                            tenpoCd,
                            imageRoot,
                            registeredFiles,
                            processMode);

                        Log.Info(string.Format("Delete Unused Face Image End<HanbaitenCode:{0}, KaisyaCode:{1}, TenpoCode:{2}>", hanbaitenCd, kaisyaCd, tenpoCd));
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Error: {hanbaitenCd}/{kaisyaCd}/{tenpoCd} {ex}");
                    }
                }

                // バッチ処理で発生したSQLログを同期書き込み
                LogManager.GetInstance().LogsWriteSync();

                // バッチ処理終了をログ出力
                Log.Info(string.Format("Delete Unused Face Image Batch End. "));
            }
            catch (Exception e)
            {
                Log.Error(e.Message, e.StackTrace);
                Log.Info(string.Format("Delete Unused Face Image Batch BadEnd. "));
            }
        }
        #endregion
    }
}