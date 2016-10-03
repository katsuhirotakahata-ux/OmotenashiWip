using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L2Biz;
using Lexus.Omotenashi.L2Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Util;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Configuration;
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
        /// 終了コード(モジュール固有エラー)
        /// </summary>
        private const string MODULE_ERROR = "5";
        /// <summary>
        /// 終了コード(データ存在エラー)
        /// </summary>
        private const string DATA_PRESENCE_ERROR = "1101";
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
            KbInOut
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
        /// サービスコンテキスト
        /// </summary>
        private L2ServiceContext serviceContext;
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
        private TVWL205TDTO ecareEntity;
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
                serviceContext = new L2ServiceContext("IC9L20101");

                // 受信データをエビデンスフォルダに出力
                serviceContext.IC9L20101Srvice.OutputEvidenceFile(evidenceFolderPath, startDt, true, paraXml);

                // パラメータXMLをロードする
                XmlDocument xml = new XmlDocument();
                xml.LoadXml(paraXml);

                // 入力チェック
                Log.Info("入力チェック 開始");
                resultCode = serviceContext.IC9L20101Srvice.CheckInputData(xml).ToString();
                if (resultCode != NO_ERROR_CODE)
                {
                    // 処理を終了
                    Log.Info("入力チェック 失敗");
                    return null;
                }

                // 非通知設定のチェック
                Log.Info("非通知設定チェック 開始");

                bool checkInfo = serviceContext.IC9L20101Srvice.CheckNonNotificationVehicleInfo(
                    xml.GetElementsByTagName(Item.CdKaisya.ToString())[0].InnerText,
                    xml.GetElementsByTagName(Item.CdTenpo.ToString())[0].InnerText,
                    xml.GetElementsByTagName(Item.NoRikush.ToString())[0].InnerText,
                    xml.GetElementsByTagName(Item.NoSyasyu.ToString())[0].InnerText,
                    xml.GetElementsByTagName(Item.NoGyotai.ToString())[0].InnerText,
                    xml.GetElementsByTagName(Item.NoSeiri.ToString())[0].InnerText);

                // 該当有
                if (checkInfo)
                {
                    // 来店通知テーブルに登録する
                    int insert = serviceContext.IC9L20101Srvice.CreateNonNotificationVehicleInfo(
                        xml.GetElementsByTagName(Item.CdKaisya.ToString())[0].InnerText,
                        xml.GetElementsByTagName(Item.CdTenpo.ToString())[0].InnerText,
                        "0", 
                        DateTime.ParseExact(xml.GetElementsByTagName(Item.DdKenchi.ToString())[0].InnerText, 
                            FMT_DT, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None),
                        new DateTime(0),
                        xml.GetElementsByTagName(Item.NoRikush.ToString())[0].InnerText,
                        xml.GetElementsByTagName(Item.NoSyasyu.ToString())[0].InnerText,
                        xml.GetElementsByTagName(Item.NoGyotai.ToString())[0].InnerText,
                        xml.GetElementsByTagName(Item.NoSeiri.ToString())[0].InnerText,
                        xml.GetElementsByTagName(Item.CdKamera.ToString())[0].InnerText,
                        serviceContext.IC9L20101Srvice.GetOptionalItem(xml, Item.KbSyasyu.ToString()),                       "1",
                        "9",
                        string.Empty,
                        FUNCTION_ID,
                        FUNCTION_ID,
                        FUNCTION_ID,
                        FUNCTION_ID); 

                    // 登録に失敗
                    if(insert < 1)
                    {
                        resultCode = DATA_UPDATE_ERROR + NOTIFICATON_INSERT;
                        Log.Info("非通知設定チェック 失敗");
                    }
                    // 処理を終了
                    return null;
                }

                // 来店中の車両のチェック
                Log.Info("来店中の車両のチェック 開始");

                checkInfo = serviceContext.IC9L20101Srvice.CheckVisitVehicleInfo(
                    xml.GetElementsByTagName(Item.CdKaisya.ToString())[0].InnerText,
                    xml.GetElementsByTagName(Item.CdTenpo.ToString())[0].InnerText,
                    xml.GetElementsByTagName(Item.NoSeiri.ToString())[0].InnerText);//TODO 通知IDどうするか
                // 該当有
                if (checkInfo)
                {
                    // 来店通知テーブルに登録する
                    int insert = serviceContext.IC9L20101Srvice.CreateNonNotificationVehicleInfo(
                        xml.GetElementsByTagName(Item.CdKaisya.ToString())[0].InnerText,
                        xml.GetElementsByTagName(Item.CdTenpo.ToString())[0].InnerText,
                        "0",
                        DateTime.ParseExact(xml.GetElementsByTagName(Item.DdKenchi.ToString())[0].InnerText,
                            FMT_DT, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None),
                        new DateTime(0),
                        xml.GetElementsByTagName(Item.NoRikush.ToString())[0].InnerText,
                        xml.GetElementsByTagName(Item.NoSyasyu.ToString())[0].InnerText,
                        xml.GetElementsByTagName(Item.NoGyotai.ToString())[0].InnerText,
                        xml.GetElementsByTagName(Item.NoSeiri.ToString())[0].InnerText,
                        xml.GetElementsByTagName(Item.CdKamera.ToString())[0].InnerText,
                        serviceContext.IC9L20101Srvice.GetOptionalItem(xml, Item.KbSyasyu.ToString()),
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
                        Log.Info("来店中の車両のチェック 失敗");
                    }
                    // 処理を終了
                    return null;
                }

                // 来店予定情報を取得
                Log.Info("来店予定情報取得 開始");

                //TODO 本当は戻り値はList<ReservationDTO>
                List<TVWL201TDTO> resInfoList = serviceContext.IC9L20101Srvice.GetReservationInfo(
                    xml.GetElementsByTagName(Item.CdKaisya.ToString())[0].InnerText,
                    xml.GetElementsByTagName(Item.CdTenpo.ToString())[0].InnerText,
                    DateTime.Now.Date,
                    xml.GetElementsByTagName(Item.NoRikush.ToString())[0].InnerText,
                    xml.GetElementsByTagName(Item.NoSyasyu.ToString())[0].InnerText,
                    xml.GetElementsByTagName(Item.NoGyotai.ToString())[0].InnerText,
                    xml.GetElementsByTagName(Item.NoSeiri.ToString())[0].InnerText);
                // 該当有
                foreach (TVWL201TDTO resInfo in resInfoList)
                {
                    // 来店通知_顧客を作成
                    customerEntity = serviceContext.IC9L20101Srvice.CreateCostomerInfo(
                        resInfo.CdRtt, resInfo.CdKaisya, resInfo.CdTenpo, "顧客ID", "担当スタッフコード",
                        "担当スタッフ名称", "顔写真", "お客様名カナ", "お客様名漢字", "担当SC_拠点",
                        "担当SC名", null, decimal.Zero, decimal.Zero, decimal.Zero, decimal.Zero,
                        resInfo.DtSakusei, resInfo.DtKosin, resInfo.CdSksisya, resInfo.CdKsnsya,
                        FUNCTION_ID, FUNCTION_ID);
                    // 来店通知_車両を作成
                    carEntity = new TVWL202TDTO();
                    // 来店通知_予定を作成
                    reservationEntity = new TVWL204TDTO();
                }
                // 該当無
                if (resInfoList.Count < 1)
                {
                    // 車両情報を取得
                    Log.Info("車両情報取得 開始");

                    carEntity = serviceContext.IC9L20101Srvice.GetNotificationCarInfo(
                        xml.GetElementsByTagName(Item.NoRikush.ToString())[0].InnerText,
                        xml.GetElementsByTagName(Item.NoSyasyu.ToString())[0].InnerText,
                        xml.GetElementsByTagName(Item.NoGyotai.ToString())[0].InnerText,
                        xml.GetElementsByTagName(Item.NoSeiri.ToString())[0].InnerText);

                    // 該当有
                    if (carEntity != null)
                    {
                        // 車両情報を保持
                        carEntity.CdKaisya = xml.GetElementsByTagName(Item.CdKaisya.ToString())[0].InnerText;
                        carEntity.CdTenpo = xml.GetElementsByTagName(Item.CdTenpo.ToString())[0].InnerText;
                        carEntity.DtSakusei = DateTime.Now;
                        carEntity.DtKosin = DateTime.Now;
                        carEntity.CdSksisya = FUNCTION_ID;
                        carEntity.CdKsnsya = FUNCTION_ID;
                        carEntity.CdSksikino = FUNCTION_ID;
                        carEntity.CdKsnsya = FUNCTION_ID;
                    }
                    // 該当無
                    else
                    {
                        // 未登録車両テーブルを検索
                        // 車両情報を保持
                        carEntity = serviceContext.IC9L20101Srvice.GetUnRegisteredCarInfo(
                            xml.GetElementsByTagName(Item.CdKaisya.ToString())[0].InnerText,
                            xml.GetElementsByTagName(Item.CdTenpo.ToString())[0].InnerText,
                            xml.GetElementsByTagName(Item.NoRikush.ToString())[0].InnerText,
                            xml.GetElementsByTagName(Item.NoSyasyu.ToString())[0].InnerText,
                            xml.GetElementsByTagName(Item.NoGyotai.ToString())[0].InnerText,
                            xml.GetElementsByTagName(Item.NoSeiri.ToString())[0].InnerText);
                    }

                    // 顧客情報を取得
                    Log.Info("顧客情報取得 開始");

                    customerEntity = serviceContext.IC9L20101Srvice.GetCostomerInfo(
                        carEntity.CdRtt.ToString());//TODO 顧客ID?
                    // 該当有
                    if (customerEntity != null)
                    {
                        // 顧客情報を保持
                    }
                    // 該当無
                    else
                    {
                        // 未登録顧客テーブルを検索
                        customerEntity = serviceContext.IC9L20101Srvice.GetUnRegisteredCostomerInfo(
                            carEntity.CdRtt.ToString());//TODO 顧客ID?
                        // 該当有
                        if (customerEntity != null)
                        {
                            // 顧客情報を保持
                        }
                    }
                }

                // eケアウォーニング情報を取得
                Log.Info("eケアウォーニング情報取得 開始");

                // 車両情報が取得できている場合のみ
                if (carEntity != null)
                {
                    // 「eケアウォーニング情報取得」APIを用いて受信ナンバーから情報を取得する
                    // 該当有
                    // ウォーニング情報を保持
                    ecareEntity = new TVWL205TDTO();
                }
                
                // 「来店通知」APIを用いて情報登録と各種通知
                Log.Info("情報登録及び各種通知 開始");
            }
            catch (Exception e)
            {
                resultCode = EXCEPTION_ERROR;
                message = e.Message;
                Log.Error(e.Message);
            }
            finally
            {
                res = this.GetResponseXml(resultCode, message, startDt);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L20101_Response));
                    outXml.Serialize(writer, res);

                    // 結果XMLをエビデンスフォルダに出力
                    serviceContext.IC9L20101Srvice.OutputEvidenceFile(
                        evidenceFolderPath, startDt, false, writer.ToString());

                    Log.Info(writer.ToString());
                    Log.Info("ナンバー通知処理 終了");
                }
            }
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

            // RequestXML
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
                serviceContext = new L2ServiceContext("IC9L20132");

                // XML項目の取得とともに値の検査を行う
                XDocument reqXml = XDocument.Parse(paraXml);
                xmlData = new IC9L20132RequestXmlData(reqXml);

                // ゲートカメラ情報の取得
                gcList = serviceContext.IC9L20132Service.GetGateCameraInfo(xmlData.KaisyaCode, xmlData.TenpoCode);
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
                resData = serviceContext.IC9L20132Service.CreateResponseXml(resultCode, message, gcList, rcvTime);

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
