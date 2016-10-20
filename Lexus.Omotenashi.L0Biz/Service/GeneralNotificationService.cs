using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 汎用通知クラス
    /// </summary>
    public class GeneralNotificationService : BaseService<L0ServiceContext, L0DbAccessContext>, IGeneralNotificationService
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public GeneralNotificationService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
            _pushUrl = ConfigurationManager.AppSettings[PUSH_URL];
            _applicationId = ConfigurationManager.AppSettings[APPLICATION_ID];
        }

        /// <summary>
        /// PushサービスURLの設定ファイルでのキー名
        /// </summary>
        private const string PUSH_URL = "PushServiceUrl";

        /// <summary>
        /// Pushサービスで利用するアプリケーションIDの設定ファイルでのキー名
        /// </summary>
        private const string APPLICATION_ID = "PushServiceApplicationId";

        /// <summary>
        /// 通知する通知IDのキー名
        /// </summary>
        private const string TUTI_KEY = "TUTIID";

        /// <summary>
        /// PushサービスURL
        /// </summary>
        private string _pushUrl;

        /// <summary>
        /// Pushサービスで利用するアプリケーションID
        /// </summary>
        public string _applicationId;

        /// <summary>
        /// Pushサービスで通知します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="parameters">パラメータ</param>
        /// <returns>Pushサービスで通知した件数</returns>
        public int Notify(string kaisyaCd, string tenpoCd, string tutiCd, Dictionary<string, string> parameters = null)
        {
            if (string.IsNullOrEmpty(_pushUrl))
            {
                throw new InvalidOperationException("PushUrl is not set.");
            }
            if (string.IsNullOrEmpty(_applicationId))
            {
                throw new InvalidOperationException("ApplicationId is not set.");
            }

            if (string.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("kaisyaCd");
            }
            if (string.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("tenpoCd");
            }
            if (string.IsNullOrEmpty(tutiCd))
            {
                throw new ArgumentException("tutiCd");
            }

            if (parameters == null)
            {
                parameters = new Dictionary<string, string>();
            }

            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("Notify Begin. kaisyaCd:{0}, tenpoCd:{1}, tutiCd:{2}", kaisyaCd, tenpoCd, tutiCd));

            if (parameters.ContainsKey(TUTI_KEY))
            {
                Log.Error(string.Format("Notify parameters are duplicated. key:{0}, value:{1}", TUTI_KEY, parameters[TUTI_KEY]));
            }

            var destList = this.DbContext.GeneralPurposeNotification.GetNotificationDestination(kaisyaCd, tenpoCd, tutiCd);
            foreach (var dest in destList)
            {
                Notify(dest, tutiCd, parameters);
            }

            Log.Info(string.Format("Notify End. elapsed:{0}, count:{1}", watch.Elapsed.ToString("s'.'ffff"), destList.Count));

            return destList.Count;
        }

        /// <summary>
        /// Pushサービスで通知します。
        /// </summary>
        /// <param name="dest">通知先</param>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="parameters">パラメータ</param>
        private void Notify(NotificationDestinationDTO dest, string tutiCd, Dictionary<string, string> parameters)
        {
            string xml = CreateNotificationXml(dest, tutiCd, parameters);

            StringContent content = new StringContent(xml, Encoding.UTF8, "application/xml");
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));

            Log.Info("Notify Post. UserID:" + dest.CdProgram + "@" + dest.CdKaisya + dest.CdTenpo);

            HttpResponseMessage response = client.PostAsync(_pushUrl, content).Result;
            if (!response.IsSuccessStatusCode)
            {
                Log.Error("PushServer response .. " + response.ToString());
                throw new ApplicationException(response.ToString());
            }
        }

        /// <summary>
        /// 通知XML文を作成します。
        /// </summary>
        /// <param name="dest">通知先</param>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="parameters">パラメータ</param>
        /// <returns>通知XML文</returns>
        private string CreateNotificationXml(NotificationDestinationDTO dest, string tutiCd, Dictionary<string, string> parameters)
        {
            string originId = this.ServiceContext.ProgramId + "@" + dest.CdKaisya + dest.CdTenpo;
            string destId = dest.CdProgram + "@" + dest.CdKaisya + dest.CdTenpo;

            StringBuilder xml = new StringBuilder();
            xml.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\" ?>");
            xml.AppendLine("<CommonCommunication>");
            xml.AppendLine("  <Head>");
            xml.AppendLine("    <Origin>");
            xml.AppendFormat("      <UserID>{0}</UserID>\r\n", originId);
            xml.AppendFormat("      <ApplicationID>{0}</ApplicationID>\r\n", _applicationId);
            xml.AppendLine("    </Origin>");
            xml.AppendLine("    <Destination>");
            xml.AppendFormat("      <UserID>{0}</UserID>\r\n", destId);
            xml.AppendFormat("      <ApplicationID>{0}</ApplicationID>\r\n", _applicationId);
            xml.AppendLine("    </Destination>");
            xml.AppendLine("    <TransferOptions>");
            xml.AppendLine("      <APNsText />");
            xml.AppendFormat("      <APNsPayload>{0}</APNsPayload>\r\n", CreateAPNsPayload(tutiCd, parameters));
            xml.AppendLine("      <IsTransmit />");
            xml.AppendLine("      <Root>server</Root>");
            xml.AppendLine("    </TransferOptions>");
            xml.AppendLine("  </Head>");
            xml.AppendLine("  <Detail>");
            xml.Append(CreateDetail(tutiCd, parameters));
            xml.AppendLine("  </Detail>");
            xml.AppendLine("</CommonCommunication>");

            return xml.ToString();
        }

        /// <summary>
        /// 通知のAPNsPayloadを作成します。
        /// </summary>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="parameters">パラメータ</param>
        /// <returns>通知のAPNsPayload</returns>
        private string CreateAPNsPayload(string tutiCd, Dictionary<string, string> parameters)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("{\"aps\":{\"content-available\":1}, \"DATAS\":[{");
            sb.AppendFormat("\"{0}\":\"{1}\"",　TUTI_KEY, tutiCd);
            foreach (var key in parameters.Keys)
            {
                sb.AppendFormat(", \"{0}\":\"{1}\"", key, parameters[key]);
            }
            sb.Append("}]}");

            return sb.ToString();
        }

        /// <summary>
        /// 通知のDetailを作成します。
        /// </summary>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="parameters">パラメータ</param>
        /// <returns>通知のDetail</returns>
        private string CreateDetail(string tutiCd, Dictionary<string, string> parameters)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("    <Parameters>");
            sb.AppendLine("      <item>");
            sb.AppendFormat("        <key>{0}</key>\r\n", TUTI_KEY);
            sb.AppendFormat("        <value>{0}</value>\r\n", tutiCd);
            sb.AppendLine("      </item>");
            foreach (var key in parameters.Keys)
            {
                sb.AppendLine("      <item>");
                sb.AppendFormat("        <key>{0}</key>\r\n", key);
                sb.AppendFormat("        <value>{0}</value>\r\n", parameters[key]);
                sb.AppendLine("      </item>");
            }
            sb.AppendLine("    </Parameters>");

            return sb.ToString();
        }
    }
}
