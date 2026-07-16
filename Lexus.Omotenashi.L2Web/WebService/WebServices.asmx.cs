using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.Mvc;
using System.Web.Services;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.IO;
using System.Reflection;
using System.Diagnostics;
using System.Linq;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Models.Visitor;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Api;
using System.Net;
using System.Collections.Specialized;
using System.Web;
using System.Net.Http;

namespace Lexus.Omotenashi.L2Web.WebService
{
    /// <summary>
    /// ナンバー通知API
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    [System.Web.Script.Services.ScriptService]
    public class WebServices : System.Web.Services.WebService
    {
        #region 定数
        /// <summary>
        /// 終了コード(データ存在エラー)
        /// </summary>
        private const string DATA_PRESENCE_ERROR = "1001";
        /// <summary>
        /// 終了コード(データ更新エラー)
        /// </summary>
        private const string DATA_UPDATE_ERROR = "90";
        /// <summary>
        /// 終了コード(来店通知登録)
        /// </summary>
        private const string NOTIFICATON_INSERT = "01";
        /// <summary>
        /// 終了コード(来店通知_車両登録)
        /// </summary>
        private const string NOTIFICATON_VEHICLE_INSERT = "02";
        /// <summary>
        /// 終了コード(来店通知_顧客登録)
        /// </summary>
        private const string NOTIFICATON_CUSTOMER_INSERT = "03";
        /// <summary>
        /// 終了コード(来店通知_予定登録)
        /// </summary>
        private const string NOTIFICATON_PLAN_INSERT = "04";
        /// <summary>
        /// 終了コード(来店通知_eケア登録)
        /// </summary>
        private const string NOTIFICATON_ECARE_INSERT = "05";

        //徒歩フラグ（0：徒歩でない）
        private const string CONST_FGTOHO_NO = "0";

        //徒歩フラグ（1：徒歩）
        private const string CONST_FGTOHO_YES = "1";

        //キャンセルフラグ（1:キャンセルする）
        private const string CONST_FGCANCEL_YES = "1";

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
        /// 終了コード：排他エラー
        /// </summary>
        private const string ResultCodeCheckError_Exclusive = "5001";

        /// <summary>
        /// 終了コード：排他エラー(別の来店を応対中)
        /// </summary>
        private const string ResultCodeCheckError_ExclusiveOther = "5002";

        /// <summary>
        /// 終了コード：データ必須チェック：来店通知テーブル
        /// </summary>
        private const string ResultCode_DataRequired = "1101";

        /// <summary>
        /// 終了コード：システムエラー
        /// </summary>
        private const string ResultCode_SystemError = "9999";

        /// <summary>
        /// 受付ｽﾃｰﾀｽ「00：未処理」
        /// </summary>
        private const string CONST_UKETSUKECODE_00 = "00";
        /// <summary>
        /// 受付ｽﾃｰﾀｽ「10：お出迎え中」
        /// </summary>
        private const string CONST_UKETSUKECODE_10 = "10";

        /// <summary>
        /// 取得元 1:ai21	2:J	3:NOA	4:おもてなし
        /// </summary>
        public static class DB_KBN
        {
            public static readonly string AI21 = "1";
            public static readonly string ICJ = "2";
            public static readonly string NOA = "3";
            public static readonly string OMTNS = "4";
        }

        /// <summary>
        /// LTCフラグ(ON)
        /// </summary>
        private const string LTCFLG = "1";

        #region 機能ID
        /// <summary>
        /// 機能ID：IC9L20101 ナンバー受信IF
        /// </summary>
        public string FUNC_ID_RECV_NUMBER = "IC9L20101";

        /// <summary>
        /// 機能ID：IC9L20130_顔認証受信
        /// </summary>
        private const string FUNC_ID_RCV_FACE_AUTHENTICATION = "IC9L20130";

        /// <summary>
        /// 機能ID：IC9L20132 カメラ設置場所一覧取得
        /// </summary>
        private const string FUNC_ID_GET_CAMERA_LIST = "IC9L20132";

        /// <summary>
        /// 機能ID：IC9L20134 お出迎え回答受信
        /// </summary>
        private const string FUNC_ID_RCV_WELCOME_ANSWER = "IC9L20134";

        /// <summary>
        /// 機能ID：IC9L20135 カメラ設置場所一覧取得
        /// </summary>
        private const string FUNC_ID_GET_CAMERA_LIST_INCLUDE_SELECT_FLG = "IC9L20135";

        /// <summary>
        /// 機能ID：IC9L20136 顔認証紐付結果取得
        /// </summary>
        private const string FUNC_ID_RCV_LINKING_LIST = "IC9L20136";

        /// <summary>
        /// 機能ID：IC9L20137_顔認証登録結果受信
        /// </summary>
        private const string FUNC_ID_RCV_FACECHECK_CREATE = "IC9L20137";

        /// <summary>
        /// 機能ID：IC9L20141_来店目的登録I/F
        /// </summary>
        private const string FUNC_ID_COM_PURPOSE_CREATE = "IC9L20141";

        /// <summary>
        /// 機能ID：IC9L20144_来店目的取得I/F
        /// </summary>
        private const string FUNC_ID_COM_PURPOSE_LIST = "IC9L20144";

        /// <summary>
        /// 機能ID：IC9L20153_その他ご用命情報取得I/F
        /// </summary>
        private const string FUNC_ID_COM_GOYOMEI_LIST = "IC9L20153";

        /// <summary>
        /// 機能ID：IC9L20201_お出迎え指示リスト取得I/F
        /// </summary>
        private const string FUNC_ID_GET_WELCOME_LIST = "IC9L20201";

        #endregion

        ///// <summary>
        ///// ai21運用情報連携取得IF-URL取得キー
        ///// </summary>
        //private const string IC9L09913_URL_KEY = "URL_IC9L09913";

        #endregion

        #region プロパティ
        /// <summary>
        /// 日付のフォーマット
        /// </summary>
        private string FMT_DT
        {
            get { return "yyyy/MM/dd HH:mm:ss"; }
        }
        /// <summary>
        /// L0サービスコンテキスト
        /// </summary>
        private L0ServiceContext l0ServiceContext;
        /// <summary>
        /// L2サービスコンテキスト
        /// </summary>
        private L2ServiceContext l2ServiceContext;
        /// <summary>
        /// 来店通知Entity
        /// </summary>
        private TVWL225TDTO notifyEntity;
        /// <summary>
        /// 車両基本Entity
        /// </summary>
        private TVWL011TDTO carEntity;
        /// <summary>
        /// 顧客基本Entity
        /// </summary>
        private TVWL010TDTO customerEntity;
        /// <summary>
        /// 来店予定リスト
        /// </summary>
        private List<TVWL101TDTO> reservationEntityList;
        /// <summary>
        /// 来店通知用 腹持ち更新コンテキスト
        /// （取込DB更新（1回目）で設定し、取込DB更新（2回目）で使用。nullなら1回目未実行）
        /// </summary>
        private RaitenTutiHaramochiContext raitenTutiHaramochiCtx;
        #endregion

