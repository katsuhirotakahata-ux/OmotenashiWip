using System;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.Common.Util;
using System.Collections.Generic;
using System.Configuration;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Net;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Data;
using System.Diagnostics;
using System.Reflection;
using Lexus.Omotenashi.L0Biz.Models.Visitor;
using Lexus.Omotenashi.Common.DbUtil;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 来店通知サービス
    /// </summary>
    public class NotifyVisitService : BaseService<L0ServiceContext, L0DbAccessContext>, INotifyVisitService
    {
        #region 定数
        /// <summary>
        /// 目的未設定機能有効フラグの設定値マスタ業務ブロックコード
        /// </summary>
        private const string PURPOSE_NOT_SET_BLOCK_CD = "L00";

        /// <summary>
        /// 目的未設定機能有効フラグの設定値マスタ設定値コード
        /// </summary>
        private const string PURPOSE_NOT_SET_SETTING_CD = "0011";

        /// <summary>
        /// 目的未設定機能有効フラグの設定値(有効)
        /// </summary>
        private const string PURPOSE_NOT_SET_ENABLE_VALUE = "1";

        /// <summary>
        /// 目的未設定の来店目的コード
        /// </summary>
        private const string PURPOSE_NOT_SET_MOKUTEKI_CD = "98";

        /// <summary>
        /// 来店通知作成時の通知ID
        /// </summary>
        private const decimal NOTIFY_TUTI_ID = 2330;

        /// <summary>
        /// 入出庫区分：出庫の場合の先頭文字
        /// </summary>
        private const string SYUKKO_PREFIX = "2";

        /// <summary>
        /// 代車来店フラグ
        /// </summary>
        private const string VISIT_BY_LOANER_CAR = "1";

        /// <summary>
        /// 代車ありフラグ
        /// </summary>
        private const string EXISTS_LOANER_CAR = "1";

        #endregion

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public NotifyVisitService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
            //l0ServiceContent = new L0ServiceContext("AC9L20102");
        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 終了コード：正常
        /// </summary>
        private const string ResultCodeSuccess = "0";

        /// <summary>
        /// 終了コード：データチェックエラー(来店通知)
        /// </summary>
        private const string ResultCodeCheckError_Notify = "1001";

        /// <summary>
        /// 終了コード：データチェックエラー(車両)
        /// </summary>
        private const string ResultCodeCheckError_Vehicle = "1002";

        /// <summary>
        /// 終了コード：データチェックエラー(顧客)
        /// </summary>
        private const string ResultCodeCheckError_Customer = "1003";

        /// <summary>
        /// 終了コード：データチェックエラー(徒歩フラグ)
        /// </summary>
        private const string ResultCodeCheckError_FgToho = "1004";
        /// <summary>
        /// 終了コード：データチェックエラー(再来店フラグ)
        /// </summary>
        private const string ResultCodeCheckError_FgSraiten = "1005";
        /// <summary>
        /// 終了コード：データチェックエラー(前回来店日時)
        /// </summary>
        private const string ResultCodeCheckError_DtZraiten = "1006";

        /// <summary>
        /// 終了コード：データ更新エラー(来店通知)
        /// </summary>
        private const string ResultCodeNotificationDbUpdate = "9001";

        /// <summary>
        /// 終了コード：データ更新エラー(来店通知_車両)
        /// </summary>
        private const string ResultCodeVehicleInfoDbUpdate = "9002";

        /// <summary>
        /// 終了コード：データ更新エラー(来店通知_顧客)
        /// </summary>
        private const string ResultCodeCustomerInfoDbUpdate = "9003";

        /// <summary>
        /// 終了コード：データ更新エラー(来店通知_予定)
        /// </summary>
        private const string ResultCodePlanInfoDbUpdate = "9004";

        /// <summary>
        /// 終了コード：データ更新エラー(来店通知_eケア)
        /// </summary>
        private const string ResultCodeEcareInfosDbUpdate = "9005";

        /// <summary>
        /// 終了コード：データ更新エラー(来店通知_予約との紐づけ処理)
        /// </summary>
        private const string ResultCodeConnectedResinfoDbUpdate = "9006";

        /// <summary>
        /// 機能ID(管理モニター（受付PC）)
        /// </summary>
        private const string FunctionCodeUkePc = "SC9A20115";

        /// <summary>
        /// 機能ID(受付iPad)
        /// </summary>
        private const string FunctionCodeUkeiPad = "SC9A20104";

        /// <summary>
        /// 機能ID(iPhone（AppleWatch用))
        /// </summary>
        private const string FunctionCodeUkeAppleWatch = "SC9A20127";

        /// <summary>
        /// 通知ID(来店通知 IC9L20101:ナンバー受信→SC9L20115:来店表示(管理モニター))
        /// </summary>
        private const string TUTI_ID_RAITEN_SC9L20115 = "2100";

        /// <summary>
        /// 通知ID(来店通知 人管理モニター（受付PC）)
        /// </summary>
        private const string TUTI_ID_RAITEN_4200 = "4200";

        /// <summary>
        /// 通知ID(3-3.	駐車エリア管理へ来店通知する)
        /// </summary>
        private const string TUTI_ID_RAITEN_4210 = "4210";

        /// <summary>
        /// 通知ID(管理モニター（受付PC）へ来店通知する（手動追加）)
        /// </summary>
        private const string TUTI_ID_RAITEN_2110 = "2110";

        /// <summary>
        /// 通知ID(来店通知 IC9L20101:ナンバー受信→SC9L20104:来店表示(受付タブレット))
        /// </summary>
        private const string TUTI_ID_RAITEN_SC9L20104 = "2020";

        /// <summary>
        /// 通知ID(来店通知 IC9L20101:ナンバー受信→SC9L20128:来店表示(来店通知(AS、警備用）:AS))
        /// </summary>
        private const string TUTI_ID_RAITEN_SC9L20128_AS = "2090";

        /// <summary>
        /// 通知ID(来店通知 IC9L20101:ナンバー受信→SC9L20128:来店表示(来店通知(AS、警備用）:警備用))
        /// </summary>
        private const string TUTI_ID_RAITEN_SC9L20128_KEIBI = "2091";

        /// <summary>
        /// 通知ID(来店通知 IC9L20101:ナンバー受信→WelcomeBoard)
        /// </summary>
        private const string TUTI_ID_WELCOM_BOARD = "2092";

        /// <summary>
        /// 来店通知メール送信　タイトル
        /// </summary>
        private const string NOTIFY_MAIL_SUBJECT = "NotifyMailSubject";
        /// <summary>
        /// 来店通知メール送信　内容
        /// </summary>
        private const string NOTIFY_MAIL_BODY = "NotifyMailBody";

        /// <summary>
        /// インフォメーションマーク表示
        /// </summary>
        private const string INFORMATION_HYOUJI = "1";

        /// <summary>
        /// インフォメーションマーク非表示
        /// </summary>
        private const string INFORMATION_HIHYOUJI = "0";


        #endregion

        #region プロパティ
        /// <summary>
        /// L0サービスコンテキスト
        /// </summary>
        //private L0ServiceContext l0ServiceContent = null;
        #endregion

        #region 公開関数

        /// <summary>
        /// 来店通知関連処理用のインターフェース
        /// 来店通知情報を作成し、各種端末へ来店通知を実施する
        /// </summary>
        /// <param name="info">来店通知情報データクラス</param>
        /// <param name="isSendMail">メール送信フラグ</param>
        /// <returns>終了コード</returns>
        public string Notify(NotifyVisitInfo info, bool isSendMail = false)
        {
            var methodWatch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            // 1)	入力チェック	
            var InputCheckError = InputCheck(info);
            if (!string.IsNullOrEmpty(InputCheckError))
            {
                return InputCheckError;
            }

            //終了コード
            string retResultCode = string.Empty;

            //来店通知情報
            var notifyEntity = info.Notification;

            // 2)	来店情報の登録
            retResultCode = RegistNotifyVisitinfo(ref info);

            //登録に失敗した場合、終了コードを返却して終了する		
            if (retResultCode != ResultCodeSuccess)
            {
                Log.Info(string.Format("{0} End. DB Update Error elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, methodWatch.Elapsed));
                return retResultCode;
            }

            var customerEntity = info.CustomerInfo;
            var vehicleEntity = info.VehicleInfo;

            // 来店通知時のステータス初期化処理
            SetInitStatusResult result = ServiceContext.VisitorService.SetInitStatus(info.Notification.CdKaisya, info.Notification.CdTenpo, info.Notification.CdRtt, vehicleEntity.CdCstmr.Value, vehicleEntity.CdVcl.Value);

            // 各種端末に通知
            #region AppleWatchへの通知処理
            //※予定リストが存在する場合は、
            //  予定リストテーブルEntity.入出庫区分が「１１、１３、２１、２２」のみである場合は処理をしない
            if (info.TutiIds == null || info.TutiIds.Contains("2090"))
            {
                var sendPushAppWatch = Stopwatch.StartNew();
                Log.Trace(string.Format("{0} AppleWatchへの通知 開始.", MethodBase.GetCurrentMethod().Name));

                List<TVWL101TDTO> planInfoListTarget = new List<TVWL101TDTO>();

                // 入出庫区分「11,13,21,22」以外に絞る
                if (info.PlanInfoList != null && info.PlanInfoList.Count != 0)
                {
                    planInfoListTarget = info.PlanInfoList.FindAll(t =>
                           t.CdNyusyukko != "11"
                        && t.CdNyusyukko != "13"
                        && t.CdNyusyukko != "21"
                        && t.CdNyusyukko != "22"
                    );
                }

                //AF対応で来店リストViewから値を取得したいものを格納する用変数
                string goyomei = string.Empty;          //ご用命
                string mousi = string.Empty;            //申し送り
                string knOkyakumei = string.Empty;      //お客様名カナ
                string kjOkyakumei = string.Empty;      //お客様名漢字
                string knSiyomei = string.Empty;        //使用者名カナ
                string kjSiyomei = string.Empty;        //使用者名漢字
                string newFlg = string.Empty;           //新規フラグ
                string zokusei = string.Empty;          //客属性
                string wTantoTen = string.Empty;        //ウォッチ用担当者/社
                string staffTen = string.Empty;         //担当店舗コード
                string okonomi = string.Empty;          //お好み
                string tantoTs = string.Empty;          //担当TS
                string ryui = string.Empty;             //留意事項
                string recall = string.Empty;           //リコール有無
                decimal CdYoyaku = 0;                  //予約ID 　　　　　　　

                //登録した来店通知情報を取得する
                var registData = this.DbContext.NotifyVisitInfomation.GetNotifyVisitInfo(info.Notification.CdRtt);
                var registRow = registData.Rows[0];

                if (registData.Rows.Count > 0)
                {
                    //情報更新
                    goyomei = registRow["MJ_SNTAGYME"].ToString();
                    mousi = registRow["MJ_MOUSI"].ToString();
                    ryui = registRow["MJ_RYUUI"].ToString();
                    string yoyakuId = registRow["CD_YOYAKU"].ToString();
                    CdYoyaku = string.IsNullOrWhiteSpace(yoyakuId) ? 0 : decimal.Parse(yoyakuId);                     //予約ID
                    //通知名称カナ
                    knOkyakumei = registRow["KN_OKYAKUSE"].ToString().Trim() + registRow["KN_OKYAKUME"].ToString().Trim();      //お客様名カナ
                    kjOkyakumei = registRow["KJ_OKYAKUM"].ToString().Trim();        //お客様名漢字
                    knSiyomei = registRow["KN_SIYOSEI"].ToString().Trim() + registRow["KN_SIYOMEI"].ToString().Trim();        //使用者名カナ
                    kjSiyomei = registRow["KJ_SIYOM"].ToString().Trim();            //使用者名漢字
                    newFlg = registRow["FG_NEW"].ToString();                        //新規フラグ
                    zokusei = registRow["KB_KYAKUZOKUSEI"].ToString();              //客属性
                    wTantoTen = registRow["MJ_WTANTO"].ToString();                  //ウォッチ用担当者/社
                    staffTen = registRow["CD_STAFFTEN"].ToString();                 //担当店舗コード

                    // 担当TS
                    if (IsDispTantoTs(notifyEntity.CdKaisya, notifyEntity.CdTenpo))
                    {
                        tantoTs = registRow["KJ_MEKA"].ToString().Trim();
                    }
                }

                // お好み取得
                if (notifyEntity.CdCstmr != 0)
                {
                    okonomi = this.DbContext.SC9L00243Repository.GetMjRtMemo(notifyEntity.CdCstmr);
                }

                // リコール情報取得
                if (this.IsRecall(notifyEntity.CdKaisya, notifyEntity.CdTenpo, notifyEntity.CdCstmr, notifyEntity.CdVcl))
                {
                    recall = "リコールあり";
                }

                if (info.PlanInfoList == null || info.PlanInfoList.Count == 0      //予約無し
                   || planInfoListTarget.Count != 0)                               //予約ありかつ入出庫区分[11,13]以外が存在
                {

                    // パラメータ配列
                    Dictionary<string, string> Parameter = new Dictionary<string, string>();

                    // 来店通知ID
                    Parameter["TUTI"] = notifyEntity.CdRtt.ToString();
                    // カメラコード
                    Parameter["CAMERACODE"] = notifyEntity.CdGcamera == null ? null : notifyEntity.CdGcamera.Trim().Trim('　');
                    // 来店時刻
                    Parameter["JIKOKU"] = notifyEntity.DtKenti.ToString("yyyy/MM/dd HH:mm:ss");

                    // 顧客表示名称(ｶﾅ)
                    Parameter["KANAMEI"] = ChangeUtility.RemoveCompanyName((string.IsNullOrWhiteSpace(knOkyakumei) ? knSiyomei : knOkyakumei));
                    // 顧客表示名称(漢字)
                    Parameter["KANJIMEI"] = ChangeUtility.RemoveCompanyName((string.IsNullOrWhiteSpace(kjOkyakumei) ? kjSiyomei : kjOkyakumei));
                    // 様不要フラグ
                    Parameter["FGSAMA"] = registRow["FG_NEW"].ToString();

                    if (vehicleEntity != null)
                    {
                        // 車種
                        Parameter["SYASYU"] = vehicleEntity.MjSyamei;
                        // 車色
                        Parameter["IRO"] = vehicleEntity.MjColor;
                        // 留意事項
                        Parameter["RYUI"] = ryui;
                    }
                    // 登録番号
                    Parameter["SYABAN"] = notifyEntity.NoNoseiri;
                    Parameter["SYABAN"] = string.IsNullOrWhiteSpace(Parameter["SYABAN"]) ? string.Empty : Parameter["SYABAN"].PadLeft(4, '0');
                    // 特記事項
                    Parameter["TOKKI"] = (string.IsNullOrWhiteSpace(notifyEntity.KjKyayobi1) ? notifyEntity.KjKyayobi2 :
                                            notifyEntity.KjKyayobi1 + (string.IsNullOrWhiteSpace(notifyEntity.KjKyayobi2) ? string.Empty : "," + notifyEntity.KjKyayobi2));

                    //担当SCまたは店舗
                    Parameter["TANTO"] = wTantoTen;
                    //担当SCコード
                    Parameter["TANTOCODE"] = customerEntity.CdStaff;
                    Parameter["LTCFLG"] = customerEntity.KbLtc;
                    //担当TS
                    Parameter["TANTOTS"] = tantoTs;

                    //自店舗客フラグ
                    Parameter["FGOWN"] = (customerEntity.CdStafften == notifyEntity.CdTenpo ? "1" : "0");

                    //応答キャンセルフラグ
                    Parameter["FGCANCEL"] = string.Empty;

                    //再来店フラグ
                    Parameter["FGSAI"] = notifyEntity.FgSraiten;

                    //もしかしてフラグ
                    Parameter["FGMOSI"] = string.Empty;

                    List<ZyuyoMemoModel> zyuyoMemoList = ServiceContext.ZyuyoMemoService.GetZyuyoMemoList(notifyEntity.CdKaisya, notifyEntity.CdCstmr);
                    Parameter["JUYOMEMO"] = ServiceContext.GeneralPurposeNotification.ToParameterValue(zyuyoMemoList);
                    Parameter["FGJMS"] = zyuyoMemoList.Count > 1 ? "1" : "0";                    
                    //車両画像
                    Parameter["VCLIMAGE"] = string.IsNullOrWhiteSpace(notifyEntity.MjVclpicnm) ? string.Empty : Path.Combine(ConfigurationManager.AppSettings["CarPicturePathAppleWatch"], notifyEntity.MjVclpicnm);                    
                    //予約情報有りの場合
                    if (info.PlanInfoList != null && info.PlanInfoList.Count > 0)
                    {
                        // 来店目的
                        StringBuilder sbMokuteki = new StringBuilder();
                        // 来店目的コード
                        StringBuilder sbMokutekiCd = new StringBuilder();
                        // 活動目的
                        StringBuilder sbKatudo = new StringBuilder();
                        // 予定時間
                        StringBuilder sbYotei = new StringBuilder();
                        // 引渡時間
                        StringBuilder sbHikyotei = new StringBuilder();
                        // メモ
                        StringBuilder sbMem = new StringBuilder();

                        // 来店目的等の複数を文字列結合　null又は空文字又は空白の場合は結合しない
                        foreach (TVWL101TDTO value in info.PlanInfoList)
                        {
                            // 来店目的
                            if (!string.IsNullOrEmpty(value.KjMokuteki) || !string.IsNullOrWhiteSpace(value.KjMokuteki))
                            {
                                sbMokuteki.Append(value.KjTutimoku);
                                sbMokuteki.Append("/");
                            }

                            // 来店目的コード
                            if (!string.IsNullOrEmpty(value.CdMokuteki) || !string.IsNullOrWhiteSpace(value.CdMokuteki))
                            {
                                sbMokutekiCd.Append(value.CdMokuteki);
                                sbMokutekiCd.Append("/");
                            }

                            // 活動目的
                            if (!string.IsNullOrEmpty(value.CdNyusyukko) || !string.IsNullOrWhiteSpace(value.CdNyusyukko))
                            {
                                sbKatudo.Append(this.DbContext.NotifyVisitRepository.GetCdNyusyukko(notifyEntity.CdKaisya, notifyEntity.CdTenpo, value.CdNyusyukko));
                                sbKatudo.Append("/");
                            }

                            // 予定時間
                            if (!string.IsNullOrEmpty(value.DtYoyaku) || !string.IsNullOrWhiteSpace(value.DtYoyaku))
                            {
                                sbYotei.Append(value.DtYoyaku);
                                sbYotei.Append(value.TmYotei);
                                sbYotei.Append("/");
                            }

                            // 引渡時間
                            if (!string.IsNullOrEmpty(value.DdHkyotei) || !string.IsNullOrWhiteSpace(value.DdHkyotei)
                                || !string.IsNullOrEmpty(value.TmHkyotei) || !string.IsNullOrWhiteSpace(value.TmHkyotei))
                            {
                                sbHikyotei.Append(value.DdHkyotei);
                                sbHikyotei.Append(value.TmHkyotei);
                                sbHikyotei.Append("/");
                            }

                            // メモ
                            if (!string.IsNullOrEmpty(value.MjMem) || !string.IsNullOrWhiteSpace(value.MjMem))
                            {
                                sbMem.Append(value.MjMem);
                                sbMem.Append(",");
                            }
                        }

                        // 結合文字列の最後尾の"/"や","を削除
                        // 文字列の長さが0ではない場合
                        if (sbMokuteki.Length != 0)
                        {
                            // 来店目的
                            sbMokuteki.Remove(sbMokuteki.Length - 1, 1);
                        }

                        // 文字列の長さが0ではない場合
                        if (sbMokutekiCd.Length != 0)
                        {
                            // 来店目的
                            sbMokutekiCd.Remove(sbMokutekiCd.Length - 1, 1);
                        }

                        // 文字列の長さが0ではない場合
                        if (sbKatudo.Length != 0)
                        {
                            // 活動目的
                            sbKatudo.Remove(sbKatudo.Length - 1, 1);
                        }

                        // 文字列の長さが0ではない場合
                        if (sbYotei.Length != 0)
                        {
                            // 予定時間
                            sbYotei.Remove(sbYotei.Length - 1, 1);
                        }

                        // 文字列の長さが0ではない場合
                        if (sbHikyotei.Length != 0)
                        {
                            // 引渡時間
                            sbHikyotei.Remove(sbHikyotei.Length - 1, 1);
                        }

                        // 文字列の長さが0ではない場合
                        if (sbMem.Length != 0)
                        {
                            // メモ
                            sbMem.Remove(sbMem.Length - 1, 1);
                        }

                        // 代車情報がある予約情報
                        TVWL101TDTO loanerReservation =
                            info.PlanInfoList.Where(plan => !string.IsNullOrWhiteSpace(plan.NoDnoseiri)) // 代車ありで絞り込み
                                             .OrderBy(plan => plan.CdYoyaku) // 予約IDの若い順
                                             .FirstOrDefault();

                        //来店目的
                        Parameter["MOKUTEKI"] = sbMokuteki.ToString();
                        //来店目的コード
                        Parameter["MOKUTEKICODE"] = sbMokutekiCd.ToString();
                        //活動目的
                        Parameter["KATUDO"] = sbKatudo.ToString();
                        //予定時間
                        Parameter["YOTEI"] = sbYotei.ToString();
                        //入庫時間
                        //Parameter["NYUKO"] = string.Empty;
                        //作業完了時間
                        //Parameter["KANRYO"] = string.Empty;
                        //引渡時間
                        Parameter["HIKYOTEI"] = sbHikyotei.ToString();
                        //メモ（申し送り）
                        Parameter["MOUSIOKURI"] = mousi;
                        //ご用命 
                        Parameter["GOYOMEI"] = goyomei;
                        //お好み
                        Parameter["TEAFAV"] = okonomi;

                        if (loanerReservation == null)
                        {
                            // 代車来店フラグ
                            Parameter["FGDAIRAITEN"] = string.Empty;
                            // 代車ありフラグ
                            Parameter["FGDAIARI"] = string.Empty;
                            // (代車)車種
                            Parameter["DAISYASYU"] = string.Empty;
                            // (代車)車番   
                            Parameter["DAISYABAN"] = string.Empty;
                        }
                        else
                        {
                            // 代車来店フラグ(代車来店の場合true)
                            bool isVisitByLoanerCar = loanerReservation.CdNyusyukko.StartsWith(SYUKKO_PREFIX);

                            // 代車来店フラグ
                            Parameter["FGDAIRAITEN"] = isVisitByLoanerCar
                                                            ? VISIT_BY_LOANER_CAR
                                                            : string.Empty;
                            // 代車ありフラグ
                            Parameter["FGDAIARI"] = isVisitByLoanerCar
                                                        ? string.Empty
                                                        : EXISTS_LOANER_CAR;
                            // (代車)車種
                            Parameter["DAISYASYU"] = loanerReservation.MjDaisyame;
                            // (代車)車番   
                            Parameter["DAISYABAN"] = loanerReservation.NoDnoseiri;
                            Parameter["DAISYABAN"] = Parameter["DAISYABAN"].PadLeft(4, '0');
                        }
                    }
                    //予約情報無しの場合
                    else
                    {
                        // 未来予定有りの場合
                        if (registRow["DD_MIRAIYOTEI"] != DBNull.Value)
                        {
                            // 未来予約日付
                            Parameter["MIRAIDATE"] = registRow["DD_MIRAIYOTEI"].ToString().Substring(4);
                            // 来店目的
                            Parameter["MOKUTEKI"] = registRow["MJ_MIRAIYOTEI"].ToString();
                        }
                    }
                    int count = this.DbContext.GetReservationList.GetOptionReservationCount(info.Notification.CdKaisya, info.Notification.CdTenpo, DateTime.Now.Date.ToString("yyyyMMdd"), info.Notification.NoNoseiri);
                    if (count > 0)
                    {
                        if (count > 1)
                        {
                            Parameter["MOKUTEKI"] = "予約候補複数あり";
                        }
                        else
                        {
                            Parameter["KANJIMEI"] = "候補)" + Parameter["KANJIMEI"];
                        }
                    }
                    // リコール情報有無
                    Parameter["RECALL"] = recall;

                    // 判断情報
                    InformationMarkDisplayJudgeInfo judgeInfo = new InformationMarkDisplayJudgeInfo();
                    // Key項目
                    judgeInfo.Key = notifyEntity.CdRtt.ToString();
                    // メモ
                    judgeInfo.Memo = mousi;
                    // ご用命
                    judgeInfo.Goyomei = goyomei;
                    // 留意事項
                    judgeInfo.Ryuui = ryui;
                    // 顧客予備区分(特記事項渡す、車両予備区分設定の必要無し)
                    judgeInfo.CustomersYobiKbn = Parameter["TOKKI"];
                    // 代車
                    if (Parameter.ContainsKey("FGDAIARI") && Parameter["FGDAIARI"] == EXISTS_LOANER_CAR)
                    {
                        judgeInfo.Daisya = Parameter["FGDAIARI"];
                    }
                    // お好み
                    judgeInfo.Okonomi = okonomi;
                    // リコール
                    judgeInfo.Recall = recall;

                    // インフォメーションマーク表示フラグを取得
                    InformationMarkDisplayResultInfo informDisplayInfo = this.ServiceContext.InformationMarkService.CheckInformationMarkDisplay(info.Notification.CdKaisya, info.Notification.CdTenpo, judgeInfo);
                    Parameter["FGINFOMARK"] = informDisplayInfo.Result ? INFORMATION_HYOUJI : INFORMATION_HIHYOUJI;

                    //3-1.	iPhone（AS用)へ来店通知する
                    Log.Trace(" iPhone（AppleWatch用)へ来店通知 開始");
                    SendPush(notifyEntity.CdKaisya, notifyEntity.CdTenpo, TUTI_ID_RAITEN_SC9L20128_AS, Parameter);
                    Log.Trace(" iPhone（AppleWatch用)へ来店通知 終了");
                }
                Log.Trace(string.Format("{0} AppleWatchへの通知 終了. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, sendPushAppWatch.Elapsed));
                sendPushAppWatch.Stop();
            }
            #endregion

            #region ReceptionBoardへの通知処理
            var sendPushRecepBoard = Stopwatch.StartNew();
            Log.Trace(string.Format("{0} ReceptionBoardへのPush通知 開始.", MethodBase.GetCurrentMethod().Name));
            //  ReceptionBoardへ来店通知(ゲートカメラ検知)
            if (info.TutiIds == null || info.TutiIds.Contains(TUTI_ID_RAITEN_SC9L20115))
            {
                Log.Trace("  ReceptionBoardへ来店通知(ゲートカメラ検知) 開始");
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                // 来店通知ID
                parameters["CAMERACODE"] = notifyEntity.CdGcamera.Trim();
                parameters["TUTI"] = notifyEntity.CdRtt.ToString();
                SendPush(notifyEntity.CdKaisya, notifyEntity.CdTenpo, TUTI_ID_RAITEN_SC9L20115, parameters);
                Log.Trace("  ReceptionBoardへ来店通知(ゲートカメラ検知) 終了");
            }

            //  ReceptionBoardへ来店通知(手動作成)
            if (info.TutiIds != null && info.TutiIds.Contains(TUTI_ID_RAITEN_2110))
            {
                Log.Trace(" ReceptionBoardへ来店通知(手動作成) 開始");
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                // 来店通知ID
                parameters["CAMERACODE"] = notifyEntity.CdGcamera.Trim();
                SendPush(notifyEntity.CdKaisya, notifyEntity.CdTenpo, TUTI_ID_RAITEN_2110, parameters);
                Log.Trace(" ReceptionBoardへ来店通知(手動作成) 終了");
            }
            Log.Trace(string.Format("{0} ReceptionBoardへのPush通知 終了. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, sendPushRecepBoard.Elapsed));
            sendPushRecepBoard.Stop();
            #endregion

            #region SMB入庫連携処理
            //4-4.SMB入庫連携	
            if (info.PlanInfoList != null && info.PlanInfoList.Exists(t => (!string.IsNullOrEmpty(t.CdNyusyukko) && t.CdNyusyukko.StartsWith("1"))))
            {
                try
                {
                    var linkSmb = Stopwatch.StartNew();
                    Log.Info(string.Format("{0} SMB入庫連携 開始.", MethodBase.GetCurrentMethod().Name));

                    //引数.予定リストテーブルEntityの入出庫区分が"1"で始まる件数＞0の場合、SMB入庫連携を実施する
                    var list = info.PlanInfoList.Where(t => (!string.IsNullOrEmpty(t.CdNyusyukko) && t.CdNyusyukko.StartsWith("1")) && t.CdSmbyoyaku != null && t.CdSmbyoyaku != "0");
                    //<LOOP>上記該当する予定数分のループ	
                    //会社コードDBの販売店コードを取得する
                    string hanbaitenCode = null;
                    string lexhanCode = null;
                    this.DbContext.NotifyVisitRepository.GetHanbaitenCode(notifyEntity.CdKaisya, notifyEntity.CdTenpo, ref hanbaitenCode, ref lexhanCode);

                    //JP-21-111-01_M1115301_ステータス更新（入庫状況更新）Webサービス
                    SMB.I46C5301 smbService = new SMB.I46C5301();
                    //「JP-21-111-01_M1115301_ステータス更新（入庫状況更新）Webサービス」の実行URL取得

                    // 2018/09/14 おもてなし-1008対応 ken.takeuchi START
                    //smbService.Url = ConfigurationManager.AppSettings["URL_SMB_UpdateNyuko"];

                    // システムURLマスタ取得
                    SystemUrlMasterModel url = this.ServiceContext.SystemUrlMaster.GetSystemUrlMaster(notifyEntity.CdKaisya, notifyEntity.CdTenpo, L0Constant.TVWL037MConst.KB_URL.NyuukoRenkei);

                    //システムURLマスタがNULLでない　かつ　システムURLがNULLor空文字でなければ
                    //システムURL設定
                    if (url != null && !string.IsNullOrWhiteSpace(url.MjUrl))
                    {
                        smbService.Url = url.MjUrl;

                        foreach (var item in list)
                        {
                            Log.Info(string.Format("SMB入庫連携 Webサービスを呼出 param: hanbaitenCode={0}, kaisyaCode={1}, tenpoCode={2}, yoyakuId={3}, userId={4}, url={5}", hanbaitenCode, notifyEntity.CdKaisya, notifyEntity.CdTenpo, long.Parse(item.CdSmbyoyaku), "GateCam@" + lexhanCode, url.MjUrl));
                            smbService.UpdateNyuko(hanbaitenCode, notifyEntity.CdKaisya, notifyEntity.CdTenpo, long.Parse(item.CdSmbyoyaku), "GateCam@" + lexhanCode);
                        }
                    }
                    //システムURL設定なし　ログ出力
                    else
                    {
                        Log.Info(string.Format("SMB入庫連携なし"));
                    }
                    // 2018/09/14 おもてなし-1008対応 ken.takeuchi END

                    Log.Info(string.Format("{0} SMB入庫連携 終了. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, linkSmb.Elapsed));
                    linkSmb.Stop();
                }
                catch (Exception)
                {
                    // SMB入庫連携でエラーが起こった場合、後続処理を行う
                }
            }
            #endregion

            #region 来店通知eMail送信処理
            //3-3.	来店通知eMailを送信する
            if (isSendMail)
            {
                try
                {

                    var sendMail = Stopwatch.StartNew();
                    Log.Trace(string.Format("{0} 担当SCへの来店通知eMail送信 開始", MethodBase.GetCurrentMethod().Name));

                    var CdMail = this.ServiceContext.SettingMaster.GetSettingMaster(notifyEntity.CdKaisya,
                        notifyEntity.CdTenpo, "L02", "0001");

                    if (CdMail != null && !string.IsNullOrWhiteSpace(CdMail.SettingValue))
                    {
                        var CdMailSetting = this.DbContext.NotifyVisitRepository.GetMailSettingMaster(
                            notifyEntity.CdKaisya, notifyEntity.CdTenpo);
                        if (CdMailSetting.Rows.Count > 0)
                        {
                            var CdMailSettingBM =
                                this.DbContext.NotifyVisitRepository.GetMailSettingBMMaster(notifyEntity.CdKaisya,
                                    notifyEntity.CdTenpo, "L02", CdMail.SettingValue);

                            if (CdMailSettingBM.Rows.Count > 0)
                            {
                                // おもてなし_顧客基本.担当SCのメールアドレスを取得する
                                var recipientMail =
                                    this.DbContext.NotifyVisitRepository.GetMailAddress(notifyEntity.CdKaisya,
                                        notifyEntity.CdTenpo, customerEntity.CdStaff);

                                if (!string.IsNullOrEmpty(recipientMail))
                                {
                                    //設定値マスタ取得APIからメール送信設定を取得する

                                    //Subjectフォーマット
                                    var subjectFormat = CdMailSettingBM.Rows[0]["MJ_SUBJECT"].ToString();
                                    //Bodyフォーマット
                                    var bodyFormat = CdMailSettingBM.Rows[0]["MJ_BODY"].ToString();

                                    //件名
                                    var subject = subjectFormat != null ? subjectFormat : string.Empty;
                                    StringFormatKey2Value(ref subject, "KJ_SIYOM",
                                        string.IsNullOrWhiteSpace(notifyEntity.KjSiyom)
                                            ? notifyEntity.KjOkyakum
                                            : notifyEntity.KjSiyom);
                                    StringFormatKey2Value(ref subject, "MJ_UMOKUTEKI",
                                        string.IsNullOrWhiteSpace(notifyEntity.MjRtmokuteki)
                                            ? string.Empty
                                            : string.Format("({0})", notifyEntity.MjRtmokuteki));

                                    string mjKatudo = string.Empty;
                                    if (info.PlanInfoList != null && info.PlanInfoList.Count != 0)
                                    {
                                        info.PlanInfoList.Sort((a, b) =>  int.Parse(a.CdMokuteki) - int.Parse(b.CdMokuteki));
                                        mjKatudo = this.DbContext.NotifyVisitRepository.GetCdNyusyukko(
                                            notifyEntity.CdKaisya, notifyEntity.CdTenpo, info.PlanInfoList[0].CdNyusyukko);
                                    }

                                    //内容
                                    var body = bodyFormat != null ? bodyFormat : string.Empty;
                                    StringFormatKey2Value(ref body, "DT_KENTI",
                                        ((DateTime)notifyEntity.DtKenti).ToString("yyyy年MM月dd日 HH:mm"));
                                    StringFormatKey2Value(ref body, "KJ_OKYAKUM", notifyEntity.KjOkyakum);
                                    if (!string.IsNullOrEmpty(notifyEntity.KjSiyom) &&
                                        !string.IsNullOrEmpty(notifyEntity.KjOkyakum) &&
                                        notifyEntity.KjSiyom != notifyEntity.KjOkyakum)
                                    {
                                        StringFormatKey2Value(ref body, "KJ_SIYOM", "(使用者：" + notifyEntity.KjSiyom + ")");
                                    }
                                    else
                                    {
                                        StringFormatKey2Value(ref body, "KJ_SIYOM", string.Empty);
                                    }

                                    if (string.IsNullOrWhiteSpace(notifyEntity.MjRtmokuteki))
                                    {
                                        StringFormatKey2Value(ref body, "MJ_RTMOKUTEKI", "予約無し");
                                    }
                                    else
                                    {
                                        StringFormatKey2Value(ref body, "MJ_RTMOKUTEKI", notifyEntity.MjRtmokuteki);
                                    }
                                    StringFormatKey2Value(ref body, "MJ_KATUDO", mjKatudo);
                                    StringFormatKey2Value(ref body, "MJ_SYASYU", notifyEntity.MjSyasyu);
                                    StringFormatKey2Value(ref body, "MJ_COLOR", notifyEntity.MjColor);
                                    StringFormatKey2Value(ref body, "KJ_RIKUSIM", notifyEntity.KjRikusim);
                                    StringFormatKey2Value(ref body, "KB_NOSYASYU", notifyEntity.KbNosyasyu);
                                    StringFormatKey2Value(ref body, "CD_NOGYOTAI", notifyEntity.CdNogyotai);
                                    StringFormatKey2Value(ref body, "NO_NOSEIRI", notifyEntity.NoNoseiri);

                                    SendGMail(recipientMail, CdMailSettingBM.Rows[0]["MJ_FROM"].ToString(),
                                        CdMailSettingBM.Rows[0]["MJ_REPLYTO"].ToString(), CdMailSetting, subject, body,
                                        new Attachment[] { });
                                }
                            }
                        }
                    }
                    Log.Trace(string.Format("{0} 担当SCへの来店通知eMail送信 終了 elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, sendMail.Elapsed));
                    sendMail.Stop();
                }
                catch (Exception e)
                {
                    // メール送信でエラーが起こった場合、エラーをログに出力して後続処理を行う
                    Log.Error(e.Message);
                    Log.Error(e.StackTrace);
                }
            }
            #endregion

            #region CustomerInfoBoardへの通知処理
            var sendPushCustBoard = Stopwatch.StartNew();
            Log.Trace(string.Format("{0} CustomerInfoBoardに更新Push通知を送信 開始", MethodBase.GetCurrentMethod().Name));
            SendPushToStoreManagement(notifyEntity.CdKaisya
                                    , notifyEntity.CdTenpo
                                    , NOTIFY_TUTI_ID
                                    , notifyEntity.CdRtt
                                    , notifyEntity.CdCstmr
                                    , notifyEntity.CdVcl
                                    , result.resultInitData.FloorCd);

            //AC9L30331_顧客情報更新通知：SendNotifyUpdateCustomerInfoメソッドを実施する
            // 当API がWatchへの通知：4260を送信
            ServiceContext.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(
                notifyEntity.CdKaisya,
                notifyEntity.CdTenpo,
                notifyEntity.CdRtt,
                false);
            Log.Trace(string.Format("{0} CustomerInfoBoardに更新Push通知を送信 終了 elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, sendPushCustBoard.Elapsed));
            sendPushCustBoard.Stop();
            #endregion

            #region WelcomBoardへの通知処理

            var sendPushWelcomBoard = Stopwatch.StartNew();
            Log.Trace(string.Format("{0} WelcomeBoardに更新Push通知を送信 開始", MethodBase.GetCurrentMethod().Name));

            //設定マスタからウェルカムボード利用フラグを取得する
            var welcomeBoardFlg = this.ServiceContext.SettingMaster.GetSettingMaster(
                                        notifyEntity.CdKaisya, 
                                        notifyEntity.CdTenpo, 
                                        L0Constant.TVWL003MConst.L2.CdGmBlock, 
                                        L0Constant.TVWL003MConst.L2.EnableWelcomeBoardFlg.CdSetting);
            //ウェルカムボード利用フラグが有効な場合、ウェブサイトへPUSH送信する
            if (welcomeBoardFlg != null && welcomeBoardFlg.SettingValue == L0Constant.TVWL003MConst.L2.EnableWelcomeBoardFlg.On)
            {
                // Push通知
                SendPush(notifyEntity.CdKaisya, notifyEntity.CdTenpo, TUTI_ID_WELCOM_BOARD);
            }

            Log.Trace(string.Format("{0} WelcomeBoardに更新Push通知を送信 終了 elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, sendPushWelcomBoard.Elapsed));
            sendPushWelcomBoard.Stop();

            #endregion

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, methodWatch.Elapsed));
            return retResultCode;
        }

        /// <summary>
        /// リコール情報取得共通化
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdVcl">車両ID</param>
        /// <returns></returns>
        public bool IsRecall(string CdKaisya, string CdTenpo, decimal CdCstmr, decimal CdVcl)
        {
            bool recall = false;

            if (CdCstmr != 0 && CdVcl != 0)
            {
                // 設定値マスタより「来店通知リコール情報送信区分」を取得する
                var settingData =
                    this.ServiceContext.SettingMaster.GetSettingMaster(
                        CdKaisya,
                        CdTenpo,
                        L0Constant.TVWL003MConst.L0.CdGmBlock,
                        L0Constant.TVWL003MConst.L0.EnableRecallInfoVisitNoticeKbn.CdSetting);

                // 来店通知リコール情報送信区分
                string isSendRecall = L0Constant.TVWL003MConst.L0.EnableRecallInfoVisitNoticeKbn.Off;
                if (settingData == null || string.IsNullOrWhiteSpace(settingData.SettingValue))
                {
                    isSendRecall = L0Constant.TVWL003MConst.L0.EnableRecallInfoVisitNoticeKbn.Off;
                }
                else
                {
                    isSendRecall = settingData.SettingValue.Trim();
                }

                // リコール情報を送信する場合、リコール有無を取得
                if (L0Constant.TVWL003MConst.L0.EnableRecallInfoVisitNoticeKbn.On.Equals(isSendRecall))
                {
                    if (this.ServiceContext.OmotenashiSyaryoService.HasRecall(CdVcl, CdCstmr))
                    {
                        // リコール情報が存在する場合
                        recall = true;
                    }
                }
            }

            return recall;
        }

        // TODO
        // これ以降の処理はL2のナンバー受信と共通化したほうがいい

        /// <summary>
        /// 車両ID採番
        /// </summary>
        /// <returns>車両ID</returns>
        public decimal GetVclCd()
        {
            return this.DbContext.NotifyVisitRepository.GetVclCd();
        }

        /// <summary>
        /// 顧客ID採番
        /// </summary>
        /// <returns>顧客ID</returns>
        public decimal GetCstmrCd()
        {
            return this.DbContext.NotifyVisitRepository.GetCstmrCd();
        }

        /// <summary>
        /// 来店通知物理削除
        /// </summary>
        /// <returns>車両ID</returns>
        public int DeleteRaitentuti(NotifyVisitModel notifyVisitModel)
        {
            if (DbContext.Connection.State != System.Data.ConnectionState.Open)
            {
                DbContext.Connection.Open();
            }
            using (var transaction = DbContext.Connection.BeginTransaction())
            {
                try
                {
                    //来店通知物理削除
                    int cnt = this.DbContext.NotifyVisitRepository.DeleteRaitenTuti(notifyVisitModel.CdRtt, transaction);
                    //申し送りリスト紐づけ解除
                    int TVWL022Tcnt = this.DbContext.NotifyVisitRepository.UpdateTVWL022T(notifyVisitModel.CdKaisya, notifyVisitModel.CdTenpo,notifyVisitModel.CdRtt,notifyVisitModel.CdVcl,notifyVisitModel.CdCstmr, transaction);
                }
                catch (Exception)
                {
                    transaction.Rollback();
                }

                transaction.Commit();
            }
            return 0;
        }

        /// <summary>
        /// ai21、またはi-CROP-Jの顧客予備区分のタイトルと値名称の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="ai21Kbn">true:ai21 false:i-CROP-J</param>
        /// <param name="CdDcstmr">顧客ID</param>
        /// <param name="customerEntity">顧客Entity</param>
        /// <returns></returns>
        public void GetCustomersYobiKbn(string kaisyaCd, string tenpoCd, bool ai21Kbn, string CdDcstmr, string CdNorikusi, string KbNosyasyu, string CdNogyotai, string NoNoseiri, ref TVWL010TDTO customerEntity)
        {
            string logictype = string.Empty;
            try
            {
                L0ServiceContext l0ServiceContext = new L0ServiceContext(ProgramId, this.ServiceContext.HanbaitenCd);
                var column1 = l0ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L00", "0001") ?? new SettingMasterModel();
                var kbnId1 = l0ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L00", "0002") ?? new SettingMasterModel();
                var column2 = l0ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L00", "0003") ?? new SettingMasterModel();
                var kbnId2 = l0ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L00", "0004") ?? new SettingMasterModel();
                var syakyaKbn1 = l0ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L00", "0017") ?? new SettingMasterModel();
                var syakyaKbn2 = l0ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, "L00", "0018") ?? new SettingMasterModel();

                if (column1.SettingValue == null
                    && column2.SettingValue == null)
                {
                    return;
                }
                if (syakyaKbn1.SettingValue == "1")
                {
                    logictype = "001";
                    //顧客予備区分のタイトルと値名称の取得  i-CROP-J
                    var yobiKbnInfo = this.DbContext.NotifyVisitRepository.GetCustomersYobiKbn(
                       kaisyaCd, CdDcstmr, ai21Kbn,
                        "02", kbnId1.SettingValue, column1.SettingValue,
                        null, null, null);
                    var yobiDto = new TVWL010TDTO();
                    Common.DbUtil.CommonUtil.SetDTOValueFromDataTable(yobiDto, yobiKbnInfo);
                    customerEntity.KjKyayobi1 = yobiDto.KjKyayobi1;
                    customerEntity.KjKyyobit1 = yobiDto.KjKyyobit1;
                }
                else if (syakyaKbn1.SettingValue == "2" 
                            && !string.IsNullOrEmpty(CdNorikusi)
                            && !string.IsNullOrEmpty(KbNosyasyu)
                            && !string.IsNullOrEmpty(CdNogyotai)
                            && !string.IsNullOrEmpty(NoNoseiri))
                {
                    logictype = "002";
                    //車両予備区分のタイトルと値名称の取得  i-CROP-J
                    var yobiKbnInfo = this.DbContext.NotifyVisitRepository.GetCarYobiKbn(
                       kaisyaCd, CdDcstmr, CdNorikusi, KbNosyasyu, CdNogyotai, NoNoseiri, ai21Kbn,
                        "02", kbnId1.SettingValue, column1.SettingValue,
                        null, null, null);
                    var yobiDto = new TVWL010TDTO();
                    Common.DbUtil.CommonUtil.SetDTOValueFromDataTable(yobiDto, yobiKbnInfo);
                    customerEntity.KjKyayobi1 = yobiDto.KjKyayobi1;
                    customerEntity.KjKyyobit1 = yobiDto.KjKyyobit1;

                }
                else
                {
                    logictype = "003";
                    customerEntity.KjKyayobi1 = string.Empty;
                    customerEntity.KjKyyobit1 = string.Empty;
                }

                if (syakyaKbn2.SettingValue == "1")
                {
                    logictype = "004";
                    //顧客予備区分のタイトルと値名称の取得  i-CROP-J
                    var yobiKbnInfo = this.DbContext.NotifyVisitRepository.GetCustomersYobiKbn(
                       kaisyaCd, CdDcstmr, ai21Kbn,
                        null, null, null,
                        "02", kbnId2.SettingValue, column2.SettingValue);
                    var yobiDto = new TVWL010TDTO();
                    Common.DbUtil.CommonUtil.SetDTOValueFromDataTable(yobiDto, yobiKbnInfo);
                    customerEntity.KjKyayobi2 = yobiDto.KjKyayobi2;
                    customerEntity.KjKyyobit2 = yobiDto.KjKyyobit2;
                }
                else if (syakyaKbn2.SettingValue == "2"
                            && !string.IsNullOrEmpty(CdNorikusi)
                            && !string.IsNullOrEmpty(KbNosyasyu)
                            && !string.IsNullOrEmpty(CdNogyotai)
                            && !string.IsNullOrEmpty(NoNoseiri))
                {
                    logictype = "005";
                    //車両予備区分のタイトルと値名称の取得  i-CROP-J
                    var yobiKbnInfo = this.DbContext.NotifyVisitRepository.GetCarYobiKbn(
                       kaisyaCd, CdDcstmr, CdNorikusi, KbNosyasyu, CdNogyotai, NoNoseiri, ai21Kbn,
                        null, null, null,
                        "02", kbnId2.SettingValue, column2.SettingValue);
                    var yobiDto = new TVWL010TDTO();
                    Common.DbUtil.CommonUtil.SetDTOValueFromDataTable(yobiDto, yobiKbnInfo);
                    customerEntity.KjKyayobi2 = yobiDto.KjKyayobi2;
                    customerEntity.KjKyyobit2 = yobiDto.KjKyyobit2;
                }
                else
                {
                    logictype = "006";
                    customerEntity.KjKyayobi2 = string.Empty;
                    customerEntity.KjKyyobit2 = string.Empty;
                }
            }
            catch (Exception)
            {
                Log.Error(string.Format("NotifyVisitService.GetCustomersYobiKbn IsError LogicRoot:{0}", logictype));

                throw;
            }
        }

        /// <summary>
        /// ai21、またはi-CROP-Jの検索結果.お客様コードからおもてなし顧客基本を検索
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="CdDcstmr"></param>
        /// <returns></returns>
        public DataTable GetCarAndCostomerInfoListForOmtns(string kaisyaCd, string CdDcstmr)
        {
            L0DbAccessContext l0DbCon = new L0DbAccessContext(this.ProgramId);
            l0DbCon.SetCdHanbaitenFunc(() => this.ServiceContext.HanbaitenCd);

            DataTable dtOmtns = l0DbCon.SC9L00402.GetCarAndCostomerInfoListForOmtns(
                        kaisyaCd, null, null, null, null, null, null, null, null, null, CdDcstmr, null);

            if (dtOmtns == null || dtOmtns.Rows.Count == 0)
            {
                return null;
            }
            return dtOmtns;
        }


        /// <summary>
        /// 来店通知から複製先店舗の来店通知を検索
        /// </summary>
        /// <param name="notifyVisitModel">来店通知</param>
        /// <returns>複製先の来店通知</returns>
        public NotifyVisitModel GetCopyRaitenTuti(NotifyVisitModel notifyVisitModel, VisitPurposeModel copyReservation)
        {
            NotifyVisitModel copyNotifyVisitModel = new NotifyVisitModel();

            DataTable dt = new DataTable();

            dt = this.DbContext.NotifyVisitRepository.GetCopyRaitenTuti(copyReservation.CdKaisya, copyReservation.CdTenpo,
                notifyVisitModel.DtKenti, notifyVisitModel.KjRikusim, notifyVisitModel.KbNosyasyu, notifyVisitModel.CdNogyotai, notifyVisitModel.NoNoseiri);
            if(dt == null || dt.Rows.Count == 0)
            {
                return null;
            }
            CommonUtil.SetDTOValueFromDataTable(copyNotifyVisitModel,dt);

            return copyNotifyVisitModel;
        }

        /// <summary>
        /// 複製先予約の予約IDから複製先店舗の来店通知を検索
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="dtKenti">検知日時</param>
        /// <returns></returns>
        public NotifyVisitModel GetCopyRaitenTutiFromYoyaku(string CdKaisya, string CdTenpo, decimal cdYoyaku, DateTime dtKenti)
        {
            NotifyVisitModel copyNotifyVisitModel = new NotifyVisitModel();

            DataTable dt = new DataTable();

            dt = this.DbContext.NotifyVisitRepository.GetCopyRaitenTutiFromYoyaku(CdKaisya,CdTenpo,cdYoyaku, dtKenti);
            if (dt == null || dt.Rows.Count == 0)
            {
                return null;
            }
            CommonUtil.SetDTOValueFromDataTable(copyNotifyVisitModel, dt);

            return copyNotifyVisitModel;
        }


        /// <summary>
        /// 来店通知と予約の紐づけ
        /// </summary>
        /// <param name="notifyVisitModel">来店通知</param>
        /// <param name="Reservation">予約</param>
        /// <returns></returns>
        public string ConnectRaitenTutiToReservation(NotifyVisitModel notifyVisitModel, VisitPurposeModel Reservation)
        {
            Log.Trace(string.Format("ConnectRaitenTutiToReservation Begin."));
            var watch = Stopwatch.StartNew();

            string resultCode = ResultCodeSuccess;
            TVWL225TDTO updateres = new TVWL225TDTO();

            try
            {
                List<ReservationDTO> reservations = new List<ReservationDTO>();
                reservations = this.DbContext.GetReservationList.GetReservationList(Reservation.CdKaisya, Reservation.CdTenpo, Reservation.DtYoyaku, Reservation.CdVcl, Reservation.CdCstmr);
                var targetReservations = reservations.Where(model => (model.CdStatus == "01" || model.CdStatus == null));
                
                // 来店目的の数、予約リストテーブルを生成
                List<TVWL101TDTO> reservationEntityList = new List<TVWL101TDTO>();
                foreach (ReservationDTO item in targetReservations)
                {
                    // 予定リストテーブルEntityを生成
                    reservationEntityList.Add(new TVWL101TDTO()
                    {
                        CdYoyaku = string.IsNullOrWhiteSpace(item.CdYoyaku) ? 0 : decimal.Parse(item.CdYoyaku),
                        CdKaisya = item.CdKaisya,
                        CdTenpo = item.CdTenpo,
                        CdOkyaku = item.CdOkyaku,
                        CdSmbyoyaku = item.CdSmbyoyaku,
                        DtYoyaku = item.DtYoyaku,
                        TmYotei = item.TmYotei,
                        KnOkyakuse = item.KnOkyakuse,
                        KnOkyakume = item.KnOkyakume,
                        KjOkyakum1 = item.KjOkyakum1,
                        KjOkyakum2 = item.KjOkyakum2,
                        CdNorikusi = item.CdNorikusi,
                        KjRikusim = item.KjRikusim,
                        KbNosyasyu = item.KbNosyasyu,
                        CdNogyotai = item.CdNogyotai,
                        NoNoseiri = item.NoNoseiri,
                        MjSyamei = item.MjSyamei,
                        KjColor = item.KjColor,
                        CdColor = item.CdColor,
                        KjSyaryopoint = item.KjSyaryopoint,
                        CdMokuteki = item.CdMokuteki,
                        KjMokuteki = item.MjMokup,
                        KjTutimoku = item.MjMokua,
                        CdNyusyukko = item.CdNyushukko,
                        MjDaisyame = item.MjDaisyame,
                        KjDrikusim = item.KjDrikusim,
                        KbDnosyasyu = item.KbDnosyasyu,
                        CdDnogyotai = item.CdDnogyotai,
                        NoDnoseiri = item.NoDnoseiri,
                        KjHantenpo = item.KjHantenpo,
                        KjTanto = item.KjTanto,
                        KjMeka = item.KjMeka,
                        DdSyknmanr = item.DdSyknmanr,
                        DdSyodotor = item.DdSyodotor,
                        MjMem = item.MjMem,
                        MjSiyosya = item.MjSiyosya,
                        CdStatus = item.CdStatus,
                        CdVcl = string.IsNullOrWhiteSpace(item.CdVcl) ? 0 : decimal.Parse(item.CdVcl),
                        CdCstmr = string.IsNullOrWhiteSpace(item.CdCstmr) ? 0 : decimal.Parse(item.CdCstmr),
                        CdTodoid = string.IsNullOrWhiteSpace(item.CdTodoid) ? 0 : decimal.Parse(item.CdTodoid),
                        CdTntsc = item.CdTntsc,
                        NoTel = item.NoTel,
                        DdHkyotei = item.DdHkyotei,
                        TmHkyotei = item.TmHkyotei,
                        MjSntagyme = item.MjSntagyme,
                        DdSgyoed = item.DdSgyoed,
                        TmSgyoed = item.TmSgyoed
                    });
                }
                // 予定情報よりおもてなし顧客Entity生成
                TVWL101TDTO firstRow = reservationEntityList.First();
                L0ServiceContext l0ServiceContext = new L0ServiceContext(ProgramId, this.ServiceContext.HanbaitenCd);
                TVWL010TDTO customerEntity = l0ServiceContext.NotifyVisitInfomationService.GetCustomerInfo(firstRow.CdCstmr);

                // 予定情報よりおもてなし車両Entityを生成
                TVWL011TDTO carEntity = l0ServiceContext.NotifyVisitInfomationService.GetCarInfo(firstRow.CdVcl, firstRow.CdCstmr);

                //アップデートする通知エンティティ作成
                updateres.CdYoyaku = firstRow.CdYoyaku;
                updateres.CdKaisya = notifyVisitModel.CdKaisya;
                updateres.CdTenpo = notifyVisitModel.CdTenpo;
                updateres.KnOkyakuse = String.IsNullOrEmpty(customerEntity.KnOkyakuse) ? "" : customerEntity.KnOkyakuse;
                updateres.KnOkyakume = String.IsNullOrEmpty(customerEntity.KnOkyakume) ? "" : customerEntity.KnOkyakume;
                updateres.KjOkyakum = String.IsNullOrEmpty(customerEntity.KjOkyakum) ? "" : customerEntity.KjOkyakum;
                updateres.CdUmokuteki = firstRow.CdMokuteki;
                updateres.MjUmokuteki = firstRow.KjMokuteki;
                updateres.MjMem = firstRow.MjMem;
                updateres.CdCstmr = carEntity.CdCstmr == null ? 0 : Convert.ToDecimal(carEntity.CdCstmr);
                updateres.CdTodoid = firstRow.CdTodoid;
                updateres.DdUmodori = firstRow.DdHkyotei;
                updateres.TmUmodori = firstRow.TmHkyotei;
                updateres.DdSgyoed = firstRow.DdSgyoed;
                updateres.TmSgyoed = firstRow.TmSgyoed;
                updateres.MjSntagyme = firstRow.MjSntagyme;
                updateres.KjKyyobit1 = customerEntity.KjKyyobit1;
                updateres.KjKyayobi1 = customerEntity.KjKyayobi1;
                updateres.KjKyyobit2 = customerEntity.KjKyyobit2;
                updateres.KjKyayobi2 = customerEntity.KjKyayobi2;

                if(firstRow.DdSyodotor == default(DateTime))
                {
                    updateres.DtShodo = null;
                }
                else
                {
                    updateres.DtShodo = firstRow.DdSyodotor;
                }

                updateres.MjSyasyu = carEntity.MjSyamei;
                updateres.MjColor = carEntity.MjColor;

                int i = 0;
                foreach(var item in reservationEntityList)
                {
                    if(i == 0)
                    {
                        updateres.MjRtmokuteki = item.KjMokuteki;
                    }
                    else
                    {
                        updateres.MjRtmokuteki = updateres.MjRtmokuteki + "/" + item.KjMokuteki;
                    }
                    i++;
                }

                if (reservationEntityList.Count>1)
                {
                    //複数目的
                    updateres.FgYoyaku = L2Constant.TVWL225TConst.FG_YOYAKU.MultipleItems;
                }
                else
                {
                    updateres.FgYoyaku = L2Constant.TVWL225TConst.FG_YOYAKU.OneItem;
                }

                updateres.CdVcl = carEntity.CdVcl == null ? 0 : Convert.ToDecimal(carEntity.CdVcl);
                updateres.CdRtt = notifyVisitModel.CdRtt;

                //お客様同一フラグ
                var kanrencstmr = this.DbContext.NotifyVisitRepository.GetCdkanrencstmr(updateres.CdVcl, updateres.CdCstmr);
                if (kanrencstmr == updateres.CdCstmr)
                {
                    updateres.KbOnaji = L2Constant.TVWL225TConst.KB_ONAJI.Same;
                }
                else
                {
                    updateres.KbOnaji = L2Constant.TVWL225TConst.KB_ONAJI.NotSame;
                }


                //使用者名カナ姓、使用者名カナ名、使用者名漢字
                var siyosyaMe = this.DbContext.NotifyVisitRepository.GetSiyosyaMe(kanrencstmr);
                if (siyosyaMe != null && siyosyaMe.Rows.Count > 0)
                {
                    updateres.KnSiyosei = siyosyaMe.Rows[0]["KN_OKYAKUSE"].ToString();
                    updateres.KnSiyomei = siyosyaMe.Rows[0]["KN_OKYAKUME"].ToString();
                    updateres.KjSiyom = siyosyaMe.Rows[0]["KJ_OKYAKUM"].ToString();
                }

                //担当SC名、担当SCペア名
                updateres.KjTanscmei = this.DbContext.NotifyVisitRepository.GetStaffMe(updateres.CdKaisya, updateres.CdTenpo, customerEntity.CdStaff);
                updateres.KjTanscpmei = this.DbContext.NotifyVisitRepository.GetPStaffMe(updateres.CdKaisya, updateres.CdTenpo, customerEntity.CdStaff);

                //購入店舗名
                updateres.MjKonyutenpo = this.DbContext.NotifyVisitRepository.GetMjKonyutenpo(updateres.CdVcl, updateres.CdCstmr);

                //新規フラグ 新規ではないので0
                updateres.FgNew = L2Constant.TVWL225TConst.FG_NEW.Existing;

                //来店予定有フラグ 
                updateres.FgYotei = L2Constant.TVWL225TConst.FG_YOTEI.On;

                //留意事項有無フラグ
                updateres.FgRyuui = this.DbContext.NotifyVisitRepository.GetFgRyuui(updateres.CdKaisya, updateres.CdTenpo, updateres.CdVcl, updateres.CdCstmr, null);
                if (string.IsNullOrEmpty(updateres.FgRyuui))
                {
                    updateres.FgRyuui = L2Constant.TVWL225TConst.FG_RYUUI.Off;
                }
                else
                {
                    updateres.FgRyuui = L2Constant.TVWL225TConst.FG_RYUUI.On;
                }

                //特別関係有無フラグ
                if (string.IsNullOrWhiteSpace(updateres.KjKyayobi1) && string.IsNullOrWhiteSpace(updateres.KjKyayobi2))
                {
                    updateres.FgTokubetu = L2Constant.TVWL225TConst.FG_TOKUBETU.Off;
                }
                else
                {
                    updateres.FgTokubetu = L2Constant.TVWL225TConst.FG_TOKUBETU.On;
                }

                //誕生日フラグ
                updateres.FgTanjyobi = this.DbContext.NotifyVisitRepository.GetFgTanjyobi(updateres.CdKaisya, customerEntity.CdDcstmr);

                //eケア有無フラグ
                List<CustomerDetailsECareModel> eCareList = l0ServiceContext.ECareService.GetECareList(updateres.CdKaisya, updateres.CdTenpo, updateres.CdVcl, updateres.CdCstmr);
                if (eCareList == null || !eCareList.Any())
                {
                    updateres.FgEkea = L2Constant.TVWL225TConst.FG_EKEA.Off;
                }
                else
                {
                    updateres.FgEkea = L2Constant.TVWL225TConst.FG_EKEA.On;
                }

                //受付ステータス　
                updateres.CdUkest = L2Constant.TVWL225TConst.CD_UKEST.Untreated;

                //受付時待ち外出区分
                updateres.KbUmatigaisyutu = "";

                //休憩外出フラグ
                updateres.FgKyukeigaisyutu = L2Constant.TVWL225TConst.FG_KYUKEIGAISYUTU.Rest;

                //受付時その他ご用命
                updateres.MjSntagyme = "";

                //データ更新日時
                updateres.DtKosin = DateTime.Now;

                // 未来予定取得月数を取得
                SettingMasterModel setMst = l0ServiceContext.SettingMaster.GetSettingMaster(
                    updateres.CdKaisya, updateres.CdTenpo, L0Constant.TVWL003MConst.L0.CdGmBlock, "0016");
                int addMonthCnt = 1;
                if (setMst == null || string.IsNullOrWhiteSpace(setMst.SettingValue))
                {
                    Log.Error(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK=L00, CD_SETTING=0016]", MethodBase.GetCurrentMethod().Name));
                }
                else
                {
                    addMonthCnt = int.Parse(setMst.SettingValue);
                }

                //未来来店予定日、未来来店予定時、未来来店予定目的
                var miraiYotei = this.DbContext.NotifyVisitRepository.GetMiraiYotei(
                    updateres.CdKaisya, updateres.CdTenpo, updateres.CdCstmr, updateres.CdVcl, addMonthCnt);
                if (miraiYotei.Rows.Count > 0)
                {
                    updateres.DdMiraiyotei = miraiYotei.Rows[0]["DT_YOYAKU"].ToString();
                    updateres.TmMiraiyotei = miraiYotei.Rows[0]["TM_YOTEI"].ToString();
                    updateres.MjMiraiyotei = miraiYotei.Rows[0]["MJ_MOKUTEKI_YDAY"].ToString();
                }

                //再来店フラグ 、前回来店日時
                var zenkaiRaiten = l0ServiceContext.NotifyVisitInfomationService.GetRaitenStatusInfo(updateres.CdKaisya, updateres.CdTenpo, updateres.CdVcl, updateres.CdCstmr);
                int cnt = 0;
                if (zenkaiRaiten != null && zenkaiRaiten.Rows.Count != 0)
                {
                    cnt = int.Parse(zenkaiRaiten.Rows[0][0].ToString());
                }
                else
                {
                    cnt = -1;
                }
                if (cnt != -1)
                {
                    updateres.FgSraiten = L2Constant.TVWL225TConst.FG_SRAITEN.VisitAgain;
                    DateTime ZRaiten;
                    if (DateTime.TryParse(zenkaiRaiten.Rows[0]["DT_ZRITEN"].ToString(), out ZRaiten))
                    {
                        updateres.DtZraiten = ZRaiten;
                    }
                }
                else
                {
                    updateres.FgSraiten = L2Constant.TVWL225TConst.FG_SRAITEN.FirstVisit;
                }

                //来店通知と既に紐づいている候補を選択した場合
                if (l0ServiceContext.ReservationService.ConnctedCheck(updateres.CdYoyaku, updateres.CdRtt))
                {
                    return ResultCodeConnectedResinfoDbUpdate;
                }
                else
                {
                    // 申し送りリストの更新
                    l0ServiceContext.TransferOfService.UpdateCdRtt(updateres.CdYoyaku, updateres.CdRtt);
                    //来店通知チップと予約情報の紐づけ処理
                    resultCode = l0ServiceContext.ReservationService.UpdateOptionReservation(updateres);
                }
                Log.Trace(string.Format("ConnectRaitenTutiToReservation End. elapsed:{0:s\'.\'ffff}", watch.Elapsed));

                return resultCode;

            }
            catch(Exception ex)
            {
                return ResultCodeNotificationDbUpdate;
            }

        }



        /// <summary>
        /// おもてなしDB更新処理
        /// </summary>
        /// <param name="customerEntity">おもてなし_顧客基本</param>
        /// <param name="carEntity">おもてなし_車両基本</param>
        /// <returns></returns>
        public int RegistNotifyVisitinfo(TVWL010TDTO customerEntity, TVWL011TDTO carEntity, TVWL013TDTO renkeiEntity)
        {
            if (DbContext.Connection.State != System.Data.ConnectionState.Open)
            {
                DbContext.Connection.Open();
            }
            using (var transaction = DbContext.Connection.BeginTransaction())
            {
                if (carEntity != null)
                {
                    try
                    {
                        // 陸支コードの存在チェック
                        if (string.IsNullOrEmpty(carEntity.CdNorikusi) && !string.IsNullOrEmpty(carEntity.KjRikusim))
                        {
                            // 陸支コードの取得
                            carEntity.CdNorikusi = this.DbContext.NotifyVisitRepository.GetRikush(carEntity.CdKaisya, carEntity.KjRikusim, transaction);
                        }
                        var tvwl216mCnt = this.DbContext.NotifyVisitRepository.MergeTVWL011T(carEntity, transaction);

                        if (tvwl216mCnt == 0)
                        {
                            transaction.Rollback();
                        }
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                    }
                }

                //来店通知_顧客
                //TODO 存在有無確認方法は要確認
                if (customerEntity != null)
                {
                    try
                    {
                        var tvwl215mCnt = this.DbContext.NotifyVisitRepository.MergeTVWL010T(customerEntity, transaction);

                        if (tvwl215mCnt == 0)
                        {
                            transaction.Rollback();
                        }
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                    }
                }

                if (renkeiEntity != null)
                {
                    try
                    {
                        var tvwl215mCnt = this.DbContext.NotifyVisitRepository.SetRenkeiCustomerInfo(renkeiEntity, transaction);

                        if (tvwl215mCnt == 0)
                        {
                            transaction.Rollback();
                        }
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                    }
                }
                transaction.Commit();
            }
            return 0;
        }

        /// <summary>
        /// 陸支名称DB存在チェック
        /// </summary>
        /// <param name="rikush">陸支名称</param>
        /// <returns>陸支名称DB存在有無</returns>
        /// <remarks>true:該当有, false:該当無</remarks>
        public int CheckRikush(string rikush)
        {

            // 陸支名称DB情報を取得
            int ct = this.DbContext.NotifyVisitRepository.GetRikush(rikush);
            return ct;
        }

        /// <summary>
        /// 顧客関連情報取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdKanrencstmr">関連顧客ID</param>
        /// <returns></returns>
        public int GetRenKeiInfo(decimal CdVcl, decimal CdCstmr, decimal CdKanrencstmr)
        {
            int ct = this.DbContext.NotifyVisitRepository.GetRenKeiInfo(CdVcl, CdCstmr, CdKanrencstmr);
            return ct;
        }

        /// <summary>
        /// 留意事項取得
        /// </summary>
        /// <param name="kaisyaCd">会社ID</param>
        /// <param name="tenpoCd">店舗ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdKotei">工程コード</param>
        /// <returns>留意事項</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        public string GetFgRyuui(string kaisyaCd, string tenpoCd, decimal cdVcl, decimal cdCstmr, string[] cdKotei)
        {
            // ログ記録開始
            Log.Trace(string.Format("GetFgRyuui Begin. kaisyaCd:{0}, tenpoCd:{1}, cdVcl{2}, cdCstmr{3}, cdKotei{4}", kaisyaCd, tenpoCd, cdVcl, cdCstmr, cdKotei));
            var watch = Stopwatch.StartNew();

            // 引数チェック 会社ID
            if (string.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Invalid value of argument [kaisyaCd]");
            }
            // 引数チェック 車両ID
            if (cdVcl == 0)
            {
                throw new ArgumentException("Invalid value of argument [cdVcl]");
            }
            // 引数チェック 顧客コード
            if (cdCstmr == 0)
            {
                throw new ArgumentException("Invalid value of argument [cdCstmr]");
            }
            string fgRyuui = this.DbContext.NotifyVisitRepository.GetFgRyuui(kaisyaCd, tenpoCd, cdVcl, cdCstmr, cdKotei);

            Log.Trace(string.Format("GetFgRyuui End. elapsed:{0:s\'.\'ffff}", watch.Elapsed));

            return fgRyuui;
        }
        #endregion

        #region 非公開関数

        /// <summary>
        /// NULL文字列を空文字列に変換して返す
        /// </summary>
        /// <param name="value">変換前文字列</param>
        /// <returns>変換後文字列</returns>
        private string ChangeNulltoEmpty(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }
            return value;
        }

        /// <summary>
        /// 入力項目のチェック処理
        /// </summary>
        /// <param name="info">来店通知情報データクラス</param>
        /// <returns>チェック結果 True:正常 False:入力エラー</returns>
        private string InputCheck(NotifyVisitInfo info)
        {
            Log.Info(" 来店通知IF 入力項目のチェック処理 開始");
            // 来店通知テーブル
            if (info == null || info.Notification == null)
            {
                return ResultCodeCheckError_Notify;
            }
            else if (info.VehicleInfo == null && info.FgToho != L2Constant.TVWL225TConst.FG_TOHO.WalkIn)
            {
                return ResultCodeCheckError_Vehicle;
            }
            else if (info.CustomerInfo == null)
            {
                return ResultCodeCheckError_Customer;
            }
            else if (string.IsNullOrEmpty(info.FgToho))
            {
                return ResultCodeCheckError_FgToho;
            }
            else if (string.IsNullOrEmpty(info.FgSraiten))
            {
                return ResultCodeCheckError_FgSraiten;
            }
            else if (info.DtZraiten == null && info.FgSraiten == L2Constant.TVWL225TConst.FG_SRAITEN.VisitAgain)
            {
                return ResultCodeCheckError_DtZraiten;
            }

            // 上記以外は任意項目の為、チェックしない。
            Log.Info(" 来店通知IF 入力項目のチェック処理 終了");
            return string.Empty;
        }

        /// <summary>
        /// 来店情報の登録処理
        /// </summary>
        /// <param name="info">来店通知情報データクラス</param>
        /// <returns>終了コード</returns>
        private string RegistNotifyVisitinfo(ref NotifyVisitInfo info)
        {
            Log.Info(" 来店通知IF 来店情報の登録処理 開始");

            var notifyEntity = info.Notification;
            var carEntity = info.VehicleInfo;
            var customerEntity = info.CustomerInfo;

            notifyEntity.CdRtt = this.DbContext.NotifyVisitRepository.GetRttCd();

            if (info.PlanInfoList != null && info.PlanInfoList.Count != 0)
            {
                info.PlanInfoList.Sort((a, b) =>  int.Parse(a.CdMokuteki) - int.Parse(b.CdMokuteki));
            }

            decimal carVclCd = 0;
            decimal carCstmr = 0;

            if (carEntity != null)
            {
                if (carEntity.CdVcl != null)
                {
                    carVclCd = (decimal)carEntity.CdVcl;
                }

                if (carEntity.CdCstmr != null)
                {
                    carCstmr = (decimal)carEntity.CdCstmr;
                }
            }

            try
            {
                //来店通知
                notifyEntity.KbRtt = "0";
                notifyEntity.CdCstmr = (decimal)customerEntity.CdCstmr;
                var kanrencstmr = this.DbContext.NotifyVisitRepository.GetCdkanrencstmr(carVclCd, carCstmr);
                if (kanrencstmr == carEntity.CdCstmr)
                {
                    notifyEntity.KbOnaji = L2Constant.TVWL225TConst.KB_ONAJI.Same;
                }

                else
                {
                    notifyEntity.KbOnaji = L2Constant.TVWL225TConst.KB_ONAJI.NotSame;
                }
                //ltcフラグ
                var ltcFlg = this.DbContext.CustomerDetails.GetLtcFlag(notifyEntity.CdCstmr, notifyEntity.CdKaisya);
                customerEntity.KbLtc = ltcFlg;
                notifyEntity.KnOkyakuse = customerEntity.KnOkyakuse;
                notifyEntity.KnOkyakume = customerEntity.KnOkyakume;
                notifyEntity.KjOkyakum = customerEntity.KjOkyakum;
                var siyosyaMe = this.DbContext.NotifyVisitRepository.GetSiyosyaMe(kanrencstmr);
                if (siyosyaMe != null && siyosyaMe.Rows.Count > 0)
                {
                    notifyEntity.KnSiyosei = siyosyaMe.Rows[0]["KN_OKYAKUSE"].ToString();
                    notifyEntity.KnSiyomei = siyosyaMe.Rows[0]["KN_OKYAKUME"].ToString();
                    notifyEntity.KjSiyom = siyosyaMe.Rows[0]["KJ_OKYAKUM"].ToString();
                }
                notifyEntity.KjTanscmei = this.DbContext.NotifyVisitRepository.GetStaffMe(notifyEntity.CdKaisya, notifyEntity.CdTenpo, customerEntity.CdStaff);
                notifyEntity.KjTanscpmei = this.DbContext.NotifyVisitRepository.GetPStaffMe(notifyEntity.CdKaisya, notifyEntity.CdTenpo, customerEntity.CdStaff);

                //顧客予備区分notifyEntityから取得

                notifyEntity.CdVcl = (decimal)carEntity.CdVcl;
                notifyEntity.MjSyasyu = carEntity.MjSyamei;
                notifyEntity.MjColor = carEntity.MjColor;
                notifyEntity.DtShodo = carEntity.DdSyotoro;

                //購入店舗名
                notifyEntity.MjKonyutenpo = this.DbContext.NotifyVisitRepository.GetMjKonyutenpo(carVclCd, carCstmr);

                //ゲートカメラコード 
                var gateCameraCd = notifyEntity.CdGcamera != null ? notifyEntity.CdGcamera.Trim() : string.Empty;
                // ゲートカメラコード←ゲートコードを設定
                notifyEntity.CdGcamera = this.DbContext.NotifyVisitRepository.GetGetoCameraMaster(notifyEntity.CdKaisya, notifyEntity.CdTenpo, gateCameraCd);
                // パスにはカメラコードのまま設定する
                //車両画像ファイル名=来店通知Entity.会社コード＋"/"+来店通知Entity.店舗コード＋"/"＋来店通知Entity.通知日＋"/"＋来店通知Entity.カメラコード+"/"＋来店通知Entity.車両画像ファイル名
                if (string.IsNullOrWhiteSpace(notifyEntity.MjVclpicnm))
                {
                    notifyEntity.MjVclpicnm = string.Empty;
                }
                else
                {
                    notifyEntity.MjVclpicnm = this.ServiceContext.HanbaitenCd + "\\" + notifyEntity.CdKaisya.Trim() + "\\" + notifyEntity.CdTenpo.Trim() + "\\" + notifyEntity.DtKenti.ToString("yyyyMMdd") + "\\" + gateCameraCd + "\\" + notifyEntity.MjVclpicnm.Trim();
                }

                //顧客予備区分
                notifyEntity.KjKyayobi1 = info.CustomerInfo.KjKyayobi1;
                notifyEntity.KjKyayobi2 = info.CustomerInfo.KjKyayobi2;
                notifyEntity.KjKyyobit1 = info.CustomerInfo.KjKyyobit1;
                notifyEntity.KjKyyobit2 = info.CustomerInfo.KjKyyobit2;

                //基幹顧客ID IS NULL　なら1、以外は0
                if (string.IsNullOrWhiteSpace(customerEntity.KnOkyakuse)
                    && string.IsNullOrWhiteSpace(customerEntity.KnOkyakume)
                    && string.IsNullOrWhiteSpace(customerEntity.KjOkyakum))
                {
                    notifyEntity.FgNew = L2Constant.TVWL225TConst.FG_NEW.New;
                }
                else
                {
                    notifyEntity.FgNew = L2Constant.TVWL225TConst.FG_NEW.Existing;
                }

                //来店予定有フラグレコード1件以上ありなら1、以外は0
                if (info.PlanInfoList != null && info.PlanInfoList.Count != 0)
                {
                    notifyEntity.FgYotei = L2Constant.TVWL225TConst.FG_YOTEI.On;
                }
                else
                {
                    notifyEntity.FgYotei = L2Constant.TVWL225TConst.FG_YOTEI.Off;
                }

                notifyEntity.FgToho = info.FgToho;

                if (info.PlanInfoList != null && info.PlanInfoList.Count != 0)
                {
                    notifyEntity.CdYoyaku = info.PlanInfoList[0].CdYoyaku;
                }

                // 「作業完了日」「作業完了予定時間」
                if (info.PlanInfoList != null && info.PlanInfoList.Count != 0)
                {
                    notifyEntity.DdSgyoed = info.PlanInfoList[0].DdSgyoed;
                    notifyEntity.TmSgyoed = info.PlanInfoList[0].TmSgyoed;
                }

                //複数予約フラグ
                if (info.PlanInfoList != null && info.PlanInfoList.Count > 1)
                {
                    notifyEntity.FgYoyaku = L2Constant.TVWL225TConst.FG_YOYAKU.MultipleItems;
                }
                else
                {
                    notifyEntity.FgYoyaku = L2Constant.TVWL225TConst.FG_YOYAKU.OneItem;
                }

                //来店通知来店目的名称
                if (info.PlanInfoList != null)
                {
                    for (int i = 0; i < info.PlanInfoList.Count; i++)
                    {
                        if (i == 0)
                        {
                            notifyEntity.MjRtmokuteki = notifyEntity.MjRtmokuteki + info.PlanInfoList[i].KjMokuteki;
                        }
                        else
                        {
                            notifyEntity.MjRtmokuteki = notifyEntity.MjRtmokuteki + '/' + info.PlanInfoList[i].KjMokuteki;
                        }
                    }
                    if (notifyEntity.MjRtmokuteki != null && notifyEntity.MjRtmokuteki.Length > 50)
                    {
                        notifyEntity.MjRtmokuteki.Remove(50);
                    }
                }

                //ToDoリストID
                if (info.PlanInfoList != null && info.PlanInfoList.Count != 0)
                {
                    notifyEntity.CdTodoid = info.PlanInfoList[0].CdTodoid;
                }

                //留意事項有無フラグ
                notifyEntity.FgRyuui = this.DbContext.NotifyVisitRepository.GetFgRyuui(notifyEntity.CdKaisya, notifyEntity.CdTenpo, carVclCd, carCstmr, null);
                if (string.IsNullOrEmpty(notifyEntity.FgRyuui))
                {
                    notifyEntity.FgRyuui = L2Constant.TVWL225TConst.FG_RYUUI.Off;
                }
                else
                {
                    notifyEntity.FgRyuui = L2Constant.TVWL225TConst.FG_RYUUI.On;
                }

                //特別関係有無フラグ
                if (string.IsNullOrWhiteSpace(notifyEntity.KjKyayobi1) && string.IsNullOrWhiteSpace(notifyEntity.KjKyayobi2))
                {
                    notifyEntity.FgTokubetu = L2Constant.TVWL225TConst.FG_TOKUBETU.Off;
                }
                else
                {
                    notifyEntity.FgTokubetu = L2Constant.TVWL225TConst.FG_TOKUBETU.On;
                }

                //誕生日フラグ
                notifyEntity.FgTanjyobi = this.DbContext.NotifyVisitRepository.GetFgTanjyobi(notifyEntity.CdKaisya, customerEntity.CdDcstmr);

                //eケア有無フラグ
                List<CustomerDetailsECareModel> eCareList = this.ServiceContext.ECareService.GetECareList(notifyEntity.CdKaisya, notifyEntity.CdTenpo, carVclCd, carCstmr);
                if (eCareList == null || !eCareList.Any())
                {
                    notifyEntity.FgEkea = L2Constant.TVWL225TConst.FG_EKEA.Off;
                }
                else
                {
                    notifyEntity.FgEkea = L2Constant.TVWL225TConst.FG_EKEA.On;
                }

                notifyEntity.KjKyayobi1 = customerEntity.KjKyayobi1;
                notifyEntity.KjKyyobit1 = customerEntity.KjKyyobit1;
                notifyEntity.KjKyayobi2 = customerEntity.KjKyayobi2;
                notifyEntity.KjKyyobit2 = customerEntity.KjKyyobit2;
                if(L2Constant.TVWL225TConst.CD_UKEST.Untreated.Equals(notifyEntity.CdUkest) || String.IsNullOrEmpty(notifyEntity.CdUkest))
                {
                    notifyEntity.CdUkest = L2Constant.TVWL225TConst.CD_UKEST.Untreated;
                }

                // 受付時その他ご用命
                if (info.PlanInfoList != null && info.PlanInfoList.Count != 0)
                {
                    notifyEntity.MjSntagyme = info.PlanInfoList[0].MjSntagyme;
                }

                //notifyEntity.FgSraiten = info.FgSraiten;
                //notifyEntity.DtZraiten = info.DtZraiten;
                notifyEntity.DtSakusei = DateTime.Now;
                notifyEntity.DtKosin = DateTime.Now;
                notifyEntity.CdSksisya = ProgramId;
                notifyEntity.CdKsnsya = ProgramId;
                notifyEntity.CdSksikino = ProgramId;
                notifyEntity.CdKsnkino = ProgramId;

                if (info.PlanInfoList == null || info.PlanInfoList.Count == 0)
                {
                    // 予約無しの場合
                    // 同一顧客車両の来店通知情報を取得する
                    var douituRttList = this.ServiceContext.ReceptionService.GetRaitenTutiInfoToSameCustVcl(notifyEntity.CdCstmr, notifyEntity.CdVcl, notifyEntity.CdKaisya, notifyEntity.CdTenpo);

                    if (douituRttList.Any())
                    {
                        // 同一顧客車両の来店通知情報が存在する場合
                        // 以下の情報を引き継ぐ、
                        // 「受付時来店目的コード」、「受付時来店目的名称」、「受付時待ち外出区分」、「受付時戻り予定日」「受付時戻り予定時間」、「受付時その他ご用命」
                        notifyEntity.CdUmokuteki = douituRttList[0].CdUmokuteki;
                        notifyEntity.MjUmokuteki = douituRttList[0].MjUmokuteki;
                        notifyEntity.KbUmatigaisyutu = douituRttList[0].KbUmatigaisyutu;
                        notifyEntity.FgKyukeigaisyutu = douituRttList[0].FgKyukeigaisyutu;
                        notifyEntity.DdUmodori = douituRttList[0].DdUmodori;
                        notifyEntity.TmUmodori = douituRttList[0].TmUmodori;
                        notifyEntity.MjSntagyme = douituRttList[0].MjSntagyme;

                        // 「作業終了年月日」、「作業終了時間」、「洗車No」、「洗車予約取得元区分」
                        notifyEntity.DdSgyoed = douituRttList[0].DdSgyoed;
                        notifyEntity.TmSgyoed = douituRttList[0].TmSgyoed;
                        notifyEntity.NoWash = douituRttList[0].NoWash;
                        notifyEntity.KbWashMoto = douituRttList[0].KbWashMoto;
                    }
                    else
                    {
                        SettingMasterModel model =
                            ServiceContext.SettingMaster.GetSettingMaster(
                                notifyEntity.CdKaisya,
                                notifyEntity.CdTenpo,
                                PURPOSE_NOT_SET_BLOCK_CD,
                                PURPOSE_NOT_SET_SETTING_CD);

                        if (model != null && model.SettingValue.Trim() == PURPOSE_NOT_SET_ENABLE_VALUE)
                        {
                            var mokuteki =
                                ServiceContext.PurposeService.GetMokutekiMaster(
                                    notifyEntity.CdKaisya,
                                    notifyEntity.CdTenpo,
                                    PURPOSE_NOT_SET_MOKUTEKI_CD);
                            notifyEntity.MjRtmokuteki = mokuteki.MjMokuteki;
                            notifyEntity.CdUmokuteki = mokuteki.CdMokuteki;
                            notifyEntity.MjUmokuteki = mokuteki.MjMokuteki;
                        }
                    }
                }
                else //#AF対応
                {
                    //予約有りの場合
                    //予約情報を受付情報の初期とする

                    var plan = info.PlanInfoList.First();

                    // 「受付時来店目的コード」、「受付時来店目的名称」、「受付時待ち外出区分」、「休憩外出フラグ」、「受付時戻り予定日」「受付時戻り予定時間」、「受付時その他ご用命」
                    notifyEntity.CdUmokuteki = plan.CdMokuteki;
                    notifyEntity.MjUmokuteki = plan.KjMokuteki;
                    notifyEntity.KbUmatigaisyutu = "";
                    notifyEntity.FgKyukeigaisyutu = L2Constant.TVWL225TConst.FG_KYUKEIGAISYUTU.Rest;
                    notifyEntity.DdUmodori = plan.DdHkyotei;
                    notifyEntity.TmUmodori = plan.TmHkyotei;
                    notifyEntity.MjSntagyme = "";
                    notifyEntity.MjMem = plan.MjMem;
                    // 「作業終了年月日」、「作業終了時間」
                    notifyEntity.DdSgyoed = plan.DdSgyoed;
                    notifyEntity.TmSgyoed = plan.TmSgyoed;

                }

                // 未来予定取得月数を取得
                SettingMasterModel setMst = this.ServiceContext.SettingMaster.GetSettingMaster(
                    notifyEntity.CdKaisya, notifyEntity.CdTenpo, L0Constant.TVWL003MConst.L0.CdGmBlock, "0016");
                int addMonthCnt = 1;
                if (setMst == null || string.IsNullOrWhiteSpace(setMst.SettingValue))
                {
                    Log.Error(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK=L00, CD_SETTING=0016]", MethodBase.GetCurrentMethod().Name));
                }
                else
                {
                    addMonthCnt = int.Parse(setMst.SettingValue);
                }

                var miraiYotei = this.DbContext.NotifyVisitRepository.GetMiraiYotei(
                    notifyEntity.CdKaisya, notifyEntity.CdTenpo, notifyEntity.CdCstmr, notifyEntity.CdVcl, addMonthCnt);

                if (miraiYotei.Rows.Count > 0)
                {
                    notifyEntity.DdMiraiyotei = miraiYotei.Rows[0]["DT_YOYAKU"].ToString();
                    notifyEntity.TmMiraiyotei = miraiYotei.Rows[0]["TM_YOTEI"].ToString();
                    notifyEntity.MjMiraiyotei = miraiYotei.Rows[0]["MJ_MOKUTEKI_YDAY"].ToString();
                }

                var tvwl225tCnt = this.DbContext.NotifyVisitRepository.InsertTVWL225T(notifyEntity);

                if (tvwl225tCnt == 0)
                {
                    return ResultCodeNotificationDbUpdate;
                }

                // 申し送りリストの更新
                ServiceContext.TransferOfService.UpdateCdRtt(notifyEntity.CdYoyaku, notifyEntity.CdRtt);
            }
            catch (Exception)
            {
                return ResultCodeNotificationDbUpdate;
            }

            Log.Info(" 来店通知IF 来店情報の登録処理 終了");
            return ResultCodeSuccess;
        }

        /// <summary>
        /// プッシュ送信
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知コード</param>
        /// <param name="parameters">パラメータ</param>
        private void SendPush(string kaisyaCd, string tenpoCd, string tutiCd, Dictionary<string, string> parameters = null)
        {
            this.ServiceContext.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd.PadRight(3, ' '), tutiCd, parameters);
        }

        /// <summary>
        /// お客様行先管理への通知処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiId">通知ID</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="vehicleId">車両ID</param>
        private void SendPushToStoreManagement(string kaisyaCd, string tenpoCd, decimal tutiId, decimal raitenTutiId, decimal cstmrCd, decimal vehicleId, string FloorCd)
        {
            string logParam = string.Format("(param:kaisyaCd=[{0}], tenpoCd=[{1}], tutiId=[{2}], raitenTutiId=[{3}]", kaisyaCd, tenpoCd, tutiId, raitenTutiId);
            Log.Info("NotifyVisitService.SendPushToStoreManagement " + logParam);

            // パラメータ作成
            Dictionary<string, string> param = new Dictionary<string, string>();

            // 会社コード
            param.Add("kaisyaCd", kaisyaCd);

            // 店舗コード
            param.Add("tenpoCd", tenpoCd);

            // 来店通知ID
            param.Add("rttCd", raitenTutiId.ToString());

            // 店内フロアコード
            param.Add("tFloorCd", FloorCd);

            // Push通知
            SendPush(kaisyaCd, tenpoCd, tutiId.ToString(), param);
        }

        /// <summary>
        /// 文字列を指定された書式文字列で整形する
        /// </summary>
        /// <param name="input"></param>
        /// <param name="key"></param>
        /// <param name="val"></param>
        private void StringFormatKey2Value(ref string input, string key, string val)
        {
            input = input.Replace("{" + key + "}", val);
        }

        #region Ｇメール送信メソッド

        private static string PostForm(string url, Dictionary<string, string> paramDic, DataTable CdMailSetting)
        {
            string postData = "";
            foreach (string key in paramDic.Keys)
            {
                string value = paramDic[key];
                if (postData != "")
                {
                    postData += "&";
                }
                postData += key + "=" + System.Web.HttpUtility.UrlEncode(value, Encoding.UTF8);
            }
            byte[] postDataBytes = System.Text.Encoding.ASCII.GetBytes(postData);

            ByteArrayContent content = new ByteArrayContent(postDataBytes);
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            httpClientHandler.UseProxy = false;

            if (!string.IsNullOrWhiteSpace(CdMailSetting.Rows[0]["MJ_SETTING6"].ToString()))
            {
                httpClientHandler.Proxy = new WebProxy(CdMailSetting.Rows[0]["MJ_SETTING6"].ToString());
                httpClientHandler.UseProxy = true;
            }

            content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
            HttpClient httpClient = new HttpClient(httpClientHandler);
            HttpResponseMessage res = httpClient.PostAsync(url, content).Result;

            System.IO.StreamReader sr = new System.IO.StreamReader(res.Content.ReadAsStreamAsync().Result, Encoding.UTF8);
            string ret = sr.ReadToEnd();
            sr.Close();

            return ret;
        }


        private static string GetAccessToken(string ClientId, string ClientSecret, string RefreshToken, string RefreshUrl, DataTable CdMailSetting)
        {
            var paramDic = new Dictionary<string, string>();

            paramDic.Add("client_id", ClientId);
            paramDic.Add("client_secret", ClientSecret);
            paramDic.Add("refresh_token", RefreshToken);
            paramDic.Add("grant_type", "refresh_token");

            string json = PostForm(RefreshUrl, paramDic, CdMailSetting);

            Console.WriteLine(json);

            var serializer = new DataContractJsonSerializer(typeof(AccessTokenJson));
            byte[] jsonBytes = Encoding.Unicode.GetBytes(json);
            MemoryStream sr = new MemoryStream(jsonBytes);
            var atj = (AccessTokenJson)serializer.ReadObject(sr);

            return atj.access_token;
        }

        private static string CreateRandomStr(int len)
        {
            Random rnd = new Random();
            byte[] rndBytes = new byte[len];
            rnd.NextBytes(rndBytes);

            string str = "";
            foreach (byte r in rndBytes)
            {
                str += r.ToString("x2");
            }
            return str;
        }

        private static string BreakLine(string src, int len)
        {
            string dest = "";
            int used = 0;

            while (src.Length - used > len)
            {
                dest += src.Substring(used, len);
                dest += "\r\n";
                used += len;
            }
            dest += src.Substring(used);
            dest += "\r\n";

            return dest;
        }

        static void SendGMail(string toAddresses, string fromAddress, string replyTo, DataTable CdMailSetting, string subject, string body, Attachment[] attachment)
        {
            string accessToken = GetAccessToken(CdMailSetting.Rows[0]["MJ_SETTING3"].ToString()
                                               , CdMailSetting.Rows[0]["MJ_SETTING4"].ToString()
                                               , CdMailSetting.Rows[0]["MJ_SETTING5"].ToString()
                                               , CdMailSetting.Rows[0]["MJ_SETTING1"].ToString()
                                               , CdMailSetting);
            string boundary = null;
            string contentType;
            if (attachment.Length == 0)
            {
                contentType = "Content-Type: text/plain;charset=UTF-8\r\n"
                    + "Content-Transfer-Encoding: 8bit\r\n";
            }
            else
            {
                boundary = CreateRandomStr(20);
                contentType = "Content-Type: multipart/mixed; boundary=\"" + boundary + "\"\r\n";
            }
            string encodedSubject = "=?utf-8?B?" + Convert.ToBase64String(Encoding.UTF8.GetBytes(subject)) + "?=";

            // ヘッダを生成
            string message =
                "To: " + toAddresses + "\r\n"
                + "From: " + fromAddress + "\r\n"
                + "Reply-To: " + replyTo + "\r\n"
                + "Subject: " + encodedSubject + "\r\n"
                + "MIME-Version: 1.0\r\n"
                + contentType
                + "\r\n";
            if (attachment.Length == 0)
            {
                message += body;
            }
            else
            {
                message += "--" + boundary + "\r\n"
                    + "Content-Type: text/plain;charset=UTF-8\r\n"
                    + "\r\n"
                    + body;
                foreach (Attachment att in attachment)
                {
                    string encodedFileName
                        = "\"=?utf-8?B?" + Convert.ToBase64String(Encoding.UTF8.GetBytes(att.FileName)) + "?=\"";
                    message += "--" + boundary + "\r\n"
                      + "Content-Type: " + att.ContentType + "; name=" + encodedFileName + "\r\n"
                        //+ "Content-Description: " + encodedFileName + "\r\n"
                      + "Content-Disposition: attachment; fliename=" + encodedFileName + "\r\n"
                      + "Content-Transfer-Encoding: base64\r\n"
                      + "\r\n";
                    string breaked = BreakLine(Convert.ToBase64String(att.Body), 60);
                    message += breaked;
                }
                message += "\r\n" + "--" + boundary + "--" + "\r\n";
            }
            Console.WriteLine("message header..\r\n" + message);

            string encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(message));
            string urlSafe = encoded.Replace("+", "-").Replace("/", "_").Replace("=", "");
            string json = "{\"raw\":\"" + urlSafe + "\"}";
            byte[] jsonBytes = Encoding.UTF8.GetBytes(json);

            ByteArrayContent content = new ByteArrayContent(jsonBytes);
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            httpClientHandler.UseProxy = false;

            if (!string.IsNullOrWhiteSpace(CdMailSetting.Rows[0]["MJ_SETTING6"].ToString()))
            {
                httpClientHandler.Proxy = new WebProxy(CdMailSetting.Rows[0]["MJ_SETTING6"].ToString());
                httpClientHandler.UseProxy = true;
            }

            content.Headers.ContentType = new MediaTypeHeaderValue("application/json")
            {
                CharSet = "UTF-8"
            };

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            HttpClient httpClient = new HttpClient(httpClientHandler);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            HttpResponseMessage res = httpClient.PostAsync(CdMailSetting.Rows[0]["MJ_SETTING2"].ToString(), content).Result;

            System.IO.StreamReader sr = new System.IO.StreamReader(res.Content.ReadAsStreamAsync().Result, Encoding.UTF8);
            string ret = sr.ReadToEnd();
            sr.Close();
        }
        #endregion

        /// <summary>
        /// 担当TSの表示有無を判断
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ture:表示 false:表示しない</returns>
        private bool IsDispTantoTs(string cdKaisya, string cdTenpo)
        {
            SettingMasterModel settingData =
                this.ServiceContext.SettingMaster.GetSettingMaster(cdKaisya, cdTenpo, L0Constant.TVWL003MConst.L1.CdGmBlock, L0Constant.TVWL003MConst.L1.KbDispService.CdSetting);

            if (settingData == null || string.IsNullOrWhiteSpace(settingData.SettingValue))
            {
                Log.Info(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK={1}, CD_SETTING={2}]",
                    MethodBase.GetCurrentMethod().Name, L0Constant.TVWL003MConst.L1.CdGmBlock, L0Constant.TVWL003MConst.L1.KbDispService.CdSetting));

                return false;
            }
            return L0Constant.TVWL003MConst.L1.KbDispService.On.Equals(settingData.SettingValue.Trim());
        }

        #endregion
    }


    // Type created for JSON at <<root>>
    [System.Runtime.Serialization.DataContractAttribute()]
    public partial class AccessTokenJson
    {
        [System.Runtime.Serialization.DataMemberAttribute()]
        public string access_token;

        [System.Runtime.Serialization.DataMemberAttribute()]
        public string token_type;

        [System.Runtime.Serialization.DataMemberAttribute()]
        public int expires_in;
    }

    class Attachment
    {
        public Attachment(string fileName, byte[] body, string contentType)
        {
            this.FileName = fileName;
            this.Body = body;
            this.ContentType = contentType;
        }
        public string FileName { get; private set; }
        public byte[] Body { get; private set; }
        public string ContentType { get; private set; }
    }
}
