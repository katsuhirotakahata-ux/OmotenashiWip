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
    public class GeneralNotificationService : BaseService<L0ServiceContext, L0DbAccessContext>, IGeneralNotificationService
    {
        public GeneralNotificationService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
            _pushUrl = ConfigurationManager.AppSettings[PUSH_URL];
            _applicationId = ConfigurationManager.AppSettings[APPLICATION_ID];
        }

        private const string PUSH_URL = "PushServiceUrl";

        private const string APPLICATION_ID = "PushServiceApplicationId";

        private string _pushUrl;

        public string _applicationId;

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

            var destList = this.DbContext.GeneralPurposeNotification.GetNotificationDestination(kaisyaCd, tenpoCd, tutiCd);
            foreach (var dest in destList)
            {
                Notify(dest, parameters);
            }

            Log.Info(string.Format("Notify End. elapsed:{0}, count:{1}", watch.Elapsed.ToString("s'.'ffff"), destList.Count));

            return destList.Count;
        }

        private void Notify(NotificationDestinationDTO dest, Dictionary<string, string> parameters)
        {
            string xml = CreateNotificationXml(dest, parameters);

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

        private string CreateNotificationXml(NotificationDestinationDTO dest, Dictionary<string, string> parameters)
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
            xml.AppendFormat("      <APNsPayload>{0}</APNsPayload>\r\n", CreateAPNsPayload(parameters));
            xml.AppendLine("      <IsTransmit />");
            xml.AppendLine("      <Root>server</Root>");
            xml.AppendLine("    </TransferOptions>");
            xml.AppendLine("  </Head>");
            xml.AppendLine("  <Detail>");
            xml.Append(CreateDetail(parameters));
            xml.AppendLine("  </Detail>");
            xml.AppendLine("</CommonCommunication>");

            return xml.ToString();
        }

        private string CreateAPNsPayload(Dictionary<string, string> parameters)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("{\"aps\":{\"content-available\":1}, \"DATAS\":[{");
            bool first = true;
            foreach (var key in parameters.Keys)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    sb.Append(", ");
                }
                sb.AppendFormat("\"{0}\":\"{1}\"", key, parameters[key]);
            }
            sb.Append("}]}");

            return sb.ToString();
        }

        private string CreateDetail(Dictionary<string, string> parameters)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("    <Parameters>");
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
