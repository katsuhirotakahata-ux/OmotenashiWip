using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Models.Api;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace Lexus.Common
{
    /// <summary>
    /// 外部WebServiceとの通信を制御するクラス
    /// </summary>
    /// <typeparam name="RequestT"></typeparam>
    /// <typeparam name="ResponseT"></typeparam>
    public class WebServiceCaller<RequestT, ResponseT>
    {
        /// <summary>
        /// XMLコンテンツをポストするときのキー名
        /// </summary>
        private const string PARAM_NAME = "paraXml";

        /// <summary>
        /// WebServiceにリクエストを送信し、レスポンスを受け取る
        /// </summary>
        /// <param name="appId">プログラムID</param>
        /// <param name="requestUri">WebServiceのURL</param>
        /// <param name="request">リクエストオブジェクト</param>
        /// <returns>レスポンスオブジェクト</returns>
        public ResponseT Send(string appId, Uri requestUri, RequestT request)
        {
            var content = default(HttpContent);

            var postData = string.Empty;
            using (var writer = new StringWriter())
            {
                var serializer = new XmlSerializer(request.GetType());
                serializer.Serialize(writer, request);
                var xml = writer.ToString();
                content = new FormUrlEncodedContent(new Dictionary<string, string> {
                        {PARAM_NAME, xml},
                    });
            }
            return CallWebService<ResponseT>(appId, requestUri, content);
        }

        /// <summary>
        /// WebServiceを呼び出す
        /// </summary>
        /// <typeparam name="ResponseT">WebServiceに対応したレスポンスオブジェクト</typeparam>
        /// <param name="appId">送信データ</param>
        /// <param name="requestUri">WebServiceのURL</param>
        /// <param name="content">送信データ</param>
        /// <returns></returns>
        private ResponseT CallWebService<ResponseT>(string appId, Uri requestUri, HttpContent content)
        {
            var rcvDate = DateTime.Now;
            Log.Info(string.Format("CallWebService Begin. appId:{0}, requestUri:{1}, rcvDate:{2}, content:{3}", appId, requestUri, rcvDate, content));

            var client = new HttpClient();
            try
            {
                var messageResponse = client.PostAsync(requestUri, content).Result;
                if (!messageResponse.IsSuccessStatusCode)
                {
                    throw new ApplicationException(messageResponse.ToString());
                }
                var resStr = messageResponse.Content.ReadAsStringAsync().Result;
                using (var resReader = new StringReader(resStr))
                {
                    var apiSerializer = new XmlSerializer(typeof(KartelessResponseXmlData));
                    var apiResponse = (KartelessResponseXmlData)apiSerializer.Deserialize(resReader);
                    using (var reader = new StringReader(apiResponse.content))
                    {
                        var xmlSerializer = new XmlSerializer(typeof(ResponseT));
                        var response = (ResponseT)xmlSerializer.Deserialize(reader);
                        Log.Info(string.Format("CallWebService End. appId:{0}, requestUri:{1}, rcvDate:{2}, response:{3}", appId, requestUri, rcvDate, response));
                        return response;

                    }
                }
            }
            catch (AggregateException ae)
            {
                // 非同期処理を同期で動かすので、取得した例外を1つに集約する
                Exception e = ae.Flatten().InnerException;
                // 発生元例外を探す
                while (e is AggregateException || e is HttpRequestException)
                {
                    e = e.InnerException;
                }
                Log.Error(string.Format("CallWebService Err. appId:{0}, requestUri:{1}, rcvDate:{2}", appId, requestUri, rcvDate), e);
                throw e;
            }
        }
    }
}
