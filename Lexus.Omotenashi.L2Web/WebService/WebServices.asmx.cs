using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz;
using Lexus.Omotenashi.L2Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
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
        /// 終了コード(正常終了)
        /// </summary>
        private const string NO_ERROR_CODE = "0";
        /// <summary>
        /// 終了コード(XML タグ不正)
        /// </summary>
        private const string RESULT_CODE_XML_ERROR = "-1";
        /// <summary>
        /// 終了コード(モジュール固有エラー)
        /// </summary>
        private const string MODULE_ERROR = "5";
        /// <summary>
        /// 終了コード(データ存在エラー)
        /// </summary>
        private const string DATA_PRESENCE_ERROR = "1001";
        /// <summary>
        /// 終了コード(データ更新エラー)
        /// </summary>
        private const string DATA_UPDATE_ERROR = "90";
        /// <summary>
        /// 終了コード(データ重複エラー)
        /// </summary>
        private const string DATA_OVERLAP_ERROR = "91";
        /// <summary>
        /// 終了コード(シーケンスチェックエラー)
        /// </summary>
        private const string SEQUENCE_ERROR = "93";
        /// <summary>
        /// 終了コード(想定外エラー発生)
        /// </summary>
        private const string EXCEPTION_ERROR = "9999";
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
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNCTION_ID = "IC9L20101";
        /// <summary>
        /// 項目
        /// </summary>
        private enum Item
        {
            /// <summary>
            /// 送信日時
            /// </summary>
            TransmissionDate,
            /// <summary>
            /// 検知日時
            /// </summary>
            DdKenchi,
            /// <summary>
            /// 会社コード
            /// </summary>
            CdKaisya,
            /// <summary>
            /// 店舗コード
            /// </summary>
            CdTenpo,
            /// <summary>
            /// 販売店コード
            /// </summary>
            CdHanbaitn,
            /// <summary>
            /// カメラコード
            /// </summary>
            CdKamera,
            /// <summary>
            /// 車番エンジン認識陸支名称
            /// </summary>
            NoRikush,
            /// <summary>
            /// 車番エンジン認識車種区分
            /// </summary>
            NoSyasyu,
            /// <summary>
            /// 車番エンジン認識業態コード
            /// </summary>
            NoGyotai,
            /// <summary>
            /// 車番エンジン認識整理番号
            /// </summary>
            NoSeiri,
            /// <summary>
            /// 車種区分
            /// </summary>
            KbSyasyu,
            /// <summary>
            /// 入出区分
            /// </summary>
            KbInOut,
            /// <summary>
            /// 車両画像ファイル名
            /// </summary>
            VclPicNm
        }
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
        public IC9L20101_Response IC9L20101(string paraXml)
        {
            // 終了コード
            string resultCode = NO_ERROR_CODE;

            // 結果Xmlストリングビルダ
            //StringBuilder sb = new StringBuilder();
            IC9L20101_Response res = new IC9L20101_Response();

            Log.Info("ナンバー通知処理 開始");

            // 開始時間
            DateTime startDt = DateTime.Now;
            string message = null;

            // エビデンスフォルダパス(共通箇所)
            string evidenceFolderPath =
                ConfigurationManager.AppSettings["Lexus.Omotenashi.Common.EvidenceLog.Path"] + FUNCTION_ID;

            try
            {
                // サービスコンテキスト
                l0ServiceContext = new L0ServiceContext("IC9L20101");
                l2ServiceContext = new L2ServiceContext("IC9L20101");

                // 受信データをエビデンスフォルダに出力
                l2ServiceContext.IC9L20101Service.OutputEvidenceFile(evidenceFolderPath, startDt, true, paraXml);

                // パラメータXMLをロードする
                XmlDocument xml = new XmlDocument();
                xml.LoadXml(paraXml);

                // 入力チェック
                Log.Info("入力チェック 開始");
                resultCode = l2ServiceContext.IC9L20101Service.CheckInputData(xml).ToString();
                if (resultCode != NO_ERROR_CODE)
                {
                    // 処理を終了
                    Log.Info("入力チェック 失敗");
                    if (resultCode == "-1")
                    {
                        message = "XML不正";
                    }
                    else if (resultCode.StartsWith("1"))
                    {
                        message = "項目必須エラー";
                    }
                    else if (resultCode.StartsWith("2"))
                    {
                        message = "項目型エラー";
                    }
                    else if (resultCode.StartsWith("3"))
                    {
                        message = "項目サイズエラー";
                    }
                    else if (resultCode.StartsWith("4"))
                    {
                        message = "値チェックエラー";
                    }
                }
                else
                {
                    Log.Info("非通知設定チェック 開始");

                    var CdKaisya = xml.GetElementsByTagName(Item.CdKaisya.ToString())[0].InnerText;
                    var CdTenpo = xml.GetElementsByTagName(Item.CdTenpo.ToString())[0].InnerText;
                    var NoRikush = xml.GetElementsByTagName(Item.NoRikush.ToString())[0].InnerText;
                    var NoSyasyu = xml.GetElementsByTagName(Item.NoSyasyu.ToString())[0].InnerText;
                    var NoGyotai = xml.GetElementsByTagName(Item.NoGyotai.ToString())[0].InnerText;
                    var NoSeiri = xml.GetElementsByTagName(Item.NoSeiri.ToString())[0].InnerText;
                    var CdKamera = xml.GetElementsByTagName(Item.CdKamera.ToString())[0].InnerText;
                    var DdKenchi = xml.GetElementsByTagName(Item.DdKenchi.ToString())[0].InnerText;
                    var VclPicNm = l2ServiceContext.IC9L20101Service.GetOptionalItem(xml, Item.VclPicNm.ToString());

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
                            l2ServiceContext.IC9L20101Service.GetOptionalItem(xml, Item.KbSyasyu.ToString()),
                            VclPicNm,
                            "1",
                            "9",
                            string.Empty,
                            FUNCTION_ID,
                            FUNCTION_ID,
                            FUNCTION_ID,
                            FUNCTION_ID);

                        // 登録に失敗
                        if (insert < 1)
                        {
                            resultCode = DATA_UPDATE_ERROR + NOTIFICATON_INSERT;
                            message = "来店通知_登録エラー";
                            Log.Info("非通知設定チェック 失敗");
                        }
                        else
                        {
                            // 処理を終了
                            message = "正常終了";
                        }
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
                                l2ServiceContext.IC9L20101Service.GetOptionalItem(xml, Item.KbSyasyu.ToString()),
                                VclPicNm,
                                "2",
                                "9",
                                string.Empty,
                                FUNCTION_ID,
                                FUNCTION_ID,
                                FUNCTION_ID,
                                FUNCTION_ID);

                            // 登録に失敗
                            if (insert < 1)
                            {
                                resultCode = DATA_UPDATE_ERROR + NOTIFICATON_INSERT;
                                message = "来店通知_登録エラー";
                                Log.Info("来店中の車両のチェック 失敗");
                            }
                            else
                            {
                                // 処理を終了
                                message = "正常終了";
                            }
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
                                KbSyasyu = l2ServiceContext.IC9L20101Service.GetOptionalItem(xml, Item.KbSyasyu.ToString()),
                                MjVclpicnm = VclPicNm,
                                KbRtt = "0",
                                CdUkest = "0",
                                CdUkesya = string.Empty,
                                DtSakusei = DateTime.Now,
                                DtKosin = DateTime.Now,
                                CdSksisya = FUNCTION_ID,
                                CdKsnsya = FUNCTION_ID,
                                CdSksikino = FUNCTION_ID,
                                CdKsnkino = FUNCTION_ID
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
                                    CdSksisya = FUNCTION_ID,
                                    CdKsnsya = FUNCTION_ID,
                                    CdSksikino = FUNCTION_ID,
                                    CdKsnkino = FUNCTION_ID
                                };

                                // 来店通知_車両を作成
                                carEntity = new TVWL202TDTO() {
                                    CdKaisya = resInfo.CdKaisya,
                                    CdTenpo = resInfo.CdTenpo,
                                    IdVhc = decimal.Zero,//TODO取得できない
                                    MjSyasyu=resInfo.MjSyamei,
                                    CdColor = resInfo.CdColor,
                                    MjColor = resInfo.KjColor,
                                    DtSakusei = DateTime.Now,
                                    DtKosin = DateTime.Now,
                                    CdSksisya = FUNCTION_ID,
                                    CdKsnsya = FUNCTION_ID,
                                    CdSksikino = FUNCTION_ID,
                                    CdKsnkino = FUNCTION_ID
                                };

                                // 来店通知_予定を作成
                                reservationEntity = new TVWL204TDTO() {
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
                                    CdSksisya = FUNCTION_ID,
                                    CdKsnsya = FUNCTION_ID,
                                    CdSksikino = FUNCTION_ID,
                                    CdKsnkino = FUNCTION_ID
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
                                    carEntity.CdSksisya = FUNCTION_ID;
                                    carEntity.CdKsnsya = FUNCTION_ID;
                                    carEntity.CdSksikino = FUNCTION_ID;
                                    carEntity.CdKsnkino = FUNCTION_ID;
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
                                        customerEntity.CdSksisya = FUNCTION_ID;
                                        customerEntity.CdKsnsya = FUNCTION_ID;
                                        customerEntity.CdSksikino = FUNCTION_ID;
                                        customerEntity.CdKsnkino = FUNCTION_ID;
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
                                            customerEntity.DtSakusei = DateTime.Now;
                                            customerEntity.DtKosin = DateTime.Now;
                                            customerEntity.CdSksisya = FUNCTION_ID;
                                            customerEntity.CdKsnsya = FUNCTION_ID;
                                            customerEntity.CdSksikino = FUNCTION_ID;
                                            customerEntity.CdKsnkino = FUNCTION_ID;
                                        }
                                    }
                                }


                                Log.Info("車両情報顧客情報取得 終了");

                            }
                            // 車両情報が存在する場合
                            if (carEntity != null)
                            {
                                // 色コード変換
                                carEntity.MjColor = Lexus.Omotenashi.L0Biz.Models.ChangeUtility.ChangeColorName(carEntity.CdColor);
                            }
                            // 顧客情報が存在する場合
                            if (customerEntity != null)
                            {
                                // 会社名を略称変換
                                customerEntity.KjMeigime = Lexus.Omotenashi.L0Biz.Models.ChangeUtility.ChangecompanyName(customerEntity.KjMeigime);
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

                            if (resultCode != NO_ERROR_CODE)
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
            }
            catch (XmlException xmlException)
            {
                resultCode = RESULT_CODE_XML_ERROR;
                message = xmlException.Message;
                Log.Error(xmlException.Message);
            }
            catch (Exception e)
            {
                resultCode = EXCEPTION_ERROR;
                message = e.Message;
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
            }
            finally
            {
                res = this.GetResponseXml(resultCode, message, startDt);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20101_Response));
                    outXml.Serialize(writer, res);

                    // 結果XMLをエビデンスフォルダに出力
                    l2ServiceContext.IC9L20101Service.OutputEvidenceFile(
                        evidenceFolderPath, startDt, false, writer.ToString());
                }
            }
            Log.Info("ナンバー通知処理 終了");
            return res;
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
                WebServiceUtil.OutputEvidencdLog("IC9L20132", rcvTime, true, paraXml);

                // サービスコンテキスト
                l2ServiceContext = new L2ServiceContext("IC9L20132");

                // XML項目の取得とともに値の検査を行う
                XDocument reqXml = XDocument.Parse(paraXml);
                xmlData = new IC9L20132RequestXmlData(reqXml);

                // ゲートカメラ情報の取得
                gcList = l2ServiceContext.IC9L20132Service.GetGateCameraInfo(xmlData.KaisyaCode, xmlData.TenpoCode);
            }
            catch (L2WebServiceException wex)
            {
                resultCode = wex.Message;
                Log.Error(string.Format("XML入力エラー：{0}", resultCode));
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
                    WebServiceUtil.OutputEvidencdLog("IC9L20132", rcvTime, false, writer.ToString());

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
                WebServiceUtil.OutputEvidencdLog("IC9L20134", rcvTime, true, paraXml);

                // サービスコンテキスト
                l2ServiceContext = new L2ServiceContext("IC9L20134");

                // XML項目の取得とともに値の検査を行う
                XDocument reqXml = XDocument.Parse(paraXml);
                xmlData = new IC9L20134RequestXmlData(reqXml);

                // お出迎え対応スタッフ情報の更新
                resultCode = l2ServiceContext.IC9L20134Service.UpdateWelcomeStaffInfo(xmlData);
            }
            catch (L2WebServiceException wex)
            {
                resultCode = wex.Message;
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
                    WebServiceUtil.OutputEvidencdLog("IC9L20134", rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                    Log.Info("お出迎え回答受信IF 終了");
                }
            }

            return resData;
        }

        #endregion

        #region 非公開関数
        /// <summary>
        /// 応答用のXMLを生成する
        /// </summary>
        /// <param name="resultCode">終了コード</param>
        /// <param name="message">メッセージ</param>
        /// <param name="startDt">受信日時</param>
        /// <returns></returns>
        private IC9L20101_Response GetResponseXml(string resultCode, string message, DateTime startDt)
        {
            // Responseクラス生成
            IC9L20101_Response createResponse = new IC9L20101_Response();

            // Headerクラスに値をセット
            IC9L20101_Response.RootHead createRespHead = new IC9L20101_Response.RootHead()
            {
                ReceivedDate = startDt.ToString(FMT_DT),
                TransmissionDate = DateTime.Now.ToString(FMT_DT)
            };

            // Detailクラス生成
            IC9L20101_Response.RootDetail createRespDetail = new IC9L20101_Response.RootDetail()
            {
                ResultCode = resultCode,
                Message = message
            };

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }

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

        #region "Responseクラス"

        /// <summary>
        /// Responseクラス(応答用XMLのIFクラス)
        /// </summary>
        /// <remarks>応答用のXML情報を格納するクラス</remarks>
        [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/Response.xsd")]
        public class IC9L20101_Response
        {
            /// <summary>
            /// Headタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
            private RootHead outHead;

            /// <summary>
            /// Detailタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
            private RootDetail outDetail;

            /// <summary>
            /// Headerタグ用プロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            public RootHead Head
            {
                get { return outHead; }
                set { outHead = value; }
            }

            /// <summary>
            /// Detailタグ用プロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            public RootDetail Detail
            {
                get { return outDetail; }
                set { outDetail = value; }
            }

            /// <summary>
            /// Headタグ用クラス
            /// </summary>
            /// <remarks></remarks>
            public class RootHead
            {
                /// <summary>
                /// ReceivedDateタグの定義
                /// </summary>
                /// <remarks></remarks>
                [System.Xml.Serialization.XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
                private string outReceivedDate;

                /// <summary>
                /// TransmissionDateタグの定義
                /// </summary>
                /// <remarks></remarks>
                [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
                private string outTransmissionDate;

                /// <summary>
                /// ReceivedDateタグ用のプロパティ
                /// </summary>
                /// <value></value>
                /// <returns></returns>
                /// <remarks></remarks>
                [System.Xml.Serialization.XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
                public string ReceivedDate
                {
                    get { return outReceivedDate; }
                    set { outReceivedDate = value; }
                }

                /// <summary>
                /// TransmissionDateタグ用のプロパティ
                /// </summary>
                /// <value></value>
                /// <returns></returns>
                /// <remarks></remarks>
                [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
                public string TransmissionDate
                {
                    get { return outTransmissionDate; }
                    set { outTransmissionDate = value; }
                }
            }

            /// <summary>
            /// Detailタグ用クラス
            /// </summary>
            /// <remarks></remarks>
            public class RootDetail
            {
                /// <summary>
                /// ResultCodeタグの定義
                /// </summary>
                /// <remarks></remarks>
                [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultCode", IsNullable = false)]
                private string outResultCode;

                /// <summary>
                /// Messageタグの定義
                /// </summary>
                /// <remarks></remarks>
                [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = false)]
                private string outMessage;

                /// <summary>
                /// ResultCodeタグ用のプロパティ
                /// </summary>
                /// <value></value>
                /// <returns></returns>
                /// <remarks></remarks>
                [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultCode", IsNullable = false)]
                public string ResultCode
                {
                    get { return outResultCode; }
                    set { outResultCode = value; }
                }

                /// <summary>
                /// Messageタグ用のプロパティ
                /// </summary>
                /// <value></value>
                /// <returns></returns>
                /// <remarks></remarks>
                [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = false)]
                public string Message
                {
                    get { return outMessage; }
                    set { outMessage = value; }
                }
            }
        }

        #endregion
    }
}
