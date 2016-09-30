//━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
//PushUtility.cs
//─────────────────────────────────────
//機能： Push共通
//補足： 
//作成： 2015/08/19 TMEJ y.nakamura
//更新： 
//─────────────────────────────────────


using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Net;
using System.IO;
using System.Xml.Linq;
using System.Globalization;
using System.Text;
using System.Web;

using System.Diagnostics;
using System.Security;
using System.Threading;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// Push送信処理を行う共通クラス.
    /// </summary>
    public class PushUtility
    {

        #region 非公開定数

        /// <summary>
        /// 接続先Pushサーバーアドレス取得不可時のログメッセージ
        /// </summary>
        private const string LOG_MESSAGE_CONECT_WEBSERVICE_NOTHING = "ConnectWebService Is Nothing";

        /// <summary>
        /// 接続先Pushサーバーアドレス
        /// </summary>
        private const string PUSH_SERVER_ADDRESS_IP = "PaperlessServer.IP";
        private const string PUSH_SERVER_ADDRESS_PORT = "PaperlessServer.Port.Push";
        private const string WEB_SERVICE_SERVICE_PORT = "PaperlessServer.Port.Paperless";

        /// <summary>
        /// Push送信パス
        /// </summary>
        private const string PUSH_SEND_PATH = "http://{0}/Push/MessageSend.aspx";
        private const string PUSH_SEND_PATH2 = "http://{0}/A0/01/Services/IC9A09901.asmx/NoticeRegistration";

        /// <summary>							
        /// 送信先Webサーバ同時接続最大数(各スレッド起動前に設定する)							
        /// </summary>							
        private int maxConnect = ServicePointManager.DefaultConnectionLimit;


        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public PushUtility()
        {

        }
        #endregion

        #region 公開メソッド

        /// <summary>
        /// Push送信処理を行う.
        /// </summary>
        /// <param name="dlrCd">販売店コード</param>
        /// <param name="pushSendData">Push送信情報</param>
        public void SendPush(string pushSendData,int pat)
        {
            try
            {
                // WebConfigより、接続先Pushサーバアドレスを取得する。
                string pushServerIp = ConfigurationManager.AppSettings[PUSH_SERVER_ADDRESS_IP];
                string pushServerPort = ConfigurationManager.AppSettings[PUSH_SERVER_ADDRESS_PORT];
                string webServicePort = ConfigurationManager.AppSettings[WEB_SERVICE_SERVICE_PORT];

                // 取得できない場合は以降の処理は行わない
                if (string.IsNullOrEmpty(pushServerIp) || string.IsNullOrEmpty(pushServerPort)
                    || string.IsNullOrEmpty(webServicePort))
                {
                    // 情報をログへ出力
                    Log.Info(LOG_MESSAGE_CONECT_WEBSERVICE_NOTHING);
                    return;
                }

                

                // 入力データを元に、Push送信用XMLを作成する。
                //string pushXml = CreatePushXml(pushSendData);

                // Push送信を行う。
                // 「&」付きのXMLを送信するとIISでエラーと判断されてしまうため、URLエンコードしない設定で呼び出す
                if (pat == 1)
                {
                    string address = pushServerIp + ":" + webServicePort;
                    CallWebServiceSite(string.Format(CultureInfo.InvariantCulture, PUSH_SEND_PATH2, address), pushSendData);
                }
                else {
                    string address = pushServerIp + ":" + pushServerPort;
                    SendRequest(
                        new Uri(string.Format(CultureInfo.InvariantCulture, PUSH_SEND_PATH, address))
                        , pushSendData, false);
                }

            }
            catch (UriFormatException)
            {
                // Uriが不正で接続先Pushサーバアドレスを取得できない場合も、処理を行わない。
                Log.Info(LOG_MESSAGE_CONECT_WEBSERVICE_NOTHING);
            }
        }

        #endregion

        #region 非公開メソッド

        /// <summary>
        /// リクエストの送信
        /// </summary>
        /// <param name="webServiceUrl">送信先WebServiceUrl</param>
        /// <param name="requestParameter">送信パラメータ</param>
        /// <param name="isUrlencoded">URLエンコードするか否か</param>
        /// <returns>Response情報</returns>
        private HttpWebResponse SendRequest(Uri webServiceUrl, string requestParameter, bool isUrlencoded = true)
        {
            try
            {
                // 送信パラメータ出力
                //AppUtil.TraceInformation("requestParameter={0}", requestParameter);
                Log.Info("requestParameter=" + requestParameter);

                return this.SendRequestPrivate(webServiceUrl, requestParameter, isUrlencoded);
            }
            catch (WebException wex)
            {
                // エラー情報をログへ出力
                Log.Error("Status=" + wex.Status + ": "+ wex);
                return null;
            }
            catch (Exception ex)
            {
                //AppUtil.LogSystemError(ex);
                Log.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// リクエストの送信
        /// </summary>
        /// <param name="webServiceUrl">送信先WebServiceUrl</param>
        /// <param name="requestParameter">送信パラメータ</param>
        /// <param name="isUrlencoded">URLエンコードするか否か</param>
        /// <returns>Response情報</returns>
        protected virtual HttpWebResponse SendRequestPrivate(Uri webServiceUrl, string requestParameter, bool isUrlencoded = true)
        {
            byte[] parameterBytes = Encoding.UTF8.GetBytes(requestParameter);

            // リクエストの作成
            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(webServiceUrl);
            request.Method = "POST";

            if (isUrlencoded)
            {
                request.ContentType = "application/x-www-form-urlencoded";
            }

            request.ContentLength = parameterBytes.Length;

            // ポスト・データの書き込み
            Stream requestStream = request.GetRequestStream();
            requestStream.Write(parameterBytes, 0, parameterBytes.Length);
            requestStream.Close();

            // レスポンスを取得し、送信結果をログへ出力
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Log.Info("Status=" + response.StatusCode + ",Message=" + response.StatusDescription);

            // responseを返却
            return response;
        }
 
        /// <summary>
        /// WebServiceのサイトを呼び出す
        /// </summary>
        /// <returns>返却XML</returns>
        /// <remarks></remarks>
        private string CallWebServiceSite(string WebServiceUrl, string xmlParm)
        {
            string xmldata = HttpUtility.UrlEncode(xmlParm);
            string postData = "xsData=" + xmldata;

            Log.Info("requestParameter=" + xmlParm);

            string returnString = null;

            //文字コードを指定する
            System.Text.Encoding enc = Encoding.GetEncoding("UTF-8");

            //POST送信するデータ
            byte[] postDataBytes = Encoding.ASCII.GetBytes(postData);


            try
            {
                string path = new Uri(WebServiceUrl).ToString();
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(new Uri(path));

                //メソッドをPOSTに設定
                req.Method = "POST";

                //ContentTypeの設定
                req.ContentType = "application/x-www-form-urlencoded;";

                //POST送信するデータの長さを設定
                req.ContentLength = postDataBytes.Length;

                //データをPOST送信するためのStream取得
                Stream reqStream = req.GetRequestStream();

                //送信するデータを書き込む
                reqStream.Write(postDataBytes, 0, postDataBytes.Length);

                reqStream.Close();

                //サーバーからの応答を受信するためのWebResponseを取得
                WebResponse res = req.GetResponse();
                //応答データを受信するためのStreamを取得
                Stream resStream = res.GetResponseStream();
                //受信
                StreamReader sr = new StreamReader(resStream, enc);

                //返却文字列を取得
                returnString = sr.ReadToEnd();

                //閉じる
                sr.Close();


            }
            catch (WebException ex)
            {
                throw new ApplicationException("test");

            }

            return returnString;

        }


    }


        #endregion


    }

