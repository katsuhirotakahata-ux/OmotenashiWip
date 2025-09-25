//using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Batch
{
    class GetWorkStatusBatch
    {

        //サービスコンテキスト生成
        static L3ServiceContext L3ServiceContext = new L3ServiceContext("MC9L30501");

        private const string FUNC_ID = "MC9L30501";

        private static string _hanbaiten;

        /// <summary>
        /// DB更新対象テーブル
        /// </summary>
        private const string UPDATE_DB = "TBSA001G,TBSA005G";

        #region メイン処理
        static void Main(string[] args)
        {
            //バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch MC9L30501", DateTime.Now);

            //バッチ処理開始時間をログ出力
            Log.Info(string.Format("GetWorkStatusBatchStart. "));

            try
            {
                //L0コンテキスト取得
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID);

                // 販売店コード存在チェック
                var hanbaitenCd = l0ServiceContext.HanbaitenCheckerService.CheckHanbaitenCode(args);

                // コンテキストに販売店コードを設定
                l0ServiceContext.SetCdHanbaitenFunc(() => hanbaitenCd);
                L3ServiceContext.SetCdHanbaitenFunc(() => hanbaitenCd);
                _hanbaiten = hanbaitenCd;

                string furiwakeKunPath = ConfigurationManager.AppSettings["FuriwakeKunPath"];

                Log.Info(string.Format("ふりわけくんバッチ実行 Start filePath:{0}", furiwakeKunPath));
                Process proc = new Process();
                proc.StartInfo.FileName = furiwakeKunPath;
                proc.StartInfo.Arguments = "--dlr=" + hanbaitenCd + " " + "--tbl=" + UPDATE_DB;
                proc.Start();
                proc.WaitForExit();
                Log.Info(string.Format("ふりわけくんバッチ実行が終了しました。バッチ名：{0}、終了コード：{1}", furiwakeKunPath, proc.ExitCode.ToString()));

                List<BatchTargetTenpoModel> tList = l0ServiceContext.GetBatchTargetTenpoService.GetBatchTargetTenpo(FUNC_ID);

                // 対象店舗分処理を繰り返す
                for (int i = 0; i < tList.Count; i++)
                {
                    GetWorkStatusProcess(tList[i].CdKaisya, tList[i].CdTenpo);
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }

            //バッチ処理で発生したSQLログを同期書き込み
            LogManager.GetInstance().LogsWriteSync();

            //バッチ処理終了メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch MC9L30501", DateTime.Now);

            //バッチ処理終了時間をログ出力
            Log.Info(string.Format("GetWorkStatusBatchEnd. "));
        }

        static void GetWorkStatusProcess(string kaisyaCode, string tenpoCode)
        {
            int yoyakuTerm = int.Parse(ConfigurationManager.AppSettings["YoyakuTerm"]);
            string fromDate = DateTime.Now.AddDays(-yoyakuTerm).ToString("yyyyMMdd");

            //設定値をログ出力
            Log.Info(string.Format("KaisyaCode:{0}, TenpoCode:{1}, fromDate:{2}", kaisyaCode, tenpoCode, fromDate));

            //設定値をコンソール出力
            Console.WriteLine("KaisyaCode:{0}, TenpoCode:{1}, fromDate:{2}", kaisyaCode, tenpoCode, fromDate);

            try
            {
                CommonKey commonKey = new CommonKey()
                {
                    KaisyaCd = kaisyaCode,
                    TenpoCd = tenpoCode
                };

                // 取得期間 設定
                L3ServiceContext.VehicleWorkStatus.SetFromDate(fromDate);

                // 最終更新日時取得
                GetLastUpdateDate(commonKey);

                // 在店車両情報取得処理
                GetInStoreVehicle(commonKey);

                // 作業完了予定日時更新処理
                UpdateChangedWorkEnd(commonKey);

                // 作業状況更新処理
                UpdateWorkStatus(commonKey);

                // 最終更新日時更新処理
                UpdateLastUpdateDate(commonKey);

                // 通知処理
                SendNotifyWorkStatus(commonKey);

                // セルフ洗車実績更新
                UpdateSelfWashJiSeki(commonKey);

            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }

        }
        #endregion

        #region 最終更新日時更新
        /// <summary>
        /// 最終更新日時取得処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        static void GetLastUpdateDate(CommonKey ck)
        {
            try
            {
                // 最終更新日時取得処理
                L3ServiceContext.VehicleWorkStatus.GetLastUpdateDate(ck);
            }
            catch (Exception ex)
            {
                // エラーログ出力
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** GetLastUpdateDate 失敗 *** "));

                // 最終更新日時設定処理
                L3ServiceContext.VehicleWorkStatus.SetLastUpdateDate(DateTime.Today.AddDays(-1));
            }
        }


        /// <summary>
        /// 最終更新日時更新処理
        /// </summary>
        /// <param name="ChangedWorkEndModel">作業完了更新モデル</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        static void UpdateLastUpdateDate(CommonKey ck)
        {
            //サービスコンテキスト生成
            L3ServiceContext cont = new L3ServiceContext("MC9L30501", _hanbaiten);

            try
            {
                // トランザクション開始
                cont.Start();

                // 最終更新日時更新処理
                L3ServiceContext.VehicleWorkStatus.UpdateLastUpdateDate(ck);

                // コミット
                cont.Success();

                //0.1秒間（100ミリ秒）停止する
                System.Threading.Thread.Sleep(100);
            }
            catch (Exception ex)
            {
                // エラーログ出力
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** UpdateLastUpdateDate 失敗 *** KaisyaCd:{0} TenpoCd:{1}"), ck.KaisyaCd, ck.TenpoCd);

                // ロールバック
                cont.Abort();
            }
        }

        #endregion

        #region 在店車両情報取得
        /// <summary>
        /// 在店車両情報取得処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        static void GetInStoreVehicle(CommonKey ck)
        {
            try
            {
                // 最終更新日時取得処理
                L3ServiceContext.VehicleWorkStatus.GetInStoreVehicle(ck);
            }
            catch (Exception ex)
            {
                // エラーログ出力
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** GetInStoreVehicle 失敗 *** "));
            }
        }
        #endregion

        #region 作業完了予定更新
        /// <summary>
        /// 作業完了予定日時更新処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        static void UpdateChangedWorkEnd(CommonKey ck) 
        {
            try
            {
                // 引渡予定時刻変更対象取得
                List<WorkEndDateModel> changedWorkEnd = L3ServiceContext.VehicleWorkStatus.GetChangedWorkEnd(ck);
                if (changedWorkEnd != null && 0 < changedWorkEnd.Count)
                {   // 変更対象が存在する場合

                    foreach (WorkEndDateModel info in changedWorkEnd)
                    {
                        // 作業完了予定時間を更新する
                        UpdateChangedWorkEnd(info);

                        // 更新対象を出力する
                        Log.Trace(string.Format("** 作業完了日時 変更 **  info.CdRtt:{0}", info.CdRtt.ToString()));
                    }

                    // 更新件数を出力する
                    Log.Trace(string.Format("作業完了日時 更新件数=[changedWorkEnd.Count:{0}]", changedWorkEnd.Count().ToString()));
                }
                else
                {
                    // 更新件数を出力する
                    Log.Trace(string.Format("作業完了日時 更新件数 COUNT=[0]"));
                }
            }
            catch (Exception ex) 
            {
                // エラーログ出力
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** GetChangedWorkEnd 失敗 *** "));
            }
        }

        /// <summary>
        /// 作業完了予定日時更新処理
        /// </summary>
        /// <param name="ChangedWorkEndModel">作業完了更新モデル</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        static void UpdateChangedWorkEnd(WorkEndDateModel info)
        {
            //サービスコンテキスト生成
            L3ServiceContext cont = new L3ServiceContext("MC9L30501", _hanbaiten);

            try
            {
                // トランザクション開始
                cont.Start();

                // 作業完了予定日時更新処理
                L3ServiceContext.VehicleWorkStatus.UpdateChangedWorkEnd(info);

                // コミット
                cont.Success();

                //0.1秒間（100ミリ秒）停止する
                System.Threading.Thread.Sleep(100);
            }
            catch(Exception ex)
            {
                // エラーログ出力
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** UpdateChangedWorkEnd 失敗 *** CdRtt:{0} DdWorkEnd:{1} TmWorkEnd:{2}"
                                        , info.CdRtt, info.DdWorkEnd, info.TmWorkEnd));

                // ロールバック
                cont.Abort();
            }
        }
        #endregion

        #region 作業実績登録
        /// <summary>
        /// 作業状況更新処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        static void UpdateWorkStatus(CommonKey ck)
        {
            try
            {
                // 作業実績更新対象取得
                List<WorkStatusModel> changedWorkStatus = L3ServiceContext.VehicleWorkStatus.GetChangedWorkStatus(ck);
                if (changedWorkStatus != null)
                {   // 作業実績更新対象が存在する場合
                    // リクエストの件数だけ結果をセットする
                    foreach (WorkStatusModel info in changedWorkStatus)
                    {
                        UpdateWorkStatus(ck, info);

                        // 更新対象を出力する
                        Log.Trace(string.Format("** 作業実績登録 変更 **  info.CdRtt:{0}", info.CdRtt.ToString()));
                    }

                    // 更新件数を出力する
                    Log.Trace(string.Format("*** 作業実績登録 更新件数 *** COUNT={0}", changedWorkStatus.Count()));
                }
                else
                {
                    // 更新件数を出力する
                    Log.Trace(string.Format("作業実績登録 更新件数=[0]"));
                }
            }
            catch (Exception ex)
            {
                // エラーログ出力
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** GetChangedWorkStatus 失敗 *** ck.uKey: {0}, ck.KaisyaCd: {1}, ck.TenpoCd: {2}"
                                        , ck.uKey.ToString(), ck.KaisyaCd, ck.TenpoCd, ck.TanmatuID));
            }
        }

        /// <summary>
        /// 作業実績更新処理
        /// </summary>
        /// <param name="WorkStatusModel">作業完了更新モデル</param>
        /// <returns></returns>
        static void UpdateWorkStatus(CommonKey ck, WorkStatusModel info)
        {
            //サービスコンテキスト生成
            L3ServiceContext cont = new L3ServiceContext("MC9L30501", _hanbaiten);

            try
            {
                // トランザクション開始
                cont.Start();

                // 作業実績登録更新処理
                L3ServiceContext.VehicleWorkStatus.UpdeteWorkJiSeki(ck, info);

                // コミット
                cont.Success();

                //0.1秒間（100ミリ秒）停止する
                System.Threading.Thread.Sleep(100);
            }
            catch (Exception ex)
            {
                // エラーログ出力
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** UpdateWorkStatus 失敗 *** CdRtt:{0} CdVcl:{1} CdSttsWorkUpd:{2} CdMaintStatUpd:{3} DtJisekiStUpd:{4} DtJisekiEndUpd:{5} DtKosin:{6}"
                                        , info.CdRtt, info.CdVcl, info.CdSttsWorkUpd, info.CdMaintStatUpd, info.DtJisekiStUpd, info.DtJisekiEndUpd,info.DtKosin));

                // ロールバック
                cont.Abort();
            }
        }
        #endregion

        #region 作業状況変更通知
        /// <summary>
        /// 作業実績更新通知処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        static void SendNotifyWorkStatus(CommonKey ck)
        {
            try
            {
                // 更新された通知IDを取得する
                List<string> rttIdList = L3ServiceContext.VehicleWorkStatus.GetUpdateCdRttList();

                // 通知対象有無判定を行う
                if (0 < rttIdList.Count)
                {   // 通知対象が有る場合
                    // 作業状況通知
                    L3ServiceContext.L3PushNotify.SendNotifyVehicleWorkStatus(L3ServiceContext.ProgramId, ck, rttIdList);
                }
            }
            catch (Exception ex)
            {
                // エラーログ出力
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** SendNotifyWorkStatus 失敗 *** "));
            }
        }
        #endregion

        #region セルフ洗車実績更新

        /// <summary>
        /// セルフ洗車実績更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        static void UpdateSelfWashJiSeki(CommonKey ck)
        {
            string WashManagementKbn = "0";

            // 基準サービスコンテキスト生成
            L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, _hanbaiten);

            try
            {
                // 設定値マスタの洗車管理区分の取得
                var mdata = l0Context.SettingMaster.GetSettingMaster(ck.KaisyaCd, ck.TenpoCd, L0Constant.TVWL003MConst.L0.CdGmBlock, L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting);

                if (mdata != null)
                {
                    WashManagementKbn = mdata.SettingValue;
                }

                // 洗車管理区分が「2: セルフ洗車」だった場合、以下の処理を実施する。
                if (WashManagementKbn == L0Constant.TVWL003MConst.L0.WashManageKbn.SELF)
                {
                    // 洗車中の車両を取得する
                    List<WashingCarInfoModel> WashingCarInfoList = L3ServiceContext.VehicleWorkStatus.GetWashingCarInfoList(ck);

                    // 洗車中の車両が取得できた場合、以下の処理を実施する。
                    if (WashingCarInfoList != null && WashingCarInfoList.Count > 0)
                    {
                        l0Context.Start();

                        // 洗車中の車両の件数分を以下の処理を行う。
                        foreach (WashingCarInfoModel washData in WashingCarInfoList)
                        {
                            // 洗車時間枠マスタ（TVWL314M）の「1時間あたりの洗車作業可能台数を取得し、1台当たりにかかる時間（分）を取得する。
                            int carwashminute = L3ServiceContext.VehicleWorkStatus.GetOneCarWashMinute(ck, washData.DtWashST.Hour);

                            // 1台当たりにかかる時間（分）を取得した場合のみ、以下の処理を実施する。
                            if (carwashminute != 0)
                            {
                                // 経過時間　≧　セルフ洗車完了間隔の場合、以下の処理を実施する。
                                if (washData.TotalLapseTime >= carwashminute)
                                {
                                    // 来店通知IDがなければ、ダミーデータを設定する。
                                    if (washData.CdRtt == null)
                                    {
                                        // 洗車計画日または洗車NoがNullの場合、次のレコード処理を行う。
                                        if (washData.strWashPlan == null || washData.iWashNo == null)
                                        {
                                            continue;
                                        }

                                        // ダミーデータを設定する。
                                        ConvertWashPlan conWashPlan = new ConvertWashPlan(washData.strWashPlan, (int)washData.iWashNo);
                                        washData.CdRtt = l0Context.VehicleWash.ecodeWashPlan(conWashPlan);
                                    }

                                    // 1工程扱いで洗車拭上完了登録を行う。
                                    int code = l0Context.VehicleWash.SetResultWash(ck.KaisyaCd, ck.TenpoCd, washData.CdVcl, washData.CdRtt, L3Constant.DB.CD_STTSWORK.WASH_COMPLETE, "");
                                }
                            }
                        }

                        l0Context.Success();
                    }
                }
            }
            catch (Exception ex)
            {
                // エラーログ出力
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** UpdateSelfWashJiSeki 失敗 *** KaisyaCd:{0} TenpoCd:{1}"), ck.KaisyaCd, ck.TenpoCd);

                // ロールバック
                l0Context.Abort();
            }
        }

        #endregion
    }
}
