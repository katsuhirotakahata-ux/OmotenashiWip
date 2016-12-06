using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;
using System.Xml.Linq;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Service;

using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Web.WebService
{
    /// <summary>
    /// 人管理データ取得API群
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    [System.Web.Script.Services.ScriptService]
    public class WebServices : System.Web.Services.WebService
    {
        /// <summary>
        /// エリア情報一覧取得サービス
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        //public IC9L30326ResponseXmlData IC9L30326(string paraXml)
        public IC9L30326ResponseXmlData IC9L30326()
        {
            Log.Trace("エリア情報一覧取得 開始");

            const string FUNC_ID = "IC9L30326";
            string result = string.Empty;

            var reslut = new IC9L30326ResponseXmlData();

            var startDate = DateTime.Now;

            // RequestXML
            IC9L30326RequestXmlData xmlData = null;

            // ResponseXML
            IC9L30326ResponseXmlData resData = null;

            // ゲートカメラ情報
            List<IC9L30326AreaInfoData> tAreaList = null;            

            try
            {
                // サービスコンテキスト
                var l3ServiceContext = new L3ServiceContext(FUNC_ID);
                                
                // XML項目の取得とともに値の検査を行う
                //XDocument reqXml = XDocument.Parse(paraXml);
                //xmlData = new IC9L30326RequestXmlData(reqXml);

                // エリア一覧情報の取得
                l3ServiceContext.Hoge.Set();

                // ゲートカメラ情報の取得
                //tAreaList = l3ServiceContext.IC9L20132Service.GetGateCameraInfo(xmlData.KaisyaCode, xmlData.TenpoCode);
            }
            catch (Exception ex)
            {
            }

/*
            // エビデンス出力
            WebServiceUtil.OutputEvidencdLog(FUNC_ID_GET_CAMERA_LIST, rcvTime, true, paraXml);

            // サービスコンテキスト
            l2ServiceContext = new L2ServiceContext(FUNC_ID_GET_CAMERA_LIST);

            // XML項目の取得とともに値の検査を行う
            XDocument reqXml = XDocument.Parse(paraXml);
            xmlData = new IC9L20132RequestXmlData(reqXml);

            // ゲートカメラ情報の取得
            gcList = l2ServiceContext.IC9L20132Service.GetGateCameraInfo(xmlData.KaisyaCode, xmlData.TenpoCode);

*/
/*
            try
            {
                // サービスコンテキスト
                var l0ServiceContext = new L0ServiceContext(FUNC_ID);

                // パラメータ取得
                var xdoc = XDocument.Parse(paraXml);
                var kaisyaCd = xdoc.Element("CdKaisya");
                var tenpoCd = xdoc.Element("CdTenpo");

                // レスポンス生成
                var resultXml = new XDocument(new XElement("Response",
                    new XElement("Head",
                        new XElement("ReceivedDate", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")),
                        new XElement("TransmissionDate", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"))),
                    new XElement("Detail",
                        new XElement("Common",
                            new XElement("ResultCode", "0000"),
                            new XElement("Message", string.Empty)),
                        new XElement("AreaList",
                            new XElement("AreaInfo",
                                new XElement("AreaCode", "01"),
                                new XElement("AreaName", "来店"),
                                new XElement("DisplayOrder", "1"),
                                new XElement("CapacityClass", string.Empty),
                                new XElement("Capacity", "5"),
                                new XElement("Space", "4"),
                                new XElement("Manseki", "false"))))));
                result = resultXml.ToString();
            }
            catch (Exception ex)
            {
            }
*/
            Log.Trace("エリア情報一覧取得 終了");

            return reslut;
        }

        /// <summary>
        /// エリア内顧客情報一覧取得
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public string IC9L30327(string paraXml)
        {
            const string FUNC_ID = "IC9L30327";
            string result = string.Empty;

            Log.Info("エリア内顧客情報一覧取得 開始");

            var startDate = DateTime.Now;

            try
            {
                // サービスコンテキスト
                var l0ServiceContext = new L0ServiceContext(FUNC_ID);

                // パラメータ取得
                var xdoc = XDocument.Parse(paraXml);
                var kaisyaCd = xdoc.Element("CdKaisya");
                var tenpoCd = xdoc.Element("CdTenpo");

                // レスポンス生成
                var resultXml = new XDocument(new XElement("Response",
                    new XElement("Head",
                        new XElement("ReceivedDate", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")),
                        new XElement("TransmissionDate", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"))),
                    new XElement("Detail",
                        new XElement("Common",
                            new XElement("ResultCode", "0000"),
                            new XElement("Message", string.Empty)),
                        new XElement("CustomerList",
                            new XElement("Count", 1),
                            new XElement("Index", 0),
                            new XElement("CustomerInfo",
                                new XElement("CustomerId", "0001"),
                                new XElement("Okyakusei", "苗字"),
                                new XElement("Okyakumei", "名前"),
                                new XElement("ImageUrl", "/image/no-image.png"),
                                new XElement("RyuuiFlag", 0))))));
                result = resultXml.ToString();
            }
            catch (Exception ex)
            {
            }

            Log.Info("エリア内顧客情報一覧取得 終了");

            return result;
        }

        /// <summary>
        /// 顧客詳細情報取得
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public string IC9L30328(string paraXml)
        {
            const string FUNC_ID = "IC9L30328";
            string result = string.Empty;

            Log.Info("顧客詳細情報取得 開始");

            try {
                // サービスコンテキスト
                var l0ServiceContext = new L0ServiceContext(FUNC_ID);

                // パラメータ取得
                var xdoc = XDocument.Parse(paraXml);
                var kaisyaCd = xdoc.Element("CdKaisya");
                var tenpoCd = xdoc.Element("CdTenpo");
                var cstmrId = xdoc.Element("CustomerId");

                // レスポンス生成
                var resultXml = new XDocument(new XElement("Response",
                    new XElement("Head",
                        new XElement("ReceivedDate", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")),
                        new XElement("TransmissionDate", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"))),
                    new XElement("Detail",
                        new XElement("Common",
                            new XElement("ResultCode", "0000"),
                            new XElement("Message", string.Empty)),
                        new XElement("CustomerInfo",
                            new XElement("CustomerId", "1"),
                            new XElement("Okyakusei", "苗字"),
                            new XElement("Okyakumei", "名前"),
                            new XElement("Siyousei", "苗字"),
                            new XElement("Siyoumei", "名前"),
                            new XElement("Tanto", "担当SC名"),
                            new XElement("Pair", "担当SCペア名"),
                            new XElement("DisplayOrder", "1"),
                            new XElement("Image", "/image/no_image.png"),
                            new XElement("Ryuui", "留意事項"),
                            new XElement("DrinkInfo",
                                new XElement("Preference", "お好み"),
                                new XElement("TeichaDate", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")),
                                new XElement("Results",
                                    new XElement("TeichaDate", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")),
                                    new XElement("DrinkName", "コーヒー"))),
                            new XElement("CarInfo"),
                            new XElement("BusinessInfo")))));
                result = resultXml.ToString();
            }
            catch (Exception ex) {
            }

            Log.Info("顧客詳細情報取得 終了");

            return result;
        }
    }
}
