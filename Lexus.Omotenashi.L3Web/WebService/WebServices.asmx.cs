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
        /// <param name="aXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public string IC9L30326(string aXml)
        {
            const string FUNC_ID = "IC9L30326";
            string result = string.Empty;

            Log.Info("エリア情報一覧取得 開始");

            var startDate = DateTime.Now;

            try
            {
                // サービスコンテキスト
                var l0ServiceContext = new L0ServiceContext(FUNC_ID);

                // パラメータ取得
                var xdoc = XDocument.Parse(aXml);
                var kaisyaCd = xdoc.Element("CdKaisya");
                var tenpoCd = xdoc.Element("CdTenpo");

                // レスポンス生成
                var resultXml = new XDocument(new XElement("Response",
                    new XElement("Head",
                        new XElement("ReceivedDate", DateTime.Now.ToString()),
                        new XElement("TransmissionDate", DateTime.Now.ToString())),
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

            Log.Info("エリア情報一覧取得 終了");

            return result;
        }

        /// <summary>
        /// エリア内顧客情報一覧取得
        /// </summary>
        /// <param name="aXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public string IS0L30327(string aXml)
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
                var xdoc = XDocument.Parse(aXml);
                var kaisyaCd = xdoc.Element("CdKaisya");
                var tenpoCd = xdoc.Element("CdTenpo");

                // レスポンス生成
                var resultXml = new XDocument(new XElement("Response",
                    new XElement("Head",
                        new XElement("ReceivedDate", DateTime.Now.ToString()),
                        new XElement("TransmissionDate", DateTime.Now.ToString())),
                    new XElement("Detail",
                        new XElement("Common",
                            new XElement("ResultCode", "0000"),
                            new XElement("Message", string.Empty)),
                        new XElement("CustomerList",
                            new XElement("Count", "1"),
                            new XElement("Index", "0"),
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
                                    new XElement("TeichaDate", DateTime.Now.ToString()),
                                    new XElement("Results",
                                        new XElement("TeichaDate", DateTime.Now.ToString()),
                                        new XElement("DrinkName", "コーヒー"))),
                                new XElement("CarInfo"),
                                new XElement("BusinessInfo"))))));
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
        /// <param name="aXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public string IS0L30328(string aXml)
        {
            const string FUNC_ID = "IC9L30328";
            string result = string.Empty;

            Log.Info("顧客詳細情報取得 開始");

            try {
                // サービスコンテキスト
                var l0ServiceContext = new L0ServiceContext(FUNC_ID);

                // パラメータ取得
                var xdoc = XDocument.Parse(aXml);
                var kaisyaCd = xdoc.Element("CdKaisya");
                var tenpoCd = xdoc.Element("CdTenpo");
                var cstmrId = xdoc.Element("CustomerId");

                // レスポンス生成
                var resultXml = new XDocument(new XElement("Response",
                    new XElement("Head",
                        new XElement("ReceivedDate", DateTime.Now.ToString()),
                        new XElement("TransmissionDate", DateTime.Now.ToString())),
                    new XElement("Detail",
                        new XElement("Common",
                            new XElement("ResultCode", "0000"),
                            new XElement("Message", string.Empty)),
                        new XElement("CustomerList",
                            new XElement("Count", "1"),
                            new XElement("Index", "0"),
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
                                    new XElement("TeichaDate", DateTime.Now.ToString()),
                                    new XElement("Results",
                                        new XElement("TeichaDate", DateTime.Now.ToString()),
                                        new XElement("DrinkName", "コーヒー"))),
                                new XElement("CarInfo"),
                                new XElement("BusinessInfo"))))));
                result = resultXml.ToString();
            }
            catch (Exception ex) {
            }

            Log.Info("顧客詳細情報取得 終了");

            return result;
        }
    }
}
