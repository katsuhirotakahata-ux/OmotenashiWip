using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;
using System.IO;                        //StringWriter
using System.Xml;                       //XmlException
using System.Xml.Linq;
using System.Xml.Serialization;         //XmlSerializer
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;           //WebServiceException
using Lexus.Omotenashi.L0Biz.Util;      //WebServiceUtil
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;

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

        #region プロパティ
        /// <summary>
        /// L3サービスコンテキスト
        /// </summary>
        private L3ServiceContext l3ServiceContext;
        #endregion

        #region メソッド
        /// <summary>
        /// エリア情報一覧取得サービス
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30326ResponseXmlData IC9L30326(string paraXml)
        {
            Log.Trace("エリア情報一覧取得 開始");


#if true
            paraXml = "<?xml version=\"1.0\" encoding=\"utf-16\"?>";
            paraXml += "            <Request xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">";
            paraXml += "                <Head>";
            paraXml += "                    <TransmissionDate>2016/12/06 13:33:20</TransmissionDate>";
           paraXml += "                </Head>";
            paraXml += "                <Detail>";
            paraXml += "                    <CdKaisya>L3</CdKaisya>";
            paraXml += "                    <CdTenpo>301</CdTenpo>";
            paraXml += "                </Detail>";
            paraXml += "            </Request>";
#endif
 
            const string FUNC_ID = "IC9L30326";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30326RequestXmlData xmlData = null;         // RequestXML
            IC9L30326ResponseXmlData resData = null;        // ResponseXML
            List<IC9L30326AreaInfoData> tAreaList = null;   // エリア情報
            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = string.Empty;                  // Message

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), false, paraXml.ToString());
                Log.Trace(paraXml.ToString());

                // サービスコンテキスト
                l3ServiceContext = new L3ServiceContext(FUNC_ID);

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30326RequestXmlData));
                    xmlData = (IC9L30326RequestXmlData)inXml.Deserialize(reader);
                }

                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30326Service.CheckXmlData(xmlData);

                // エリア一覧情報の取得
                tAreaList = l3ServiceContext.IC9L30326Service.GetTAreaInfo(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo);
            }
            catch (WebServiceException wex)     // 引数エラー
            {
                resultCode = wex.ResultCode;
                message = wex.Message;
                Log.Error(wex.Message);
            }
            catch (InvalidOperationException xmlEx) // XMLエラー
            {
                Log.Error(xmlEx.Message);
                resultCode = WebServiceUtil.XmlError;
                message = xmlEx.Message;
            }
            catch (Exception e)                 // DB例外エラー
            {
                resultCode = WebServiceUtil.SystemError;
                message = e.Message;
                Log.Error(e.Message);
            }

            // ResponseXML生成
            resData = l3ServiceContext.IC9L30326Service.CreateResponseXml(resultCode, message, tAreaList, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30326ResponseXmlData));
                outXml.Serialize(writer, resData);
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
                Log.Trace(writer.ToString());
            }

            Log.Trace("エリア情報一覧取得 終了");

            return resData;
        }

        /// <summary>
        /// エリア内顧客情報一覧取得
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30327ResponseXmlData IC9L30327(string paraXml)
        {

                        
            DateTime rcvTime = DateTime.Now;                        // 受信時間
            IC9L30327RequestXmlData xmlData = null;                 // RequestXML
            IC9L30327ResponseXmlData resData = null;                // ResponseXML
            IC9L30327Model tCustomerList = null;                    // 指定エリア内顧客情報
            string resultCode = WebServiceUtil.Succeed;             // 終了コード
            string message = string.Empty;                          // Message
            
            
            const string FUNC_ID = "IC9L30327";
            string result = string.Empty;

            Log.Trace("エリア内顧客情報一覧取得 開始");

            var startDate = DateTime.Now;

            try
            {
                // サービスコンテキスト
                l3ServiceContext = new L3ServiceContext(FUNC_ID);

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30327RequestXmlData));
                    xmlData = (IC9L30327RequestXmlData)inXml.Deserialize(reader);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, reader.ToString());
                    Log.Info(reader.ToString());
                }
                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30327Service.CheckXmlData(xmlData);

                // エリア一覧情報の取得
                //tCustomerList = l3ServiceContext.IC9L30327Service.GetCustomerInfo(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.AreaCode);
                tCustomerList = l3ServiceContext.IC9L30327Service.GetCustomerInfo(xmlData);
            }
            catch (WebServiceException wex)     // 引数エラー
            {
                resultCode = wex.ResultCode;
                message = wex.Message;
                //tAreaList = new List<IC9L30326AreaInfoData>();
                Log.Error(wex.Message);
            }
            catch (InvalidOperationException xmlEx) // XMLエラー
            {
                Log.Error(xmlEx.Message);
                resultCode = WebServiceUtil.XmlError;
                message = xmlEx.Message;
            }
            //catch (XmlException xmlEx)          // XMLエラー
            //{
            //    Log.Error(xmlEx.Message);
            //    resultCode = WebServiceUtil.XmlError;
            //    message = xmlEx.Message;
            //}
            catch (Exception e)                 // DB例外エラー
            {
                resultCode = WebServiceUtil.SystemError;
                message = e.Message;
                Log.Error(e.Message);
            }


            // ResponseXML生成
            resData = l3ServiceContext.IC9L30327Service.CreateResponseXml(resultCode, message, tCustomerList, rcvTime, xmlData);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30327ResponseXmlData));
                outXml.Serialize(writer, resData);
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
                Log.Info(writer.ToString());
            }

            Log.Trace("エリア内顧客情報一覧取得 終了");

            return resData;
        
            
