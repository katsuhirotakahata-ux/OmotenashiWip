using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz;
using Lexus.Omotenashi.L2Biz.Service;
using Lexus.Omotenashi.L2Biz.Util;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web.Mvc;
using System.Web.Services;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.IO;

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

        #region 機能ID
        /// <summary>
        /// 機能ID：IC9L20101 ナンバー受信IF
        /// </summary>
        private const string FUNC_ID_RECV_NUMBER = "IC9L20101";

        /// <summary>
        /// 機能ID：IC9L20132 カメラ設置場所一覧取得
        /// </summary>
        private const string FUNC_ID_GET_CAMERA_LIST = "IC9L20132";

        /// <summary>
        /// 機能ID：IC9L20134 お出迎え回答受信
        /// </summary>
        private const string FUNC_ID_RCV_WELCOME_ANSWER = "IC9L20134";

        /// <summary>
        /// 機能ID：IC9L20136 顔認証紐付結果取得
        /// </summary>
        private const string FUNC_ID_RCV_LINKING_LIST = "IC9L20136";
        
        /// <summary>
        /// 機能ID：IC9L20137_顔認証登録結果受信
        /// </summary>
        private const string FUNC_ID_RCV_FACECHECK_CREATE = "IC9L20137";
        #endregion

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
        private TVWL201TDTO notifyEntity;
        /// <summary>
        /// 来店通知_車両Entity
        /// </summary>
        private TVWL202TDTO carEntity;
        /// <summary>
        /// 来店通知_顧客Entity
        /// </summary>
        private TVWL203TDTO customerEntity;
        /// <summary>
        /// 来店通知_予約Entity
        /// </summary>
        private TVWL204TDTO reservationEntity;
        /// <summary>
        /// 来店通知_eケアEntity
        /// </summary>
        private List<TVWL205TDTO> ecareEntity;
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
            // RequestXML
            IC9L20101RequestXmlData xmlData = null;

            // ResponseXML
            IC9L20101ResponseXmlData resXml = new IC9L20101ResponseXmlData();

            Log.Info("ナンバー通知処理 開始");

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

                // XML項目の取得とともに値の検査を行う
                XDocument reqXml = XDocument.Parse(paraXml);
                xmlData = new IC9L20101RequestXmlData(reqXml);

                Log.Info("非通知設定チェック 開始");

                var CdKaisya = xmlData.CdKaisya;
                var CdTenpo = xmlData.CdTenpo;
                var NoRikush = xmlData.NoRikush;
                var NoSyasyu = xmlData.NoSyasyu;
                var NoGyotai = xmlData.NoGyotai;
                var NoSeiri = xmlData.NoSeiri;
                var CdKamera = xmlData.CdKamera;
                var DdKenchi = xmlData.DdKenchi;
                var VclPicNm = xmlData.VclPicNm;

                // 登録NO業態コード(半角カナ変換)
                string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(NoGyotai,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                // 登録NO整理番号(左0埋め)
                string keyNoSeiriNo = NoSeiri.PadLeft(4, '0');

                bool checkInfo = l2ServiceContext.IC9L20101Service.CheckNonNotificationVehicleInfo(
                    CdKaisya,
                    CdTenpo,
                    NoRikush,
                    NoSyasyu,
                    keyNoGyotaiCd,
                    keyNoSeiriNo);

                // 該当有
                if (checkInfo)
                {
                    // 来店通知テーブルに登録する
                    int insert = l2ServiceContext.IC9L20101Service.CreateNonNotificationVehicleInfo(
                        CdKaisya,
                        CdTenpo,
                        "0",
                        DateTime.ParseExact(DdKenchi,
                            FMT_DT, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None),
                        new DateTime(0),
                        NoRikush,
                        NoSyasyu,
                        NoGyotai,
                        NoSeiri,
                        CdKamera,
                        xmlData.KbSyasyu,
                        VclPicNm,
                        "1",
                        "9",
                        string.Empty,
                        FUNC_ID_RECV_NUMBER,
                        FUNC_ID_RECV_NUMBER,
                        FUNC_ID_RECV_NUMBER,
                        FUNC_ID_RECV_NUMBER);
                }
                else
                {
                    // 来店中の車両のチェック
                    Log.Info("来店中の車両のチェック 開始");

                    checkInfo = l2ServiceContext.IC9L20101Service.CheckVisitVehicleInfo(
                        CdKaisya,
                        CdTenpo,
                        NoSeiri);//TODO 通知IDどうするか
                    // 該当有
                    if (checkInfo)
                    {
                        // 来店通知テーブルに登録する
                        int insert = l2ServiceContext.IC9L20101Service.CreateNonNotificationVehicleInfo(
                            CdKaisya,
                            CdTenpo,
                            "0",
                            DateTime.ParseExact(DdKenchi,
                                FMT_DT, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None),
                            new DateTime(0),
                            NoRikush,
                            NoSyasyu,
                            NoGyotai,
                            NoSeiri,
                            CdKamera,
                            xmlData.KbSyasyu,
                            VclPicNm,
                            "2",
                            "9",
                            string.Empty,
                            FUNC_ID_RECV_NUMBER,
                            FUNC_ID_RECV_NUMBER,
                            FUNC_ID_RECV_NUMBER,
                            FUNC_ID_RECV_NUMBER);
                    }
                    else
                    {
                        //処理続き、来店通知データ保持
                        notifyEntity = new TVWL201TDTO()
                        {
                            CdKaisya = CdKaisya,
                            CdTenpo = CdTenpo,
                            FgToho = "0",
                            DtKenti = DateTime.ParseExact(DdKenchi,
                                 FMT_DT, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None),
                            DtUketsike = null,
                            KjRikusim = NoRikush,
                            KbNosyasyu = NoSyasyu,
                            CdNogyotai = NoGyotai,
                            NoNoseiri = NoSeiri,
                            CdGkamera = CdKamera,
                            KbSyasyu = xmlData.KbSyasyu,
                            MjVclpicnm = VclPicNm,
                            KbRtt = "0",
                            CdUkest = "0",
                            CdUkesya = string.Empty,
                            DtSakusei = DateTime.Now,
                            DtKosin = DateTime.Now,
                            CdSksisya = FUNC_ID_RECV_NUMBER,
                            CdKsnsya = FUNC_ID_RECV_NUMBER,
                            CdSksikino = FUNC_ID_RECV_NUMBER,
                            CdKsnkino = FUNC_ID_RECV_NUMBER
                        };

                        // 来店予定情報を取得
                        Log.Info("来店予定情報取得 開始");

                        List<ReservationModel> resInfoList = l0ServiceContext.Reservation.GetReservationList(
                                CdKaisya,
                                CdTenpo,
                                DateTime.Now.Date.ToString("yyyyMMdd"),
                                NoRikush,
                                NoSyasyu,
                                keyNoGyotaiCd,
                                keyNoSeiriNo);

                        // 該当有、
                        //結果から来店通知_顧客、来店通知_車両、来店通知_予定を取得
                        foreach (ReservationModel resInfo in resInfoList)
                        {
                            // 来店通知_顧客を作成
                            customerEntity = new TVWL203TDTO()
                            {
                                CdKaisya = resInfo.CdKaisya,
                                CdTenpo = resInfo.CdTenpo,
                                IdCstmr = resInfo.CdOkyaku,
                                KnMeigime = Trim(resInfo.KnOkyakuse) + " " + Trim(resInfo.KnOkyakume),
                                KjMeigime = Trim(resInfo.KjOkyakum1) + " " + Trim(resInfo.KjOkyakum2),
                                CdTntsc = "",//TODO取得できない
                                KjTntsc = resInfo.KjTanto,
                                CdTntsv = "",//TODO取得できない
                                KjTntsv = "",//TODO取得できない
                                MjShasin = "",//TODO取得できない
                                DtSakusei = DateTime.Now,
                                DtKosin = DateTime.Now,
                                CdSksisya = FUNC_ID_RECV_NUMBER,
                                CdKsnsya = FUNC_ID_RECV_NUMBER,
                                CdSksikino = FUNC_ID_RECV_NUMBER,
                                CdKsnkino = FUNC_ID_RECV_NUMBER,
                                KnOkyakuse = Trim(resInfo.KnOkyakuse),
                                KnOkyakume = Trim(resInfo.KnOkyakume),
                                KjOkyakum1 = Trim(resInfo.KjOkyakum1),
                                KjOkyakum2 = Trim(resInfo.KjOkyakum2)
                            };

                            // 来店通知_車両を作成
                            carEntity = new TVWL202TDTO()
                            {
                                CdKaisya = resInfo.CdKaisya,
                                CdTenpo = resInfo.CdTenpo,
                                IdVhc = decimal.Zero,//TODO取得できない
                                MjSyasyu = resInfo.MjSyamei,
                                CdColor = resInfo.CdColor,
                                MjColor = resInfo.KjColor,
                                DtSakusei = DateTime.Now,
                                DtKosin = DateTime.Now,
                                CdSksisya = FUNC_ID_RECV_NUMBER,
                                CdKsnsya = FUNC_ID_RECV_NUMBER,
                                CdSksikino = FUNC_ID_RECV_NUMBER,
                                CdKsnkino = FUNC_ID_RECV_NUMBER
                            };

                            // 来店通知_予定を作成
                            reservationEntity = new TVWL204TDTO()
                            {
                                CdKaisya = resInfo.CdKaisya,
                                CdTenpo = resInfo.CdTenpo,
                                CdYotei = resInfo.Cdraitenid,//TODO取得できない
                                CdMokuteki = resInfo.CdMokuteki,
                                MjMokuteki = resInfo.KjMokuteki,
                                DtRtyotei = DateTime.ParseExact(resInfo.DtYoyaku + resInfo.TmYotei, "yyyyMMddHHmm", CultureInfo.CurrentCulture),
                                TmWorkst = "",             //TODO取得できない
                                TmWorked = "",           //TODO取得できない
                                TmOut = DateTime.Now,    //TODO取得できない
                                MjGoyoumei = "",         //TODO取得できない
                                MjTntmei = "",           //TODO取得できない
                                MjBasyo = "",            //TODO取得できない
                                MjMeka = "",             //TODO取得できない
                                MjKatudo = "",           //TODO取得できない
                                MjDaisha = "",           //TODO取得できない
                                MjIti = "",              //TODO取得できない
                                KbMatiazukari = "",      //TODO取得できない
                                DtSakusei = DateTime.Now,
                                DtKosin = DateTime.Now,
                                CdSksisya = FUNC_ID_RECV_NUMBER,
                                CdKsnsya = FUNC_ID_RECV_NUMBER,
                                CdSksikino = FUNC_ID_RECV_NUMBER,
                                CdKsnkino = FUNC_ID_RECV_NUMBER
                            };

                            // eケアウォーニング情報を取得
                            //TODO取得できない　来店予定情報結果からeケア情報を取得
                            ecareEntity = new List<TVWL205TDTO>();
                        }
                        Log.Info("来店予定情報取得 終了　Count：" + resInfoList.Count);

                        // 該当無
                        if (resInfoList.Count < 1)
                        {
                            //一括取得
                            Log.Info("車両情報顧客情報取得 開始");
                            DataTable dt = l2ServiceContext.IC9L20101Service.GetCarAndCostomerInfo(
                                     CdKaisya,
                                     CdTenpo,
                                     NoRikush,
                                     NoSyasyu,
                                     NoGyotai,
                                     NoSeiri);

                            if (dt != null)
                            {
                                // 車両情報を取得
                                carEntity = new TVWL202TDTO();
                                CommonUtil.SetDTOValueFromDataTable(carEntity, dt);
                                // 店舗コード
                                carEntity.CdTenpo = CdTenpo;
                                //車両情報を保持
                                carEntity.DtSakusei = DateTime.Now;
                                carEntity.DtKosin = DateTime.Now;
                                carEntity.CdSksisya = FUNC_ID_RECV_NUMBER;
                                carEntity.CdKsnsya = FUNC_ID_RECV_NUMBER;
                                carEntity.CdSksikino = FUNC_ID_RECV_NUMBER;
                                carEntity.CdKsnkino = FUNC_ID_RECV_NUMBER;
                                // 顧客情報を取得
                                customerEntity = new TVWL203TDTO();
                                CommonUtil.SetDTOValueFromDataTable(customerEntity, dt);
                                // 店舗コード
                                customerEntity.CdTenpo = CdTenpo;
                                // 該当有
                                if (customerEntity != null)
                                {
                                    // 顧客情報を保持
                                    customerEntity.KnMeigime = Trim(customerEntity.KnMeigime);
                                    customerEntity.KjMeigime = Trim(customerEntity.KjMeigime);
                                    customerEntity.CdKaisya = CdKaisya;
                                    customerEntity.DtSakusei = DateTime.Now;
                                    customerEntity.DtKosin = DateTime.Now;
                                    customerEntity.CdSksisya = FUNC_ID_RECV_NUMBER;
                                    customerEntity.CdKsnsya = FUNC_ID_RECV_NUMBER;
                                    customerEntity.CdSksikino = FUNC_ID_RECV_NUMBER;
                                    customerEntity.CdKsnkino = FUNC_ID_RECV_NUMBER;
                                }
                                // 該当無
                                else
                                {
                                    // 車両情報から未登録顧客テーブルを検索
                                    customerEntity = l2ServiceContext.IC9L20101Service.GetUnRegisteredCostomerInfo(
                                        dt.Rows[0]["CD_OKYAKU"].ToString());
                                    // 該当有
                                    if (customerEntity != null)
                                    {
                                        // 顧客情報を保持
                                        customerEntity.KnMeigime = Trim(customerEntity.KnMeigime);
                                        customerEntity.KjMeigime = Trim(customerEntity.KjMeigime);
                                        customerEntity.DtSakusei = DateTime.Now;
                                        customerEntity.DtKosin = DateTime.Now;
                                        customerEntity.CdSksisya = FUNC_ID_RECV_NUMBER;
                                        customerEntity.CdKsnsya = FUNC_ID_RECV_NUMBER;
                                        customerEntity.CdSksikino = FUNC_ID_RECV_NUMBER;
                                        customerEntity.CdKsnkino = FUNC_ID_RECV_NUMBER;
                                    }
                                }
                            }

                            Log.Info("車両情報顧客情報取得 終了");

                        }
                        // 車両情報が存在する場合
                        if (carEntity != null)
                        {
                            // 色コード変換
                            carEntity.MjColor = ChangeUtility.ChangeColorName(carEntity.CdColor);
                        }
                        // 顧客情報が存在する場合
                        if (customerEntity != null)
                        {
                            // 会社名を略称変換
                            customerEntity.KjMeigime = ChangeUtility.ChangecompanyName(customerEntity.KjMeigime);
                            // 会社名（カナ）を略称変換
                            customerEntity.KnMeigime = Lexus.Omotenashi.L0Biz.Models.ChangeUtility.ChangecompanyName(customerEntity.KnMeigime);
                            // お客様カナ姓を略称変換
                            customerEntity.KnOkyakuse = Lexus.Omotenashi.L0Biz.Models.ChangeUtility.ChangecompanyName(customerEntity.KnOkyakuse);
                            // お客様カナ名を略称変換
                            customerEntity.KnOkyakume = Lexus.Omotenashi.L0Biz.Models.ChangeUtility.ChangecompanyName(customerEntity.KnOkyakume);
                            // お客様名漢字１を略称変換
                            customerEntity.KjOkyakum1 = Lexus.Omotenashi.L0Biz.Models.ChangeUtility.ChangecompanyName(customerEntity.KjOkyakum1);
                            // お客様名漢字２を略称変換
                            customerEntity.KjOkyakum2 = Lexus.Omotenashi.L0Biz.Models.ChangeUtility.ChangecompanyName(customerEntity.KjOkyakum2);
                        }

                        // 「来店通知」APIを用いて情報登録と各種通知
                        Log.Info("情報登録及び各種通知 開始");
                        resultCode = l2ServiceContext.NotifyVisitService.Notify(new NotifyVisitInfo()
                        {
                            Notification = notifyEntity,
                            PlanInfo = reservationEntity,
                            VehicleInfo = carEntity,
                            CustomerInfo = customerEntity,
                            EcareInfos = ecareEntity
                        });

                        if (resultCode != WebServiceUtil.Succeed)
                        {
                            switch (resultCode)
                            {
                                case DATA_PRESENCE_ERROR:
                                    message = "来店通知テーブルEntity必須エラー";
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
                        Log.Info("情報登録及び各種通知 終了（結果：" + resultCode + "）");
                    }
                }
            }
            catch (L2WebServiceException wex)
            {
                resultCode = wex.ResultCode;
                message = wex.Message;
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
                resXml = l2ServiceContext.IC9L20101Service.CreateResponseXml(resultCode, message, startDt);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20101ResponseXmlData));
                    outXml.Serialize(writer, resXml);

                    // 結果XMLをエビデンスフォルダに出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID_RECV_NUMBER, startDt, false, writer.ToString());
                }
            }
            Log.Info("ナンバー通知処理 終了");
            return resXml;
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
            Log.Info("顔認証受信IF 開始");

            // RequestXML
            IC9L20130RequestXmlData xmlData = null;

            // ResponseXML
            IC9L20130ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // エビデンス出力
            WebServiceUtil.OutputEvidencdLog("IC9L20130", rcvTime, true, paraXml);
            // サービスコンテキスト
            l2ServiceContext = new L2ServiceContext("IC9L20130");
            //リクエストデータの項目チェック結果を保持
            List<string[]> result = new List<string[]>();

            using (StringReader reader = new StringReader(paraXml))
            {
                try
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20130RequestXmlData));
                    xmlData = (IC9L20130RequestXmlData)outXml.Deserialize(reader);
                    // リクエストデータの項目チェックを実施
                    result = l2ServiceContext.IC9L20130Service.CheckAndSaveData(xmlData);
                }
                catch (Exception e)
                {
                    result.Add(new string[]{
                        WebServiceUtil.XmlError,
                        e.Message
                    });
                    Log.Error(string.Format("XML入力エラー: {0}", e.Message));
                }
            }
            
            // ResponseXML生成
            resData = l2ServiceContext.IC9L20130Service.CreateResponseXml(result, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20130ResponseXmlData));
                outXml.Serialize(writer, resData);

                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog("IC9L20130", rcvTime, false, writer.ToString());

                Log.Info(writer.ToString());
                Log.Info("顔認証受信IF 終了");
            }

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
            Log.Info("カメラ設置場所一覧取得IF 開始");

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

                // ゲートカメラ情報の取得
                gcList = l2ServiceContext.IC9L20132Service.GetGateCameraInfo(xmlData.KaisyaCode, xmlData.TenpoCode);
            }
            catch (L2WebServiceException wex)
            {
                resultCode = wex.ResultCode;
                message = wex.Message;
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
                    Log.Info("カメラ設置場所一覧取得IF 終了");
                }
            }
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
            Log.Info("お出迎え回答受信IF 開始");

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

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID_RCV_WELCOME_ANSWER, rcvTime, true, paraXml);

                // サービスコンテキスト
                l2ServiceContext = new L2ServiceContext(FUNC_ID_RCV_WELCOME_ANSWER);

                // XML項目の取得とともに値の検査を行う
                XDocument reqXml = XDocument.Parse(paraXml);
                xmlData = new IC9L20134RequestXmlData(reqXml);

                // お出迎え対応スタッフ情報の更新
                resultCode = l2ServiceContext.IC9L20134Service.UpdateWelcomeStaffInfo(xmlData);
            }
            catch (L2WebServiceException wex)
            {
                resultCode = wex.ResultCode;
                message = wex.Message;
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
                resData = l2ServiceContext.IC9L20134Service.CreateResponseXml(resultCode, message, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20134ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID_RCV_WELCOME_ANSWER, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                    Log.Info("お出迎え回答受信IF 終了");
                }
            }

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
            Log.Info("顔認証紐付結果取得IF 開始");

            // RequestXML
            IC9L20136RequestXmlData xmlData = null;

            // ResponseXML
            IC9L20136ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            var Common = new IC9L20136ResponseXmlData.Common() {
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

                try
                {
                    //xml解析
                    using (StringReader reader = new StringReader(paraXml))
                    {
                        XmlSerializer inXml = new XmlSerializer(typeof(IC9L20136RequestXmlData));
                        xmlData = (IC9L20136RequestXmlData)inXml.Deserialize(reader);
                    }
                }
                catch(Exception) { 
                    throw new XmlException();
                }

                //入力チェック
                l2ServiceContext.IC9L20136Service.CheckData(xmlData);

                //顔認証紐付結果取得更新
                l2ServiceContext.IC9L20136Service.GetAndUpdateFaceLinkingInfo(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, ref ResultList);
            }
            catch (L2WebServiceException wex)
            {
                Common.ResultCode = wex.ResultCode;
                Common.Message = wex.Message;
            }
            catch (XmlException xmlEx)
            {
                Common.ResultCode = WebServiceUtil.XmlError;
                Common.Message = xmlEx.Message;
                Log.Error(xmlEx.Message);
            }
            catch (Exception ex)
            {
                Common.ResultCode = WebServiceUtil.SystemError;
                Common.Message = ex.Message;
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
            finally
            {
                // ResponseXML生成
                resData = l2ServiceContext.IC9L20136Service.CreateResponseXml(Common, ResultList ,rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20136ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID_RCV_LINKING_LIST, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                    Log.Info("顔認証紐付結果取得IF 終了");
                }
            }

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
            Log.Info("顔認証登録結果受信IF 開始");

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
                catch { 
                    throw new XmlException();
                }

                //入力チェック
                l2ServiceContext.IC9L20137Service.CheckData(xmlData, ref ResultList);

                //顔認証登録結果の登録
                l2ServiceContext.IC9L20137Service.UpdateFaceCheckInfo(xmlData, ref ResultList);
            }
            catch (L2WebServiceException wex)
            {
                ResultList.Add(new IC9L20137ResponseXmlData.ResultInformation()
                   {
                       ResultCode = wex.ResultCode,
                       Message = wex.Message
                   });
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
                    Log.Info("顔認証登録結果受信IF 終了");
                }
            }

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
