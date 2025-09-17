using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.Common.Util;

using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;

namespace Lexus.Omotenashi.L3Batch
{
    class SMBCarWashReservationBatch
    {
        //サービスコンテキスト生成
        static L3ServiceContext L3ServiceContext;

        private const string FUNC_ID = "MC9L30901";

        // 販売店コード
        static private string _hanbaitenCd;

        static private List<string> m_UpdateRttList;

        static private int m_UpdateYoyakuIdCnt;

        static void Main(string[] args)
        {
            //バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch MC9L30901", DateTime.Now);

            //バッチ処理開始時間をログ出力
            Log.Info(string.Format("SMBCarWashReservationBatchStart. "));

            try
            {
                //L0コンテキスト取得
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID);

                // 販売店コード存在チェック
                var hanbaitenCd = l0ServiceContext.HanbaitenCheckerService.CheckHanbaitenCode(args);

                // コンテキストに販売店コードを設定
                l0ServiceContext.SetCdHanbaitenFunc(() => hanbaitenCd);
                _hanbaitenCd = hanbaitenCd;

                List<BatchTargetTenpoModel> tList = l0ServiceContext.GetBatchTargetTenpoService.GetBatchTargetTenpo(FUNC_ID);

                //サービスコンテキスト生成
                L3ServiceContext = new L3ServiceContext(FUNC_ID, hanbaitenCd);

                // 対象店舗分処理を繰り返す
                for (int i = 0; i < tList.Count; i++)
                {
                    m_UpdateRttList = new List<string>();

                    m_UpdateYoyakuIdCnt = 0;

                    GetCarWashReservProcess(tList[i].CdKaisya, tList[i].CdTenpo);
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
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch MC9L30901", DateTime.Now);

            //バッチ処理終了時間をログ出力
            Log.Info(string.Format("SMBCarWashReservationBatchEnd. "));
        }

        static void GetCarWashReservProcess(string kaisyaCode, string tenpoCode)
        {
            //設定値をログ出力
            Log.Info(string.Format("KaisyaCode:{0}, TenpoCode:{1}", kaisyaCode, tenpoCode));

            //設定値をコンソール出力
            Console.WriteLine("KaisyaCode:{0}, TenpoCode:{1}", kaisyaCode, tenpoCode);

            try
            {
                CommonKey commonKey = new CommonKey()
                {
                    KaisyaCd = kaisyaCode,
                    TenpoCd = tenpoCode
                };

                // SMBCarWashReservation内で使用する会社コード、店舗コード単位のデータ作成
                SetSMBCarWashReservationCommonData(commonKey);

                // 洗車予約削除対象取得
                List<MC9L30901Model> delList = GetCancelCarWashReserv(commonKey);
                if (delList != null)
                {   // 洗車予約削除対象が存在している場合

                    // 洗車予約のキャンセルを行う
                    CancelCarWashReserv(delList);
                }

                // 実績ステータス更新対象取得
                List<MC9L30901ModelJiseki> changeJisekiStList = GetUpdateCdJisekiStatus(commonKey);
                if (changeJisekiStList != null)
                {   // 実績ステータス更新対象が存在している場合

                    // 実績ステータス更新処理
                    UpdateCdJisekiStatus(changeJisekiStList);
                }

                // 洗車予約作成対象取得
                List<MC9L30901Model> makeList = GetMakeCarWashReserv(commonKey);
                if (makeList != null)
                {   // 実績ステータス更新対象が存在している場合

                    // 実績ステータス更新処理
                    MakeCarWashReserv(commonKey, makeList);
                }

                // 通知対象有無判定を行う
                if (0 < m_UpdateRttList.Count || 0 < m_UpdateYoyakuIdCnt)
                {   // 通知対象が有る場合
                    // 作業状況通知を行う
                    L3ServiceContext.L3PushNotify.SendNotifySMBCarWashReservation(L3ServiceContext.ProgramId, commonKey);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
        }

        #region 共通データの作成
        /// <summary>
        /// 共通データの作成
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <returns></returns>
        static void SetSMBCarWashReservationCommonData(CommonKey commonKey)
        {
            try
            {
                L3ServiceContext.SMBCarWashReservation.SetCommonKeyData(commonKey.KaisyaCd, commonKey.TenpoCd);
            }
            catch (Exception ex)
            {
                // エラーログ出力
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** SetSMBCarWashReservationService 失敗 *** "));
            }
        }
        #endregion

        #region 洗車予約削除
        /// <summary>
        /// 洗車予約削除対象取得
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <returns></returns>
        static List<MC9L30901Model> GetCancelCarWashReserv(CommonKey commonKey)
        {
            // SMB洗車予約削除対象
            List<MC9L30901Model> delList = null;

            try
            {
                delList = L3ServiceContext.SMBCarWashReservation.GetCancelCarWashReserv(commonKey.KaisyaCd, commonKey.TenpoCd);
            }
            catch (Exception ex)
            {
                // エラーログ出力
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** GetCancelCarWashReserv 失敗 *** "));
            }

            return delList;
        }

        /// <summary>
        /// 洗車予約削除処理
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        static void CancelCarWashReserv(List<MC9L30901Model> delList)
        {
            // 更新件数分洗車予約作成処理を行う
            foreach (MC9L30901Model info in delList)
            {
                // 洗車予約のキャンセルを行う
                CancelCarWashReserv(info);
            }
        }

        /// <summary>
        /// 洗車予約削除処理
        /// </summary>
        /// <param name="">共通キークラス</param>
        /// <returns></returns>
        static void CancelCarWashReserv(MC9L30901Model delInfo)
        {
            //サービスコンテキスト生成
            L3ServiceContext cont = new L3ServiceContext("MC9L30901", _hanbaitenCd);

            try
            {
                // トランザクション
                cont.Start();

                // 洗車予約削除処理
                cont.SMBCarWashReservation.CancelCarWashReserv(delInfo);

                // コミット
                cont.Success();

                //0.1秒間（100ミリ秒）停止する
                System.Threading.Thread.Sleep(100);
            }
            catch (Exception ex)
            {
                // ロールバック
                cont.Abort();
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
        }
        #endregion

        #region 実績ステータス更新
        /// <summary>
        /// 実績ステータス更新対象取得
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <returns></returns>
        static List<MC9L30901ModelJiseki> GetUpdateCdJisekiStatus(CommonKey commonKey)
        {
            // 作業実績ステータス更新対象
            List<MC9L30901ModelJiseki> changeJisekiStList = null;

            try
            {
                changeJisekiStList = L3ServiceContext.SMBCarWashReservation.GetUpdateCdJisekiStatus(commonKey.KaisyaCd, commonKey.TenpoCd);
            }
            catch (Exception ex)
            {
                // エラーログ出力
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** GetUpdateCdJisekiStatus 失敗 *** "));
            }

            return changeJisekiStList;
        }

        /// <summary>
        /// 洗車予約削除処理
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        static void UpdateCdJisekiStatus(List<MC9L30901ModelJiseki> changeJisekiStList)
        {
            // 更新件数分洗車予約作成処理を行う
            foreach (MC9L30901ModelJiseki info in changeJisekiStList)
            {
                // 洗車予約のキャンセルを行う
                UpdateCdJisekiStatus(info);
            }
        }

        /// <summary>
        /// 洗車予約削除処理
        /// </summary>
        /// <param name="">共通キークラス</param>
        /// <returns></returns>
        static void UpdateCdJisekiStatus(MC9L30901ModelJiseki changeJisekiStInfo)
        {
            //サービスコンテキスト生成
            L3ServiceContext cont = new L3ServiceContext("MC9L30901", _hanbaitenCd);

            try
            {
                //洗車管理区分の取得
                string washmanagekbn = L3ServiceContext.SMBCarWashReservation.GetWashManageKbn();

                // トランザクション
                cont.Start();

                // 洗車予約削除処理
                cont.SMBCarWashReservation.UpdateCdJisekiStatus(changeJisekiStInfo, washmanagekbn);

                // コミット
                cont.Success();

                //0.1秒間（100ミリ秒）停止する
                System.Threading.Thread.Sleep(100);
            }
            catch (Exception ex)
            {
                // ロールバック
                cont.Abort();
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
        }
        #endregion

        #region 洗車予約作成
        /// <summary>
        /// 洗車予約作成対象取得
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <returns></returns>
        static List<MC9L30901Model> GetMakeCarWashReserv(CommonKey commonKey)
        {
            // SMB洗車予約作成対象
            List<MC9L30901Model> makeCarWashReservList = null;

            try
            {
                makeCarWashReservList = L3ServiceContext.SMBCarWashReservation.GetMakeCarWashReserv(commonKey.KaisyaCd, commonKey.TenpoCd);
            }
            catch (Exception ex)
            {
                // エラーログ出力
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** GetMakeCarWashReserv 失敗 *** "));
            }

            return makeCarWashReservList;
        }

        /// <summary>
        /// 洗車予約作成処理
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        static void MakeCarWashReserv(CommonKey ck, List<MC9L30901Model> makeCarWashReservList)
        {
            // 更新件数分洗車予約作成処理を行う
            foreach (MC9L30901Model info in makeCarWashReservList)
            {
                // 洗車予約のキャンセルを行う
                MakeCarWashReserv(ck, info);
            }
        }

        /// <summary>
        /// 洗車予約作成処理
        /// </summary>
        /// <param name="">共通キークラス</param>
        /// <returns></returns>
        static void MakeCarWashReserv(CommonKey ck, MC9L30901Model makeCarWashReservInfo)
        {
            //サービスコンテキスト生成
            L3ServiceContext cont = new L3ServiceContext("MC9L30901", _hanbaitenCd);

            try
            {
                // トランザクション
                cont.Start();

                // 洗車予約作成処理
                cont.SMBCarWashReservation.MakeCarWashReserv(ck, makeCarWashReservInfo);

                // コミット
                cont.Success();

                //0.1秒間（100ミリ秒）停止する
                System.Threading.Thread.Sleep(100);

                // おもてなし-1152 cont(L3ServiceContext) が本メソッドのスコープ内のみに存在するため
                //   更新対象の来店通知IDを m_UpdateRttList に足し込む
                m_UpdateRttList.AddRange(cont.SMBCarWashReservation.GetUpdateCdRttList());

                m_UpdateYoyakuIdCnt += cont.SMBCarWashReservation.GetUpdateYoyakuIdCnt();
            }
            catch (Exception ex)
            {
                // ロールバック
                cont.Abort();
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
        }
        #endregion

    }
}
