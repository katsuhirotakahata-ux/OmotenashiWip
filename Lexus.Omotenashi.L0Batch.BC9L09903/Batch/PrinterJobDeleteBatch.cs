//using Lexus.Omotenashi.L3Biz.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using System.Printing;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.BC9L09903Biz.Models;
using Lexus.Omotenashi.BC9L09903Biz.Service;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;

namespace Lexus.Omotenashi.L0Batch
{
    class PrinterJobDeleteBatch
    {
        private const string FUNC_ID = "BC9L09903";

        //サービスコンテキスト生成
        static BC9L09903ServiceContext ServiceContext = new BC9L09903ServiceContext("BC9L09903");

        static void Main(string[] args)
        {
            //バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch BC9L09903", DateTime.Now);

            //バッチ処理開始時間をログ出力
            Log.Info(string.Format("PrinterJobDeleteBatchStart. "));

            try
            {
                //L0コンテキスト取得
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID);

                // バッチ処理対象会社・店舗情報を取得する
                List<BatchTargetTenpoModel> tList = l0ServiceContext.GetBatchTargetTenpoService.GetBatchTargetTenpo(FUNC_ID);

                if (tList == null || tList.Count == 0)
                {
                    Log.Info("処理対象の会社・店舗が存在しないため、スプール削除処理を終了します。");
                }
                else
                {
                    // 対象店舗分処理を繰り返す
                    for (int i = 0; i < tList.Count; i++)
                    {
                        PrinterJobDeleteProcess(tList[i].CdKaisya, tList[i].CdTenpo);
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
            Log.Info(string.Format("PrinterJobDeleteBatchEnd. "));

            //バッチ処理終了メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch BC9L09903", DateTime.Now);

        }

        static void PrinterJobDeleteProcess(string kaisyaCode, string tenpoCode)
        {
            //設定値をログ出力
            Log.Info(string.Format("会社コード:{0}, 店舗コード:{1}", kaisyaCode, tenpoCode));

            //設定値をコンソール出力
            Console.WriteLine("会社コード:{0}, 店舗コード:{1}", kaisyaCode, tenpoCode);

            try
            {
                //L0コンテキスト取得
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID);

                // 設定値マスタから「鍵タグラベル印刷有無」取得
                SettingMasterModel smPrintUmu = l0ServiceContext.SettingMaster.GetSettingMaster(kaisyaCode, tenpoCode, "L00", "0012");

                // 鍵タグラベル印刷を行うか判定し、'0'「印刷無し」の場合、削除処理を行わない
                if (smPrintUmu != null && smPrintUmu.SettingValue == "0")
                {
                    Log.Info("鍵タグラベル印刷無しのため、スプール削除処理を行いません。");
                    return;
                }

                // 設定値マスタから「鍵タグラベル打ち分けモード」取得
                SettingMasterModel smMode = l0ServiceContext.SettingMaster.GetSettingMaster(kaisyaCode, tenpoCode, "L00", "0019");

                bool printerFlg = false;

                // 鍵タグラベル打ち分けモードがゲートカメラ打ち分けモードかを判定
                if (smMode != null && smMode.SettingValue == "1")
                {
                    Log.Info(" *** ゲートカメラモード ***");

                    // 対象のプリンターリストを取得する
                    BC9L09903Model model = ServiceContext.PrinterJobDelete.GetPrinter(kaisyaCode, tenpoCode);

                    // プリンター印刷ジョブ削除処理を実行する
                    for (int i = 0; i < model.printerList.Count; i++)
                    {
                        //プリンタ名が取得できなかった場合、次のプリンターへ
                        if (String.IsNullOrEmpty(model.printerList[i].mjPrinter))
                        {
                            continue;
                        }

                        printerFlg = true;

                        // 対象プリンターの印刷ジョブを削除
                        PrinterJobDelete(kaisyaCode, tenpoCode, model.printerList[i].mjPrinter);
                    }
                }
                else
                {
                    Log.Info(" *** サービスモード ***");
                    

                    // 設定値マスタから「鍵タグラベル印刷用プリンター名」取得
                    SettingMasterModel smPrintName = l0ServiceContext.SettingMaster.GetSettingMaster(kaisyaCode, tenpoCode, "L00", "0013");
                    string strKeyTagPrinterName = "";

                    // 設定値マスタから「サービスの鍵タグラベル印刷用プリンター名」取得
                    SettingMasterModel smServicePrintName = l0ServiceContext.SettingMaster.GetSettingMaster(kaisyaCode, tenpoCode, "L00", "0014");

                    if (smPrintName != null && String.IsNullOrEmpty(smPrintName.SettingValue) == false)
                    {
                        printerFlg = true;

                        strKeyTagPrinterName = smPrintName.SettingValue;

                        // 鍵タグラベル印刷用プリンターの印刷ジョブを削除
                        PrinterJobDelete(kaisyaCode, tenpoCode, smPrintName.SettingValue);
                    }

                    if (smServicePrintName != null && String.IsNullOrEmpty(smServicePrintName.SettingValue) == false && smServicePrintName.SettingValue != strKeyTagPrinterName)
                    {
                        printerFlg = true;

                        // サービスの鍵タグラベル印刷用プリンターの印刷ジョブを削除
                        PrinterJobDelete(kaisyaCode, tenpoCode, smServicePrintName.SettingValue);
                    }
                    
                }

                if (printerFlg == false)
                {
                    Log.Info("スプール削除処理対象プリンター名が存在しないため、スプール削除処理を行いません。");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
        }

        static void PrinterJobDelete(string kaisyaCode, string tenpoCode, string printerName) 
        {
            try
            {
                LocalPrintServer lps = new LocalPrintServer();

                PrintQueue que = new PrintQueue(lps, printerName, 2);

                PrintJobInfoCollection jobs = que.GetPrintJobInfoCollection();

                int intDeleteCnt = 0;

                // 対象プリンターの印刷ジョブを削除
                foreach (PrintSystemJobInfo job in jobs)
                {
                    job.Cancel();
                    intDeleteCnt++;
                }

                if (intDeleteCnt == 0)
                {
                    Log.Info(string.Format("削除するスプールがありませんでした。 プリンター名={0}", printerName));
                }
                else
                {
                    Log.Info(string.Format("正常にスプール削除しました。 プリンター名={0} 削除件数={1}", printerName, intDeleteCnt));
                }
            }
            catch(Exception ex)
            {
                Log.Info(string.Format("エラーが発生しました。エラーログを確認してください。 プリンター名={0}", printerName));
                Log.Error(string.Format("スプール削除に失敗しました。 プリンター名={0}", printerName));
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
        }
    }
}
