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
    /// 人・車管理データ取得API群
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

        #region 人管理データ取得API群

        #region エリア情報一覧取得サービス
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
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());
                //Log.Trace(paraXml.ToString());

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
                //Log.Trace(writer.ToString());
            }

            Log.Trace("エリア情報一覧取得 終了");

            return resData;
        }
        #endregion

        #region エリア内顧客情報一覧取得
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
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());
                //Log.Info(paraXml.ToString());

                // サービスコンテキスト
                l3ServiceContext = new L3ServiceContext(FUNC_ID);

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30327RequestXmlData));
                    xmlData = (IC9L30327RequestXmlData)inXml.Deserialize(reader);
                }
                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30327Service.CheckXmlData(xmlData);

                // エリア一覧情報の取得
                tCustomerList = l3ServiceContext.IC9L30327Service.GetAreaVisitors(xmlData.Detail.CdKaisya,
                                                                                  xmlData.Detail.CdTenpo,
                                                                                  xmlData.Detail.AreaCode,
                                                                                  xmlData.Detail.Index,
                                                                                  xmlData.Detail.Size,
                                                                                  xmlData.Head.TransmissionDate);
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
            resData = l3ServiceContext.IC9L30327Service.CreateResponseXml(resultCode, message, tCustomerList, rcvTime, xmlData);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30327ResponseXmlData));
                outXml.Serialize(writer, resData);
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
                //Log.Info(writer.ToString());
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
        #endregion

        #region 顧客詳細情報取得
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
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());
                //Log.Trace(paraXml.ToString());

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
                //Log.Trace(writer.ToString());
            }

            Log.Trace("顧客詳細情報取得 終了");
            return resData;
        }
        #endregion

        #region 近辺エリア顧客情報一覧取得IF
        /// <summary>
        /// 近辺エリア顧客情報一覧取得
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30330ResponseXmlData IC9L30330(string paraXml)
        {
            Log.Trace("近辺エリア顧客情報一覧取得 開始");

            const string FUNC_ID = "IC9L30330";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30330RequestXmlData xmlData = null;         // RequestXML
            IC9L30330ResponseXmlData resData = null;        // ResponseXML
            List<IC9L30330Model> customerInfoList = null;   // 店内顧客情報
            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = string.Empty;                  // Message
            var ck = new CommonKey();                       // 共通キークラス

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());

                // サービスコンテキスト
                l3ServiceContext = new L3ServiceContext(FUNC_ID);

                // 文字列を読み込む
                xmlData = ReadXml<IC9L30330RequestXmlData>(paraXml);

                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30330Service.CheckXmlData(xmlData);

                // 共通キークラスにデータ挿入
                ck.KaisyaCd = xmlData.Detail.CdKaisya;
                ck.TenpoCd = xmlData.Detail.CdTenpo;

                // 店内顧客情報の取得
                customerInfoList = l3ServiceContext.IC9L30330Service.GetCustomerInfoAppleWatch(ck, xmlData.Detail.AreaCode);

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
            resData = l3ServiceContext.IC9L30330Service.CreateResponseXml(ck, resultCode, message, customerInfoList, rcvTime);


            // エビデンス出力
            WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, WriteXml<IC9L30330ResponseXmlData>(resData));

            Log.Trace("近辺エリア顧客情報一覧取得 終了");
            return resData;
        }
        #endregion

        #endregion

        #region 洗車拭上関連API群

        #region 洗車拭上リスト取得サービス
        /// <summary>
        /// 洗車拭上リスト取得サービス
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30907ResponseXmlData IC9L30907(string paraXml)
        {
            Log.Trace("洗車拭上リスト取得 開始");

            const string FUNC_ID = "IC9L30907";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30907RequestXmlData xmlData = null;         // RequestXML
            IC9L30907ResponseXmlData resData = null;        // ResponseXML
            List<IC9L30907CarWashInfoData> tCarWashList = null;// 洗車情報
            List<IC9L30907WipeUpInfoData> tWipeUpList = null; // 拭き上げ情報
            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = string.Empty;                  // Message

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());
                //Log.Trace(paraXml.ToString());

                // サービスコンテキスト
                l3ServiceContext = new L3ServiceContext(FUNC_ID);

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30907RequestXmlData));
                    xmlData = (IC9L30907RequestXmlData)inXml.Deserialize(reader);
                }

                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30907Service.CheckXmlData(xmlData);

                // 洗車情報
                tCarWashList = l3ServiceContext.IC9L30907Service.GetTCarWashInfo(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.CdSyain);
                // 拭き上げ情報
                tWipeUpList = l3ServiceContext.IC9L30907Service.GetTWipeUpInfo(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.CdSyain);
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
            resData = l3ServiceContext.IC9L30907Service.CreateResponseXml(resultCode, message, tCarWashList, tWipeUpList, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30907ResponseXmlData));
                outXml.Serialize(writer, resData);
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
                //Log.Trace(writer.ToString());
            }

            Log.Trace("洗車拭上リスト取得 終了");

            return resData;             
        }
        #endregion

        #region 洗車拭上実績登録サービス
        /// <summary>
        /// 洗車拭上実績登録サービス
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30909ResponseXmlData IC9L30909(string paraXml)
        {
            Log.Trace("洗車拭上実績登録 開始");
            const string FUNC_ID = "IC9L30909";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30909RequestXmlData xmlData = null;         // RequestXML
            IC9L30909ResponseXmlData resData = null;        // ResponseXML

            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = string.Empty;                  // Message

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());
                //Log.Trace(paraXml.ToString());

                // サービスコンテキスト
                l3ServiceContext = new L3ServiceContext(FUNC_ID);

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30909RequestXmlData));
                    xmlData = (IC9L30909RequestXmlData)inXml.Deserialize(reader);
                }

                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30909Service.CheckXmlData(xmlData);

                // 洗車拭上実績登録
                int result = l3ServiceContext.IC9L30909Service.UpdateCarWashWipeUp(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.CdVehicle, xmlData.Detail.CdNotifyVisit, xmlData.Detail.CdStatus, xmlData.Detail.CdSyain);

                // 通知送信
                if (result > 0)
                {
                    CommonKey cmnKey = new CommonKey();
                    cmnKey.KaisyaCd = xmlData.Detail.CdKaisya;
                    cmnKey.TenpoCd = xmlData.Detail.CdTenpo;
                    L3ServiceContext l3ServiceContent = new L3ServiceContext(FUNC_ID);
                    Log.Trace("通知送信 開始");
                    l3ServiceContent.L3PushNotify.SendNotifyCarWashWipeUp(FUNC_ID, cmnKey, xmlData.Detail.CdStatus);
                    Log.Trace("通知送信 終了");
                }
                else {
                    resultCode = WebServiceUtil.ErrorType.Existence + "01";
                    message = "";
                    Log.Error("データ存在ない");
                }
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
            resData = l3ServiceContext.IC9L30909Service.CreateResponseXml(resultCode, message, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30909ResponseXmlData));
                outXml.Serialize(writer, resData);
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
                //Log.Trace(writer.ToString());
            }
            Log.Trace("洗車拭上実績登録 終了");
            return resData;
        }

        #endregion

        #region 洗車拭上作業予約サービス
        /// <summary>
        /// 洗車拭上作業予約サービス
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30910ResponseXmlData IC9L30910(string paraXml)
        {
            Log.Trace("洗車拭上作業予約 開始");
            const string FUNC_ID = "IC9L30910";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30910RequestXmlData xmlData = null;         // RequestXML
            IC9L30910ResponseXmlData resData = null;        // ResponseXML

            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = string.Empty;                  // Message
            string washCompletionDate = "";

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());
                //Log.Trace(paraXml.ToString());

                // サービスコンテキスト
                l3ServiceContext = new L3ServiceContext(FUNC_ID);

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30910RequestXmlData));
                    xmlData = (IC9L30910RequestXmlData)inXml.Deserialize(reader);
                }

                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30910Service.CheckXmlData(xmlData);

                // 洗車拭上作業予約
                washCompletionDate = l3ServiceContext.IC9L30910Service.UpdateYoyakuCarWashWipeUp(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.CdVehicle, xmlData.Detail.CdNotifyVisit, xmlData.Detail.DtWashWished, xmlData.Detail.KbWashReservation);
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
            resData = l3ServiceContext.IC9L30910Service.CreateResponseXml(resultCode, message, rcvTime, washCompletionDate);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30910ResponseXmlData));
                outXml.Serialize(writer, resData);
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
                //Log.Trace(writer.ToString());
            }
            Log.Trace("洗車拭上作業予約 終了");
            return resData;
        }

        #endregion

        #endregion


        #region Private Method

        #region XML Controller

        /// <summary>
        /// 文字列からXML形式へ読み込む
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="paraXml"></param>
        private static T ReadXml<T>(string paraXml)
        {
            using (var reader = new StringReader(paraXml))
            {
                var inXml = new XmlSerializer(typeof(T));
                T xmlData = (T)inXml.Deserialize(reader);
                return xmlData;
            }
        }

        /// <summary>
        /// XML形式から文字列へ書き出す
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="xmlData"></param>
        private static string WriteXml<T>(T xmlData)
        {
            using (var writer = new StringWriter())
            {
                var outXml = new XmlSerializer(typeof(T));
                outXml.Serialize(writer, xmlData);
                return writer.ToString();
            }
        }

        #endregion

        #endregion
        #endregion
    }
}
