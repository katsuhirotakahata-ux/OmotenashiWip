using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Web.Services;
using System.IO;                        //StringWriter
using System.Xml;                       //XmlException
using System.Xml.Linq;
using System.Xml.Serialization;         //XmlSerializer
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;           //WebServiceException
using Lexus.Omotenashi.L0Biz.Util;      //WebServiceUtil
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.WebService;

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
            const string EXCLUSIVE_ERROR = "001";           // 排他制御によるステータス更新失敗エラーコード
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
                    l3ServiceContent.L3PushNotify.SendNotifyCarWashWipeUp(FUNC_ID, cmnKey, xmlData.Detail.CdStatus, decimal.Parse(xmlData.Detail.CdNotifyVisit));
                    Log.Trace("通知送信 終了");
                }
                else {
                    resultCode = EXCLUSIVE_ERROR;
                    message = "";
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

        #endregion

        #region 洗車待ち時間取得API
        
        /// <summary>
        /// 洗車待ち時間取得IF
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果Xml</returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30414ResponseXmlData IC9L30414(string paraXml)
        {
            Log.Trace("洗車待ち時間取得IF 開始");

            const string FUNC_ID = "IC9L30414";

            // RequestXML
            IC9L30414RequestXmlData xmlData = null;

            // ResponseXML
            IC9L30414ResponseXmlData resData = null;

            // 終了コード
            string resultCode = WebServiceUtil.Succeed;

            // Message
            string message = string.Empty;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 洗車待ち時間
            int carWashWaitTime = 0;

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, true, paraXml);

                // XML項目の取得とともに値の検査を行う
                XDocument reqXml = XDocument.Parse(paraXml);
                xmlData = new IC9L30414RequestXmlData(reqXml);

                // 洗車待ち時間の取得
                L0ServiceContext l0SvcCon = new L0ServiceContext(FUNC_ID);
                carWashWaitTime = l0SvcCon.VehicleWash.GetWashWaitTime(xmlData.KaisyaCode, xmlData.TenpoCode);
            }
            catch (WebServiceException wex)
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
                L3ServiceContext l3SvcCon = new L3ServiceContext(FUNC_ID);
                resData = l3SvcCon.IC9L30414Service.CreateResponseXml(resultCode, message, carWashWaitTime, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L30414ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
                }
            }

            Log.Trace("洗車待ち時間取得IF 開始");
            return resData;
        }

        #endregion

        #region 回送指示リスト取得API

        /// <summary>
        /// 回送指示リスト取得IF
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果Xml</returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30606ResponseXmlData IC9L30606(string paraXml)
        {
            Log.Trace("回送指示リスト取得IF 開始");

            const string FUNC_ID = "IC9L30606";

            // 回送の通知IDリスト
            List<string> tutiCdList = new List<string>()
            {
                "3040",
                "3060",
                "3070",
                "3080",
                "3090"
            };

            // RequestXML
            NotificationHistoryRequestXmlData xmlData = null;

            // ResponseXML
            IC9L30606ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            var Common = new IC9L30606ResponseXmlData.Common()
            {
                ResultCode = WebServiceUtil.Succeed,
                Message = string.Empty
            };

            // 回送指示リスト
            List<TVWL020TDTO> list = null;

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, true, paraXml);

                //xml解析
                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(NotificationHistoryRequestXmlData));
                    xmlData = (NotificationHistoryRequestXmlData)inXml.Deserialize(reader);
                }

                // サービスコンテキスト
                var l0ServiceContext = new L0ServiceContext(FUNC_ID);

                //入力チェック
                l0ServiceContext.NotificationHistoryService.CheckData(xmlData);

                //回送指示リスト取得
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
                resData = new IC9L30606Service().CreateResponseXml(Common, list, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
                }
            }

            Log.Trace("回送指示リスト取得IF 終了");
            return resData;
        }

        #endregion

        #region お見送り指示リスト取得API

        /// <summary>
        /// お見送り指示リスト取得IF
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果Xml</returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30804ResponseXmlData IC9L30804(string paraXml)
        {
            Log.Trace("お見送り指示リスト取得IF 開始");

            const string FUNC_ID = "IC9L30804";

            // お見送りの通知IDリスト
            List<string> tutiCdList = new List<string>()
            {
                "3200",
                "3210",
                "3220",
                "3230",
                "3240"
            };

            // RequestXML
            NotificationHistoryRequestXmlData xmlData = null;

            // ResponseXML
            IC9L30804ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            var Common = new IC9L30804ResponseXmlData.Common()
            {
                ResultCode = WebServiceUtil.Succeed,
                Message = string.Empty
            };

            // お見送り指示リスト
            List<TVWL020TDTO> list = null;

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, true, paraXml);

                //xml解析
                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(NotificationHistoryRequestXmlData));
                    xmlData = (NotificationHistoryRequestXmlData)inXml.Deserialize(reader);
                }

                // サービスコンテキスト
                var l0ServiceContext = new L0ServiceContext(FUNC_ID);

                //入力チェック
                l0ServiceContext.NotificationHistoryService.CheckData(xmlData);

                // お見送り指示リスト取得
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
                resData = new IC9L30804Service().CreateResponseXml(Common, list, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
                }
            }

            Log.Trace("お見送り指示リスト取得IF 終了");
            return resData;
        }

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

        #region 車管理データ取得API群

        #region 回送応対受信サービスIF

        /// <summary>
        /// 回送応対受信IF
        /// </summary>
        /// <param name="paraXml"></param>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30605ResponseXmlData IC9L30605(string paraXml)
        {
            Log.Trace("回送応対受信 開始");

            const string FUNC_ID = "IC9L30605";
            const string KAISO_COMPLETE = "4";              // 回送応対区分: 回送完了
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30605RequestXmlData xmlData = null;         // RequestXML
            IC9L30605ResponseXmlData resData = null;        // ResponseXML
            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = "";                            // Message

            // サービスコンテキスト
            l3ServiceContext = new L3ServiceContext(FUNC_ID);

            try
            {

                // トランザクション処理の開始
                l3ServiceContext.Start();

                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());

                // 文字列を読み込む
                xmlData = ReadXml<IC9L30605RequestXmlData>(paraXml);

                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30605Service.CheckXmlData(xmlData);

                // 回送応対区分が4:回送完了の場合
                if (xmlData.Detail.KbnOperation == KAISO_COMPLETE)
                {
                    // 駐車エリア登録API実行、結果を終了コードへ格納
                    resultCode = l3ServiceContext.IC9L30605Service.SetParkingArea(xmlData.Detail.CdKaisya,
                        xmlData.Detail.CdTenpo, xmlData.Detail.CdVehicle).ToString();
                }
                else
                {
                    // 回送応答登録API実行、結果を終了コードへ格納
                    resultCode = l3ServiceContext.IC9L30605Service.SetKaisoAnswer(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo,
                        xmlData.Detail.CdVehicle, xmlData.Detail.CdNotifyVisit, xmlData.Detail.KbnOperation, xmlData.Detail.CdStaff).ToString();
                }

                // コミット
                l3ServiceContext.Success();
            }
            catch (WebServiceException wex)     // 引数エラー
            {
                Log.Error(wex.Message);
                resultCode = wex.ResultCode;
                message = wex.Message;
                // トランザクション処理の中断
                l3ServiceContext.Abort();
            }
            catch (InvalidOperationException xmlEx) // XMLエラー
            {
                Log.Error(xmlEx.Message);
                resultCode = WebServiceUtil.XmlError;
                message = xmlEx.Message;
                // トランザクション処理の中断
                l3ServiceContext.Abort();
            }
            catch (Exception e)                 // DB例外エラー
            {
                resultCode = WebServiceUtil.SystemError;
                message = e.Message;
                Log.Error(e.Message);
                // トランザクション処理の中断
                l3ServiceContext.Abort();
            }

            // ResponseXML生成
            resData = l3ServiceContext.IC9L30605Service.CreateResponseXml(resultCode, message, rcvTime);

            // エビデンス出力
            WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, WriteXml<IC9L30605ResponseXmlData>(resData));

            Log.Trace("回送応対受信 終了");

            return resData;
        }

        #endregion

        #region 駐車エリア情報取得サービスIF

        /// <summary>
        /// 駐車エリア情報取得サービス
        /// </summary>
        /// <param name="paraXml"></param>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30413ResponseXmlData IC9L30413(string paraXml)
        {
            Log.Trace("駐車エリア情報取得 開始");

            const string FUNC_ID = "IC9L30413";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30413RequestXmlData xmlData = null;         // RequestXML
            IC9L30413ResponseXmlData resData = null;        // ResponseXML
            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = "";                            // Message
            var list = new List<ParkingAreaModel.ParkingInfo>();  // 駐車場空き情報クラス

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());

                // サービスコンテキスト
                l3ServiceContext = new L3ServiceContext(FUNC_ID);

                // 文字列を読み込む
                xmlData = ReadXml<IC9L30413RequestXmlData>(paraXml);

                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30413Service.CheckXmlData(xmlData);

                // エリア空き情報取得APIの実行
                list = l3ServiceContext.IC9L30413Service.GetParkingAreaInfo(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo);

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
            resData = l3ServiceContext.IC9L30413Service.CreateResponseXml(resultCode, message, list, rcvTime);


            // エビデンス出力
            WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, WriteXml<IC9L30413ResponseXmlData>(resData));

            Log.Trace("駐車エリア情報取得 終了");

            return resData;
        }

        #endregion

        #endregion

        #endregion

        #endregion
    }
}
