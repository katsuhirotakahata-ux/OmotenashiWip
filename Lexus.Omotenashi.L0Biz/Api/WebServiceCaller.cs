using Lexus.Omotenashi.L0Biz.Util;
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Xml.Serialization;

namespace Lexus.Omotenashi.L0Biz.Api
{
    /// <summary>
    /// 外部WebServiceとの通信を制御するクラス
    /// </summary>
    /// <typeparam name="RequestT"></typeparam>
    /// <typeparam name="ResponseT"></typeparam>
    public class WebServiceCaller<RequestT, ResponseT>
    {
        /// <summary>
        /// StringWriter
        /// </summary>
        private sealed class Utf8StringWriter : StringWriter
        {
            public override Encoding Encoding { get { return Encoding.UTF8; } }
        }

        /// <summary>
        /// WebServiceにリクエストを送信し、レスポンスを受け取る
        /// </summary>
        /// <param name="appId">プログラムID</param>
        /// <param name="url">WebServiceのURL</param>
        /// <param name="request">リクエストオブジェクト</param>
        /// <returns>レスポンスオブジェクト</returns>
        public ResponseT Send(string appId, string url, RequestT request)
        {
            string xmlString = string.Empty;

            using (Utf8StringWriter writer = new Utf8StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(request.GetType());
                outXml.Serialize(writer, request);
                xmlString = writer.ToString();
            }
            return CallWebService<ResponseT>(appId, xmlString, url);
        }

        /// <summary>
        /// WebServiceにリクエストを送信し、レスポンスを受け取る
        /// </summary>
        /// <param name="appId">プログラムID</param>
        /// <param name="url">WebServiceのURL</param>
        /// <param name="request">リクエストオブジェクト</param>
        /// <param name="postParamName">ポストパラメータの名称</param>
        /// <param name="addXmlns">名前空間の付加有無</param>
        /// <returns>レスポンスオブジェクト</returns>
        public ResponseT Send(string appId, string url, RequestT request, string postParamName, bool addXmlns = true)
        {
            string xmlString = string.Empty;

            using (Utf8StringWriter writer = new Utf8StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(request.GetType());
                if (addXmlns)
                {
                    outXml.Serialize(writer, request);
                }
                else
                {
                    XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                    ns.Add(String.Empty, String.Empty);
                    outXml.Serialize(writer, request, ns);
                }
                xmlString = writer.ToString();
            }
            return CallWebService<ResponseT>(appId, xmlString, url, postParamName);
        }

        /// <summary>
        /// WebServiceを呼び出す
        /// </summary>
        /// <typeparam name="ResponseT">WebServiceに対応したレスポンスオブジェクト</typeparam>
        /// <param name="postData">送信データ</param>
        /// <param name="webServiceUrl">WebServiceのURL</param>
        /// <param name="postParamName"></param>
        /// <returns></returns>
        private static ResponseT CallWebService<ResponseT>(string appId, string postData, string webServiceUrl, string postParamName = "paraXml")
        {
            ResponseT response = default(ResponseT);
            string keyword = string.Empty;
            string contentType = "application/x-www-form-urlencoded;";

            string postXml = "";

            if (!string.IsNullOrEmpty(postParamName))
            {
                keyword = postParamName + "=";
                postXml = WebUtility.UrlEncode(postData);
            }
            else
            {
                contentType = "text/xml";
                postXml = postData;
            }
            postXml = keyword + postXml + "";

            Encoding enc = new UTF8Encoding(false);

            byte[] postDataBytes;

            // 既存処理への影響を抑えるため
            // postParamNameがない場合のみ処理を変える
            if (!string.IsNullOrEmpty(postParamName))
            {
                postDataBytes = Encoding.ASCII.GetBytes(postXml);
            }
            else
            {
                postDataBytes = enc.GetBytes(postXml);
            }


            try
            {
                string path = new Uri(webServiceUrl).ToString();
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(new Uri(path));

                DateTime rcvDate = DateTime.Now;

                StringBuilder sb = new StringBuilder();
                sb.AppendLine(webServiceUrl);
                sb.AppendLine("-------------------------------------------------------------------------");
                sb.AppendLine(postXml);
                sb.AppendLine("-------------------------------------------------------------------------");
                sb.AppendLine(postData);

                WebServiceUtil.OutputEvidencdLog(appId, rcvDate, true, sb.ToString());

                req.Method = "POST";
                req.ContentType = contentType;
                req.ContentLength = postDataBytes.Length;
                using (Stream reqStream = req.GetRequestStream())
                {
                    reqStream.Write(postDataBytes, 0, postDataBytes.Length);
                }

                using (WebResponse res = req.GetResponse())
                using (Stream resStream = res.GetResponseStream())
                using (StreamReader sr = new StreamReader(resStream, enc))
                {
                    string stringResponse = sr.ReadToEnd();

                    WebServiceUtil.OutputEvidencdLog(appId, rcvDate, false, stringResponse);

                    using (StringReader stringReader = new StringReader(stringResponse))
                    {
                        XmlSerializer serializer = new XmlSerializer(typeof(ResponseT));
                        response = (ResponseT)serializer.Deserialize(stringReader);
                    }
                }
            }
            catch (Exception e)
            {
                throw;
            }

            return response;
        }
    }
}