#region コメントアウト
            //try
            //{
            //    // サービスコンテキスト
            //    var l0ServiceContext = new L0ServiceContext(FUNC_ID);

            //    // パラメータ取得
            //    var xdoc = XDocument.Parse(paraXml);
            //    var kaisyaCd = xdoc.Element("CdKaisya");
            //    var tenpoCd = xdoc.Element("CdTenpo");

            //    // レスポンス生成
            //    var resultXml = new XDocument(new XElement("Response",
            //        new XElement("Head",
            //            new XElement("ReceivedDate", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")),
            //            new XElement("TransmissionDate", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"))),
            //        new XElement("Detail",
            //            new XElement("Common",
            //                new XElement("ResultCode", "0000"),
            //                new XElement("Message", string.Empty)),
            //            new XElement("CustomerList",
            //                new XElement("Count", 1),
            //                new XElement("Index", 0),
            //                new XElement("CustomerInfo",
            //                    new XElement("CustomerId", "0001"),
            //                    new XElement("Okyakusei", "苗字"),
            //                    new XElement("Okyakumei", "名前"),
            //                    new XElement("ImageUrl", "/image/no-image.png"),
            //                    new XElement("RyuuiFlag", 0))))));
            //    result = resultXml.ToString();
            //}
            //catch (Exception ex)
            //{
            //}
            //Log.Info("エリア内顧客情報一覧取得 終了");
            //return result;
#endregion
        }

        /// <summary>
        /// 顧客詳細情報取得
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30329ResponseXmlData IC9L30329(string paraXml)
        {
            Log.Trace("顧客詳細情報取得 開始");

#if true
            paraXml = "<?xml version=\"1.0\" encoding=\"utf-16\"?>";
            paraXml += "            <Request xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">";
            paraXml += "                <Head>";
            paraXml += "                    <TransmissionDate>2016/12/06 13:33:20</TransmissionDate>";
            paraXml += "                </Head>";
            paraXml += "                <Detail>";
            paraXml += "                    <CdKaisya>L3</CdKaisya>";
            paraXml += "                    <CdTenpo>301</CdTenpo>";
            paraXml += "                    <CdNotifyVisit>13030301</CdNotifyVisit>";
            paraXml += "                    <CustomerId>13030301</CustomerId>";
            paraXml += "                </Detail>";
            paraXml += "            </Request>";
#endif

            const string FUNC_ID = "IC9L30329";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30329RequestXmlData xmlData = null;         // RequestXML
            IC9L30329ResponseXmlData resData = null;        // ResponseXML
            IC9L30329CustomerInfoData custmerInfo = null;   // 顧客情報
            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = string.Empty;                  // Message

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), false, paraXml.ToString());
                Log.Trace(paraXml.ToString());

                // サービスコンテキスト
                l3ServiceContext = new L3ServiceContext(FUNC_ID);

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30329RequestXmlData));
                    xmlData = (IC9L30329RequestXmlData)inXml.Deserialize(reader);
                }

                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30329Service.CheckXmlData(xmlData);

                // 顧客情報の取得
                custmerInfo = l3ServiceContext.IC9L30329Service.GetCustomerInfo(xmlData.Detail.CdKaisya, 
                                                                                xmlData.Detail.CdTenpo, 
                                                                                xmlData.Detail.CdNotifyVisit, 
                                                                                xmlData.Detail.CustomerId);
            }
            catch (WebServiceException wex)         // 引数エラー
            {
                resultCode = wex.ResultCode;
                message = wex.Message;
                Log.Error(wex.Message);
            }
            catch (InvalidOperationException xmlEx) // XMLエラー
            {
                Log.Error(xmlEx.Message);
                resultCode = WebServiceUtil.XmlError;
                message = xmlEx.Message;
            }
            catch (Exception e)                     // DB例外エラー
            {
                resultCode = WebServiceUtil.SystemError;
                message = e.Message;
                Log.Error(e.Message);
            }

            // ResponseXML生成
            resData = l3ServiceContext.IC9L30329Service.CreateResponseXml(resultCode, message, custmerInfo, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30329ResponseXmlData));
                outXml.Serialize(writer, resData);
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
                Log.Trace(writer.ToString());
            }

            Log.Trace("顧客詳細情報取得 終了");
            return resData;
        }

        #endregion
    }
}
