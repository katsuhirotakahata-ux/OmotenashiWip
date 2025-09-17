//using Lexus.Omotenashi.L3Biz.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;


namespace Lexus.Omotenashi.L3Batch
{
    class NoticeWorkWarningBatch
    {
        // 販売店コード
        static private string _hanbaitenCd;

        //サービスコンテキスト生成
        static L3ServiceContext l3ServiceContext = new L3ServiceContext("MC9L30340");

        private const string FUNC_ID = "MC9L30340";


        static void Main(string[] args)
        {
            //バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch MC9L30340", DateTime.Now);

            //バッチ処理開始時間をログ出力
            Log.Info(string.Format("NoticeWorkWarningBatchStart. "));

            try
            {
                //L0コンテキスト取得
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID);

                // 販売店コード存在チェック
                var hanbaitenCd = l0ServiceContext.HanbaitenCheckerService.CheckHanbaitenCode(args);

                // コンテキストに販売店コードを設定
                l0ServiceContext.SetCdHanbaitenFunc(() => hanbaitenCd);
                l3ServiceContext.SetCdHanbaitenFunc(() => hanbaitenCd);
                _hanbaitenCd = hanbaitenCd;

                List<BatchTargetTenpoModel> tList = l0ServiceContext.GetBatchTargetTenpoService.GetBatchTargetTenpo(FUNC_ID);

                // 対象店舗分処理を繰り返す
                for (int i = 0; i < tList.Count; i++)
                {
                    NoticeProcess(l0ServiceContext, tList[i].CdKaisya, tList[i].CdTenpo);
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
            Log.Info("NoticeWorkWarningBatchEnd. ");

            //バッチ処理終了メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch MC9L30340", DateTime.Now);

        }

        /// <summary>
        /// 店舗毎処理
        /// </summary>
        static void NoticeProcess(L0ServiceContext l0ServiceContext, string kaisyaCode, string tenpoCode)
        {
            //設定値をログ出力
            Log.Info(string.Format("KaisyaCode:{0}, TenpoCode:{1}", kaisyaCode, tenpoCode));

            //設定値をコンソール出力
            Console.WriteLine("KaisyaCode:{0}, TenpoCode:{1}", kaisyaCode, tenpoCode);

            try
            {
                if (string.IsNullOrWhiteSpace(kaisyaCode))
                {
                    throw new Exception("*** 会社コードは必須です ***");
                }
                if (string.IsNullOrWhiteSpace(tenpoCode))
                {
                    throw new Exception("*** 店舗コードは必須です ***");
                }

                CommonParameter commonParam = new CommonParameter(FUNC_ID)
                {
                    cdKaisya = kaisyaCode,
                    cdTenpo = tenpoCode
                };

                //設定値マスタからサービス入庫区分取得
                SettingMasterModel setting = l0ServiceContext.SettingMaster.GetSettingMaster(commonParam.cdKaisya, commonParam.cdTenpo,
                                                                                             L3Constant.DB.CD_GMBLOCK.L01,
                                                                                             L3Constant.CD_SETTING.KB_SERVICE_DISP);
                //設定値マスタから洗車管理区分取得
                SettingMasterModel wMgSetting = l0ServiceContext.SettingMaster.GetSettingMaster(commonParam.cdKaisya, commonParam.cdTenpo,
                                                                                                L0Constant.TVWL003MConst.L0.CdGmBlock,
                                                                                                L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting);
                //設定値マスタから作業完了通知有無区分取得
                SettingMasterModel wCompNtcSetting = l0ServiceContext.SettingMaster.GetSettingMaster(commonParam.cdKaisya, commonParam.cdTenpo,
                                                                                                     L3Constant.DB.CD_GMBLOCK.L03,
                                                                                                     L3Constant.CD_SETTING.WORK_COMP_NOICE);

                //設定値マスタから作業遅延通知有無区分取得
                SettingMasterModel wDlyNtcSetting = l0ServiceContext.SettingMaster.GetSettingMaster(commonParam.cdKaisya, commonParam.cdTenpo,
                                                                                                     L3Constant.DB.CD_GMBLOCK.L03,
                                                                                                     L3Constant.CD_SETTING.WORK_DELAY_NOTICE);

                //設定値マスタから作業完了前通知有無区分取得
                SettingMasterModel wCompbfrNtcSetting = l0ServiceContext.SettingMaster.GetSettingMaster(commonParam.cdKaisya, commonParam.cdTenpo,
                                                                                                     L3Constant.DB.CD_GMBLOCK.L03,
                                                                                                     L3Constant.CD_SETTING.WORK_COMPBFR_NOTICE);

                //設定値マスタから作業完了前通知するN分前時間を取得
                SettingMasterModel wCompbfrNtcNMinSetting = l0ServiceContext.SettingMaster.GetSettingMaster(commonParam.cdKaisya, commonParam.cdTenpo,
                                                                                                     L3Constant.DB.CD_GMBLOCK.L03,
                                                                                                     L3Constant.CD_SETTING.WORK_COMPBFR_NOTICE_TIME);

                // 在店顧客情報取得
                List<MC9L30340Model> instoreCustomer = l3ServiceContext.NoticeWorkWarning.GetInstoreCustomer(commonParam);
                if (instoreCustomer != null)
                {
                    if (wCompNtcSetting.SettingValue == L3Constant.DB.KB_WORK_COMP_NOTICE.ON)
                    {//作業完了通知区分が1: 通知有　になっている場合
                        // 作業完了警告通知フラグ更新
                        NoticeWorkComp(commonParam, instoreCustomer, setting.SettingValue, wMgSetting.SettingValue);
                    }

                    if (wDlyNtcSetting.SettingValue == L3Constant.DB.KB_WORK_DELAY_NOTICE.ON)
                    {//作業遅延通知区分が1: 通知有　になっている場合
                        // 作業遅延警告通知フラグ更新
                        NoticeWorkTien(commonParam, instoreCustomer, setting.SettingValue, wMgSetting.SettingValue);
                    }

                    int wCompbfrNMin;
                    if (wCompbfrNtcSetting.SettingValue == L3Constant.DB.KB_WORK_COMPBFR_NOTICE.ON &&
                        int.TryParse(wCompbfrNtcNMinSetting.SettingValue, out wCompbfrNMin) == true)
                    {//作業完了前通知区分が1: 通知有　になっている かつ 作業完了前通知するN分前時間が数値の場合
                        // 作業完了前通知フラグ更新
                        NoticeWorkCompbfr(commonParam, instoreCustomer, setting.SettingValue, wMgSetting.SettingValue, wCompbfrNMin);
                    }

                    // 再呈茶警告通知フラグ更新
                    NoticeTeitya(commonParam, instoreCustomer, setting.SettingValue);

                    // 初回呈茶フラグ更新
                    NoticeFirstTeitya(commonParam, instoreCustomer, setting.SettingValue);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }

            return;
        }

        /// <summary>
        /// 作業完了通知
        /// </summary>
        static void NoticeWorkComp(CommonParameter commonParam, List<MC9L30340Model> instoreCustomer, string kbServiceDisp, string kbWashManage)
        {
            // 作業完了対象抽出
            List<MC9L30340Model> workCompList = instoreCustomer.Where(warning => warning.FlgWCompph == L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE &&      // 作業完了通知が未実施
                                                                                 IsWorkComped(warning, kbWashManage) == true &&                           // 作業完了している
                                                                                 warning.IS_NOTICE == L3Constant.DB_L2.FG_TUTIKINSI.OK &&                 // 通知OKである
                                                                                 warning.KbKanryoHokoku == L3Constant.DB.KB_HOKOKU.NOT_HOKOKU &&          // 作業完了報告が未実施
                                                                                 warning.FlgWCompbfrph == L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE      // 作業前完了通知が未実施
                                                                     ).ToList();

            foreach (MC9L30340Model data in workCompList)
            {
                // サービス表示区分を格納
                data.KbServiceDisp = kbServiceDisp;
                // 作業完了通知
                NoticeWorkComp(commonParam, data);
            }
        }

        /// <summary>
        /// 作業完了通知
        /// </summary>
        static void NoticeWorkComp(CommonParameter commonParam, MC9L30340Model data)
        {
            L3ServiceContext cont = new L3ServiceContext("MC9L30340", _hanbaitenCd);

            try
            {
                // トランザクション
                cont.Start();

                // 呈茶通知フラグ更新
                cont.NoticeWorkWarning.NoticeWorkComp(commonParam, data);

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
                Log.Error(string.Format(" *** NoticeWorkComp 失敗 *** CdRtt={0} CdCstmr={1} CdTArea={2} CdUMokuteki={3}", data.CdRtt, data.CdCstmr, data.CdTArea, data.CdUMokuteki));

                // ロールバック
                cont.Abort();
            }
        }


        /// <summary>
        /// 作業遅延警告通知
        /// </summary>
        static void NoticeWorkTien(CommonParameter commonParam, List<MC9L30340Model> instoreCustomer, string kbServiceDisp, string kbWashManage)
        {
            // 作業遅延対象抽出
            // おもてなし-1300 mod start 作業完了日時判定ではなく出庫日時(引渡日時)判定に変更
            //List<MC9L30340Model> workTienList = instoreCustomer.Where(warning => Util.ConvDbDate(warning.DdSagyoEnd, warning.TmSagyoEnd) <= DateTime.Now &&                 // 作業完了日時が現在日付より過去
            List<MC9L30340Model> workTienList = instoreCustomer.Where(warning => Util.ConvDbDate(warning.DdHYotei, warning.TmHYotei) <= DateTime.Now &&                     // 出庫日時が現在日付より過去
            // おもてなし-1300 mod end 作業完了日時判定ではなく出庫日時(引渡日時)判定に変更
                                                                                                   warning.FlgWDelayph == L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE &&     // 作業遅延通知が未実施
                                                                                                   IsCheckWorkComped(warning) == true &&                                    // 作業報告対象で有る
                                                                                                   IsWorkTien(warning, kbWashManage) == true &&                             // 作業遅延している
                                                                                                   warning.IS_NOTICE == L3Constant.DB_L2.FG_TUTIKINSI.OK &&                 // 通知OKである
                                                                                                   warning.KbTienHokoku == L3Constant.DB.KB_HOKOKU.NOT_HOKOKU).ToList();    // 作業遅延報告が未実施
            foreach (MC9L30340Model data in workTienList)
            {
                // サービス表示区分を格納
                data.KbServiceDisp = kbServiceDisp;
                // 作業遅延通知
                NoticeWorkTien(commonParam, data);
            }

        }

        /// <summary>
        /// 作業遅延警告通知
        /// </summary>
        static void NoticeWorkTien(CommonParameter commonParam, MC9L30340Model data)
        {
            L3ServiceContext cont = new L3ServiceContext("MC9L30340", _hanbaitenCd);

            try
            {
                // トランザクション
                cont.Start();

                // 作業遅延警告
                cont.NoticeWorkWarning.NoticeWorkTien(commonParam, data);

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
                Log.Error(string.Format(" *** NoticeWorkTien 失敗 *** CdRtt={0} CdCstmr={1} CdTArea={2} CdUMokuteki={3}", data.CdRtt, data.CdCstmr, data.CdTArea, data.CdUMokuteki));

                // ロールバック
                cont.Abort();
            }
        }

        /// <summary>
        /// 作業完了前通知
        /// </summary>
        static void NoticeWorkCompbfr(CommonParameter commonParam, List<MC9L30340Model> instoreCustomer, string kbServiceDisp, string kbWashManage, int wCompbfrNMin)
        {
            // 作業完了前対象抽出
            List<MC9L30340Model> workCompbfrList = instoreCustomer.Where(warning => warning.FlgWCompph == L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE &&     // 作業完了通知が未実施
                                                                                    warning.IS_NOTICE == L3Constant.DB_L2.FG_TUTIKINSI.OK &&                // 通知OKである
                                                                                    !string.IsNullOrEmpty(warning.CdSmbyoyaku) &&                           // SMB予約である
                                                                                    warning.CdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE &&          // 来店目的がサービスである
                                                                                    warning.CdNyusyukko == L3Constant.DB_L1.CD_NYUSYUKKO.NYUKO_MACHI &&     // 入庫状態である
                                                                                    warning.FlgWCompbfrph == L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE &&  // 作業前完了通知が未実施
            // おもてなし-1300 mod start 作業完了日時判定ではなく出庫日時(引渡日時)判定に変更
            //                                                                        IsCompbfrNtcTm(warning.DdSagyoStart, warning.TmSagyoStart,              // 作業完了前通知の時間内である
            //                                                                            warning.DdSagyoEnd, warning.TmSagyoEnd, wCompbfrNMin)
                                                                                    IsCompbfrNtcTm(warning.DdSagyoStart, warning.TmSagyoStart,              // 作業完了前通知の時間内である
                                                                                        warning.DdHYotei, warning.TmHYotei, wCompbfrNMin)
            // おもてなし-1300 mod end 作業完了日時判定ではなく出庫日時(引渡日時)判定に変更
                                                                        ).ToList();

            foreach (MC9L30340Model data in workCompbfrList)
            {
                // サービス表示区分を格納
                data.KbServiceDisp = kbServiceDisp;
                // 作業完了前通知
                NoticeWorkCompbrf(commonParam, data);
            }
        }

        /// <summary>
        /// 作業完了前通知
        /// </summary>
        static void NoticeWorkCompbrf(CommonParameter commonParam, MC9L30340Model data)
        {
            L3ServiceContext cont = new L3ServiceContext("MC9L30340", _hanbaitenCd);

            try
            {
                // トランザクション
                cont.Start();

                // 作業完了前通知
                cont.NoticeWorkWarning.NoticeWorkCompbfr(commonParam, data);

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
                Log.Error(string.Format(" *** NoticeWorkCompbfr 失敗 *** CdRtt={0} CdCstmr={1} CdTArea={2} CdUMokuteki={3}", data.CdRtt, data.CdCstmr, data.CdTArea, data.CdUMokuteki));

                // ロールバック
                cont.Abort();
            }
        }

        /// <summary>
        /// 再呈茶警告通知
        /// </summary>
        static void NoticeTeitya(CommonParameter commonParam, List<MC9L30340Model> instoreCustomer, string kbServiceDisp)
        {
            try
            {
                // 再呈茶対象抽出
                List<MC9L30340Model> teityaList =
                                instoreCustomer.Where(warning => warning.DtNTeicya < DateTime.Now &&                      // 再呈茶日時が現在日時より過去日時
                                                      warning.FlgTSiji == L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE &&   // 再呈茶通知が未実施
                                                      warning.KbTeicyaHuyo == "1" &&                                      // 再呈茶が必要
                                                      warning.FlFTeicha == L3Constant.DB.FL_FTEICHA.COMP &&               // 初回呈茶通知フラグ
                                                      warning.FlNTeicha == L3Constant.DB.FL_NTEICHA.DISP &&               // 呈茶/再呈茶アラート表示フラグ
                                                      warning.KbTArea == L3Constant.DB.KB_TAREA.TENPO_AREA).ToList();     // 店内エリア区分が店内エリア

                foreach (MC9L30340Model data in teityaList)
                {
                    // サービス表示区分を格納
                    data.KbServiceDisp = kbServiceDisp;
                    // 再呈茶通知を行う
                    NoticeTeitya(commonParam, data);
                }
            }
            catch(Exception ex)
            {
                // エラーログ出力
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** NoticeTeitya 失敗 *** "));
            }
        }

        /// <summary>
        /// 再呈茶警告通知
        /// </summary>
        static void NoticeTeitya(CommonParameter commonParam, MC9L30340Model data)
        {
            L3ServiceContext cont = new L3ServiceContext("MC9L30340", _hanbaitenCd);

            try
            {
                // トランザクション
                cont.Start();

                // 呈茶通知フラグ更新
                cont.NoticeWorkWarning.NoticeTeitya(commonParam, data);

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
                Log.Error(string.Format(" *** NoticeTeitya 失敗 *** CdRtt={0} CdCstmr={1} CdTArea={2} CdUMokuteki={3} commonParam.cdKaisya={4} commonParam.cdTenpo={5}"
                                            , data.CdRtt, data.CdCstmr, data.CdTArea, data.CdUMokuteki, commonParam.cdKaisya, commonParam.cdTenpo));

                // ロールバック
                cont.Abort();
            }
        }

        /// <summary>
        /// 初回呈茶警告通知
        /// </summary>
        static void NoticeFirstTeitya(CommonParameter commonParam, List<MC9L30340Model> instoreCustomer, string kbServiceDisp)
        {
            try
            {
                // 再呈茶対象抽出
                List<MC9L30340Model> teityaList =
                                instoreCustomer.Where(warning => warning.DtNTeicya < DateTime.Now &&                      // 再呈茶日時が現在日時より過去日時
                                                      warning.FlgTSiji == L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE &&   // 再呈茶通知が未実施
                                                      warning.KbTeicyaHuyo == "1" &&                                      // 呈茶が必要
                                                      warning.FlFTeicha == L3Constant.DB.FL_FTEICHA.NONE &&               // 初回呈茶通知フラグ
                                                      warning.FlNTeicha == L3Constant.DB.FL_NTEICHA.DISP &&               // 呈茶/再呈茶アラート表示フラグ
                                                      warning.KbTArea == L3Constant.DB.KB_TAREA.TENPO_AREA).ToList();     // 店内エリア区分が店内エリア

                foreach (MC9L30340Model data in teityaList)
                {
                    // サービス表示区分を格納
                    data.KbServiceDisp = kbServiceDisp;
                    // 再呈茶通知を行う
                    NoticeFirstTeitya(commonParam, data);
                }
            }
            catch (Exception ex)
            {
                // エラーログ出力
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                Log.Error(string.Format(" *** NoticeFirstTeitya 失敗 *** "));
            }
        }

        /// <summary>
        /// 初回呈茶警告通知
        /// </summary>
        static void NoticeFirstTeitya(CommonParameter commonParam, MC9L30340Model data)
        {
            L3ServiceContext cont = new L3ServiceContext("MC9L30340", _hanbaitenCd);

            try
            {
                // トランザクション
                cont.Start();

                // 呈茶通知フラグ更新
                cont.NoticeWorkWarning.NoticeFirstTeitya(commonParam, data);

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
                Log.Error(string.Format(" *** NoticeFirstTeitya 失敗 *** CdRtt={0} CdCstmr={1} CdTArea={2} CdUMokuteki={3}", data.CdRtt, data.CdCstmr, data.CdTArea, data.CdUMokuteki));

                // ロールバック
                cont.Abort();
            }
        }

        /// <summary>
        /// 作業報告対象チェック
        /// </summary>
        /// <param name="checkData"></param>
        /// <returns>true:作業完了有  false:作業完了無</returns>
        static bool IsCheckWorkComped(MC9L30340Model checkData)
        {
            bool isCheckWorkComped = false;

            if (checkData.CdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH)
            {
                // 来店目的が「洗車」
                isCheckWorkComped = true;
            }
            else if (checkData.CdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE)
            {
                // 来店目的が「サービス」
                isCheckWorkComped = true;
            }

            return isCheckWorkComped;
        }

        /// <summary>
        /// 作業完了取得
        /// </summary>
        /// <param name="checkData"></param>
        /// <returns>true:作業完了  false:作業未完了</returns>
        static bool IsWorkComped(MC9L30340Model checkData, string kbWashManage)
        {
            bool isWorkComped = false;

            if (checkData.CdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE)
            {
                // 来店目的が「サービス」
                if (kbWashManage == L0Constant.TVWL003MConst.L0.WashManageKbn.ON ||
                    kbWashManage == L0Constant.TVWL003MConst.L0.WashManageKbn.SELF)
                {
                    // 洗車管理区分が1: 洗車管理有 または2: セルフ洗車の時
                    if (checkData.CdMntStts == L3Constant.DB.CD_MAINTSTAT.COMPLETE &&
                        checkData.CdWashStts == L3Constant.DB.CD_WASHSTAT.COMPLETE &&
                        checkData.CdWipeStts == L3Constant.DB.CD_WIPESTAT.COMPLETE)
                    {
                        // 作業ステータスが「整備完了」かつ「洗車完了」かつ「拭上完了」 
                        isWorkComped = true;
                    }
                }
                else
                {
                    // 洗車管理区分が0: 洗車管理無の時
                    if (checkData.CdMntStts == L3Constant.DB.CD_MAINTSTAT.COMPLETE)
                    {
                        // 作業ステータスが「整備完了」
                        isWorkComped = true;
                    }
                }

            }
            else if (checkData.CdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH)
            {
                // 来店目的が「洗車」
                if (kbWashManage != L0Constant.TVWL003MConst.L0.WashManageKbn.SELF)
                {
                    // 洗車管理区分が2: セルフ洗車【以外】の時
                    if (checkData.CdWashStts == L3Constant.DB.CD_WASHSTAT.COMPLETE &&
                        checkData.CdWipeStts == L3Constant.DB.CD_WIPESTAT.COMPLETE)
                    {
                        // 作業ステータスが「洗車完了」かつ「拭上完了」
                        isWorkComped = true;
                    }

                }
            }
            return isWorkComped;
        }

        /// <summary>
        /// 作業遅延取得
        /// </summary>
        /// <param name="checkData"></param>
        /// <returns>true:作業遅延あり  false:作業遅延なし</returns>
        static bool IsWorkTien(MC9L30340Model checkData, string kbWashManage)
        {
            bool isWorkTien = true;

            if (checkData.CdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE)
            {
                // 来店目的が「サービス」
                if (kbWashManage == L0Constant.TVWL003MConst.L0.WashManageKbn.ON ||
                    kbWashManage == L0Constant.TVWL003MConst.L0.WashManageKbn.SELF)
                {
                    // 洗車管理区分が1: 洗車管理有 または2: セルフ洗車の時
                    if (checkData.CdMntStts == L3Constant.DB.CD_MAINTSTAT.COMPLETE &&
                        checkData.CdWashStts == L3Constant.DB.CD_WASHSTAT.COMPLETE &&
                        checkData.CdWipeStts == L3Constant.DB.CD_WIPESTAT.COMPLETE)
                    {
                        // 作業ステータスが「整備完了」かつ「洗車完了」かつ「拭上完了」 
                        isWorkTien = false;
                    }
                }
                else
                {
                    // 洗車管理区分が0: 洗車管理無の時
                    if (checkData.CdMntStts == L3Constant.DB.CD_MAINTSTAT.COMPLETE)
                    {
                        // 作業ステータスが「整備完了」
                        isWorkTien = false;
                    }
                }
            }
            else if (checkData.CdUMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH)
            {
                // 来店目的が「洗車」
                if (kbWashManage == L0Constant.TVWL003MConst.L0.WashManageKbn.SELF)
                {
                    // 洗車管理区分が2: セルフ洗車の時
                    isWorkTien = false;
                }
                else
                {
                    // 洗車管理区分が2: セルフ洗車【以外】の時
                    if (checkData.CdWashStts == L3Constant.DB.CD_WASHSTAT.COMPLETE &&
                        checkData.CdWipeStts == L3Constant.DB.CD_WIPESTAT.COMPLETE)
                    {
                        // 作業ステータスが「洗車完了」かつ「拭上完了」
                        isWorkTien = false;
                    }
                }
            }        
            return isWorkTien;
        }

        /// <summary>
        /// 作業完了前通知の時間内かどうか確認する
        /// </summary>
        /// <param name="DdSagyoStart"></param>
        /// <param name="TmSagyoStart"></param>
        /// <param name="DdSagyoEnd"></param>
        /// <param name="TmSagyoEnd"></param>
        /// <param name="wCompbfrNMin"></param>
        /// <returns>true:作業完了前通知の送信対象の時間内である  false:時間外である</returns>
        static bool IsCompbfrNtcTm(string DdSagyoStart, string TmSagyoStart, string DdSagyoEnd, string TmSagyoEnd, int wCompbfrNMin)
        {
            bool isCompbfrNtcTm = false;
            DateTime dtNow = DateTime.Now;

            // 作業開始・完了の予定日時を取得
            DateTime? dtSagyoStart = Util.ConvDbDate(DdSagyoStart, TmSagyoStart);
            DateTime? dtSagyoEnd = Util.ConvDbDate(DdSagyoEnd, TmSagyoEnd);

            // 作業開始・完了の予定日の取得成功
            if (dtSagyoStart != null && dtSagyoEnd != null)
            {
                // 作業時間が、作業完了前通知するN分前時間より大きい場合
                TimeSpan workTs = dtSagyoEnd.Value.Subtract(dtSagyoStart.Value);
                if (wCompbfrNMin < workTs.TotalMinutes)
                {
                    // 現在時刻が、作業完了のN分前時間～作業完了時間に、含まれる場合は通知フラグを ON
                    if (dtSagyoEnd.Value.AddMinutes(-wCompbfrNMin) <= dtNow && dtNow < dtSagyoEnd.Value)
                    {
                        isCompbfrNtcTm = true;
                    }
                }
            }
            return isCompbfrNtcTm;
        }
    }
}
