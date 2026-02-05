using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Lexus.Omotenashi.L0Web.WebService
{
    /// <summary>
    /// WebService の概要の説明です
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    [System.Web.Script.Services.ScriptService]
    public class WebService : System.Web.Services.WebService
    {
        #region 定数
        /// <summary>
        /// 終了コード(正常終了)
        /// </summary>
        private const int NO_ERROR_CODE = 0;

        /// <summary>
        /// 終了コード(XML不正)
        /// </summary>
        private const int ILLEGAL_XML = -1;

        /// <summary>
        /// 終了コード(項目必須エラー)
        /// </summary>
        private const int FIELD_REQUIRED_ERROR = 1000;

        /// <summary>
        /// 終了コード(販売店コード DB存在エラー)
        /// </summary>
        private const int ERROR_NO_HANBAITEN_CODE = 1101;

        /// <summary>
        /// 終了コード(想定外エラー発生)
        /// </summary>
        private const int EXCEPTION_ERROR = 9999;

        /// <summary>
        /// 終了コード(正常終了)
        /// </summary>
        private const string NO_ERROR_MESSAGE = "ログイン成功";

        /// <summary>
        /// メッセージ(ユーザーID 項目必須エラー)
        /// </summary>
        private const string ERROR_USER_NOT_FOUND_MESSAGE = "ログインに失敗しました(ユーザーIDまたはパスワードが存在しません)";

        /// <summary>
        /// メッセージ(販売店コード DB存在エラー)
        /// </summary>
        private const string ERROR_NO_HANBAITEN_MESSAGE = "ログインに失敗しました(販売店コードが存在しません)";

        private const string FIELD_KAISYA_CD_NAME = "KaisyaCD";
        private const int FIELD_KAISYA_CD_INDEX = 1;

        private const string FIELD_TENPO_CD_NAME = "TenpoCD";
        private const int FIELD_TENPO_CD_INDEX = 2;

        private const string FIELD_TUTI_CD_NAME = "TutiID";
        private const int FIELD_TUTI_CD_INDEX = 3;

        private const string FIELD_HANBAITEN_CD_NAME = "HanbaitenCD";
        private const int FIELD_HANBAITEN_CD_INDEX = 4;

        private const string FIELD_PARAMETERS_NAME = "Parameters";

        private const string FIELD_KEY_NAME = "key";

        private const string FIELD_VALUE_NAME = "value";

        public const int HTTP_STATUS_BAD_REQUEST = 400;

        public const int HTTP_STATUS_NOT_FOUND = 404;

        public const int HTTP_STATUS_SERVER_ERROR = 500;

        #endregion

        #region メソッド

        [WebMethod]
        [ValidateInput(false)]
        public XmlDocument OC9L00301(string paraXml)
        {
            DateTime startDt = DateTime.Now;
            var resultCode = NO_ERROR_CODE;
            string responseMessage = null;

            try
            {
                string hanbaitenCd;
                string kaisyaCd;
                string tenpoCd;
                string tutiCd;
                Dictionary<string, string> parameters;
                resultCode = ParseOC9L00301Request(paraXml, out hanbaitenCd, out kaisyaCd, out tenpoCd, out tutiCd, out parameters);
                if (resultCode == NO_ERROR_CODE)
                {
                    var serviceContext = new L0ServiceContext("OC9L00301", hanbaitenCd);
                    serviceContext.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, tutiCd, parameters);

                }
            }
            catch (Exception ex)
            {
                resultCode = EXCEPTION_ERROR;
                responseMessage = ex.Message;
            }

            return CreateOC9L00301Response(startDt, resultCode, responseMessage);
        }

        private int ParseOC9L00301Request(string paraXml, out string hanbaitenCd, out string kaisyaCd, out string tenpoCd, out string tutiCd, out Dictionary<string, string> parameters)
        {
            hanbaitenCd = null;
            kaisyaCd = null;
            tenpoCd = null;
            tutiCd = null;
            parameters = new Dictionary<string, string>();

            try
            {
                XmlDocument xml = new XmlDocument();
                xml.LoadXml(paraXml);

                hanbaitenCd = GetXmlElementValue(xml, FIELD_HANBAITEN_CD_NAME);
                if (string.IsNullOrEmpty(hanbaitenCd))
                {
                    return FIELD_REQUIRED_ERROR + FIELD_HANBAITEN_CD_INDEX;
                }

                kaisyaCd = GetXmlElementValue(xml, FIELD_KAISYA_CD_NAME);
                if (string.IsNullOrEmpty(kaisyaCd))
                {
                    return FIELD_REQUIRED_ERROR + FIELD_KAISYA_CD_INDEX;
                }

                tenpoCd = GetXmlElementValue(xml, FIELD_TENPO_CD_NAME);
                if (string.IsNullOrEmpty(tenpoCd))
                {
                    return FIELD_REQUIRED_ERROR + FIELD_TENPO_CD_INDEX;
                }

                tutiCd = GetXmlElementValue(xml, FIELD_TUTI_CD_NAME);
                if (string.IsNullOrEmpty(tutiCd))
                {
                    return FIELD_REQUIRED_ERROR + FIELD_TUTI_CD_INDEX;
                }

                var para = xml.GetElementsByTagName(FIELD_PARAMETERS_NAME);
                if (para != null && para.Count > 0)
                {
                    for (int i = 0; i < para[0].ChildNodes.Count; i++)
                    {
                        var item = para[0].ChildNodes[i];
                        string key = null;
                        string value = null;
                        for (int j = 0; j < item.ChildNodes.Count; j++)
                        {
                            var elem = item.ChildNodes[j];
                            switch (elem.Name)
                            {
                                case FIELD_KEY_NAME:
                                    key = elem.InnerText;
                                    break;

                                case FIELD_VALUE_NAME:
                                    value = elem.InnerText;
                                    break;
                            }
                        }
                        if (key != null && value != null)
                        {
                            parameters[key] = value;
                        }
                    }
                }
            }
            catch
            {
                return ILLEGAL_XML;
            }

            return NO_ERROR_CODE;
        }

        private string GetXmlElementValue(XmlDocument xml, string tagName)
        {
            var elements = xml.GetElementsByTagName(tagName);
            return elements.Count > 0 ? elements[0].InnerText : null;
        }

        private XmlDocument CreateOC9L00301Response(DateTime startDt, int resultCode, string message)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<Response>");
            sb.AppendLine("<Head>");
            sb.AppendFormat("<ReceivedDate>{0}</ReceivedDate>\r\n", startDt.ToString("yyyy/MM/dd HH:mm:ss"));
            sb.AppendFormat("<TransmissionDate>{0}</TransmissionDate>\r\n", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
            sb.AppendLine("</Head>");
            sb.AppendLine("<Detail>");
            sb.AppendFormat("<ResultCode>{0}</ResultCode>\r\n", resultCode);
            if (!string.IsNullOrEmpty(message))
            {
                sb.AppendFormat("<Message>{0}</Message>\r\n", message);
            }
            sb.AppendLine("</Detail>");
            sb.AppendLine("</Response>");

            XmlDocument xml = new XmlDocument();
            xml.LoadXml(sb.ToString());
            return xml;
        }

        /// <summary>
        /// iBeacon設定取得
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L00303ResponseXmlData IC9L00303(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            const string FUNC_ID = "IC9L00303";

            // RequestXML
            IC9L00303RequestXmlData xmlData = null;

            // ResponseXML
            IC9L00303ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            var Common = new IC9L00303ResponseXmlData.DetailCommon()
            {
                ResultCode = WebServiceUtil.Succeed,
                Message = string.Empty
            };

            // Beacon設定
            IC9L00303Model IC9L00303Model = null;

            // エビデンス出力
            WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, true, paraXml);

            // サービスコンテキスト
            var l0ServiceContext = new L0ServiceContext(FUNC_ID);

            // トランザクション開始
            l0ServiceContext.Start();

            try
            {
                //xml解析
                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L00303RequestXmlData));
                    xmlData = (IC9L00303RequestXmlData)inXml.Deserialize(reader);
                }

                //入力チェック
                l0ServiceContext.IC9L00303Service.CheckXmlData(xmlData);

                //Beacon設定取得
                IC9L00303Model = l0ServiceContext.IC9L00303Service.GetBeaconSetting(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo);

                // トランザクション終了[コミット]
                l0ServiceContext.Success();
            }
            catch (WebServiceException wex)
            {
                // トランザクション終了[ロールバック]
                l0ServiceContext.Abort();
                Common.ResultCode = wex.ResultCode;
                Common.Message = wex.Message;
            }
            catch (InvalidOperationException xmlEx)
            {
                // トランザクション終了[ロールバック]
                l0ServiceContext.Abort();
                Common.ResultCode = WebServiceUtil.XmlError;
                Common.Message = xmlEx.Message;
                Log.Error(xmlEx.Message);
            }
            catch (Exception ex)
            {
                // トランザクション終了[ロールバック]
                l0ServiceContext.Abort();
                Common.ResultCode = WebServiceUtil.SystemError;
                Common.Message = ex.Message.Replace("\r", "").Replace("\n", "");
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
            finally
            {
                // ResponseXML生成
                resData = l0ServiceContext.IC9L00303Service.CreateResponseXml(Common, IC9L00303Model, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L00303ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }
            }

            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return resData;
        }

        /// <summary>
        /// 工程情報取得
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L00304ResponseXmlData IC9L00304(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            const string FUNC_ID = "IC9L00304";

            // RequestXML
            IC9L00304RequestXmlData xmlData = null;

            // ResponseXML
            IC9L00304ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            var Common = new IC9L00304ResponseXmlData.DetailCommon()
            {
                ResultCode = WebServiceUtil.Succeed,
                Message = string.Empty
            };

            // 工程情報取得
            List<IC9L00304DTO> processList = new List<IC9L00304DTO>();

            // エビデンス出力
            WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, true, paraXml);

            // サービスコンテキスト
            var l0ServiceContext = new L0ServiceContext(FUNC_ID);

            // トランザクション開始
            l0ServiceContext.Start();

            try
            {
                //xml解析
                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L00304RequestXmlData));
                    xmlData = (IC9L00304RequestXmlData)inXml.Deserialize(reader);
                }

                //入力チェック
                l0ServiceContext.IC9L00304Service.CheckXmlData(xmlData);

                // 販売店コードをコンテキストに設定する
                l0ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);

                //工程情報取得
                processList = l0ServiceContext.IC9L00304Service.GetProcessList(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo);

                // トランザクション終了[コミット]
                l0ServiceContext.Success();
            }
            catch (WebServiceException wex)
            {
                // トランザクション終了[ロールバック]
                l0ServiceContext.Abort();
                Common.ResultCode = wex.ResultCode;
                Common.Message = wex.Message;
            }
            catch (InvalidOperationException xmlEx)
            {
                // トランザクション終了[ロールバック]
                l0ServiceContext.Abort();
                Common.ResultCode = WebServiceUtil.XmlError;
                Common.Message = xmlEx.Message;
                Log.Error(xmlEx.Message);
            }
            catch (Exception ex)
            {
                // トランザクション終了[ロールバック]
                l0ServiceContext.Abort();
                Common.ResultCode = WebServiceUtil.SystemError;
                Common.Message = ex.Message.Replace("\r", "").Replace("\n", "");
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
            finally
            {
                // ResponseXML生成
                resData = l0ServiceContext.IC9L00304Service.CreateResponseXml(Common, processList, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L00304ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }
            }

            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return resData;
        }

        /// <summary>
        /// 設定値情報取得
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L00306ResponseXmlData IC9L00306(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            const string FUNC_ID = "IC9L00306";

            // RequestXml
            IC9L00306RequestXmlData xmlData = null;

            // ResponseXml
            IC9L00306ResponseXmlData resData = null;

            // 受信時間
            System.DateTime rcvTime = System.DateTime.Now;

            var Common = new IC9L00306ResponseXmlData.DetailCommon()
            {
                ResultCode = WebServiceUtil.Succeed,
                Message = string.Empty
            };

            IC9L00306Model watchSettings = new IC9L00306Model();

            //　エビデンス出力
            WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, true, paraXml);

            // サービスコンテキスト
            var l0ServiceContext = new L0ServiceContext(FUNC_ID);

            try
            {
                //xml解析
                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L00306RequestXmlData));
                    xmlData = (IC9L00306RequestXmlData)inXml.Deserialize(reader);
                }

                // 入力チェック
                l0ServiceContext.IC9L00306Service.CheckXmlData(xmlData);

                // 販売店コードをコンテキストに設定する
                l0ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);

                //ウォッチ設定値情報取得
                watchSettings = l0ServiceContext.IC9L00306Service.GetWatchSettings(xmlData);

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
                resData = l0ServiceContext.IC9L00306Service.CreateResponseXml(Common, watchSettings, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L00306ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }
            }

            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return resData;
        }

        /// <summary>
        /// 工程情報取得
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L00307ResponseXmlData IC9L00307(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            const string FUNC_ID = "IC9L00307";

            // RequestXML
            IC9L00307RequestXmlData xmlData = null;

            // ResponseXML
            IC9L00307ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            var Common = new IC9L00307ResponseXmlData.DetailCommon()
            {
                ResultCode = WebServiceUtil.Succeed,
                Message = string.Empty
            };

            // 工程情報取得
            List<IC9L00307DTO> processList = new List<IC9L00307DTO>();

            // エビデンス出力
            WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, true, paraXml);

            // サービスコンテキスト
            var l0ServiceContext = new L0ServiceContext(FUNC_ID);

            // トランザクション開始
            l0ServiceContext.Start();

            try
            {
                //xml解析
                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L00307RequestXmlData));
                    xmlData = (IC9L00307RequestXmlData)inXml.Deserialize(reader);
                }

                //入力チェック
                l0ServiceContext.IC9L00307Service.CheckXmlData(xmlData);

                // 販売店コードをコンテキストに設定する
                l0ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);

                //工程情報取得
                processList = l0ServiceContext.IC9L00307Service.GetProcessList(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.CdShain);

                // トランザクション終了[コミット]
                l0ServiceContext.Success();
            }
            catch (WebServiceException wex)
            {
                // トランザクション終了[ロールバック]
                l0ServiceContext.Abort();
                Common.ResultCode = wex.ResultCode;
                Common.Message = wex.Message;
            }
            catch (InvalidOperationException xmlEx)
            {
                // トランザクション終了[ロールバック]
                l0ServiceContext.Abort();
                Common.ResultCode = WebServiceUtil.XmlError;
                Common.Message = xmlEx.Message;
                Log.Error(xmlEx.Message);
            }
            catch (Exception ex)
            {
                // トランザクション終了[ロールバック]
                l0ServiceContext.Abort();
                Common.ResultCode = WebServiceUtil.SystemError;
                Common.Message = ex.Message.Replace("\r", "").Replace("\n", "");
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
            finally
            {
                // ResponseXML生成
                resData = l0ServiceContext.IC9L00307Service.CreateResponseXml(Common, processList, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L00307ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }
            }

            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return resData;
        }


        /// <summary>
        /// T-Connect開通ステイタス取得API
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L09901ResponseXmlData IC9L09901(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            const string FUNC_ID = "IC9L09901";

            // RequestXml
            IC9L09901RequestXmlData xmlData = null;

            // ResponseXml
            IC9L09901ResponseXmlData resData = null;

            // 受信時間
            System.DateTime rcvTime = System.DateTime.Now;

            var Common = new IC9L09901ResponseXmlData.DetailCommon()
            {
                ResultCode = WebServiceUtil.Succeed,
                Message = string.Empty
            };

            //　エビデンス出力
            WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, true, paraXml);

            // サービスコンテキスト
            var l0ServiceContext = new L0ServiceContext(FUNC_ID);

            try
            {
                //xml解析
                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L09901RequestXmlData));
                    xmlData = (IC9L09901RequestXmlData)inXml.Deserialize(reader);
                }

                // 入力チェック
                l0ServiceContext.IC9L09901Service.CheckXmlData(xmlData);

                //T-Connect開通状況取得
                resData = l0ServiceContext.IC9L09901Service.GetTConnectStatus(paraXml);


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

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L09901ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }
            }

            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return resData;
        }

        /// <summary>
        /// eケアウォーニング通知IF
        /// </summary>
        /// <param name="paraXml">RequestXML</param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L09902ResponseXmlData IC9L09902(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            string methodName = MethodBase.GetCurrentMethod().Name;
            Log.Info(string.Format("{0} WebService Begin. RequestXML={1}", methodName, paraXml));

            const string FunctionId = "IC9L09902";

            // RequestXml
            IC9L09902RequestXmlData xmlData = null;

            // ResponseXml
            IC9L09902ResponseXmlData resData = null;

            // 受信時間
            System.DateTime rcvTime = System.DateTime.Now;

            //　エビデンス出力
            WebServiceUtil.OutputEvidencdLog(FunctionId, rcvTime, true, paraXml);

            // サービスコンテキスト
            var l0ServiceContext = new L0ServiceContext(FunctionId);

            // リクエストデータの項目チェック結果を保持
            List<IC9L09902ResponseXmlData.RootResultInformation> resultList = new List<IC9L09902ResponseXmlData.RootResultInformation>();

            IC9L09902ResponseXmlData.RootResultInformation commonResult = new IC9L09902ResponseXmlData.RootResultInformation();

            try
            {
                // XML解析
                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L09902RequestXmlData));
                    xmlData = (IC9L09902RequestXmlData)inXml.Deserialize(reader);
                }

                // 入力チェック及び通知処理
                resultList = l0ServiceContext.IC9L09902.CheckAndSendAppleWatch(xmlData);
            }
            catch (WebServiceException wex)
            {
                commonResult.ResultCode = wex.ResultCode;
                commonResult.Message = wex.Message;
                resultList.Add(commonResult);
                Log.Info(string.Format("{0} WebService An Exception Occurred. RequestXML={1}", methodName, paraXml));
            }
            catch (InvalidOperationException xmlEx)
            {
                commonResult.ResultCode = WebServiceUtil.XmlError;
                commonResult.Message = xmlEx.Message;
                resultList.Add(commonResult);
                Log.Error(string.Format("{0} WebService An Exception Occurred. RequestXML={1}", methodName, paraXml));
                Log.Error(xmlEx.Message);
            }
            catch (Exception ex)
            {
                commonResult.ResultCode = WebServiceUtil.SystemError;
                commonResult.Message = ex.Message.Replace("\r", "").Replace("\n", "");
                resultList.Add(commonResult);
                Log.Error(string.Format("{0} WebService An Exception Occurred. RequestXML={1}", methodName, paraXml));
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
            }
            finally
            {
                // ResponseXML生成
                resData = l0ServiceContext.IC9L09902.CreateResponseXml(resultList, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L09902ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FunctionId, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }
            }

            Log.Info(string.Format("{0} WebService End. elapsed:{1}", methodName, watch.Elapsed.ToString("s'.'ffff")));
            return resData;
        }

        /// <summary>
        /// ai21情報連携登録IF
        /// </summary>
        /// <param name="paraXml">RequestXML</param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L09911ResponseXmlData IC9L09911(string paraXml)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} WebService Begin.", MethodBase.GetCurrentMethod().Name));

            const string FunctionId = "IC9L09911";

            // RequestXML
            IC9L09911RequestXmlData xmlData = null;

            // ResponseXML
            IC9L09911ResponseXmlData resData = null;

            // 受信時間
            DateTime rcvTime = DateTime.Now;

            // 終了コード
            var detail = new IC9L09911ResponseXmlData.RootDetail()
            {
                ResultCode = WebServiceUtil.Succeed,
                Message = string.Empty
            };

            // エビデンス出力
            WebServiceUtil.OutputEvidencdLog(FunctionId, rcvTime, true, paraXml);

            // サービスコンテキスト
            var l0ServiceContext = new L0ServiceContext(FunctionId);

            try
            {
                // XML項目の取得とともに値の検査を行う
                XDocument reqXml = XDocument.Parse(paraXml);
                xmlData = new IC9L09911RequestXmlData(reqXml);

                // 販売店コードをコンテキストに設定する
                l0ServiceContext.SetCdHanbaitenFunc(() => xmlData.CdHanbaiten);

                //ai21時間外判定共通部品のインスタンス生成
                IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0ServiceContext);

                //キャッシュ更新処理呼び出し
                ai21Service.UpdateAi21OperationInfo(xmlData.ConnectionStatus, xmlData.UpdateDate);
            }
            catch (WebServiceException wex)
            {
                detail.ResultCode = wex.ResultCode;
                detail.Message = wex.Message;
            }
            catch (XmlException xmlEx)
            {
                detail.ResultCode = WebServiceUtil.XmlError;
                detail.Message = xmlEx.Message;
                Log.Error(xmlEx.Message);
            }
            catch (Exception ex)
            {
                detail.ResultCode = "9001";
                detail.Message = "キャッシュ更新失敗エラー：" + ex.Message.Replace("\r", "").Replace("\n", "");
                Log.Info(ex.Message);
                Log.Info(ex.StackTrace);
            }
            finally
            {
                // ResponseXML生成
                resData = l0ServiceContext.IC9L09911Service.CreateResponseXml(detail, rcvTime);

                using (StringWriter writer = new StringWriter())
                {
                    XmlSerializer outXml = new XmlSerializer(typeof(IC9L09911ResponseXmlData));
                    outXml.Serialize(writer, resData);

                    // エビデンス出力
                    WebServiceUtil.OutputEvidencdLog(FunctionId, rcvTime, false, writer.ToString());

                    Log.Info(writer.ToString());
                }
            }

            Log.Info(string.Format("{0} WebService End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));

            //レスポンスXMLを返却
            return resData;
        }

        /// <summary>
        /// 工程別ウォッチ表示選択状態登録サービス
        /// </summary>
        /// <param name="paraXml"></param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public IC9L00305ResponseXmlData IC9L00305(string paraXml)
        {
            Log.Trace("工程別ウォッチ表示選択状態登録 開始");

            const string FUNC_ID = "IC9L00305";
            DateTime rcvTime = DateTime.Now;                // 受信時間
            IC9L00305RequestXmlData xmlData = null;         // RequestXML
            string resultCode = WebServiceUtil.Succeed;     // 終了コード
            string message = string.Empty;                  // Message

            L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID);
            try
            {
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime.AddSeconds(-1), true, paraXml.ToString());

                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L00305RequestXmlData));
                    xmlData = (IC9L00305RequestXmlData)inXml.Deserialize(reader);
                }

                l0ServiceContext.IC9L00305Service.CheckXmlData(xmlData);

                // 販売店コードをコンテキストに設定する
                l0ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.CdHanbaiten);

                l0ServiceContext.Start();
                l0ServiceContext.IC9L00305Service.RegisterProcessWatchDisplaySelection(xmlData.Detail.CdKaisya, xmlData.Detail.CdTenpo, xmlData.Detail.CdShain, xmlData.Detail.ProcessWatchDisplaySelectionListModel?.ProcessWatchDisplaySelectionList);
                l0ServiceContext.Success();
            }
            catch (WebServiceException wex)     // 引数エラー
            {
                l0ServiceContext.Abort();
                resultCode = wex.ResultCode;
                message = wex.Message;
                Log.Error(wex.Message);
            }
            catch (InvalidOperationException xmlEx) // XMLエラー
            {
                l0ServiceContext.Abort();
                Log.Error(xmlEx.Message);
                resultCode = WebServiceUtil.XmlError;
                message = xmlEx.Message;
            }
            catch (Exception e)                 // DB例外エラー
            {
                l0ServiceContext.Abort();
                resultCode = WebServiceUtil.SystemError;
                message = e.Message;
                Log.Error(e.Message);
            }

            IC9L00305ResponseXmlData resData = l0ServiceContext.IC9L00305Service.CreateResponseXml(resultCode, message, rcvTime);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L00305ResponseXmlData));
                outXml.Serialize(writer, resData);
                WebServiceUtil.OutputEvidencdLog(FUNC_ID, rcvTime, false, writer.ToString());
            }

            Log.Trace("工程別ウォッチ表示選択状態登録 終了");

            return resData;
        }

        /// <summary>
        /// iPhone_ログインAPI
        /// </summary>
        /// <param name="paraXml">RequestXML</param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public AC9L09902ResponseXmlData AC9L09902(string paraXml)
        {
            // ログ
            var watch = Stopwatch.StartNew();
            string methodName = MethodBase.GetCurrentMethod().Name;
            Log.Info($"{methodName} WebService Begin. RequestXML={paraXml}");

            // 初期値
            const string FunctionId = "AC9L09902";
            DateTime rcvTime = DateTime.Now;
            int resultCode = NO_ERROR_CODE;
            string message = NO_ERROR_MESSAGE;

            // サービス初期化
            var l0ServiceContext = new L0ServiceContext(FunctionId);
            var loginService = new LoginService(l0ServiceContext);

            // XMLデータ（リクエスト/レスポンス）
            AC9L09902RequestXmlData xmlData = null;
            AC9L09902ResponseXmlData.RootDetail detail = null;
            AC9L09902ResponseXmlData resData = new AC9L09902ResponseXmlData();

            try
            {
                using (StringReader reader = new StringReader(paraXml))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(AC9L09902RequestXmlData));
                    xmlData = (AC9L09902RequestXmlData)serializer.Deserialize(reader);
                }

                // 認証情報取得
                string loginId = xmlData?.Detail?.UserId;
                string password = "";

                // Request値チェック(ユーザーID)
                if (string.IsNullOrEmpty(loginId))
                {
                    resultCode = FIELD_REQUIRED_ERROR;
                    message = ERROR_USER_NOT_FOUND_MESSAGE;
                    detail = new AC9L09902ResponseXmlData.RootDetail
                    {
                        ResultCode = resultCode,
                        Message = message
                    };
                }
                else
                {
                    // ログイン認証
                    UserInfo userInfo = loginService.Authenticate(loginId, password);

                    if (string.IsNullOrEmpty(userInfo.CdHanbaiten))

                    {
                        // 販売店コードがないユーザーだった場合
                        resultCode = ERROR_NO_HANBAITEN_CODE;
                        message = ERROR_NO_HANBAITEN_MESSAGE;
                        detail = new AC9L09902ResponseXmlData.RootDetail
                        {
                            ResultCode = resultCode,
                            Message = message
                        };
                    }
                    else
                    {
                        // 販売店コードをコンテキストに設定する
                        l0ServiceContext.SetCdHanbaitenFunc(() => userInfo.CdHanbaiten);

                        // 設定値マスタから「蓋フラグ」取得
                        SettingMasterModel FgFuta = l0ServiceContext.SettingMaster.GetSettingMaster(userInfo.CdKaisya, userInfo.CdSyozoTen, L0Constant.TVWL003MConst.L0.CdGmBlock, L0Constant.TVWL003MConst.L0.KbFuta.CdSetting);

                        // クッキー発行
                        var cookies = l0ServiceContext.IphoneCookiesService.SetCookies(loginId);

                        // 成功時
                        resData.Head = new AC9L09902ResponseXmlData.RootHead
                        {
                            ReceivedDate = rcvTime.ToString("yyyy/MM/dd HH:mm:ss"),
                            TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
                        };

                        detail = new AC9L09902ResponseXmlData.RootDetail
                        {
                            ResultCode = resultCode,
                            Message = message,
                            CdKaisya = userInfo.CdKaisya,
                            CdSyain = userInfo.CdSyain,
                            KjSyainMei = userInfo.KjSyainMei,
                            CdSyozoTen = userInfo.CdSyozoTen,
                            CdDealer = userInfo.CdDealer,
                            CdHanbaiten = userInfo.CdHanbaiten,
                            FgFuta = FgFuta.SettingValue,
                            Cookies = cookies,
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                resultCode = EXCEPTION_ERROR;
                detail = new AC9L09902ResponseXmlData.RootDetail
                {
                    ResultCode = resultCode,
                    Message = ex.Message
                };
            }
            finally
            {
                // ResponseXML生成
                resData = loginService.CreateResponseXml(detail, rcvTime);
                Log.Info($"{methodName} WebService End. elapsed:{watch.Elapsed.ToString("s'.'ffff")}");
            }

            return resData;
        }

        /// <summary>
        /// iPhone用画像取得API
        /// </summary>
        /// <param name="para">Request</param>
        /// <returns></returns>
        [WebMethod]
        [ValidateInput(false)]
        public void AC9L09903(string para)
        {
            var methodName = nameof(AC9L09903);
            Log.Info($"{methodName} Begin. Request={para}");

            try
            {
                if (string.IsNullOrWhiteSpace(para))
                {
                    HttpContext.Current.Response.StatusCode = HTTP_STATUS_BAD_REQUEST;
                    return;
                }

                var virtualPath = para;

                // 物理パス作成
                var physicalPath = HttpContext.Current.Server.MapPath(virtualPath);

                if (string.IsNullOrEmpty(physicalPath) || !File.Exists(physicalPath))
                {
                    HttpContext.Current.Response.StatusCode = HTTP_STATUS_NOT_FOUND;
                    return;
                }

                var contentType = GuessContentType(physicalPath);
                var fi = new FileInfo(physicalPath);

                var res = HttpContext.Current.Response;
                res.Clear();
                res.ContentType = contentType;
                res.AddHeader("Content-Disposition", $"inline; filename=\"{Path.GetFileName(physicalPath)}\"");
                res.AddHeader("Content-Length", fi.Length.ToString());

                // キャッシュ
                res.Cache.SetCacheability(HttpCacheability.Private);
                res.Cache.SetMaxAge(TimeSpan.FromHours(6));
                res.Cache.SetLastModified(File.GetLastWriteTimeUtc(physicalPath));

                // バイナリを書き込む
                using (var fs = File.OpenRead(physicalPath))
                {
                    fs.CopyTo(res.OutputStream);
                }

                res.Flush();
                HttpContext.Current.ApplicationInstance.CompleteRequest();

                Log.Info($"{methodName} End. contentType={contentType}, size={fi.Length}");
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                HttpContext.Current.Response.StatusCode = HTTP_STATUS_SERVER_ERROR;
            }
        }
        private string GuessContentType(string path)
        {
            var ext = Path.GetExtension(path)?.ToLowerInvariant();
            switch (ext)
            {
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                case ".png": return "image/png";
                case ".gif": return "image/gif";
                case ".webp": return "image/webp";
                default: return "application/octet-stream";
            }
        }
        #endregion
    }
}