using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;                        //StringWriter
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;
using System.Xml;                       //XmlException
using System.Xml.Linq;
using System.Xml.Serialization;         //XmlSerializer
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;           //WebServiceException
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Util;      //WebServiceUtil
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.WebService;
using API_CONST = Lexus.Omotenashi.Common.Constant.L3Constant.API_CONST;
using PUSH_NOTIFY = Lexus.Omotenashi.L3Biz.Common.PushNotify;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;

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

                // 販売店コードをコンテキストに設定する
                if (!string.IsNullOrEmpty(xmlData.Detail.CdHanbaiten))
                {
                    l3ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);
                }
                else
                {
                    l3ServiceContext.SetCdHanbaitenFunc(() => ConfigurationManager.AppSettings["CD_HANBAITEN"]);
                }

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

        #region エリア情報一覧取得サービス
        /// <summary>
        /// エリア情報一覧取得サービス
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30333ResponseXmlData IC9L30333(string paraXml)
        {
            Log.Trace("エリア情報一覧取得 開始");

            const string FUNC_ID = "IC9L30333";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30333RequestXmlData xmlData = null;         // RequestXML
            IC9L30333ResponseXmlData resData = null;        // ResponseXML
            List<IC9L30333AreaInfoData> tAreaList = null;   // エリア情報
            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = string.Empty;                  // Message

            // サービスコンテキスト
            l3ServiceContext = new L3ServiceContext(FUNC_ID, ConfigurationManager.AppSettings["CD_HANBAITEN"]);
            l3ServiceContext.Start();
            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());
                //Log.Trace(paraXml.ToString());

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30333RequestXmlData));
                    xmlData = (IC9L30333RequestXmlData)inXml.Deserialize(reader);
                }

                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30333Service.CheckXmlData(xmlData);

                // エリア一覧情報の取得
                tAreaList = l3ServiceContext.IC9L30333Service.GetTAreaInfo(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.CdShain);
                l3ServiceContext.Success();
            }
            catch (WebServiceException wex)     // 引数エラー
            {
                l3ServiceContext.Abort();
                resultCode = wex.ResultCode;
                message = wex.Message;
                Log.Error(wex.Message);
            }
            catch (InvalidOperationException xmlEx) // XMLエラー
            {
                l3ServiceContext.Abort();
                Log.Error(xmlEx.Message);
                resultCode = WebServiceUtil.XmlError;
                message = xmlEx.Message;
            }
            catch (Exception e)                 // DB例外エラー
            {
                l3ServiceContext.Abort();
                resultCode = WebServiceUtil.SystemError;
                message = e.Message;
                Log.Error(e.Message);
            }

            // ResponseXML生成
            resData = l3ServiceContext.IC9L30333Service.CreateResponseXml(resultCode, message, tAreaList, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30333ResponseXmlData));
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

                // サービスコンテキスト
                l3ServiceContext = new L3ServiceContext(FUNC_ID);

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30327RequestXmlData));
                    xmlData = (IC9L30327RequestXmlData)inXml.Deserialize(reader);
                }
                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30327Service.CheckXmlData(xmlData);

                // 販売店コードをコンテキストに設定する
                if (!string.IsNullOrEmpty(xmlData.Detail.CdHanbaiten))
                {
                    l3ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);
                }
                else
                {
                    l3ServiceContext.SetCdHanbaitenFunc(() => ConfigurationManager.AppSettings["CD_HANBAITEN"]);
                }

                // エリア一覧情報の取得
                tCustomerList = l3ServiceContext.IC9L30327Service.GetAreaVisitors(xmlData.Detail.CdKaisya,
                                                                                  xmlData.Detail.CdTenpo,
                                                                                  xmlData.Detail.AreaCode,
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
            }

            Log.Trace("エリア内顧客情報一覧取得 終了");

            return resData;
            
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

                // サービスコンテキスト
                l3ServiceContext = new L3ServiceContext(FUNC_ID);

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30329RequestXmlData));
                    xmlData = (IC9L30329RequestXmlData)inXml.Deserialize(reader);
                }

                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30329Service.CheckXmlData(xmlData);

                // 販売店コードをコンテキストに設定する
                if (!string.IsNullOrEmpty(xmlData.Detail.CdHanbaiten))
                {
                    l3ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);
                }
                else
                {
                    l3ServiceContext.SetCdHanbaitenFunc(() => ConfigurationManager.AppSettings["CD_HANBAITEN"]);
                }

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

                // 販売店コードをコンテキストに設定する
                if (!string.IsNullOrEmpty(xmlData.Detail.CdHanbaiten))
                {
                    l3ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);
                }
                else
                {
                    l3ServiceContext.SetCdHanbaitenFunc(() => ConfigurationManager.AppSettings["CD_HANBAITEN"]);
                }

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
        /// ※現在使用していない　2017/10/20 北中
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        /// [WebMethod]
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
            }

            Log.Trace("洗車拭上リスト取得 終了");

            return resData;             
        }
        #endregion

        #region 洗車拭上実績登録サービス
        /// <summary>
        /// 洗車拭上実績登録サービス
        /// ※現在使用していない　2017/10/20 北中
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        /// [WebMethod]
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

                // サービスコンテキスト
                l3ServiceContext = new L3ServiceContext(FUNC_ID, ConfigurationManager.AppSettings["CD_HANBAITEN"]);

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
                    L3ServiceContext l3ServiceContent = new L3ServiceContext(FUNC_ID, ConfigurationManager.AppSettings["CD_HANBAITEN"]);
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

                L0ServiceContext l0SvcCon = new L0ServiceContext(FUNC_ID, ConfigurationManager.AppSettings["CD_HANBAITEN"]);

                // 販売店コードをコンテキストに設定する
                if (!string.IsNullOrEmpty(xmlData.HanbaitenCode))
                {
                    l0SvcCon.SetCdHanbaitenFunc(() => xmlData.HanbaitenCode);
                }
                else
                {
                    l0SvcCon.SetCdHanbaitenFunc(() => ConfigurationManager.AppSettings["CD_HANBAITEN"]);
                }

                // 洗車待ち時間の取得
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
                L3ServiceContext l3SvcCon = new L3ServiceContext(FUNC_ID, ConfigurationManager.AppSettings["CD_HANBAITEN"]);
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
            List<string> list = null;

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

                // 販売店コードをコンテキストに設定する
                if (!string.IsNullOrEmpty(xmlData.Detail.CdHanbaiten))
                {
                    l0ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);
                }
                else
                {
                    l0ServiceContext.SetCdHanbaitenFunc(() => ConfigurationManager.AppSettings["CD_HANBAITEN"]);
                }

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
            List<string> list = null;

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

                // 販売店コードをコンテキストに設定する
                if (!string.IsNullOrEmpty(xmlData.Detail.CdHanbaiten))
                {
                    l0ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);
                }
                else
                {
                    l0ServiceContext.SetCdHanbaitenFunc(() => ConfigurationManager.AppSettings["CD_HANBAITEN"]);
                }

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

        #region 作業応対登録
        /// <summary>
        /// 作業応対登録サービス
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30505ResponseXmlData IC9L30505(string paraXml)
        {
            Log.Trace("作業応対登録 開始");
            const string FUNC_ID = "IC9L30505";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30505RequestXmlData xmlData = null;         // RequestXML
            IC9L30505ResponseXmlData resData = null;        // ResponseXML

            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            const string EXCLUSIVE_ERROR = "5001";           // 排他制御によるステータス更新失敗エラーコード
            string message = string.Empty;                  // Message

            //サービスコンテキスト生成
            L3ServiceContext l3ServiceContext = new L3ServiceContext(FUNC_ID, ConfigurationManager.AppSettings["CD_HANBAITEN"]);

            try
            {
                // トランザクション処理の開始
                l3ServiceContext.Start();

                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30505RequestXmlData));
                    xmlData = (IC9L30505RequestXmlData)inXml.Deserialize(reader);
                }

                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30505Service.CheckXmlData(xmlData);

                // 販売店コードをコンテキストに設定する
                string cdHanbaiten = ConfigurationManager.AppSettings["CD_HANBAITEN"];
                if (!string.IsNullOrEmpty(xmlData.Detail.CdHanbaiten))
                {
                    cdHanbaiten = xmlData.Detail.CdHanbaiten;
                    l3ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);
                }
                else
                {
                    cdHanbaiten = ConfigurationManager.AppSettings["CD_HANBAITEN"];
                }

                // 作業応対登録
                int result = l3ServiceContext.IC9L30505Service.UpdateWorkOtai(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.CdNotifyVisit,
                                                                              xmlData.Detail.KbnOtai, xmlData.Detail.CdSyain);

                // トランザクション処理の開始
                l3ServiceContext.Success();

                // 通知送信
                if (0 < result || xmlData.Detail.KbnOtai == API_CONST.KB_WORK_OTAI_DETAIL.WORKTIEN_COMP || xmlData.Detail.KbnOtai == API_CONST.KB_WORK_OTAI_DETAIL.TEITYA_COMP)
                {
                    CommonParameter cp = new CommonParameter(FUNC_ID)
                    {
                        cdKaisya = xmlData.Detail.CdKaisya,
                        cdTenpo = xmlData.Detail.CdTenpo
                    };

                    Log.Trace("通知送信 開始");

                    // パラメータ配列
                    Dictionary<string, string> Parameter = new Dictionary<string, string>();

                    string tutiID = "";
                    tutiID = xmlData.Detail.KbnOtai == API_CONST.KB_WORK_OTAI_DETAIL.WORKCOMP_COMP  ? "4330" :   // 作業完了
                             xmlData.Detail.KbnOtai == API_CONST.KB_WORK_OTAI_DETAIL.WORKTIEN_COMP  ? "4330" :   // 作業遅延
                             xmlData.Detail.KbnOtai == API_CONST.KB_WORK_OTAI_DETAIL.TEITYA_COMP    ? "4330" :   // 呈茶のいずれかの場合、通知IDを設定する
                             "-1";

                    if(tutiID != "-1")
                    {
                        // 来店通知ID
                        Parameter["TUTI"] = xmlData.Detail.CdNotifyVisit;

                        // 応対区分
                        Parameter["OTAIKBN"]  = xmlData.Detail.KbnOtai == API_CONST.KB_WORK_OTAI_DETAIL.WORKCOMP_COMP  ? "1" :   // 作業完了
                                                xmlData.Detail.KbnOtai == API_CONST.KB_WORK_OTAI_DETAIL.WORKTIEN_COMP  ? "2" :   // 作業遅延
                                                xmlData.Detail.KbnOtai == API_CONST.KB_WORK_OTAI_DETAIL.TEITYA_COMP    ? "3" :   // 再呈茶
                                                "-1";

                        // チップNO
                        Parameter["CHIPNO"] = xmlData.Detail.CdChip;

                        //3-1.	iPhone（AS用)へ来店通知する
                        Log.Info(" iPhone（AppleWatch用)へ警告通知 開始");
                        L0ServiceContext L0cont = new L0ServiceContext(FUNC_ID, cdHanbaiten);
                        L0cont.GeneralPurposeNotification.Notify(cp.cdKaisya, cp.cdTenpo.PadRight(3, ' '), tutiID, Parameter);
                        Log.Info(" iPhone（AppleWatch用)へ警告通知 終了");
                    }

                    string reportKbn = "";
                    reportKbn = xmlData.Detail.KbnOtai == L3Constant.API_CONST.KB_WORK_OTAI_DETAIL.WORKCOMP_COMP ? API_CONST.KB_WORK_OTAI.WORKCOMP_WATCH    // 作業完了
                              : xmlData.Detail.KbnOtai == L3Constant.API_CONST.KB_WORK_OTAI_DETAIL.WORKTIEN_COMP ? API_CONST.KB_WORK_OTAI.WORKTIEN          // 作業遅延
                              : xmlData.Detail.KbnOtai == L3Constant.API_CONST.KB_WORK_OTAI_DETAIL.TEITYA_COMP   ? API_CONST.KB_WORK_OTAI.TEITYA            // 再呈茶
                                                                                                                 : "-1";

                    if (reportKbn != "-1")
                    {
                        // 顧客画面へ作業完了報告通知を送信する
                        Log.Info(" 顧客画面へ作業完了報告通知 開始");
                        l3ServiceContext.L3PushNotify.SendNotifyWorkCompletedReport(FUNC_ID, cp, decimal.Parse(xmlData.Detail.CdNotifyVisit), decimal.Parse(L3Constant.DB.KB_RCHIP.PARENT), reportKbn);
                        Log.Info(" 顧客画面へ作業完了報告通知 終了");
                    }

                    Log.Trace("通知送信 終了");
                }
                else
                {
                    resultCode = EXCLUSIVE_ERROR;
                    message = "";
                }
            }
            catch (WebServiceException wex)     // 引数エラー
            {
                resultCode = wex.ResultCode;
                message = wex.Message;
                Log.Error(wex.Message);

                // ロールバック
                l3ServiceContext.Abort();
            }
            catch (InvalidOperationException xmlEx) // XMLエラー
            {
                Log.Error(xmlEx.Message);
                resultCode = WebServiceUtil.XmlError;
                message = xmlEx.Message;

                // ロールバック
                l3ServiceContext.Abort();
            }
            catch (Exception e)                 // DB例外エラー
            {
                resultCode = WebServiceUtil.SystemError;
                message = e.Message;
                Log.Error(e.Message);

                // ロールバック
                l3ServiceContext.Abort();
            }
            // ResponseXML生成
            resData = l3ServiceContext.IC9L30505Service.CreateResponseXml(resultCode, message, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30505ResponseXmlData));
                outXml.Serialize(writer, resData);
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
            }
            Log.Trace("作業応対登録 終了");
            return resData;
        }
        #endregion

        #region 作業通知指示リスト取得API

        /// <summary>
        /// 作業通知指示リスト取得IF
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果Xml</returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30807ResponseXmlData IC9L30807(string paraXml)
        {
            Log.Trace("作業通知指示リスト取得IF 開始");

            const string FUNC_ID = "IC9L30807";

            // 作業通知の通知IDリスト
            List<string> tutiCdList = new List<string>()
            {
                "4310",
                "4330",
            };

            // RequestXML
            NotificationHistoryRequestXmlData xmlData = null;

            // ResponseXML
            IC9L30807ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            var Common = new IC9L30807ResponseXmlData.Common()
            {
                ResultCode = WebServiceUtil.Succeed,
                Message = string.Empty
            };

            // 作業通知指示リスト
            List<string> list = null;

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

                // 販売店コードをコンテキストに設定する
                if (!string.IsNullOrEmpty(xmlData.Detail.CdHanbaiten))
                {
                    l0ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);
                }
                else
                {
                    l0ServiceContext.SetCdHanbaitenFunc(() => ConfigurationManager.AppSettings["CD_HANBAITEN"]);
                }

                // 作業通知指示リスト取得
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
                resData = new IC9L30807Service().CreateResponseXml(Common, list, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
                }
            }

            Log.Trace("作業通知指示リスト取得IF 終了");
            return resData;
        }

        #endregion

        #region 洗車実績登録
        /// <summary>
        /// 洗車実績登録
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30917ResponseXmlData IC9L30917(string paraXml)
        {
            Log.Trace("洗車実績登録 開始");
            const string FUNC_ID = "IC9L30917";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30917RequestXmlData xmlData = null;         // RequestXML
            IC9L30917ResponseXmlData resData = null;        // ResponseXML

            int cnt = 0;                                    // 登録件数
            const string DATA_GET_ERROR = "5001";           // データ取得エラー
            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = string.Empty;                  // Message

            // サービスコンテキスト生成
            L3ServiceContext l3ServiceContext = new L3ServiceContext(FUNC_ID, ConfigurationManager.AppSettings["CD_HANBAITEN"]);

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, true, paraXml);

                // xml解析
                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30917RequestXmlData));
                    xmlData = (IC9L30917RequestXmlData)inXml.Deserialize(reader);
                }

                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30917Service.CheckXmlData(xmlData);

                // 販売店コードをコンテキストに設定する
                if (!string.IsNullOrEmpty(xmlData.Detail.CdHanbaiten))
                {
                    l3ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);
                }
                else
                {
                    l3ServiceContext.SetCdHanbaitenFunc(() => ConfigurationManager.AppSettings["CD_HANBAITEN"]);
                }

                // 洗車実績登録
                cnt = l3ServiceContext.IC9L30917Service.WashWorkRegist(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.KbnWash,
                                                                       xmlData.Detail.KbnWashWork, xmlData.Detail.CdRikush, xmlData.Detail.KbnSyasyu,
                                                                       xmlData.Detail.CdGyotai, xmlData.Detail.NoSeiri, xmlData.Detail.MjRFIDTag);
                if (cnt != 1)
                {
                    resultCode = DATA_GET_ERROR;
                    message = "";
                    Log.Error(
                        string.Format("IC9L30917 WashWorkRegist Error : CdKaisya:{0}, CdTenpo:{1}, KbnWash:{2}, KbnWashWork:{3}, CdRikush:{4}, KbnSyasyu:{5}, CdGyotai:{6}, NoSeiri:{7}, MjRFIDTag:{8}", 
                        xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.KbnWash,
                        xmlData.Detail.KbnWashWork, xmlData.Detail.CdRikush, xmlData.Detail.KbnSyasyu, 
                        xmlData.Detail.CdGyotai, xmlData.Detail.NoSeiri, xmlData.Detail.MjRFIDTag)
                    );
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
            resData = l3ServiceContext.IC9L30917Service.CreateResponseXml(resultCode, message, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30917ResponseXmlData));
                outXml.Serialize(writer, resData);

                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
            }
            Log.Trace("洗車実績登録 終了");
            return resData;
        }
        #endregion

        #region セルフ洗車_サービス洗車一覧取得
        /// <summary>
        ///  セルフ洗車_サービス洗車一覧取得
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30919ResponseXmlData IC9L30919(string paraXml)
        {
            Log.Trace("セルフ洗車_サービス洗車一覧取得 開始");

            const string FUNC_ID = "IC9L30919";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30919RequestXmlData xmlData = null;         // RequestXML
            IC9L30919ResponseXmlData resData = null;        // ResponseXML
            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = string.Empty;                  // Message
            List<IC9L30919WashInfoData> washWaitDataList = null;

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());

                // サービスコンテキスト
                l3ServiceContext = new L3ServiceContext(FUNC_ID);

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30919RequestXmlData));
                    xmlData = (IC9L30919RequestXmlData)inXml.Deserialize(reader);
                }

                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30919Service.CheckXmlData(xmlData);

                // 販売店コードをコンテキストに設定する
                if (!string.IsNullOrEmpty(xmlData.Detail.CdHanbaiten))
                {
                    l3ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);
                }
                else
                {
                    l3ServiceContext.SetCdHanbaitenFunc(() => ConfigurationManager.AppSettings["CD_HANBAITEN"]);
                }

                // 洗車枠時間取得
                int washTime = l3ServiceContext.IC9L30919Service.GetWashHourSpec(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo);

                // セルフ洗車／サービス洗車の一覧
                WashWaitList washWaitList = l3ServiceContext.IC9L30919Service.GetVechileWashInfoList(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, washTime);
                // セルフ洗車／サービス洗車の一覧取得できたときのみ、予定時間を取得
                if (washWaitList != null)
                {
                    // 投入車予定時間リストの取得
                    washWaitDataList = l3ServiceContext.IC9L30919Service.GetWashWaitDataList(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, washWaitList);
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
            resData = l3ServiceContext.IC9L30919Service.CreateResponseXml(resultCode, message, washWaitDataList, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30919ResponseXmlData));
                outXml.Serialize(writer, resData);
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());

                Log.Trace(writer.ToString());
            }

            Log.Trace("セルフ洗車_サービス洗車一覧取得 終了");

            return resData;
        }
        #endregion

        #region セルフ洗車_洗車有無切替
        /// <summary>
        ///  セルフ洗車_洗車有無切替
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30920ResponseXmlData IC9L30920(string paraXml)
        {
            Log.Trace("セルフ洗車_洗車有無切替 開始");

            const string FUNC_ID = "IC9L30920";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30920RequestXmlData xmlData = null;         // RequestXML
            IC9L30920ResponseXmlData resData = null;        // ResponseXML
            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = string.Empty;                  // Message

            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());

                // サービスコンテキスト
                l3ServiceContext = new L3ServiceContext(FUNC_ID);

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30920RequestXmlData));
                    xmlData = (IC9L30920RequestXmlData)inXml.Deserialize(reader);
                }

                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30920Service.CheckXmlData(xmlData);

                // 販売店コードをコンテキストに設定する
                if (!string.IsNullOrEmpty(xmlData.Detail.CdHanbaiten))
                {
                    l3ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);
                }
                else
                {
                    l3ServiceContext.SetCdHanbaitenFunc(() => ConfigurationManager.AppSettings["CD_HANBAITEN"]);
                }

                try
                {
                    // 洗車有無切替処理を実施
                    l3ServiceContext.IC9L30920Service.DisableCarWash(xmlData);
                }
                catch (WebServiceException wex)     // 引数エラー
                {
                    // ログ出力済みなので、ここではログ出力しない
                    resultCode = wex.ResultCode;
                    message = wex.Message;
                    // 調査しやすいようにデバッグログにもログ出力しておく
                    Log.Trace(wex.Message);
                }

            }
            catch (InvalidOperationException xmlEx) // XMLエラー
            {
                Log.Error(xmlEx.Message);
                resultCode = WebServiceUtil.XmlError;
                message = xmlEx.Message;
            }
            catch (WebServiceException wex)     // 引数エラー
            {
                resultCode = wex.ResultCode;
                message = wex.Message;
                Log.Error(wex.Message);
            }
            catch (Exception e)                 // DB例外エラー
            {
                resultCode = WebServiceUtil.SystemError;
                message = e.Message;
                Log.Error(e.Message);
            }

            // ResponseXML生成
            resData = l3ServiceContext.IC9L30920Service.CreateResponseXml(resultCode, message, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30920ResponseXmlData));
                outXml.Serialize(writer, resData);
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());

                Log.Trace(writer.ToString());
            }

            Log.Trace("セルフ洗車_洗車有無切替 終了");

            return resData;
        }
        #endregion

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態取得サービス
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30331ResponseXmlData IC9L30331(string paraXml)
        {
            Log.Trace("作業通知別ウォッチ表示選択状態取得 開始");

            const string FUNC_ID = "IC9L30331";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30331RequestXmlData xmlData = null;         // RequestXML
            IC9L30331ResponseXmlData resData = null;        // ResponseXML
            List<IC9L30331WorkNotificationWatchDisplaySelectionData> dataList = null;
            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = string.Empty;                  // Message

            // サービスコンテキスト
            l3ServiceContext = new L3ServiceContext(FUNC_ID, ConfigurationManager.AppSettings["CD_HANBAITEN"]);
            l3ServiceContext.Start();
            try
            {
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());
                //Log.Trace(paraXml.ToString());


                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30331RequestXmlData));
                    xmlData = (IC9L30331RequestXmlData)inXml.Deserialize(reader);
                }

                // リクエストデータの項目チェックを実施
                l3ServiceContext.IC9L30331Service.CheckXmlData(xmlData);

                // エリア一覧情報の取得
                dataList = l3ServiceContext.IC9L30331Service.GetWorkNotificationWatchDisplaySelectionList(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.CdShain);
                l3ServiceContext.Success();
            }
            catch (WebServiceException wex)     // 引数エラー
            {
                l3ServiceContext.Abort();
                resultCode = wex.ResultCode;
                message = wex.Message;
                Log.Error(wex.Message);
            }
            catch (InvalidOperationException xmlEx) // XMLエラー
            {
                l3ServiceContext.Abort();
                Log.Error(xmlEx.Message);
                resultCode = WebServiceUtil.XmlError;
                message = xmlEx.Message;
            }
            catch (Exception e)                 // DB例外エラー
            {
                l3ServiceContext.Abort();
                resultCode = WebServiceUtil.SystemError;
                message = e.Message;
                Log.Error(e.Message);
            }

            // ResponseXML生成
            resData = l3ServiceContext.IC9L30331Service.CreateResponseXml(resultCode, message, dataList, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30331ResponseXmlData));
                outXml.Serialize(writer, resData);
                // エビデンス出力
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
                //Log.Trace(writer.ToString());
            }

            Log.Trace("作業通知別ウォッチ表示選択状態取得 終了");

            return resData;
        }

        /// <summary>
        /// 店内エリア別ウォッチ表示選択状態登録サービス
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30328ResponseXmlData IC9L30328(string paraXml)
        {
            Log.Trace("店内エリア別ウォッチ表示選択状態登録 開始");

            const string FUNC_ID = "IC9L30328";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30328RequestXmlData xmlData = null;         // RequestXML
            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = string.Empty;                  // Message

            l3ServiceContext = new L3ServiceContext(FUNC_ID, ConfigurationManager.AppSettings["CD_HANBAITEN"]);
            l3ServiceContext.Start();
            try
            {
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30328RequestXmlData));
                    xmlData = (IC9L30328RequestXmlData)inXml.Deserialize(reader);
                }

                l3ServiceContext.IC9L30328Service.CheckXmlData(xmlData);

                l3ServiceContext.IC9L30328Service.RegisterInStoreAreaWatchDisplaySelection(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.CdShain, xmlData.Detail.InStoreAreaWatchDisplaySelectionListModel?.InStoreAreaWatchDisplaySelectionList);
                l3ServiceContext.Success();
            }
            catch (WebServiceException wex)     // 引数エラー
            {
                l3ServiceContext.Abort();
                resultCode = wex.ResultCode;
                message = wex.Message;
                Log.Error(wex.Message);
            }
            catch (InvalidOperationException xmlEx) // XMLエラー
            {
                l3ServiceContext.Abort();
                Log.Error(xmlEx.Message);
                resultCode = WebServiceUtil.XmlError;
                message = xmlEx.Message;
            }
            catch (Exception e)                 // DB例外エラー
            {
                l3ServiceContext.Abort();
                resultCode = WebServiceUtil.SystemError;
                message = e.Message;
                Log.Error(e.Message);
            }

            IC9L30328ResponseXmlData resData = l3ServiceContext.IC9L30328Service.CreateResponseXml(resultCode, message, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30328ResponseXmlData));
                outXml.Serialize(writer, resData);
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
            }

            Log.Trace("店内エリア別ウォッチ表示選択状態登録 終了");

            return resData;
        }

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態登録サービス
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L30332ResponseXmlData IC9L30332(string paraXml)
        {
            Log.Trace("作業通知別ウォッチ表示選択状態登録 開始");

            const string FUNC_ID = "IC9L30332";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L30332RequestXmlData xmlData = null;         // RequestXML
            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = string.Empty;                  // Message

            l3ServiceContext = new L3ServiceContext(FUNC_ID, ConfigurationManager.AppSettings["CD_HANBAITEN"]);
            l3ServiceContext.Start();
            try
            {
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L30332RequestXmlData));
                    xmlData = (IC9L30332RequestXmlData)inXml.Deserialize(reader);
                }

                l3ServiceContext.IC9L30332Service.CheckXmlData(xmlData);

                l3ServiceContext.IC9L30332Service.RegisterWorkNotificationWatchDisplaySelection(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.CdShain, xmlData.Detail.WorkNotificationWatchDisplaySelectionListModel?.WorkNotificationWatchDisplaySelectionList);
                l3ServiceContext.Success();
            }
            catch (WebServiceException wex)     // 引数エラー
            {
                l3ServiceContext.Abort();
                resultCode = wex.ResultCode;
                message = wex.Message;
                Log.Error(wex.Message);
            }
            catch (InvalidOperationException xmlEx) // XMLエラー
            {
                l3ServiceContext.Abort();
                Log.Error(xmlEx.Message);
                resultCode = WebServiceUtil.XmlError;
                message = xmlEx.Message;
            }
            catch (Exception e)                 // DB例外エラー
            {
                l3ServiceContext.Abort();
                resultCode = WebServiceUtil.SystemError;
                message = e.Message;
                Log.Error(e.Message);
            }

            IC9L30332ResponseXmlData resData = l3ServiceContext.IC9L30332Service.CreateResponseXml(resultCode, message, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30332ResponseXmlData));
                outXml.Serialize(writer, resData);
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
            }

            Log.Trace("作業通知別ウォッチ表示選択状態登録 終了");

            return resData;
        }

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
