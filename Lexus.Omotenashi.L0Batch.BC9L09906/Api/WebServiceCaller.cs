using Lexus.Omotenashi.BC9L09906Common.Util;
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Xml.Serialization;

namespace Lexus.Omotenashi.BC9L09906Api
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
        /// WebServiceを呼び出す
        /// </summary>
        /// <typeparam name="ResponseT">WebServiceに対応したレスポンスオブジェクト</typeparam>
        /// <param name="postData">送信データ</param>
        /// <param name="webServiceUrl">WebServiceのURL</param>
        /// <returns></returns>
        private static ResponseT CallWebService<ResponseT>(string appId, string postData, string webServiceUrl)
        {
            ResponseT response = default(ResponseT);
            string postXml = "paraXml=" + WebUtility.UrlEncode(postData) + "";
            byte[] postDataBytes = Encoding.ASCII.GetBytes(postXml);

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
                req.ContentType = "application/x-www-form-urlencoded;";
                req.ContentLength = postDataBytes.Length;
                using (Stream reqStream = req.GetRequestStream())
                {
                    reqStream.Write(postDataBytes, 0, postDataBytes.Length);
                }

                using (WebResponse res = req.GetResponse())
                using (Stream resStream = res.GetResponseStream())
                using (StreamReader sr = new StreamReader(resStream, new UTF8Encoding(false)))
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
            catch (Exception ex)
            {
                throw ex;
            }

            return response;
        }
    }
}