        #region メソッド
        /// <summary>
        /// ナンバー通知のレスポンス
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果Xml</returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L20101ResponseXmlData IC9L20101(string paraXml)
        {

            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            // RequestXML
            IC9L20101RequestXmlData xmlData = null;

            // ResponseXML
            IC9L20101ResponseXmlData resXml = new IC9L20101ResponseXmlData();

            // 開始時間
            DateTime startDt = DateTime.Now;

            // 終了コード
            string resultCode = WebServiceUtil.Succeed;

            // Message
            string message = string.Empty;

            try
            {
                // 受信データをエビデンスフォルダに出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID_RECV_NUMBER, startDt, true, paraXml);

                // サービスコンテキスト
                l0ServiceContext = new L0ServiceContext(FUNC_ID_RECV_NUMBER);
                l2ServiceContext = new L2ServiceContext(FUNC_ID_RECV_NUMBER);

                //try
                //{
                //    // ai21稼働時間外チェック
                //    // ai21運用情報連携取得IFにPOST送信して結果を得る
                //    string url = ConfigurationManager.AppSettings[IC9L09913_URL_KEY];
                //    byte[] responseData = null;
                //    using (WebClient webClient = new WebClient())
                //    {
                //        responseData = webClient.UploadValues(url, new NameValueCollection());
                //    }

                //    string isAi21Usable = Encoding.UTF8.GetString(responseData);

                //    // ai21稼働時間外の場合、システムエラーとして処理を終了する
                //    if (L0Constant.IC9L09913Const.AI21_UNAVAILABLE == isAi21Usable)
                //    {
                //        throw new WebServiceAi21Exception(ResultCode_SystemError, "ai21稼働時間外エラー");
                //    }
                //}
                //catch (WebServiceAi21Exception)
                //{
                //    // ai21稼働時間外エラーの場合は例外をそのままスローし、大元のcatch文で処理する
                //    throw;
                //}
                //catch (Exception e)
                //{
                //    // 通信エラーなど、例外が発生した場合は処理継続
                //    Log.Info(e.Message);
                //    Log.Info(e.StackTrace);
                //}

                // XML項目の取得とともに値の検査を行う
                XDocument reqXml = XDocument.Parse(paraXml);
                xmlData = new IC9L20101RequestXmlData(reqXml);

                // 販売店コードをコンテキストに設定する
                l0ServiceContext.SetCdHanbaitenFunc(() => xmlData.CdHanbaitn);
                l2ServiceContext.SetCdHanbaitenFunc(() => xmlData.CdHanbaitn);

                //業態コードに"？"または"?"が含まれているかチェック
                if (l2ServiceContext.IC9L20101Service.CheckContainQuestionMark(xmlData.NoGyotai))
                {
                    // 終了コードとメッセージを登録
                    resultCode = WebServiceUtil.ErrorType.Check + IC9L20101RequestXmlData.ItemID.NoGyotai;
                    message = WebServiceUtil.ErrorTypeMessage.Check;
                    resXml = l2ServiceContext.IC9L20101Service.CreateResponseXml(resultCode, message, startDt);
                    Log.Info(string.Format(WebServiceUtil.ErrorTypeMessage.Check + "<Target:{0}, ItemCode:{1}, ValueType:{2}>", xmlData.NoGyotai, IC9L20101RequestXmlData.ItemID.NoGyotai, WebServiceUtil.ValueType.OTHER));
                    return resXml;
                }

                //陸支コードDB存在チェック
                int rikushCount = l2ServiceContext.IC9L20101Service.CheckRikush(xmlData.NoRikush);

                if (rikushCount < 1)
                {
                    throw new WebServiceException("1101", "");
                }
                #region <条件>非通知チェック*************************************************

                Log.Info("非通知設定チェック 開始");

                var CdKaisya = xmlData.CdKaisya;
                var CdTenpo = xmlData.CdTenpo;
                var NoRikush = xmlData.NoRikush;
                var NoSyasyu = xmlData.NoSyasyu.PadRight(3, ' ');
                var NoGyotai = xmlData.NoGyotai;
                var NoSeiri = xmlData.NoSeiri;
                var CdKamera = xmlData.CdKamera;
                var DdKenchi = xmlData.DdKenchi;
                var KbSyasyu = xmlData.KbSyasyu ?? "";
                var KbInOut = xmlData.KbInOut ?? "";
                var VclPicNm = xmlData.VclPicNm ?? "";

                // 登録NO業態コード(半角カナ変換)
                string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(NoGyotai,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                // 登録NO業態コード(全角変換)
                string UpperNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(NoGyotai,
                            Microsoft.VisualBasic.VbStrConv.Hiragana |
                            Microsoft.VisualBasic.VbStrConv.Wide,
                            0x411);
                // 登録NO整理番号(左0埋め)
                string keyNoSeiriNo = NoSeiri.PadLeft(4, '0');

                //非通知設定のチェック
                bool checkInfo = l2ServiceContext.IC9L20101Service.CheckNonNotificationVehicleInfo(
                    CdKaisya,
                    CdTenpo,
                    NoRikush,
                    NoSyasyu,
                    NoGyotai,
                    keyNoSeiriNo);

                #endregion

                // 該当有
                if (checkInfo)
                {
                    #region 非通知対象*************************************************

                    try
                    {
                        var CdGeto = l2ServiceContext.IC9L20101Service.GetGetoCd(CdKaisya, CdTenpo, CdKamera);
                        // 来店通知テーブルに登録する
                        int insert = l2ServiceContext.IC9L20101Service.CreateNonNotificationVehicleInfo(
                            CdKaisya,
                            CdTenpo,
                            DdKenchi,
                            NoRikush,
                            NoSyasyu,
                            UpperNoGyotaiCd,
                            keyNoSeiriNo,
                            CdGeto,
                            KbSyasyu,
                            KbInOut,
                            l2ServiceContext.HanbaitenCd + "\\" + CdKaisya + "\\" + CdTenpo + "\\" + DateTime.Today.ToString("yyyyMMdd") + "\\" + CdKamera + "\\" + VclPicNm,
                            L2Constant.TVWL225TConst.KB_RTT.NotNotificationTarget,       // 1:非通知対象
                            L2Constant.TVWL225TConst.FG_TOHO.CarIn,                      // 0:徒歩でない
                            L2Constant.TVWL225TConst.CD_UKEST.ExcludedOfNonNotify);      // 91:対象外(非通知)
                    }
                    catch (Exception)
                    {
                        throw new WebServiceException("9001", "");
                    }

                    #endregion
                }
                else
                {
                    #region 非通知対象外*************************************************

                    #region <条件>外出中車両チェック********************************************

                    // 外出中の車両のチェック
                    Log.Info("外出中の車両のチェック 開始");

                    checkInfo = l2ServiceContext.IC9L20101Service.IsGoOut(
                        CdKaisya,
                        CdTenpo,
                        NoRikush,
                        NoSyasyu,
                        NoGyotai,
                        keyNoSeiriNo);
                    #endregion

                    // 該当有
                    if (checkInfo)
                    {
                        #region 外出中*******************************************

                        try
                        {
                            // 来店通知テーブルに登録する
                            var CdGeto = l2ServiceContext.IC9L20101Service.GetGetoCd(CdKaisya, CdTenpo, CdKamera);
                            int insert = l2ServiceContext.IC9L20101Service.CreateNonNotificationVehicleInfo(
                                CdKaisya,
                                CdTenpo,
                                DdKenchi,
                                NoRikush,
                                NoSyasyu,
                                UpperNoGyotaiCd,
                                keyNoSeiriNo,
                                CdGeto,
                                KbSyasyu,
                                KbInOut,
                                l2ServiceContext.HanbaitenCd + "\\" + CdKaisya + "\\" + CdTenpo + "\\" + DateTime.Today.ToString("yyyyMMdd") + "\\" + CdKamera + "\\" + VclPicNm,
                                L2Constant.TVWL225TConst.KB_RTT.NotNotificationTarget,  //  1:非通知対象
                                L2Constant.TVWL225TConst.FG_TOHO.CarIn,                 //  0:徒歩でない
                                L2Constant.TVWL225TConst.CD_UKEST.ExcludedOfGoOut);     // 94:対象外(外出中)
                        }
                        catch (Exception)
                        {
                            throw new WebServiceException("9001", "");
                        }

                        #endregion
                    }
                    else
                    {
                        #region 外出中でない************************************

                        // ai21／i-CROP-J 取込DB更新（1回目：通知前）
                        // SQL(1)～(6)で通知処理が参照する腹持ちテーブルを最新化する。
                        // 取得した顧客リスト等は取込DB更新（2回目）へ引き回す
                        RunRaitenTutiHaramochiPre(
                            CdKaisya, NoRikush, NoSyasyu,
                            keyNoGyotaiCd, keyNoSeiriNo);

                        //処理続き、来店通知データ保持
                        notifyEntity = new TVWL225TDTO()
                        {
                            CdKaisya = CdKaisya,
                            CdTenpo = CdTenpo,
                            DtKenti = DateTime.Parse(DdKenchi),
                            KjRikusim = NoRikush,
                            KbNosyasyu = NoSyasyu,
                            CdNogyotai = UpperNoGyotaiCd,
                            NoNoseiri = keyNoSeiriNo,
                            CdGcamera = CdKamera,
                            KbSyasyu = xmlData.KbSyasyu,
                            MjVclpicnm = VclPicNm,
                            KbInout = xmlData.KbInOut,
                            KbRtt = "0",
                            FgSraiten = L2Constant.TVWL225TConst.FG_SRAITEN.FirstVisit
                        };

                        #region <条件>来店予定取得****************************************

                        // 来店予定情報を取得
                        Log.Info("来店予定情報取得 開始");

                        List<ReservationModel> resInfoListAll = l0ServiceContext.Reservation.GetReservationListForUke(
                                CdKaisya,
                                CdTenpo,
                                DateTime.Now.Date.ToString("yyyyMMdd"),
                                NoRikush,
                                NoSyasyu,
                                keyNoGyotaiCd,
                                keyNoSeiriNo,
                                0                   // PC用
                                );
                        reservationEntityList = new List<TVWL101TDTO>();

                        Log.Info("来店予定情報取得 終了　Count：" + resInfoListAll.Count);

                        // 来店予定ステータスが未来店のみに絞る
                        var resInfoList = resInfoListAll.Where(model => (model.CdStatus == "01" || model.CdStatus == null));

                        if (resInfoList.Count() <= 0)
                        {
                            // 「AC9L10102_来店予定取得（代車）」APIを実行する。
                            resInfoListAll = l0ServiceContext.Reservation.GetReservationListDaisya(
                                CdKaisya,
                                CdTenpo,
                                DateTime.Now.Date.ToString("yyyyMMdd"),
                                NoRikush,
                                NoSyasyu,
                                keyNoGyotaiCd,
                                keyNoSeiriNo);

                            resInfoList = resInfoListAll.Where(model => (model.CdStatus == "01" || model.CdStatus == null));

                            var loanerReservation = resInfoList.Where(plan => !string.IsNullOrWhiteSpace(plan.NoDnoseiri)) // 代車ありで絞り込み
                                                               .OrderBy(plan => plan.CdYoyaku) // 予約IDの若い順
                                                               .FirstOrDefault();

                            // ＜該当有＞
                            if (loanerReservation != null)
                            {
                                var CdGeto = l2ServiceContext.IC9L20101Service.GetGetoCd(CdKaisya, CdTenpo, CdKamera);
                                // 来店通知テーブルに登録する（履歴として代車も登録は実施する）
                                int insert = l2ServiceContext.IC9L20101Service.CreateNonNotificationVehicleInfo(
                                    CdKaisya,
                                    CdTenpo,
                                    DdKenchi,
                                    NoRikush,
                                    NoSyasyu,
                                    UpperNoGyotaiCd,
                                    keyNoSeiriNo,
                                    CdGeto,
                                    KbSyasyu,
                                    KbInOut,
                                    l2ServiceContext.HanbaitenCd + "\\" + CdKaisya + "\\" + CdTenpo + "\\" + DateTime.Today.ToString("yyyyMMdd") + "\\" + CdKamera + "\\" + VclPicNm,
                                    L2Constant.TVWL225TConst.KB_RTT.NotNotificationTarget,       // 1:非通知対象
                                    L2Constant.TVWL225TConst.FG_TOHO.CarIn,                      // 0:徒歩でない
                                    L2Constant.TVWL225TConst.CD_UKEST.VisitByLoanerCar);         // 93:代車来店

                                // 顧客車両で通知内容を書き換え
                                notifyEntity.KjRikusim = String.IsNullOrEmpty(loanerReservation.KjRikusim) ? null : loanerReservation.KjRikusim;
                                notifyEntity.KbNosyasyu = String.IsNullOrEmpty(loanerReservation.KbNosyasyu) ? null : loanerReservation.KbNosyasyu;
                                notifyEntity.CdNogyotai = String.IsNullOrEmpty(loanerReservation.CdNogyotaid) ? null : loanerReservation.CdNogyotaid.Trim();
                                notifyEntity.NoNoseiri = String.IsNullOrEmpty(loanerReservation.NoNoseiri) ? null : loanerReservation.NoNoseiri.Trim().PadLeft(4, '0');
                            }
                        }

                        #endregion

                        if (resInfoList.Count() > 0)
                        {
                            #region 予定有り*******************************************

                            // 予定情報よりおもてなし顧客Entity生成
                            ReservationModel firstRow = resInfoList.First();

                            var resModelList = resInfoList.Where(model => model.TmYotei == firstRow.TmYotei);

                            decimal CdCstmr = string.IsNullOrWhiteSpace(firstRow.CdCstmr) ? 0 : decimal.Parse(firstRow.CdCstmr);

                            customerEntity = l2ServiceContext.IC9L20101Service.GetCustomerInfo(CdCstmr);

                            // 予定情報よりおもてなし車両Entityを生成
                            decimal CdVcl = string.IsNullOrWhiteSpace(firstRow.CdVcl) ? 0 : decimal.Parse(firstRow.CdVcl);
                            carEntity = l2ServiceContext.IC9L20101Service.GetCarInfo(CdVcl, CdCstmr);

                            //予約情報にSMB予約IDがある かつ 洗車区分が「洗車あり」または「エンジニア洗車」 かつ 登録元区分が「SMB」の場合
                            if (!string.IsNullOrEmpty(firstRow.CdSmbyoyaku) &&
                            (firstRow.KbSensha == Common.Constant.L1Constant.TVWL101TConst.KB_SENSHA.SenshaAri ||
                                firstRow.KbSensha == Common.Constant.L1Constant.TVWL101TConst.KB_SENSHA.EnjiniaSensha) &&
                            firstRow.KbTorokumot == Common.Constant.L1Constant.TVWL101TConst.KB_TOROKMOT.SMB)
                            {
                                //notifyEntity.NoWash = l2ServiceContext.IC9L20101Service.GetNoWash(firstRow.CdYoyaku, firstRow.CdKaisya, firstRow.CdTenpo);
                                //残課題対応_21PRJ00165　配信後の不具合対応のため追加
                                notifyEntity.NoWash = null;
                            }

                            // 来店目的の数、予約リストテーブルを生成
                            foreach (ReservationModel item in resModelList)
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

                            //8)	来店状況の取得	
                            //おもてなしDBの車両・顧客情報の検索で該当があった場合に実施	
                            DataTable zenkaiRaiten = l2ServiceContext.IC9L20101Service.GetRaitenStatusInfo(CdKaisya, CdTenpo, (decimal)carEntity.CdVcl, (decimal)customerEntity.CdCstmr);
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
                                if (cnt > 0)
                                {
                                    //来店中人数　＞　0　の場合は「来店中」
                                    //「来店中」と判断した場合、来店通知テーブルに追加して終了処理へ		
                                    try
                                    {
                                        // 来店通知テーブルに登録する
                                        var CdGeto = l2ServiceContext.IC9L20101Service.GetGetoCd(CdKaisya, CdTenpo, CdKamera);
                                        int insert = l2ServiceContext.IC9L20101Service.CreateNonNotificationVehicleInfo(
                                            CdKaisya,
                                            CdTenpo,
                                            DdKenchi,
                                            NoRikush,
                                            NoSyasyu,
                                            UpperNoGyotaiCd,
                                            keyNoSeiriNo,
                                            CdGeto,
                                            KbSyasyu,
                                            KbInOut,
                                            l2ServiceContext.HanbaitenCd + "\\" + CdKaisya + "\\" + CdTenpo + "\\" + DateTime.Today.ToString("yyyyMMdd") + "\\" + CdKamera + "\\" + VclPicNm,
                                            L2Constant.TVWL225TConst.KB_RTT.NotNotificationTarget,  //1:非通知対象
                                            L2Constant.TVWL225TConst.FG_TOHO.CarIn,                 //0:徒歩でない
                                            L2Constant.TVWL225TConst.CD_UKEST.ExcludedOfVisit);     //90：対象外(来店中)
                                    }
                                    catch (Exception)
                                    {
                                        throw new WebServiceException("9001", "");
                                    }
                                }
                                else
                                {
                                    notifyEntity.FgSraiten = L2Constant.TVWL225TConst.FG_SRAITEN.VisitAgain;
                                    DateTime ZRaiten;
                                    if (DateTime.TryParse(zenkaiRaiten.Rows[0]["DT_ZRITEN"].ToString(), out ZRaiten))
                                    {
                                        notifyEntity.DtZraiten = ZRaiten;
                                    }

                                    //来店通知API処理へ
                                    RunNotifyVisitService(ref resultCode, ref message, cnt);
                                }
                            }
                            else
                            {
                                //来店通知API処理へ
                                RunNotifyVisitService(ref resultCode, ref message, cnt);
                            }

                            #endregion

                        }
                        else
                        {
                            #region 予定無し******************************************

                            //予約候補検索
                            Log.Info("予約候補情報取得開始");
                            List<ReservationModel> optionResInfoListAll = l0ServiceContext.Reservation.GetReservationListForUke(
                                CdKaisya,
                                CdTenpo,
                                DateTime.Now.Date.ToString("yyyyMMdd"),
                                NoRikush,
                                NoSyasyu,
                                keyNoGyotaiCd,
                                keyNoSeiriNo,
                                0,                   // PC用
                                true
                                );
                            reservationEntityList = new List<TVWL101TDTO>();
                            Log.Info("予約候補情報取得終了");

                            // 来店予定ステータスが未来店のみに絞る
                            var optionResInfoList = optionResInfoListAll.Where(model => (model.CdStatus == "01" || model.CdStatus == null));


                            if (optionResInfoList.GroupBy(model => new { model.CdVcl, model.CdCstmr }).Count() == 1)
                            {
                                #region 1件の予定候補あり******************************************
                                //予約候補紐づけ
                                Log.Info("予約候補紐づけ開始");

                                // 予定情報よりおもてなし顧客Entity生成
                                ReservationModel firstRow = optionResInfoList.First();

                                var optionResModelList = optionResInfoList.Where(model => model.TmYotei == firstRow.TmYotei);

                                decimal CdCstmr = string.IsNullOrWhiteSpace(firstRow.CdCstmr) ? 0 : decimal.Parse(firstRow.CdCstmr);

                                customerEntity = l2ServiceContext.IC9L20101Service.GetCustomerInfo(CdCstmr);

                                // 予定情報よりおもてなし車両Entityを生成
                                decimal CdVcl = string.IsNullOrWhiteSpace(firstRow.CdVcl) ? 0 : decimal.Parse(firstRow.CdVcl);
                                carEntity = l2ServiceContext.IC9L20101Service.GetCarInfo(CdVcl, CdCstmr);

                                // 車両情報を更新
                                l0ServiceContext.ReservationService.UpdateVehicleInfo(CdVcl, CdCstmr, NoRikush, NoSyasyu, keyNoGyotaiCd, UpperNoGyotaiCd);

                                // 来店目的の数、予約リストテーブルを生成
                                foreach (ReservationModel item in optionResModelList)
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

                                //8)	来店状況の取得	
                                //おもてなしDBの車両・顧客情報の検索で該当があった場合に実施	
                                DataTable zenkaiRaiten = l2ServiceContext.IC9L20101Service.GetRaitenStatusInfo(CdKaisya, CdTenpo, (decimal)carEntity.CdVcl, (decimal)customerEntity.CdCstmr);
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
                                    if (cnt > 0)
                                    {
                                        //来店中人数　＞　0　の場合は「来店中」
                                        //「来店中」と判断した場合、来店通知テーブルに追加して終了処理へ		
                                        try
                                        {
                                            // 来店通知テーブルに登録する
                                            var CdGeto = l2ServiceContext.IC9L20101Service.GetGetoCd(CdKaisya, CdTenpo, CdKamera);
                                            int insert = l2ServiceContext.IC9L20101Service.CreateNonNotificationVehicleInfo(
                                                CdKaisya,
                                                CdTenpo,
                                                DdKenchi,
                                                NoRikush,
                                                NoSyasyu,
                                                UpperNoGyotaiCd,
                                                keyNoSeiriNo,
                                                CdGeto,
                                                KbSyasyu,
                                                KbInOut,
                                                l2ServiceContext.HanbaitenCd + "\\" + CdKaisya + "\\" + CdTenpo + "\\" + DateTime.Today.ToString("yyyyMMdd") + "\\" + CdKamera + "\\" + VclPicNm,
                                                L2Constant.TVWL225TConst.KB_RTT.NotNotificationTarget,  //1:非通知対象
                                                L2Constant.TVWL225TConst.FG_TOHO.CarIn,                 //0:徒歩でない
                                                L2Constant.TVWL225TConst.CD_UKEST.ExcludedOfVisit);     //90：対象外(来店中)
                                        }
                                        catch (Exception)
                                        {
                                            throw new WebServiceException("9001", "");
                                        }
                                    }
                                    else
                                    {
                                        notifyEntity.FgSraiten = L2Constant.TVWL225TConst.FG_SRAITEN.VisitAgain;
                                        DateTime ZRaiten;
                                        if (DateTime.TryParse(zenkaiRaiten.Rows[0]["DT_ZRITEN"].ToString(), out ZRaiten))
                                        {
                                            notifyEntity.DtZraiten = ZRaiten;
                                        }

                                        //来店通知API処理へ
                                        RunNotifyVisitService(ref resultCode, ref message, cnt);
                                    }
                                }
                                else
                                {
                                    //来店通知API処理へ
                                    RunNotifyVisitService(ref resultCode, ref message, cnt);
                                }
                                #endregion
                            }
                            else
                            {
                                // 予定が存在しない場合
                                // ※腹持ちDB更新は外出中チェック直後の取込DB更新（1回目）で実施済み

                                Log.Info("車両情報顧客情報取得 開始");

                                //AI21車両情報顧客情報取得
                                DataTable dtAi21j = l2ServiceContext.IC9L20101Service.GetCarAndCostomerInfoForAi21j(
                                         CdKaisya,
                                         CdTenpo,
                                         NoRikush,
                                         NoSyasyu,
                                         UpperNoGyotaiCd,
                                         keyNoSeiriNo);

                                //i-CROP-J車両情報顧客情報取得
                                DataTable dtIcj = l2ServiceContext.IC9L20101Service.GetCarAndCostomerInfoForICJ(
                                         CdKaisya,
                                         CdTenpo,
                                         NoRikush,
                                         NoSyasyu,
                                         UpperNoGyotaiCd,
                                         keyNoSeiriNo);

                                //おもてなし車両情報顧客情報取得
                                DataTable dtOmtns = l2ServiceContext.IC9L20101Service.GetCarAndCostomerInfoForOmotenashi(
                                        CdKaisya,
                                        CdTenpo,
                                        NoRikush,
                                        NoSyasyu,
                                        UpperNoGyotaiCd,
                                        keyNoSeiriNo);

                                if (dtOmtns == null)
                                {
                                    #region おもてなし登録無し（初回来店）*******************************
                                    var dbKbn = string.Empty;
                                    if (dtAi21j != null || dtIcj != null)
                                    {
                                        #region 基幹から登録>>>>>>>>>>>>>>>>>>>>

                                        // 顧客情報を保持
                                        var CdCstmr = l0ServiceContext.NotifyVisitService.GetCstmrCd();

                                        customerEntity = new TVWL010TDTO();
                                        carEntity = new TVWL011TDTO();
                                        carEntity.KbSyutoku = L0Constant.TVWL011TConst.KB_SYUTOKU.Kikan;
                                        if (dtAi21j != null)
                                        {
                                            // ai21Jのデータからおもてなしデータを作成する
                                            CommonUtil.SetDTOValueFromDataTable(carEntity, dtAi21j);
                                            CommonUtil.SetDTOValueFromDataTable(customerEntity, dtAi21j);
                                            // UT-758、761暫定対応
                                            try
                                            {
                                                l0ServiceContext.NotifyVisitService.GetCustomersYobiKbn(CdKaisya, CdTenpo, true, customerEntity.CdDcstmr, carEntity.CdNorikusi, carEntity.KbNosyasyu, carEntity.CdNogyotai, carEntity.NoNoseiri, ref customerEntity);
                                            }
                                            catch (Exception e)
                                            {
                                                Log.Error("SC9L20101 IsError LogicRoot:[001]");
                                                Log.Error(e.Message);
                                                Log.Error(e.StackTrace);
                                            }
                                            dbKbn = DB_KBN.AI21;
                                        }
                                        else if (dtIcj != null)
                                        {
                                            // i-CROP-Jのデータからおもてなしデータを作成する
                                            CommonUtil.SetDTOValueFromDataTable(carEntity, dtIcj);
                                            CommonUtil.SetDTOValueFromDataTable(customerEntity, dtIcj);
                                            // UT-758、761暫定対応
                                            try
                                            {
                                                l0ServiceContext.NotifyVisitService.GetCustomersYobiKbn(CdKaisya, CdTenpo, false, customerEntity.CdDcstmr, carEntity.CdNorikusi, carEntity.KbNosyasyu, carEntity.CdNogyotai, carEntity.NoNoseiri, ref customerEntity);
                                            }
                                            catch (Exception e)
                                            {
                                                Log.Error("SC9L20101 IsError LogicRoot:[002]");
                                                Log.Error(e.Message);
                                                Log.Error(e.StackTrace);
                                            }
                                            dbKbn = DB_KBN.ICJ;
                                        }

                                        //※車両はなくても顧客情報は別の車両来店時に作成されている可能性があるので検索して判断
                                        DataTable dt = l2ServiceContext.IC9L20101Service.GetCarAndCostomerInfoListForOmtns(CdKaisya, customerEntity.CdDcstmr);

                                        if (dt != null)
                                        {
                                            var customer = new TVWL010TDTO();
                                            //var car = new TVWL011TDTO();
                                            CommonUtil.SetDTOValueFromDataTable(customer, dt);
                                            //CommonUtil.SetDTOValueFromDataTable(car, dt);
                                            if (customer.CdCstmr != null)
                                            {
                                                customerEntity.CdCstmr = customer.CdCstmr;
                                            }
                                            else
                                            {
                                                customerEntity.CdCstmr = l0ServiceContext.NotifyVisitService.GetCstmrCd();
                                            }
                                            //if (car.CdVcl != null)
                                            //{
                                            //    carEntity.CdVcl = car.CdVcl;
                                            //}
                                            //else
                                            //{
                                            carEntity.CdVcl = l0ServiceContext.NotifyVisitService.GetVclCd();
                                            //}
                                        }
                                        else
                                        {
                                            customerEntity.CdCstmr = l0ServiceContext.NotifyVisitService.GetCstmrCd();
                                            carEntity.CdVcl = l0ServiceContext.NotifyVisitService.GetVclCd();
                                        }

                                        customerEntity.CdKaisya = CdKaisya;
                                        customerEntity.KnOkyakuse = ChangeUtility.ChangecompanyName(Trim(customerEntity.KnOkyakuse));
                                        customerEntity.KnOkyakume = ChangeUtility.ChangecompanyName(Trim(customerEntity.KnOkyakume));
                                        customerEntity.KjOkyakum = ChangeUtility.ChangecompanyName(customerEntity.KjOkyakum);
                                        customerEntity.DtSakusei = DateTime.Now;
                                        customerEntity.DtKosin = DateTime.Now;
                                        customerEntity.CdSksisya = FUNC_ID_RECV_NUMBER;
                                        customerEntity.CdKsnsya = FUNC_ID_RECV_NUMBER;
                                        customerEntity.CdSksikino = FUNC_ID_RECV_NUMBER;
                                        customerEntity.CdKsnkino = FUNC_ID_RECV_NUMBER;

                                        var CdVcl = l0ServiceContext.NotifyVisitService.GetVclCd();
                                        // 店舗コード
                                        carEntity.CdKaisya = CdKaisya;
                                        carEntity.CdCstmr = customerEntity.CdCstmr;
                                        carEntity.KjRikusim = NoRikush;
                                        carEntity.CdNogyotaid = UpperNoGyotaiCd;
                                        carEntity.MjColor = ChangeUtility.ChangeColorName(CdKaisya, carEntity.MjColor);
                                        //車両情報を保持
                                        carEntity.DtSakusei = DateTime.Now;
                                        carEntity.DtKosin = DateTime.Now;
                                        carEntity.CdSksisya = FUNC_ID_RECV_NUMBER;
                                        carEntity.CdKsnsya = FUNC_ID_RECV_NUMBER;
                                        carEntity.CdSksikino = FUNC_ID_RECV_NUMBER;
                                        carEntity.CdKsnkino = FUNC_ID_RECV_NUMBER;

                                        #endregion
                                    }
                                    else
                                    {
                                        #region 新規客>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

                                        //新規顧客/車両でおもてなしデータを作成する
                                        // 顧客情報を保持
                                        var CdCstmr = l0ServiceContext.NotifyVisitService.GetCstmrCd();
                                        customerEntity = new TVWL010TDTO();
                                        customerEntity.CdKaisya = CdKaisya;
                                        //customerEntity.CdTenpo = CdTenpo;
                                        customerEntity.CdCstmr = CdCstmr;
                                        customerEntity.DtSakusei = DateTime.Now;
                                        customerEntity.DtKosin = DateTime.Now;
                                        customerEntity.CdSksisya = FUNC_ID_RECV_NUMBER;
                                        customerEntity.CdKsnsya = FUNC_ID_RECV_NUMBER;
                                        customerEntity.CdSksikino = FUNC_ID_RECV_NUMBER;
                                        customerEntity.CdKsnkino = FUNC_ID_RECV_NUMBER;

                                        //車両情報を保持
                                        var CdVcl = l0ServiceContext.NotifyVisitService.GetVclCd();
                                        carEntity = new TVWL011TDTO();
                                        carEntity.CdKaisya = CdKaisya;
                                        //carEntity.CdTenpo = CdTenpo;
                                        carEntity.CdVcl = CdVcl;
                                        carEntity.CdCstmr = CdCstmr;
                                        carEntity.KjRikusim = NoRikush;
                                        carEntity.CdNogyotai = NoGyotai;
                                        carEntity.CdNorikusi = string.Empty;
                                        carEntity.KbNosyasyu = NoSyasyu;
                                        carEntity.CdNogyotaid = UpperNoGyotaiCd;
                                        carEntity.CdNogyotai = keyNoGyotaiCd;
                                        carEntity.NoNoseiri = keyNoSeiriNo;
                                        carEntity.KbSyutoku = L0Constant.TVWL011TConst.KB_SYUTOKU.Omtns;

                                        carEntity.DtSakusei = DateTime.Now;
                                        carEntity.DtKosin = DateTime.Now;
                                        carEntity.CdSksisya = FUNC_ID_RECV_NUMBER;
                                        carEntity.CdKsnsya = FUNC_ID_RECV_NUMBER;
                                        carEntity.CdSksikino = FUNC_ID_RECV_NUMBER;
                                        carEntity.CdKsnkino = FUNC_ID_RECV_NUMBER;
                                        dbKbn = DB_KBN.OMTNS;

                                        #endregion

                                    }

                                    //おもてなしＤＢ更新・新規
                                    var renkeiEntity = new TVWL013TDTO();
                                    renkeiEntity.CdVcl = (decimal)carEntity.CdVcl;
                                    renkeiEntity.CdCstmr = (decimal)carEntity.CdCstmr;
                                    renkeiEntity.CdKanrencstmr = (decimal)carEntity.CdCstmr;
                                    renkeiEntity.KbZokugara = "0";
                                    renkeiEntity.DtSakusei = DateTime.Now;
                                    renkeiEntity.DtKosin = DateTime.Now;
                                    renkeiEntity.CdSksisya = FUNC_ID_RECV_NUMBER;
                                    renkeiEntity.CdKsnsya = FUNC_ID_RECV_NUMBER;
                                    renkeiEntity.CdSksikino = FUNC_ID_RECV_NUMBER;
                                    renkeiEntity.CdKsnkino = FUNC_ID_RECV_NUMBER;
                                    if (l0ServiceContext.NotifyVisitService.GetRenKeiInfo(renkeiEntity.CdVcl, renkeiEntity.CdCstmr, renkeiEntity.CdKanrencstmr) == 0)
                                    {
                                        l0ServiceContext.NotifyVisitService.RegistNotifyVisitinfo(customerEntity, carEntity, renkeiEntity);
                                    }
                                    else
                                    {
                                        l0ServiceContext.NotifyVisitService.RegistNotifyVisitinfo(customerEntity, carEntity, null);
                                    }

                                    //使用者登録
                                    if (dtAi21j != null && !string.IsNullOrEmpty(customerEntity.CdDcstmr))
                                    {
                                        var result = l0ServiceContext.OmotenashiKokyakuService.CreateUpdateSiyosya(
                                            carEntity.CdKaisya
                                            , carEntity.CdVcl.Value
                                            , carEntity.CdCstmr.Value
                                            , customerEntity.CdDcstmr
                                            , carEntity.CdNorikusi
                                            , carEntity.KbNosyasyu
                                            , carEntity.CdNogyotai
                                            , carEntity.NoNoseiri
                                            , customerEntity.KjOkyakum1
                                            , customerEntity.KjOkyakum2
                                            , customerEntity.MjSiyosya);
                                    }

                                    //お客様属性取得呼び出し
                                    l0ServiceContext.OmotenashiKokyakuService.SetKyakuzokusei(CdKaisya, CdTenpo, dbKbn, carEntity.KbSyryskbt, carEntity.CdHankaisy, carEntity.CdHantenpo, customerEntity.CdStafften, carEntity.MjSyamei, carEntity.CdCstmr.Value);

                                    //来店通知API処理へ
                                    RunNotifyVisitService(ref resultCode, ref message);

                                    #endregion

                                }
                                else
                                {
                                    #region おもてなし登録有り****************************

                                    // おもてなし顧客情報を保持
                                    customerEntity = new TVWL010TDTO();
                                    CommonUtil.SetDTOValueFromDataTable(customerEntity, dtOmtns);

                                    // おもてなし車両情報を保持
                                    carEntity = new TVWL011TDTO();
                                    CommonUtil.SetDTOValueFromDataTable(carEntity, dtOmtns);

                                    //8)	来店状況の取得	
                                    //おもてなしDBの車両・顧客情報の検索で該当があった場合に実施	
                                    DataTable zenkaiRaiten = l2ServiceContext.IC9L20101Service.GetRaitenStatusInfo(CdKaisya, CdTenpo, (decimal)carEntity.CdVcl, (decimal)customerEntity.CdCstmr);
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
                                        if (cnt > 0)
                                        {
                                            //来店中人数　＞　0　の場合は「来店中」
                                            //「来店中」と判断した場合、来店通知テーブルに追加して終了処理へ		
                                            try
                                            {
                                                // 来店通知テーブルに登録する
                                                var CdGeto = l2ServiceContext.IC9L20101Service.GetGetoCd(CdKaisya, CdTenpo, CdKamera);
                                                int insert = l2ServiceContext.IC9L20101Service.CreateNonNotificationVehicleInfo(
                                                    CdKaisya,
                                                    CdTenpo,
                                                    DdKenchi,
                                                    NoRikush,
                                                    NoSyasyu,
                                                    UpperNoGyotaiCd,
                                                    keyNoSeiriNo,
                                                    CdGeto,
                                                    KbSyasyu,
                                                    KbInOut,
                                                    l2ServiceContext.HanbaitenCd + "\\" + CdKaisya + "\\" + CdTenpo + "\\" + DateTime.Today.ToString("yyyyMMdd") + "\\" + CdKamera + "\\" + VclPicNm,
                                                    L2Constant.TVWL225TConst.KB_RTT.NotNotificationTarget,  //1:非通知対象
                                                    L2Constant.TVWL225TConst.FG_TOHO.CarIn,                 //0:徒歩でない
                                                    L2Constant.TVWL225TConst.CD_UKEST.ExcludedOfVisit);     //90：対象外(来店中)
                                            }
                                            catch (Exception)
                                            {
                                                throw new WebServiceException("9001", "");
                                            }
                                        }
                                        else
                                        {
                                            //来店中人数　＝　0　の場合は「再来店」　※本日の来店実績がある
                                            notifyEntity.FgSraiten = L2Constant.TVWL225TConst.FG_SRAITEN.VisitAgain;
                                            DateTime ZRaiten;
                                            if (DateTime.TryParse(zenkaiRaiten.Rows[0]["DT_ZRITEN"].ToString(), out ZRaiten))
                                            {
                                                notifyEntity.DtZraiten = ZRaiten;
                                            }

                                            //「再来店」と判断した場合、以下のおもてなしDB更新処理を実施後、来店通知API処理を実施
                                            if (dtAi21j != null || dtIcj != null)
                                            {
                                                //AI21J顧客情報
                                                var customerEntityAi21j = new TVWL010TDTO();
                                                var carEntityAi21j = new TVWL011TDTO();
                                                var dbKbn = string.Empty;
                                                if (dtAi21j != null)
                                                {
                                                    // ai21Jのデータからおもてなしデータを作成する
                                                    CommonUtil.SetDTOValueFromDataTable(carEntityAi21j, dtAi21j);
                                                    CommonUtil.SetDTOValueFromDataTable(customerEntityAi21j, dtAi21j);
                                                    // UT-758、761暫定対応
                                                    try
                                                    {
                                                        l0ServiceContext.NotifyVisitService.GetCustomersYobiKbn(CdKaisya, CdTenpo, true, customerEntityAi21j.CdDcstmr, carEntityAi21j.CdNorikusi, carEntityAi21j.KbNosyasyu, carEntityAi21j.CdNogyotai, carEntityAi21j.NoNoseiri, ref customerEntity);
                                                    }
                                                    catch (Exception e)
                                                    {
                                                        Log.Error("SC9L20101 IsError LogicRoot:[003]");
                                                        Log.Error(e.Message);
                                                        Log.Error(e.StackTrace);
                                                    }
                                                    dbKbn = DB_KBN.AI21;
                                                }
                                                else if (dtIcj != null)
                                                {
                                                    // i-CROP-Jのデータからおもてなしデータを作成する
                                                    CommonUtil.SetDTOValueFromDataTable(carEntityAi21j, dtIcj);
                                                    CommonUtil.SetDTOValueFromDataTable(customerEntityAi21j, dtIcj);
                                                    // UT-758、761暫定対応
                                                    try
                                                    {
                                                        l0ServiceContext.NotifyVisitService.GetCustomersYobiKbn(CdKaisya, CdTenpo, false, customerEntityAi21j.CdDcstmr, carEntityAi21j.CdNorikusi, carEntityAi21j.KbNosyasyu, carEntityAi21j.CdNogyotai, carEntityAi21j.NoNoseiri, ref customerEntity);
                                                    }
                                                    catch (Exception e)
                                                    {
                                                        Log.Error("SC9L20101 IsError LogicRoot:[004]");
                                                        Log.Error(e.Message);
                                                        Log.Error(e.StackTrace);
                                                    }
                                                    dbKbn = DB_KBN.ICJ;
                                                }

                                                customerEntity.KbSex = customerEntityAi21j.KbSex;
                                                customerEntity.CdDcstmr = customerEntityAi21j.CdDcstmr;
                                                customerEntity.KnOkyakuse = ChangeUtility.ChangecompanyName(Trim(customerEntityAi21j.KnOkyakuse));
                                                customerEntity.KnOkyakume = ChangeUtility.ChangecompanyName(Trim(customerEntityAi21j.KnOkyakume));
                                                customerEntity.KjOkyakum = ChangeUtility.ChangecompanyName(customerEntityAi21j.KjOkyakum);
                                                customerEntity.CdStaff = customerEntityAi21j.CdStaff;
                                                customerEntity.CdStafften = customerEntityAi21j.CdStafften;
                                                customerEntity.NoKeitai = customerEntityAi21j.NoKeitai;
                                                customerEntity.NoTel = customerEntityAi21j.NoTel;
                                                customerEntity.DtKosin = DateTime.Now;
                                                customerEntity.CdKsnsya = FUNC_ID_RECV_NUMBER;
                                                customerEntity.CdKsnkino = FUNC_ID_RECV_NUMBER;
                                                customerEntity.MjSiyosya = customerEntityAi21j.MjSiyosya;

                                                //AI21J車両情報
                                                carEntity.MjSyamei = carEntityAi21j.MjSyamei;
                                                carEntity.MjColor = ChangeUtility.ChangeColorName(CdKaisya, carEntityAi21j.MjColor);
                                                carEntity.DdSyotoro = carEntityAi21j.DdSyotoro;
                                                carEntity.CdHankaisy = carEntityAi21j.CdHankaisy;
                                                carEntity.CdHantenpo = carEntityAi21j.CdHantenpo;
                                                carEntity.MjFramekat = carEntityAi21j.MjFramekat;
                                                carEntity.NoFrame = carEntityAi21j.NoFrame;
                                                carEntity.DtKosin = DateTime.Now;
                                                carEntity.CdKsnsya = FUNC_ID_RECV_NUMBER;
                                                carEntity.CdKsnkino = FUNC_ID_RECV_NUMBER;
                                                carEntity.KbSyryskbt = carEntityAi21j.KbSyryskbt;

                                                //おもてなしＤＢ更新・新規
                                                l0ServiceContext.NotifyVisitService.RegistNotifyVisitinfo(customerEntity, carEntity, null);

                                                //使用者登録
                                                if (dtAi21j != null && !string.IsNullOrEmpty(customerEntity.CdDcstmr))
                                                {
                                                    var result = l0ServiceContext.OmotenashiKokyakuService.CreateUpdateSiyosya(
                                                        carEntity.CdKaisya
                                                        , carEntity.CdVcl.Value
                                                        , carEntity.CdCstmr.Value
                                                        , customerEntity.CdDcstmr
                                                        , carEntity.CdNorikusi
                                                        , carEntity.KbNosyasyu
                                                        , carEntity.CdNogyotai
                                                        , carEntity.NoNoseiri
                                                        , customerEntityAi21j.KjOkyakum1
                                                        , customerEntityAi21j.KjOkyakum2
                                                        , customerEntityAi21j.MjSiyosya);
                                                }

                                                //お客様属性取得呼び出し
                                                l0ServiceContext.OmotenashiKokyakuService.SetKyakuzokusei(CdKaisya, CdTenpo, dbKbn, carEntity.KbSyryskbt, carEntity.CdHankaisy, carEntity.CdHantenpo, customerEntity.CdStafften, carEntity.MjSyamei, carEntity.CdCstmr.Value);

                                            }
                                            //来店通知API処理へ
                                            RunNotifyVisitService(ref resultCode, ref message, cnt);
                                        }
                                    }
                                    else
                                    {
                                        //※本日の初回来店
                                        if (dtAi21j != null || dtIcj != null)
                                        {
                                            //AI21J顧客情報
                                            var customerEntityAi21j = new TVWL010TDTO();
                                            var carEntityAi21j = new TVWL011TDTO();
                                            var dbKbn = string.Empty;
                                            if (dtAi21j != null)
                                            {
                                                // ai21Jのデータからおもてなしデータを作成する
                                                CommonUtil.SetDTOValueFromDataTable(carEntityAi21j, dtAi21j);
                                                CommonUtil.SetDTOValueFromDataTable(customerEntityAi21j, dtAi21j);
                                                // UT-758、761暫定対応
                                                try
                                                {
                                                    l0ServiceContext.NotifyVisitService.GetCustomersYobiKbn(CdKaisya, CdTenpo, true, customerEntityAi21j.CdDcstmr, carEntityAi21j.CdNorikusi, carEntityAi21j.KbNosyasyu, carEntityAi21j.CdNogyotai, carEntityAi21j.NoNoseiri, ref customerEntity);
                                                }
                                                catch (Exception e)
                                                {
                                                    Log.Error("SC9L20101 IsError LogicRoot:[005]");
                                                    Log.Error(e.Message);
                                                    Log.Error(e.StackTrace);
                                                }
                                                dbKbn = DB_KBN.AI21;
                                            }
                                            else if (dtIcj != null)
                                            {
                                                // i-CROP-Jのデータからおもてなしデータを作成する
                                                CommonUtil.SetDTOValueFromDataTable(carEntityAi21j, dtIcj);
                                                CommonUtil.SetDTOValueFromDataTable(customerEntityAi21j, dtIcj);
                                                try
                                                {
                                                    l0ServiceContext.NotifyVisitService.GetCustomersYobiKbn(CdKaisya, CdTenpo, false, customerEntityAi21j.CdDcstmr, carEntityAi21j.CdNorikusi, carEntityAi21j.KbNosyasyu, carEntityAi21j.CdNogyotai, carEntityAi21j.NoNoseiri, ref customerEntity);
                                                }
                                                catch (Exception e)
                                                {
                                                    // UT-758、761暫定対応
                                                    Log.Error("SC9L20101 IsError LogicRoot:[006]");
                                                    Log.Error(e.Message);
                                                    Log.Error(e.StackTrace);
                                                }
                                                dbKbn = DB_KBN.ICJ;
                                            }

                                            customerEntity.KbSex = customerEntityAi21j.KbSex;
                                            customerEntity.CdDcstmr = customerEntityAi21j.CdDcstmr;
                                            customerEntity.KnOkyakuse = ChangeUtility.ChangecompanyName(Trim(customerEntityAi21j.KnOkyakuse));
                                            customerEntity.KnOkyakume = ChangeUtility.ChangecompanyName(Trim(customerEntityAi21j.KnOkyakume));
                                            customerEntity.KjOkyakum = ChangeUtility.ChangecompanyName(customerEntityAi21j.KjOkyakum);
                                            customerEntity.CdStaff = customerEntityAi21j.CdStaff;
                                            customerEntity.CdStafften = customerEntityAi21j.CdStafften;
                                            customerEntity.NoKeitai = customerEntityAi21j.NoKeitai;
                                            customerEntity.NoTel = customerEntityAi21j.NoTel;
                                            customerEntity.DtKosin = DateTime.Now;
                                            customerEntity.CdKsnsya = FUNC_ID_RECV_NUMBER;
                                            customerEntity.CdKsnkino = FUNC_ID_RECV_NUMBER;
                                            customerEntity.MjSiyosya = customerEntityAi21j.MjSiyosya;

                                            //AI21J車両情報
                                            carEntity.MjSyamei = carEntityAi21j.MjSyamei;
                                            carEntity.MjColor = ChangeUtility.ChangeColorName(CdKaisya, carEntityAi21j.MjColor);
                                            carEntity.DdSyotoro = carEntityAi21j.DdSyotoro;
                                            carEntity.CdHankaisy = carEntityAi21j.CdHankaisy;
                                            carEntity.CdHantenpo = carEntityAi21j.CdHantenpo;
                                            carEntity.MjFramekat = carEntityAi21j.MjFramekat;
                                            carEntity.NoFrame = carEntityAi21j.NoFrame;
                                            carEntity.DtKosin = DateTime.Now;
                                            carEntity.CdKsnsya = FUNC_ID_RECV_NUMBER;
                                            carEntity.CdKsnkino = FUNC_ID_RECV_NUMBER;
                                            carEntity.KbSyryskbt = carEntityAi21j.KbSyryskbt;

                                            //おもてなしＤＢ更新・新規
                                            l0ServiceContext.NotifyVisitService.RegistNotifyVisitinfo(customerEntity, carEntity, null);

                                            //使用者登録
                                            if (dtAi21j != null && !string.IsNullOrEmpty(customerEntity.CdDcstmr))
                                            {
                                                var result = l0ServiceContext.OmotenashiKokyakuService.CreateUpdateSiyosya(
                                                    carEntity.CdKaisya
                                                    , carEntity.CdVcl.Value
                                                    , carEntity.CdCstmr.Value
                                                    , customerEntity.CdDcstmr
                                                    , carEntity.CdNorikusi
                                                    , carEntity.KbNosyasyu
                                                    , carEntity.CdNogyotai
                                                    , carEntity.NoNoseiri
                                                    , customerEntityAi21j.KjOkyakum1
                                                    , customerEntityAi21j.KjOkyakum2
                                                    , customerEntityAi21j.MjSiyosya);
                                            }

                                            //お客様属性取得呼び出し
                                            l0ServiceContext.OmotenashiKokyakuService.SetKyakuzokusei(CdKaisya, CdTenpo, dbKbn, carEntity.KbSyryskbt, carEntity.CdHankaisy, carEntity.CdHantenpo, customerEntity.CdStafften, carEntity.MjSyamei, carEntity.CdCstmr.Value);
                                        }
                                        //来店通知API処理へ
                                        RunNotifyVisitService(ref resultCode, ref message, cnt);
                                    }

                                    #endregion
                                }

                                Log.Info("車両情報顧客情報取得 終了");
                            }

                            #endregion

                        }

                        #endregion
                    }

                    #endregion
                }
            }
            catch (WebServiceAi21Exception wex)
            {
                resultCode = wex.ResultCode;
                message = wex.Message;

                // ai21稼働時間外エラーである場合はエラーログを出力しない
                Log.Trace(wex.ToString());
            }
            catch (WebServiceException wex)
            {
                resultCode = wex.ResultCode;
                message = wex.Message;
                // おもてなし-1183 sh.ka 2019/07/19 START
                Log.Error(wex.ToString());
                // おもてなし-1183 sh.ka 2019/07/19 END
            }
            catch (XmlException xmlException)
            {
                resultCode = WebServiceUtil.XmlError;
                message = xmlException.Message;
                Log.Error(xmlException.Message);
            }
            catch (Exception e)
            {
                resultCode = WebServiceUtil.SystemError;
                message = e.Message;
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
            }
            finally
            {
                // ai21／i-CROP-J 取込DB更新（2回目：通知後）
                // 1回目実行済みの場合のみ、残りテーブル（SQL(7)～(10)）を更新する。
                // 通知APIの実行有無・成否によらず実行する（非通知対象・外出中で終了した場合は
                // コンテキスト未設定のため自動的にスキップされる）
                RunRaitenTutiHaramochiPost();

                resXml = l2ServiceContext.IC9L20101Service.CreateResponseXml(resultCode, message, startDt);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20101ResponseXmlData));
                    outXml.Serialize(writer, resXml);

                    // 結果XMLをエビデンスフォルダに出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID_RECV_NUMBER, startDt, false, writer.ToString());
                }
            }
            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return resXml;
        }

        #region
        /// <summary>
        /// ai21／i-CROP-J 取込DB更新（1回目：通知前）を実施する
        /// </summary>
        /// <remarks>
        /// SQL(1)～(6)により、通知処理が参照する腹持ちテーブルを最新化する。<br/>
        /// 取得した顧客リスト・陸支コード・レプリカDB更新日時はコンテキストとして保持し、
        /// 取込DB更新（2回目）で使用する。<br/>
        /// 例外発生時はログのみで処理続行（来店通知の機能継続を優先）。
        /// </remarks>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="noRikush">登録NO陸支名称（生値）</param>
        /// <param name="noSyasyu">登録NO車種区分（PadRight済3桁）</param>
        /// <param name="keyNoGyotaiCd">登録NO業態コード（半角カナ変換済）</param>
        /// <param name="keyNoSeiriNo">登録NO整理番号（0埋め4桁）</param>
        private void RunRaitenTutiHaramochiPre(
            string cdKaisya,
            string noRikush,
            string noSyasyu,
            string keyNoGyotaiCd,
            string keyNoSeiriNo)
        {
            Log.Info("ai21／i-CROP-J 取込DB更新（1回目） 開始");
            try
            {
                raitenTutiHaramochiCtx = l0ServiceContext.PurposeService
                    .Ai21ImportDBUpdateForRaitenTutiPre(
                        cdKaisya,
                        noRikush,
                        noSyasyu,
                        keyNoGyotaiCd,
                        keyNoSeiriNo);

                if (raitenTutiHaramochiCtx == null)
                {
                    Log.Info("ai21／i-CROP-J 取込DB更新（1回目） 対象なしまたは失敗のためスキップ");
                }
                else
                {
                    Log.Info(string.Format(
                        "ai21／i-CROP-J 取込DB更新（1回目） 完了 対象顧客={0}",
                        raitenTutiHaramochiCtx.OkyakuList.Count));
                }
            }
            catch (Exception refreshEx)
            {
                // 取込DB更新失敗はログ出力のみ。来店通知の機能継続を優先し
                // 後続の既存処理（GetCarAndCostomerInfoForAi21j 等）は継続する
                Log.Error("ai21／i-CROP-J 取込DB更新（1回目）失敗。古い腹持ちDBで後続処理を続行");
                Log.Error(refreshEx.Message);
                Log.Error(refreshEx.StackTrace);
                raitenTutiHaramochiCtx = null;
            }
        }

        /// <summary>
        /// ai21／i-CROP-J 取込DB更新（2回目：通知後）を実施する
        /// </summary>
        /// <remarks>
        /// 取込DB更新（1回目）で保持したコンテキストをもとに、残りの腹持ちテーブル
        /// （SQL(7)～(10)）を最新化する。1回目未実行（コンテキストなし）の場合は何もしない。<br/>
        /// 例外発生時はログのみで処理続行。
        /// </remarks>
        private void RunRaitenTutiHaramochiPost()
        {
            if (raitenTutiHaramochiCtx == null)
            {
                Log.Info("ai21／i-CROP-J 取込DB更新（2回目） ：1回目が失敗したためスキップ");
                return;
            }

            Log.Info("ai21／i-CROP-J 取込DB更新（2回目） 開始");
            try
            {
                bool importResult = l0ServiceContext.PurposeService
                    .Ai21ImportDBUpdateForRaitenTutiPost(raitenTutiHaramochiCtx);

                if (importResult)
                {
                    Log.Info("ai21／i-CROP-J 取込DB更新（2回目） 完了");
                }
                else
                {
                    Log.Warn("ai21／i-CROP-J 取込DB更新（2回目） 失敗");
                }
            }
            catch (Exception refreshEx)
            {
                Log.Error("ai21／i-CROP-J 取込DB更新（2回目）失敗");
                Log.Error(refreshEx.Message);
                Log.Error(refreshEx.StackTrace);
            }
        }

        #endregion

        /// <summary>
        /// 「来店通知」API　呼出
        /// </summary>
        /// <param name="resultCode"></param>
        /// <param name="message"></param>
        private void RunNotifyVisitService(ref string resultCode, ref string message, int kbn = -1)
        {
            if (customerEntity != null && carEntity != null)
            {
                UpdateLtcFlg();
            }

            // 「来店通知」APIを用いて情報登録と各種通知
            Log.Info("情報登録及び各種通知 開始");
            // 腹持ちテーブルはIC9L20101側の事前処理（RunRaitenTutiHaramochiPre/Post）で既に更新済みのため、
            // Notify内の重要メモ取得ではふりわけくんAPIによる再更新・API照会を行わずローカル腹持ちテーブルから直接取得する
            resultCode = l0ServiceContext.NotifyVisitService.Notify(new NotifyVisitInfo()
            {
                Notification = notifyEntity,
                VehicleInfo = carEntity,
                CustomerInfo = customerEntity,
                PlanInfoList = reservationEntityList,
                FgToho = CONST_FGTOHO_NO,
                FgSraiten = kbn > 0 ? "1" : "0",
                DtZraiten = kbn > 0 ? (DateTime?)notifyEntity.DtKenti : null
            }, true, true);

            if (resultCode != WebServiceUtil.Succeed)
            {
                switch (resultCode)
                {
                    case DATA_PRESENCE_ERROR:
                        message = "来店通知テーブルEntity必須エラー";
                        break;
                    case ResultCodeCheckError_Vehicle:
                        message = "おもてなし_車両基本テーブルEntity必須エラー";
                        break;
                    case ResultCodeCheckError_Customer:
                        message = "おもてなし_顧客基本テーブルEntity必須エラー";
                        break;
                    case ResultCodeCheckError_FgToho:
                        message = "徒歩フラグ必須エラー";
                        break;
                    case DATA_UPDATE_ERROR + NOTIFICATON_INSERT:
                        message = "来店通知_登録エラー";
                        break;
                    case DATA_UPDATE_ERROR + NOTIFICATON_VEHICLE_INSERT:
                        message = "来店通知_車両情報登録エラー";
                        break;
                    case DATA_UPDATE_ERROR + NOTIFICATON_CUSTOMER_INSERT:
                        message = "来店通知_顧客情報登録エラー";
                        break;
                    case DATA_UPDATE_ERROR + NOTIFICATON_PLAN_INSERT:
                        message = "来店通知_予定情報登録エラー";
                        break;
                    case DATA_UPDATE_ERROR + NOTIFICATON_ECARE_INSERT:
                        message = "来店通知_eケア情報登録エラー";
                        break;
                    default:
                        break;
                }
            }
            else
            {
                // 鍵タグラベルの印刷
                l2ServiceContext.IC9L20101Service.PrintKeyTagLabel(
                                                    notifyEntity.CdKaisya,
                                                    notifyEntity.CdTenpo,
                                                    notifyEntity.CdRtt);
            }
            Log.Info("情報登録及び各種通知 終了（結果：" + resultCode + "）");
        }
        /// <summary>
        /// LtcフラグををON
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">顧客</param>
        private int UpdateLtcFlg()
        {
            int ret = 0;
            var data = l0ServiceContext.GetRiyouHanbaitenMasterService.GetConfigValue("CD_LTCFLG");
            string ltcValue = (LTCFLG).Equals(data["CD_LTCFLG"].ToString()) ? "LTC" : null;
            if (!String.IsNullOrEmpty(ltcValue))
            {
                string[] ltcValues = ltcValue.Split(',');
                int i = 0;
                if (!string.IsNullOrEmpty(customerEntity.CdDcstmr))
                {
                    i = l0ServiceContext.ZyuyoMemoService.CheckLTCById(notifyEntity.CdKaisya, customerEntity.CdDcstmr, ltcValues);
                }
                else
                {
                    if (carEntity.CdNorikusi != null && carEntity.CdNogyotai != null && carEntity.KbNosyasyu != null && carEntity.NoNoseiri != null)
                    {
                        i = l0ServiceContext.ZyuyoMemoService.CheckLTCByNo(notifyEntity.CdKaisya, carEntity.CdNorikusi, carEntity.CdNogyotai.Trim(), carEntity.KbNosyasyu, carEntity.NoNoseiri, ltcValues);
                    }
                }

                if (i > 0)
                {
                    ret = l0ServiceContext.CustomerDetailsService.UpdateLtcFlag((decimal)customerEntity.CdCstmr, "1");
                }
            }
            return ret;
        }

        /// <summary>
        /// 顔認証受信IF
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果</returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L20130ResponseXmlData IC9L20130(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            // RequestXML
            IC9L20130RequestXmlData xmlData = null;

            // ResponseXML
            IC9L20130ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // エビデンス出力
            WebServiceUtil.OutputEvidencdLog(FUNC_ID_RCV_FACE_AUTHENTICATION, rcvTime, true, paraXml);
            // サービスコンテキスト
            l2ServiceContext = new L2ServiceContext(FUNC_ID_RCV_FACE_AUTHENTICATION);
            //リクエストデータの項目チェック結果を保持
            List<IC9L20130ResultData> resultList = new List<IC9L20130ResultData>();
            //
            IC9L20130ResultData result = new IC9L20130ResultData();

            using (StringReader reader = new StringReader(paraXml))
            {
                try
                {
                    try
                    {
                        XmlSerializer inXml = new XmlSerializer(typeof(IC9L20130RequestXmlData));
                        xmlData = (IC9L20130RequestXmlData)inXml.Deserialize(reader);
                    }
                    catch (Exception e)
                    {
                        throw new XmlException();
                    }

                    // リクエストデータの項目チェックを実施
                    resultList = l2ServiceContext.IC9L20130Service.CheckAndSaveData(xmlData);
                }
                catch (WebServiceException wex)
                {
                    result.resultCode = wex.ResultCode;
                    result.resultMessage = wex.Message;
                    resultList.Add(result);
                    // おもてなし-1183 sh.ka 2019/07/19 START
                    //Log.Error(wex.Message);
                    Log.Error(wex.ToString());
                    // おもてなし-1183 sh.ka 2019/07/19 END
                }
                catch (XmlException xmlEx)
                {
                    result.resultCode = WebServiceUtil.XmlError;
                    result.resultMessage = xmlEx.Message;
                    resultList.Add(result);
                    Log.Error(xmlEx.Message);
                }
                catch (Exception e)
                {
                    result.resultCode = WebServiceUtil.SystemError;
                    result.resultMessage = e.Message;
                    resultList.Add(result);
                    Log.Error(e.Message);
                }
            }

            // ResponseXML生成
            resData = l2ServiceContext.IC9L20130Service.CreateResponseXml(resultList, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20130ResponseXmlData));
                outXml.Serialize(writer, resData);
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID_RCV_FACE_AUTHENTICATION, rcvTime, false, writer.ToString());
                Log.Info(writer.ToString());
            }

            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return resData;
        }

        /// <summary>
        /// カメラ設置場所一覧取得IF
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果Xml</returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L20132ResponseXmlData IC9L20132(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            // RequestXML
            IC9L20132RequestXmlData xmlData = null;

            // ResponseXML
            IC9L20132ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            string resultCode = WebServiceUtil.Succeed;

            // Message
            string message = string.Empty;

            // ゲートカメラ情報
            List<IC9L20132GateCameraData> gcList = null;

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID_GET_CAMERA_LIST, rcvTime, true, paraXml);

                // サービスコンテキスト
                l2ServiceContext = new L2ServiceContext(FUNC_ID_GET_CAMERA_LIST);

                // XML項目の取得とともに値の検査を行う
                XDocument reqXml = XDocument.Parse(paraXml);
                xmlData = new IC9L20132RequestXmlData(reqXml);

                // 販売店コードをコンテキストに設定する
                l2ServiceContext.SetCdHanbaitenFunc(() => xmlData.HanbaitenCode);

                // ゲートカメラ情報の取得
                gcList = l2ServiceContext.IC9L20132Service.GetGateCameraInfo(xmlData.KaisyaCode, xmlData.TenpoCode);
            }
            catch (WebServiceException wex)
            {
                resultCode = wex.ResultCode;
                message = wex.Message;
                // おもてなし-1183 sh.ka 2019/07/19 START
                Log.Error(wex.ToString());
                // おもてなし-1183 sh.ka 2019/07/19 END
            }
            catch (XmlException xmlEx)
            {
                resultCode = WebServiceUtil.XmlError;
                message = xmlEx.Message;
                Log.Error(message);
            }
            catch (Exception ex)
            {
                resultCode = WebServiceUtil.SystemError;
                message = ex.Message;
                Log.Error(message);
                Log.Error(ex.StackTrace);
            }
            finally
            {
                // ResponseXML生成
                resData = l2ServiceContext.IC9L20132Service.CreateResponseXml(resultCode, message, gcList, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20132ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID_GET_CAMERA_LIST, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }
            }
            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return resData;
        }

        /// <summary>
        /// お出迎え回答受信IF
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果Xml</returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L20134ResponseXmlData IC9L20134(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            // RequestXML
            IC9L20134RequestXmlData xmlData = null;

            // ResponseXML
            IC9L20134ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            string resultCode = WebServiceUtil.Succeed;

            // Message
            string message = string.Empty;

            // 作業終了時間
            string tmSagyoed = string.Empty;

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID_RCV_WELCOME_ANSWER, rcvTime, true, paraXml);

                // サービスコンテキスト
                l2ServiceContext = new L2ServiceContext(FUNC_ID_RCV_WELCOME_ANSWER);

                // トランザクション開始
                l2ServiceContext.Start();

                l0ServiceContext = new L0ServiceContext(FUNC_ID_RCV_WELCOME_ANSWER, l2ServiceContext);

                // XML項目の取得とともに値の検査を行う
                XDocument reqXml = XDocument.Parse(paraXml);
                xmlData = new IC9L20134RequestXmlData(reqXml);

                // 販売店コードをコンテキストに設定する
                string cdHanbaiten = xmlData.HanbaitenCode;
                l2ServiceContext.SetCdHanbaitenFunc(() => cdHanbaiten);
                l0ServiceContext.SetCdHanbaitenFunc(() => cdHanbaiten);

                //来店通知情報を取得する
                // 排他フラグ
                bool haitaFlg = false;
                L2DbAccess.DTO.TVW240VDTO dto = l2ServiceContext.IC9L20134Service.GetNotifyVisitInfo(xmlData.NotifyVisitId, ref haitaFlg);
                if (dto == null)
                {
                    if (haitaFlg)
                    {
                        resultCode = "5001";
                        message = "排他エラー";
                        Log.Info("同タイミングでお出迎え回答受信IFを行ったことによる排他エラー発生。先に処理された方にてお出迎え受信処理は済んでいるため、後に処理された方(排他エラーが発生した方)は、処理中断で問題なし。");
                    }
                    else
                    {
                        resultCode = ResultCode_DataRequired;
                    }
                }
                else
                {
                    //リクエストXML.キャンセルフラグ<>1の場合
                    if (!CONST_FGCANCEL_YES.Equals(xmlData.FgCancel))
                    {
                        if (dto.CdUkest != CONST_UKETSUKECODE_00)
                        {
                            // 受付ｽﾃｰﾀｽが「00：未処理」以外の場合
                            // 終了コード「5001」を設定し処理を終了する
                            resultCode = ResultCodeCheckError_Exclusive;
                        }
                        else if (l2ServiceContext.IC9L20134Service.IsWelcoming(xmlData.WelcomeStaffCode))
                        {
                            // リクエストの応対スタッフが別の来店の応対中の場合
                            // 終了コード「5002」を設定し処理を終了する
                            resultCode = ResultCodeCheckError_ExclusiveOther;
                        }
                        else
                        {
                            if (dto.CdUmokuteki != L2Constant.TVWL221MConst.CD_MOKUTEKI.Service)
                            {
                                // 来店予約がない場合、洗車予約取得処理実行
                                WashWaitInfo washInfo = l0ServiceContext.ReceptionService.GetCarWashReservation(
                                    xmlData.KaisyaCode, xmlData.TenpoCode, dto.CdRtt, L2Constant.TVWL225TConst.KB_WASHMOTO.AppleWatch);

                                tmSagyoed = washInfo.WashEndTime.ToString("HHmm");

                                l2ServiceContext.IC9L20134Service.UpdateCarWashInfo(dto.CdRtt, washInfo, false);
                            }

                            // お出迎え対応スタッフ情報の更新
                            resultCode = l2ServiceContext.IC9L20134Service.UpdateWelcomeStaffInfo(xmlData);
                        }
                    }
                    else
                    {

                        //リクエストXML.キャンセルフラグ＝1の場合
                        if (dto.CdUkest != CONST_UKETSUKECODE_10 || xmlData.WelcomeStaffCode != dto.CdWelst)
                        {
                            //終了コード「5001」を設定し処理を終了する
                            resultCode = ResultCodeCheckError_Exclusive;
                        }
                        else
                        {
                            if (dto.CdUmokuteki != L2Constant.TVWL221MConst.CD_MOKUTEKI.Service)
                            {
                                // 来店予約がない場合、洗車予約キャンセル処理を実施
                                l0ServiceContext.ReceptionService.CarWashReservationCancel(
                                    xmlData.KaisyaCode, xmlData.TenpoCode, dto.CdRtt, L2Constant.TVWL225TConst.KB_WASHMOTO.AppleWatch);

                                l2ServiceContext.IC9L20134Service.UpdateCarWashInfo(dto.CdRtt, null, true);
                            }

                            // お出迎え対応スタッフ情報の更新
                            resultCode = l2ServiceContext.IC9L20134Service.UpdateWelcomeStaffInfo(xmlData.NotifyVisitId);
                        }
                    }

                    // トランザクション終了[コミット]
                    l2ServiceContext.Success();

                    //更新結果が０件場合、終了コードを設定し処理を終了する			
                    if (resultCode == WebServiceUtil.Succeed)
                    {
                        //関連機能への通知を行う
                        L0ServiceContext l0ServiceContent = new L0ServiceContext(FUNC_ID_RCV_WELCOME_ANSWER, cdHanbaiten);
                        Dictionary<string, string> parameters = new Dictionary<string, string>();

                        //来店表示（管理モニター）への通知
                        parameters.Add("CAMERACODE", dto.CdGcamera.Trim());
                        parameters.Add("TUTI", dto.CdRtt.ToString());
                        parameters.Add("FGCANCEL", xmlData.FgCancel);
                        l0ServiceContent.GeneralPurposeNotification.Notify(xmlData.KaisyaCode, xmlData.TenpoCode.PadRight(3, ' '), "2200", parameters);

                        // 洗車待ち目安への通知
                        l0ServiceContent.GeneralPurposeNotification.Notify(xmlData.KaisyaCode, xmlData.TenpoCode.PadRight(3, ' '), "2320", null);
                    }
                }
            }
            catch (WebServiceException wex)
            {
                // トランザクション終了[ロールバック]
                l2ServiceContext.Abort();
                resultCode = wex.ResultCode;
                message = wex.Message;
                // おもてなし-1183 sh.ka 2019/07/19 START
                Log.Error(wex.ToString());
                // おもてなし-1183 sh.ka 2019/07/19 END
            }
            catch (XmlException xmlEx)
            {
                // トランザクション終了[ロールバック]
                l2ServiceContext.Abort();
                resultCode = WebServiceUtil.XmlError;
                message = xmlEx.Message;
                Log.Error(message);
            }
            catch (Exception ex)
            {
                // トランザクション終了[ロールバック]
                l2ServiceContext.Abort();
                resultCode = WebServiceUtil.SystemError;
                message = ex.Message;
                Log.Error(message);
                Log.Error(ex.StackTrace);
            }
            finally
            {
                // ResponseXML生成
                resData = l2ServiceContext.IC9L20134Service.CreateResponseXml(resultCode, message, tmSagyoed, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20134ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID_RCV_WELCOME_ANSWER, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }
            }

            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return resData;
        }

        /// <summary>
        /// カメラ設置場所一覧取得IF
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果Xml</returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L20135ResponseXmlData IC9L20135(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            // RequestXML
            IC9L20135RequestXmlData xmlData = null;

            // ResponseXML
            IC9L20135ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            string resultCode = WebServiceUtil.Succeed;

            // Message
            string message = string.Empty;

            // ゲートカメラ情報
            List<IC9L20135GateCameraData> gcList = null;

            // サービスコンテキスト
            l2ServiceContext = new L2ServiceContext(FUNC_ID_GET_CAMERA_LIST_INCLUDE_SELECT_FLG);
            l2ServiceContext.Start();
            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID_GET_CAMERA_LIST_INCLUDE_SELECT_FLG, rcvTime, true, paraXml);

                // XML項目の取得とともに値の検査を行う
                XDocument reqXml = XDocument.Parse(paraXml);
                xmlData = new IC9L20135RequestXmlData(reqXml);

                // 販売店コードをコンテキストに設定する
                l2ServiceContext.SetCdHanbaitenFunc(() => xmlData.HanbaitenCode);

                // ゲートカメラ情報の取得
                gcList = l2ServiceContext.IC9L20135Service.GetGateCameraInfo(xmlData.KaisyaCode, xmlData.TenpoCode, xmlData.ShainCode);
                l2ServiceContext.Success();
            }
            catch (WebServiceException wex)
            {
                l2ServiceContext.Abort();
                resultCode = wex.ResultCode;
                message = wex.Message;
                // おもてなし-1183 sh.ka 2019/07/19 START
                Log.Error(wex.ToString());
                // おもてなし-1183 sh.ka 2019/07/19 END
            }
            catch (XmlException xmlEx)
            {
                l2ServiceContext.Abort();
                resultCode = WebServiceUtil.XmlError;
                message = xmlEx.Message;
                Log.Error(message);
            }
            catch (Exception ex)
            {
                l2ServiceContext.Abort();
                resultCode = WebServiceUtil.SystemError;
                message = ex.Message;
                Log.Error(message);
                Log.Error(ex.StackTrace);
            }
            finally
            {
                // ResponseXML生成
                resData = l2ServiceContext.IC9L20135Service.CreateResponseXml(resultCode, message, gcList, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20135ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID_GET_CAMERA_LIST_INCLUDE_SELECT_FLG, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }
            }
            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return resData;
        }

        /// <summary>
        /// 顔認証紐付結果取得IF
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果</returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L20136ResponseXmlData IC9L20136(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            // RequestXML
            IC9L20136RequestXmlData xmlData = null;

            // ResponseXML
            IC9L20136ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            var Common = new IC9L20136ResponseXmlData.Common()
            {
                ResultCode = WebServiceUtil.Succeed,
                Message = string.Empty
            };

            // 顔認証紐付結果リスト
            var ResultList = new IC9L20136ResponseXmlData.ResultLinkingKaoImageList();

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID_RCV_LINKING_LIST, rcvTime, true, paraXml);

                // サービスコンテキスト
                l2ServiceContext = new L2ServiceContext(FUNC_ID_RCV_LINKING_LIST);

                // トランザクション開始
                l2ServiceContext.Start();

                try
                {
                    //xml解析
                    using (StringReader reader = new StringReader(paraXml))
                    {
                        XmlSerializer inXml = new XmlSerializer(typeof(IC9L20136RequestXmlData));
                        xmlData = (IC9L20136RequestXmlData)inXml.Deserialize(reader);
                    }
                }
                catch (Exception)
                {
                    throw new XmlException();
                }

                //入力チェック
                l2ServiceContext.IC9L20136Service.CheckData(xmlData);

                // 販売店コードをコンテキストに設定する
                l2ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);

                //顔認証紐付結果取得更新
                l2ServiceContext.IC9L20136Service.GetAndUpdateFaceLinkingInfo(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.KbGet, ref ResultList);

                // トランザクション終了[コミット]
                l2ServiceContext.Success();
            }
            catch (WebServiceException wex)
            {
                // トランザクション終了[ロールバック]
                l2ServiceContext.Abort();
                Common.ResultCode = wex.ResultCode;
                Common.Message = wex.Message;
                // おもてなし-1183 sh.ka 2019/07/19 START
                Log.Error(wex.ToString());
                // おもてなし-1183 sh.ka 2019/07/19 END
            }
            catch (XmlException xmlEx)
            {
                // トランザクション終了[ロールバック]
                l2ServiceContext.Abort();
                Common.ResultCode = WebServiceUtil.XmlError;
                Common.Message = xmlEx.Message;
                Log.Error(xmlEx.Message);
            }
            catch (Exception ex)
            {
                // トランザクション終了[ロールバック]
                l2ServiceContext.Abort();
                Common.ResultCode = WebServiceUtil.SystemError;
                Common.Message = ex.Message;
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
            finally
            {
                // ResponseXML生成
                resData = l2ServiceContext.IC9L20136Service.CreateResponseXml(Common, ResultList, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20136ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID_RCV_LINKING_LIST, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }
            }

            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return resData;
        }


        /// <summary>
        /// 顔認証登録結果受信IF
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果Xml</returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L20137ResponseXmlData IC9L20137(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            // RequestXML
            IC9L20137RequestXmlData xmlData = null;

            // ResponseXML
            IC9L20137ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            var ResultList = new List<IC9L20137ResponseXmlData.ResultInformation>();

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID_RCV_FACECHECK_CREATE, rcvTime, true, paraXml);

                // サービスコンテキスト
                l2ServiceContext = new L2ServiceContext(FUNC_ID_RCV_FACECHECK_CREATE);

                try
                {
                    //xml解析
                    using (StringReader reader = new StringReader(paraXml))
                    {
                        XmlSerializer inXml = new XmlSerializer(typeof(IC9L20137RequestXmlData));
                        xmlData = (IC9L20137RequestXmlData)inXml.Deserialize(reader);
                    }
                }
                catch
                {
                    throw new XmlException();
                }

                //入力チェック
                l2ServiceContext.IC9L20137Service.CheckData(xmlData, ref ResultList);

                //顔認証登録結果の登録
                l2ServiceContext.IC9L20137Service.UpdateFaceCheckInfo(xmlData, ref ResultList);
            }
            catch (WebServiceException wex)
            {
                ResultList.Add(new IC9L20137ResponseXmlData.ResultInformation()
                {
                    ResultCode = wex.ResultCode,
                    Message = wex.Message
                });
                // おもてなし-1183 sh.ka 2019/07/19 START
                Log.Error(wex.ToString());
                // おもてなし-1183 sh.ka 2019/07/19 END
            }
            catch (XmlException xmlEx)
            {
                ResultList.Add(new IC9L20137ResponseXmlData.ResultInformation()
                {
                    ResultCode = WebServiceUtil.XmlError,
                    Message = xmlEx.Message
                });
                Log.Error(xmlEx.Message);
            }
            catch (Exception ex)
            {
                ResultList.Add(new IC9L20137ResponseXmlData.ResultInformation()
                {
                    ResultCode = WebServiceUtil.SystemError,
                    Message = ex.Message
                });
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
            finally
            {
                // ResponseXML生成
                resData = l2ServiceContext.IC9L20137Service.CreateResponseXml(ResultList, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20137ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID_RCV_FACECHECK_CREATE, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }
            }

            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return resData;
        }


        /// <summary>
        /// 来店目的登録IF
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果</returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L20141ResponseXmlData IC9L20141(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));
            Log.Info(paraXml);

            // RequestXML
            IC9L20141RequestXmlData xmlData = null;

            // ResponseXML
            IC9L20141ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            string resultCode = WebServiceUtil.Succeed;

            // Message
            string message = string.Empty;

            // エビデンス出力
            WebServiceUtil.OutputEvidencdLog(FUNC_ID_COM_PURPOSE_CREATE, rcvTime, true, paraXml);

            // サービスコンテキスト
            l2ServiceContext = new L2ServiceContext(FUNC_ID_COM_PURPOSE_CREATE);

            L0ServiceContext l0ServiceContent = new L0ServiceContext(FUNC_ID_RCV_WELCOME_ANSWER, l2ServiceContext);

            //リクエストデータの項目チェック結果を保持
            List<IC9L20141ResultData> resultList = new List<IC9L20141ResultData>();

            // トランザクション開始
            l2ServiceContext.Start();

            using (StringReader reader = new StringReader(paraXml))
            {
                try
                {
                    try
                    {
                        XmlSerializer inXml = new XmlSerializer(typeof(IC9L20141RequestXmlData));
                        xmlData = (IC9L20141RequestXmlData)inXml.Deserialize(reader);
                    }
                    catch (Exception)
                    {
                        throw new XmlException();
                    }

                    // リクエストデータの項目チェックを実施
                    resultList = l2ServiceContext.IC9L20141Service.CheckAndSaveData(xmlData);

                    // 販売店コードをコンテキストに設定する
                    l0ServiceContent.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);
                    l2ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);

                    if (resultList.Count != 0 && !resultList[0].resultCode.Equals(WebServiceUtil.Succeed))
                    {
                        // トランザクション終了[ロールバック]
                        l2ServiceContext.Abort();

                        // ResponseXML生成
                        resData = l2ServiceContext.IC9L20141Service.CreateResponseXml(resultList[0].resultCode, resultList[0].resultMessage, rcvTime);

                        using (StringWriter writer = new StringWriter())
                        {
                            XmlSerializer outXml = new XmlSerializer(typeof(IC9L20141ResponseXmlData));
                            outXml.Serialize(writer, resData);

                            // エビデンス出力
                            WebServiceUtil.OutputEvidencdLog(FUNC_ID_COM_PURPOSE_CREATE, rcvTime, false, writer.ToString());

                            Log.Info(writer.ToString());
                        }

                        Log.Info(string.Format("{0} WebService End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                        return resData;
                    }
                    // リクエストデータのモジュール固有チェックを実施
                    l2ServiceContext.IC9L20141Service.CheckModuleInput(xmlData);

                    L2DbAccess.DTO.TVWL225TDTO dto = l2ServiceContext.IC9L20141Service.GetNotifyVisitInfo(xmlData.Detail.CdNotifyVisit);

                    Dictionary<string, string> pushParam;
                    if (string.Equals("XX", xmlData.Detail.CdRaitenMokuteki))
                    {
                        // 退店の場合
                        // 洗車予約をキャンセル
                        l0ServiceContent.ReceptionService.CarWashReservationCancel(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, decimal.Parse(xmlData.Detail.CdNotifyVisit), string.Empty, true);

                        // 同一顧客車両の来店通知情報を全て削除する
                        var raitenTutiList = l0ServiceContent.ReceptionService.GetRaitenTutiInfoToSameCustVcl(dto.CdCstmr, dto.CdVcl, dto.CdKaisya, dto.CdTenpo);
                        List<decimal> delRttId = new List<decimal>();
                        foreach (var item in raitenTutiList.Where(p => L2Constant.TVWL225TConst.CD_UKEST.Untreated.Equals(p.CdUkest) ||
                            L2Constant.TVWL225TConst.CD_UKEST.Welcome.Equals(p.CdUkest) || L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete.Equals(p.CdUkest)))
                        {
                            // 受付ステータスを更新
                            l0ServiceContent.ReceptionService.UpdateUketukeStatus(item.CdRtt, L2Constant.TVWL225TConst.CD_UKEST.Leaving);

                            //AppleWatchで「退店」を選択された場合にCustomerInfoBoardのチップを削除する
                            l0ServiceContent.VisitorChipService.SetVisitorChip(dto.CdKaisya, dto.CdTenpo, VisitorChipService.OPERATION.DELETE, item.CdRtt, dto.CdCstmr);
                            delRttId.Add(item.CdRtt);
                        }

                        //来店目的ワークテーブルの物理削除
                        l2ServiceContext.IC9L20141Service.DeleteVisitPurpose(dto.CdKaisya, dto.CdTenpo, dto.CdVcl, dto.CdCstmr);

                        // トランザクション終了[コミット]
                        l2ServiceContext.Success();

                        //関連機能への通知を行う
                        //来店表示（管理モニター）への通知
                        foreach (var id in delRttId)
                        {
                            //AppleWatchで「退店」を選択された場合にCustomerInfoBoardへの更新Push通知を飛ばす
                            Dictionary<string, string> SC9L30302Params = new Dictionary<string, string>();
                            SC9L30302Params.Add("kaisyaCd", dto.CdKaisya);
                            SC9L30302Params.Add("tenpoCd", dto.CdTenpo);
                            SC9L30302Params.Add("rttCd", id.ToString());
                            l0ServiceContent.GeneralPurposeNotification.Notify(dto.CdKaisya, dto.CdTenpo, "4200", SC9L30302Params);
                            //Watchへの通知：4260を送信します
                            l0ServiceContent.SendNotifyUpdateCustomerInfoService.SendNotifyDeleteCustomerInfo(dto.CdKaisya, dto.CdTenpo, id);
                            pushParam = new Dictionary<string, string>
                            {
                                {"CAMERACODE", dto.CdGcamera.Trim()},
                                {"TUTI", id.ToString(CultureInfo.InvariantCulture)}
                            };
                            l0ServiceContent.GeneralPurposeNotification.Notify(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo.PadRight(3, ' '), "2120", pushParam);
                        }
                    }
                    else
                    {
                        // 退店以外の場合
                        // 来店目的の登録処理
                        l2ServiceContext.IC9L20141Service.ResistVisitPurpose(xmlData);

                        // 外出の場合
                        OutAreaModel ret = null;
                        if (L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut.Equals(xmlData.Detail.KbGaisyutu))
                        {
                            // 外出エリア移動API呼び出し
                            CommonParameter cp = new CommonParameter("IC9L20141")
                            {
                                cdKaisya = xmlData.Detail.CdKaisya,
                                cdTenpo = xmlData.Detail.CdTenpo
                            };

                            ret = l0ServiceContent.VisitorService.SetOutArea(cp, decimal.Parse(xmlData.Detail.CdNotifyVisit), 1);
                        }

                        // トランザクション終了[コミット]
                        l2ServiceContext.Success();

                        //関連機能への通知を行う
                        //来店表示（管理モニター）への通知
                        if (string.IsNullOrEmpty(dto.CdGcamera))
                        {
                            pushParam = new Dictionary<string, string>
                            {
                                {"CAMERACODE", ""}
                            };
                        }
                        else
                        {
                            pushParam = new Dictionary<string, string>
                            {
                                {"CAMERACODE", dto.CdGcamera.Trim()}
                            };
                        }

                        l0ServiceContent.GeneralPurposeNotification.Notify(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo.PadRight(3, ' '), "2210", pushParam);

                        l0ServiceContent.GeneralPurposeNotification.Notify(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo.PadRight(3, ' '), "2320", null);

                        //来店通知（AS,警備用）への通知
                        pushParam = new Dictionary<string, string>
                        {
                            {"TUTI", dto.CdRtt.ToString(CultureInfo.InvariantCulture)}
                        };
                        l0ServiceContent.GeneralPurposeNotification.Notify(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo.PadRight(3, ' '), "2040", pushParam);

                        // AC9L30331_顧客情報更新通知：SendNotifyDeleteCustomerInfoメソッドを実施する
                        l0ServiceContent.SendNotifyUpdateCustomerInfoService.SendNotifyRestoreCustomerInfo(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo.PadRight(3, ' '), dto.CdRtt);

                        // 外出エリア移動APIの実行結果が0:成功の場合
                        if (ret != null && ret.Result == 0)
                        {
                            var param = new Dictionary<string, string>();
                            param["kaisyaCd"] = xmlData.Detail.CdKaisya;
                            param["tenpoCd"] = xmlData.Detail.CdTenpo;
                            param["rttCd"] = ret.RttCd.ToString();
                            param["ChipNo"] = ret.ChipNo.ToString();
                            param["movePrevTenpoFloor"] = ret.prevTFloorCd;
                            param["moveNextTenpoFloor"] = ret.nextTFloorCd;
                            param["movePrevTenpoArea"] = ret.prevTAreaCd;
                            param["moveNextTenpoArea"] = ret.nextTAreaCd;
                            param["tableNo"] = null;

                            // 顧客情報更新通知
                            l0ServiceContent.GeneralPurposeNotification.Notify(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, "4030", param);
                        }
                    }
                }
                catch (WebServiceException wex)
                {
                    // トランザクション終了[ロールバック]
                    l2ServiceContext.Abort();
                    resultCode = wex.ResultCode;
                    message = wex.Message;
                    Log.Info(string.Format("WebServiceException Occurred. ResultCode:{0} Message:{1}", resultCode, message));
                    // おもてなし-1183 sh.ka 2019/07/19 START
                    Log.Error(wex.ToString());
                    // おもてなし-1183 sh.ka 2019/07/19 END
                }
                catch (XmlException xmlEx)
                {
                    // トランザクション終了[ロールバック]
                    l2ServiceContext.Abort();
                    resultCode = WebServiceUtil.XmlError;
                    message = xmlEx.Message;
                    Log.Error(message);
                }
                catch (Exception ex)
                {
                    // トランザクション終了[ロールバック]
                    l2ServiceContext.Abort();
                    resultCode = WebServiceUtil.SystemError;
                    message = ex.Message;
                    Log.Error(message);
                    Log.Error(ex.StackTrace);
                }

                // ResponseXML生成
                resData = l2ServiceContext.IC9L20141Service.CreateResponseXml(resultCode, message, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20141ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID_COM_PURPOSE_CREATE, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }

                Log.Info(string.Format("{0} WebService End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                return resData;
            }
        }

        /// <summary>
        /// 来店目的取得IF
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果</returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L20144ResponseXmlData IC9L20144(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            // RequestXML
            IC9L20144RequestXmlData xmlData = null;

            // ResponseXML
            IC9L20144ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            var Common = new IC9L20144ResponseXmlData.Common()
            {
                ResultCode = WebServiceUtil.Succeed,
                Message = string.Empty
            };

            // 来店目的リスト
            var ResultList = new IC9L20144ResponseXmlData.VisitPurposeList();

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID_COM_PURPOSE_LIST, rcvTime, true, paraXml);

                // サービスコンテキスト
                l2ServiceContext = new L2ServiceContext(FUNC_ID_COM_PURPOSE_LIST);

                // トランザクション開始
                l2ServiceContext.Start();

                try
                {
                    //xml解析
                    using (StringReader reader = new StringReader(paraXml))
                    {
                        XmlSerializer inXml = new XmlSerializer(typeof(IC9L20144RequestXmlData));
                        xmlData = (IC9L20144RequestXmlData)inXml.Deserialize(reader);
                    }
                }
                catch (Exception)
                {
                    throw new XmlException();
                }

                //入力チェック
                l2ServiceContext.IC9L20144Service.CheckData(xmlData);

                // 販売店コードをコンテキストに設定する
                l2ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);

                //来店目的取得
                l2ServiceContext.IC9L20144Service.GetMokutekiMasterInfo(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, ref ResultList);

                // トランザクション終了[コミット]
                l2ServiceContext.Success();
            }
            catch (WebServiceException wex)
            {
                // トランザクション終了[ロールバック]
                l2ServiceContext.Abort();
                Common.ResultCode = wex.ResultCode;
                Common.Message = wex.Message;
                // おもてなし-1183 sh.ka 2019/07/19 START
                Log.Error(wex.ToString());
                // おもてなし-1183 sh.ka 2019/07/19 END
            }
            catch (XmlException xmlEx)
            {
                // トランザクション終了[ロールバック]
                l2ServiceContext.Abort();
                Common.ResultCode = WebServiceUtil.XmlError;
                Common.Message = xmlEx.Message;
                Log.Error(xmlEx.Message);
            }
            catch (Exception ex)
            {
                // トランザクション終了[ロールバック]
                l2ServiceContext.Abort();
                Common.ResultCode = WebServiceUtil.SystemError;
                Common.Message = ex.Message;
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
            finally
            {
                // ResponseXML生成
                resData = l2ServiceContext.IC9L20144Service.CreateResponseXml(Common, ResultList, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20144ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID_COM_PURPOSE_LIST, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }
            }

            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return resData;
        }

        /// <summary>
        /// その他ご用命情報取得IF
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果</returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L20153ResponseXmlData IC9L20153(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            // RequestXML
            IC9L20153RequestXmlData xmlData = null;

            // ResponseXML
            IC9L20153ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            var Common = new IC9L20153ResponseXmlData.Common()
            {
                ResultCode = WebServiceUtil.Succeed,
                Message = string.Empty
            };

            // 来店目的リスト
            var ResultList = new IC9L20153ResponseXmlData.GoyomeiList();

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID_COM_GOYOMEI_LIST, rcvTime, true, paraXml);

                // サービスコンテキスト
                l2ServiceContext = new L2ServiceContext(FUNC_ID_COM_GOYOMEI_LIST);

                // トランザクション開始
                l2ServiceContext.Start();

                try
                {
                    //xml解析
                    using (StringReader reader = new StringReader(paraXml))
                    {
                        XmlSerializer inXml = new XmlSerializer(typeof(IC9L20153RequestXmlData));
                        xmlData = (IC9L20153RequestXmlData)inXml.Deserialize(reader);
                    }
                }
                catch (Exception)
                {
                    throw new XmlException();
                }

                //入力チェック
                l2ServiceContext.IC9L20153Service.CheckData(xmlData);

                // 販売店コードをコンテキストに設定する
                l2ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);

                //その他ご用命情報取得
                l2ServiceContext.IC9L20153Service.GetGoyomeiMasterInfo(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, ref ResultList);

                // トランザクション終了[コミット]
                l2ServiceContext.Success();
            }
            catch (WebServiceException wex)
            {
                // トランザクション終了[ロールバック]
                l2ServiceContext.Abort();
                Common.ResultCode = wex.ResultCode;
                Common.Message = wex.Message;
                // おもてなし-1183 sh.ka 2019/07/19 START
                Log.Error(wex.ToString());
                // おもてなし-1183 sh.ka 2019/07/19 END
            }
            catch (XmlException xmlEx)
            {
                // トランザクション終了[ロールバック]
                l2ServiceContext.Abort();
                Common.ResultCode = WebServiceUtil.XmlError;
                Common.Message = xmlEx.Message;
                Log.Error(xmlEx.Message);
            }
            catch (Exception ex)
            {
                // トランザクション終了[ロールバック]
                l2ServiceContext.Abort();
                Common.ResultCode = WebServiceUtil.SystemError;
                Common.Message = ex.Message;
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
            finally
            {
                // ResponseXML生成
                resData = l2ServiceContext.IC9L20153Service.CreateResponseXml(Common, ResultList, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20153ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID_COM_GOYOMEI_LIST, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }
            }

            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return resData;
        }

        /// <summary>
        /// お出迎え指示リスト取得IF
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L20201ResponseXmlData IC9L20201(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            // お出迎えの通知IDリスト
            List<string> tutiCdList = new List<string>()
            {
                "2040",
                "2080",
                "2090",
                "2120",
                "2200",
            };

            // RequestXML
            NotificationHistoryRequestXmlData xmlData = null;

            // ResponseXML
            IC9L20201ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            var Common = new IC9L20201ResponseXmlData.Common()
            {
                ResultCode = WebServiceUtil.Succeed,
                Message = string.Empty
            };

            // お出迎え指示リスト
            List<string> list = null;

            // エビデンス出力
            WebServiceUtil.OutputEvidencdLog(FUNC_ID_GET_WELCOME_LIST, rcvTime, true, paraXml);

            // サービスコンテキスト
            var l0ServiceContext = new L0ServiceContext(FUNC_ID_GET_WELCOME_LIST);


            try
            {
                // xml解析
                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(NotificationHistoryRequestXmlData));
                    xmlData = (NotificationHistoryRequestXmlData)inXml.Deserialize(reader);
                }

                // 入力チェック
                l0ServiceContext.NotificationHistoryService.CheckData(xmlData);

                // 販売店コードをコンテキストに設定する
                l0ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);

                // お出迎え指示リスト取得
                list = l0ServiceContext.NotificationHistoryService.GetNotificationHistory(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, tutiCdList, DateTime.Parse(xmlData.Detail.AcquisitionDate));

            }
            catch (WebServiceException wex)
            {
                Common.ResultCode = wex.ResultCode;
                Common.Message = wex.Message;
            }
            catch (InvalidOperationException xmlEx)
            {
                Common.ResultCode = WebServiceUtil.XmlError;
                Common.Message = xmlEx.Message;
                Log.Error(xmlEx.Message);
            }
            catch (Exception ex)
            {
                Common.ResultCode = WebServiceUtil.SystemError;
                Common.Message = ex.Message.Replace("\r", "").Replace("\n", "");
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
            finally
            {
                // ResponseXML生成
                resData = new IC9L20201Service().CreateResponseXml(Common, list, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID_GET_WELCOME_LIST, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }
            }

            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return resData;
        }

        /// <summary>
        /// ゲートカメラ別ウォッチ表示選択状態登録サービス
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L20133ResponseXmlData IC9L20133(string paraXml)
        {
            Log.Trace("ゲートカメラ別ウォッチ表示選択状態登録 開始");

            const string FUNC_ID = "IC9L20133";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L20133RequestXmlData xmlData = null;         // RequestXML
            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = string.Empty;                  // Message

            L2ServiceContext l2ServiceContext = new L2ServiceContext(FUNC_ID);
            l2ServiceContext.Start();
            try
            {
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L20133RequestXmlData));
                    xmlData = (IC9L20133RequestXmlData)inXml.Deserialize(reader);
                }

                l2ServiceContext.IC9L20133Service.CheckXmlData(xmlData);

                // 販売店コードをコンテキストに設定する
                l2ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);

                l2ServiceContext.IC9L20133Service.RegisterGateCameraWatchDisplaySelection(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.CdShain, xmlData.Detail.GateCameraWatchDisplaySelectionListModel?.GateCameraWatchDisplaySelectionList);
                l2ServiceContext.Success();
            }
            catch (WebServiceException wex)     // 引数エラー
            {
                l2ServiceContext.Abort();
                resultCode = wex.ResultCode;
                message = wex.Message;
                Log.Error(wex.Message);
            }
            catch (InvalidOperationException xmlEx) // XMLエラー
            {
                l2ServiceContext.Abort();
                Log.Error(xmlEx.Message);
                resultCode = WebServiceUtil.XmlError;
                message = xmlEx.Message;
            }
            catch (Exception e)                 // DB例外エラー
            {
                l2ServiceContext.Abort();
                resultCode = WebServiceUtil.SystemError;
                message = e.Message;
                Log.Error(e.Message);
            }

            IC9L20133ResponseXmlData resData = l2ServiceContext.IC9L20133Service.CreateResponseXml(resultCode, message, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20133ResponseXmlData));
                outXml.Serialize(writer, resData);
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
            }

            Log.Trace("ゲートカメラ別ウォッチ表示選択状態登録 終了");

            return resData;
        }

        #endregion

        #region 非公開関数
        /// <summary>
        /// 文字列の空白を除去
        /// </summary>
        /// <param name="value">変換前文字列</param>
        /// <returns>変換後文字列</returns>
        private string Trim(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }
            return value.Trim();
        }

        #endregion
    }
}