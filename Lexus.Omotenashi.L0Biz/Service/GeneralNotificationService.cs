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
using System.Security;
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
        /// 通知する会社コードのキー名
        /// </summary>
        private const string KAISYA_KEY = "KAISYACD";

        /// <summary>
        /// 通知する店舗コードのキー名
        /// </summary>
        private const string TENPO_KEY = "TENPOCD";

        /// <summary>
        /// 通知する通知IDのキー名
        /// </summary>
        private const string TUTI_KEY = "TUTIID";

        /// <summary>
        /// 通知する送信日時のキー名
        /// </summary>
        private const string DATE_KEY = "DATE";

        /// <summary>
        /// 通知する送信日時のフォーマット
        /// </summary>
        private const string DATE_FORMAT = "yyyy/MM/dd HH:mm:ss.fff";

        /// <summary>
        /// PushサービスURL
        /// </summary>
        private string _pushUrl;

        /// <summary>
        /// Pushサービスで利用するアプリケーションID
        /// </summary>
        public string _applicationId;

        //おもてなし-979 p.sandymyat 2019/01/07 add start

        /// <summary>
        /// サブ区分
        /// </summary>
        private string _subKbn = "0";
        
        /// <summary>
        /// Pushサービスで通知します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="subKbn">通知ID</param>
        /// <param name="parameters">パラメータ</param>
        /// <returns>Pushサービスで通知した件数</returns>
        public int Notify(string kaisyaCd, string tenpoCd, string tutiCd, string subKbn, Dictionary<string, string> parameters = null)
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

            //おもてなし-979 サブ区分を取得してNullチェック
            _subKbn = subKbn;
            if (string.IsNullOrEmpty(_subKbn))
            {
                throw new ArgumentException("subKbn");
            }

            if (parameters == null)
            {
                parameters = new Dictionary<string, string>();
            }
                        
            var watch = Stopwatch.StartNew();

            //おもてなし-979 サブ区分含めてログ
            Log.Info(string.Format("Notify Begin. kaisyaCd:{0}, tenpoCd:{1}, tutiCd:{2}", kaisyaCd, tenpoCd, tutiCd, _subKbn));
            //おもてなし-979 サブ区分含めてメソッド実行
            var destList = this.DbContext.GeneralPurposeNotification.GetNotificationDestination(kaisyaCd, tenpoCd, tutiCd, _subKbn);
            foreach (var dest in destList)
            {
                Notify(dest, tutiCd, parameters);
            }

            // 通知履歴保存
            if (destList.Count > 0)
            {
                DateTime transDate = DateTime.Now;
                this.ServiceContext.NotificationHistoryService.CreateNotificationHistory(destList[0].CdKaisya, destList[0].CdTenpo, tutiCd, transDate, CreateDetail(destList[0], tutiCd, parameters, transDate));
            }

            Log.Info(string.Format("Notify End. elapsed:{0}, count:{1}", watch.Elapsed.ToString("s'.'ffff"), destList.Count));

            return destList.Count;
        }
        //おもてなし-979 p.sandymyat 2019/01/07 add end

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

            //おもてなし-979 p.sandymyat 2019/01/07 upd start
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("Notify Begin. kaisyaCd:{0}, tenpoCd:{1}, tutiCd:{2}", kaisyaCd, tenpoCd, tutiCd, _subKbn));

            var destList = this.DbContext.GeneralPurposeNotification.GetNotificationDestination(kaisyaCd, tenpoCd, tutiCd, _subKbn);
            //おもてなし-979 p.sandymyat 2019/01/07 upd end
            foreach (var dest in destList)
            {
                Notify(dest, tutiCd, parameters);
            }

            // 通知履歴保存
            if (destList.Count > 0)
            {
                DateTime transDate = DateTime.Now;
                this.ServiceContext.NotificationHistoryService.CreateNotificationHistory(destList[0].CdKaisya, destList[0].CdTenpo, tutiCd, transDate, CreateDetail(destList[0], tutiCd, parameters, transDate));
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
            DateTime transDate = DateTime.Now;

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
            xml.AppendFormat("      <APNsPayload>{0}</APNsPayload>\r\n", CreateAPNsPayload(dest, tutiCd, parameters, transDate));
            xml.AppendLine("      <IsTransmit />");
            xml.AppendLine("      <Root>server</Root>");
            xml.AppendLine("    </TransferOptions>");
            xml.AppendLine("  </Head>");
            xml.AppendLine("  <Detail>");
            xml.Append(CreateDetail(dest, tutiCd, parameters, transDate));
            xml.AppendLine("  </Detail>");
            xml.AppendLine("</CommonCommunication>");

            return xml.ToString();
        }

        /// <summary>
        /// 通知のAPNsPayloadを作成します。
        /// </summary>
        /// <param name="dest">通知先</param>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="parameters">パラメータ</param>
        /// <param name="transDate">送信日時</param>
        /// <returns>通知のAPNsPayload</returns>
        private string CreateAPNsPayload(NotificationDestinationDTO dest, string tutiCd, Dictionary<string, string> parameters, DateTime transDate)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("{\"aps\":{\"content-available\":1}, \"HEADERS\":[{");
            sb.AppendFormat("\"{0}\":\"{1}\"", KAISYA_KEY, dest.CdKaisya);
            sb.AppendFormat(", \"{0}\":\"{1}\"", TENPO_KEY, dest.CdTenpo);
            sb.AppendFormat(", \"{0}\":\"{1}\"", TUTI_KEY, tutiCd);
            sb.AppendFormat(", \"{0}\":\"{1}\"", DATE_KEY, transDate.ToString(DATE_FORMAT));
            sb.Append("}], \"DATAS\":[{");
            sb.Append(string.Join(", ", parameters.Keys.Select(key =>
                string.Format("\"{0}\":\"{1}\"",
                SecurityElement.Escape(key),
                SecurityElement.Escape(parameters[key])))));
            sb.Append("}]}");

            return sb.ToString();
        }

        /// <summary>
        /// 通知のDetailを作成します。
        /// </summary>
        /// <param name="dest">通知先</param>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="parameters">パラメータ</param>
        /// <param name="transDate">送信日時</param>
        /// <returns>通知のDetail</returns>
        private string CreateDetail(NotificationDestinationDTO dest, string tutiCd, Dictionary<string, string> parameters, DateTime transDate)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("    <Request>");
            sb.AppendLine("      <Destination>");
            sb.AppendFormat("        <KaisyaCD>{0}</KaisyaCD>\r\n", dest.CdKaisya);
            sb.AppendFormat("        <TenpoCD>{0}</TenpoCD>\r\n", dest.CdTenpo);
            sb.AppendFormat("        <TutiID>{0}</TutiID>\r\n", tutiCd);
            sb.AppendFormat("        <TransmissionDate>{0}</TransmissionDate>\r\n", transDate.ToString(DATE_FORMAT));
            sb.AppendLine("      </Destination>");
            sb.AppendLine("      <Parameters>");
            foreach (var key in parameters.Keys)
            {
                sb.AppendLine("        <item>");
                sb.AppendFormat("          <key>{0}</key>\r\n", SecurityElement.Escape(key));
                sb.AppendFormat("          <value>{0}</value>\r\n", SecurityElement.Escape(parameters[key]));
                sb.AppendLine("        </item>");
            }
            sb.AppendLine("      </Parameters>");
            sb.AppendLine("    </Request>");

            return sb.ToString();
        }
    }
}
