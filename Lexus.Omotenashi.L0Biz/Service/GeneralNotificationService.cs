using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util.Kana;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Newtonsoft.Json;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 汎用通知クラス
    /// </summary>
    public class GeneralNotificationService : BaseService<L0ServiceContext, L0DbAccessContext>, IGeneralNotificationService
    {
        /// <summary>
        /// HTTPクライアント
        /// </summary>
        private static HttpClient Client { get; } = new HttpClient();

        /// <summary>
        /// static初期化
        /// </summary>
        static GeneralNotificationService()
        {
            Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));
        }

        /// <summary>
        /// 通知コード
        /// </summary>
        private enum TutiCds
        {

            /// <summary>
            /// APNs/WebSoketの疎通確認成功（iOSアプリでの通知種別：LineConfirm）
            /// </summary>
            //LineConfirm = 1000,

            /// <summary>
            /// ネットリクスト通知（iOSアプリでの通知種別：NetRequest）
            /// </summary>
            //NetRequest = 1001,

            /// <summary>
            /// ＳＮＳ通知（iOSアプリでの通知種別：SNS）
            /// </summary>
            //SNS = 1002,

            /// <summary>
            /// お出迎え通知（iOSアプリでの通知種別：WelcomeHidden）（IC9L20201:お出迎え指示リスト取得から通知履歴テーブル経由で参照）
            /// </summary>
            WelcomeHidden = 2040,

            /// <summary>
            /// お出迎え通知（iOSアプリでの通知種別：WelcomeDelete）（IC9L20201:お出迎え指示リスト取得から通知履歴テーブル経由で参照）
            /// </summary>
            WelcomeDelete1 = 2080,

            /// <summary>
            /// お出迎え通知（iOSアプリでの通知種別：WelcomeInsert）（IC9L20201:お出迎え指示リスト取得から通知履歴テーブル経由で参照）（APNs通知対象）
            /// </summary>
            WelcomeInsert = 2090,

            /// <summary>
            /// お出迎え通知（iOSアプリでの通知種別：WelcomeInsert）
            /// </summary>
            WelcomeInsert2 = 2091,

            /// <summary>
            /// お出迎え通知（iOSアプリでの通知種別：WelcomeDelete）（IC9L20201:お出迎え指示リスト取得から通知履歴テーブル経由で参照）
            /// </summary>
            WelcomeDelete2 = 2120,

            /// <summary>
            /// お出迎え通知（iOSアプリでの通知種別：WelcomeUpdate）（IC9L20201:お出迎え指示リスト取得から通知履歴テーブル経由で参照）
            /// </summary>
            WelcomeUpdate = 2200,

            /// <summary>
            /// お見送り通知（iOSアプリでの通知種別：SendOffInsert）（IC9L30804:お見送り指示リスト取得から通知履歴テーブル経由で参照）（APNs通知対象）
            /// </summary>
            SendOffInsert = 3200,

            /// <summary>
            /// お見送り通知（iOSアプリでの通知種別：SendOffDelete）（IC9L30804:お見送り指示リスト取得から通知履歴テーブル経由で参照）
            /// </summary>
            SendOffDelete = 3210,

            /// <summary>
            /// お見送り通知（iOSアプリでの通知種別：SendOffDelete）（IC9L30804:お見送り指示リスト取得から通知履歴テーブル経由で参照）
            /// </summary>
            SendOffComplete = 3220,

            /// <summary>
            /// お見送り通知（iOSアプリでの通知種別：SendOffUpdate）（IC9L30804:お見送り指示リスト取得から通知履歴テーブル経由で参照）
            /// </summary>
            SendOffUpdate1 = 3230,

            /// <summary>
            /// お見送り通知（iOSアプリでの通知種別：SendOffUpdate）（IC9L30804:お見送り指示リスト取得から通知履歴テーブル経由で参照）
            /// </summary>
            SendOffUpdate2 = 3240,

            /// <summary>
            /// 店内移動通知（iOSアプリでの通知種別：CustomerUpdate）（APNs通知対象）
            /// </summary>
            CustomerUpdate = 4260,

            /// <summary>
            /// 作業通知（iOSアプリでの通知種別：WorkInsert）（IC9L30807:作業通知指示リスト取得から通知履歴テーブル経由で参照）（APNs通知対象）
            /// </summary>
            WorkInsert = 4310,

            /// <summary>
            /// 作業通知（iOSアプリでの通知種別：WorkDelete）（IC9L30807:作業通知指示リスト取得から通知履歴テーブル経由で参照）
            /// </summary>
            WorkDelete = 4330,

            /// <summary>
            /// 作業完了前通知（iOSアプリでの通知種別：BeforeCompleteNotify）（IC9L30807:作業通知指示リスト取得から通知履歴テーブル経由で参照）（APNs通知対象）
            /// </summary>
            BeforeCompleteNotify = 4410,

            /// <summary>
            /// スタッフ呼び出し通知（iOSアプリでの通知種別：CallStaff）
            /// </summary>
            //CallStaff = 9010,

            /// <summary>
            /// ワーニング通知（iOSアプリでの通知種別：eCareWarning）
            /// </summary>
            //eCareWarning = 9020,
        }

        /// <summary>
        /// APNs通知タイプ
        /// </summary>
        private enum PushAPNsNotificationTypes
        {
            /// <summary>
            /// なし
            /// </summary>
            None = -1,

            /// <summary>
            /// お出迎え通知
            /// </summary>
            WelcomeInsert = 0,

            /// <summary>
            /// お出迎え通知
            /// </summary>
            //WelcomeUpdate = 1,

            /// <summary>
            /// お出迎え通知
            /// </summary>
            //WelcomeHidden = 2,

            /// <summary>
            /// お出迎え通知
            /// </summary>
            //WelcomeDelete = 3,

            /// <summary>
            /// お見送り通知
            /// </summary>
            SendOffInsert = 4,

            /// <summary>
            /// お見送り通知
            /// </summary>
            //SendOffUpdate = 5,

            /// <summary>
            /// お見送り通知
            /// </summary>
            //SendOffDelete = 6,

            /// <summary>
            /// 店内移動通知
            /// </summary>
            CustomerUpdate = 7,

            /// <summary>
            /// 作業通知
            /// </summary>
            WorkInsert = 8,

            /// <summary>
            /// 作業通知
            /// </summary>
            //WorkDelete = 9,

            /// <summary>
            /// APNs/WebSoketの疎通確認成功
            /// </summary>
            //LineConfirm = 10,

            /// <summary>
            /// ＳＮＳ通知
            /// </summary>
            //SNS = 11,

            /// <summary>
            /// ネットリクスト通知
            /// </summary>
            //NetRequest = 12,

            /// <summary>
            /// スタッフ呼び出し通知
            /// </summary>
            //CallStaff = 13,

            /// <summary>
            /// ワーニング通知
            /// </summary>
            //eCareWarning = 14,

            /// <summary>
            /// 作業完了前通知
            /// </summary>
            BeforeCompleteNotify = 15,
        }

        /// <summary>
        /// 作業通知コード
        /// </summary>
        private enum WorkNoticeCodes
        {
            /// <summary>
            /// 作業完了
            /// </summary>
            Complete = 1,

            /// <summary>
            /// 作業遅延
            /// </summary>
            Delayed = 2,

            /// <summary>
            /// 再呈茶
            /// </summary>
            PresentingTea = 3,

            /// <summary>
            /// 作業完了前
            /// </summary>
            BeforeComplete = 4
        }

        /// <summary>
        /// インカム用通知コード
        /// </summary>
        private enum IncomNotification
        {
            /// <summary>
            /// お出迎え
            /// </summary>
            WelcomeInsert = 1,

            /// <summary>
            /// 店内移動
            /// </summary>
            CustomerUpdate = 2,

            /// <summary>
            /// 作業完了前
            /// </summary>
            BeforeCompleteNotify = 3,

            /// <summary>
            /// 作業遅延
            /// </summary>
            Delayed = 4,

            /// <summary>
            /// 作業完了
            /// </summary>
            Complete = 5,

            /// <summary>
            /// 再呈茶
            /// </summary>
            PresentingTea = 6,

            /// <summary>
            /// お見送り
            /// </summary>
            SendOffInsert = 7,

        }

        /// <summary>
        /// 受付ステータス
        /// </summary>
        private enum WelcomeNew
        {
            /// <summary>
            /// チップ選択可能
            /// </summary>
            Selectable = 0,

            /// <summary>
            /// チップ選択不可能
            /// </summary>
            Unselectable = 1,
        }

        /// <summary>
        /// お見送りステータス
        /// </summary>
        private enum SendOffStatus
        {
            /// <summary>
            /// 生成
            /// </summary>
            Create = 0,

            /// <summary>
            /// 更新
            /// </summary>
            Update = 1,

            /// <summary>
            /// キャンセル
            /// </summary>
            Cancel = 2,

            /// <summary>
            /// 削除
            /// </summary>
            Delete = 3
        }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        private static class VISIT_PURPOSE_CODE
        {
            /// <summary>
            /// SMBサービス
            /// </summary>
            public const string SmbService = "10";

            /// <summary>
            /// 洗車
            /// </summary>
            public const string Wash = "20";

            /// <summary>
            /// サービス飛込
            /// </summary>
            public const string InterruptService = "40";
        }

        /// <summary>
        /// 受付時待ち外出区分
        /// </summary>
        private static class KB_UMATIGAISYUTU
        {
            /// <summary>
            /// 待ち
            /// </summary>
            public const string Wait = "1";

            /// <summary>
            /// 外出
            /// </summary>
            public const string GoOut = "2";
        }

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

        //おもてなし-979 p.sandymyat 2019/01/07 add start
        /// <summary>
        /// 作業通知区分
        /// </summary>
        private const string TSUCHI_KBN_4310 = "4310";

        /// <summary>
        /// 通知する作業報告区分のキー名
        /// </summary>
        private const string OTAIKBN_KEY = "OTAIKBN";
        //おもてなし-979 p.sandymyat 2019/01/07 add end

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
        //おもてなし-979 p.sandymyat 2019/01/07 add end

        /// <summary>
        /// LTCフラグ ON
        /// </summary>
        private const string LTC_FLG_ON = "1";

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

            return OriginalNotify(kaisyaCd, tenpoCd, tutiCd, AdditionalDataAcquisition(kaisyaCd, tenpoCd, tutiCd, parameters));
        }

        /// <summary>
        /// 追加データの取得を行います。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCdString">通知ID</param>
        /// <param name="originalParameters">パラメータ</param>
        /// <returns>追加したパラメータ</returns>
        private Dictionary<string, string> AdditionalDataAcquisition(string kaisyaCd, string tenpoCd, string tutiCdString, Dictionary<string, string> originalParameters)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>(originalParameters);

            if (!(Enum.TryParse(tutiCdString, out TutiCds tutiCd) && Enum.IsDefined(typeof(TutiCds), tutiCd)))
            {
                return parameters;
            }

            switch (tutiCd)
            {
                case TutiCds.WelcomeInsert:
                case TutiCds.SendOffInsert:
                    // LTCフラグ・重要メモともに呼び元で取得済み
                    break;
                case TutiCds.WorkInsert:
                case TutiCds.CustomerUpdate:
                case TutiCds.BeforeCompleteNotify:
                    // LTCフラグを呼び元で取得済み、重要メモは利用しないため追加不要
                    break;
                case TutiCds.WelcomeDelete1:
                case TutiCds.WelcomeDelete2:
                case TutiCds.SendOffDelete:
                case TutiCds.SendOffComplete:
                case TutiCds.WorkDelete:
                    // iOS側のソースから削除系の通知のためLTCフラグ・重要メモともに追加不要
                    break;
                case TutiCds.WelcomeHidden:
                case TutiCds.WelcomeUpdate:
                    // 呼び元の現行の引き渡しパラメータからLTCフラグ・重要メモともに追加不要
                    break;
                case TutiCds.WelcomeInsert2:
                case TutiCds.SendOffUpdate1:
                case TutiCds.SendOffUpdate2:
                    // 呼び元が存在しない
                    break;
                default:
                    break;
            }

            return parameters;
        }

        /// <summary>
        /// Pushサービスで通知します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="parameters">パラメータ</param>
        /// <returns>Pushサービスで通知した件数</returns>
        private int OriginalNotify(string kaisyaCd, string tenpoCd, string tutiCd, Dictionary<string, string> parameters)
        {
            //おもてなし-979 p.sandymyat 2019/01/07 upd start

            if (tutiCd == TSUCHI_KBN_4310 && parameters.ContainsKey(OTAIKBN_KEY))
            {
                _subKbn = (string)parameters[OTAIKBN_KEY];
            }
            else
            {
                _subKbn = "0";
            }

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

            // APNs通知
            NotifyAPNs(kaisyaCd, tenpoCd, tutiCd, parameters);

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

            Log.Info("Notify Post. UserID:" + dest.CdProgram + "@" + this.ServiceContext.HanbaitenCd + dest.CdKaisya + dest.CdTenpo);
            try
            {
                PushServerPostAsync(_pushUrl, xml).Wait();
            }
            catch (AggregateException ae)
            {
                foreach (var inner in ae.InnerExceptions)
                {
                    Log.Error("Inner exception: " + inner.GetType().Name + ": " + inner.Message);
                    Log.Error("Stack trace: " + inner.StackTrace);
                }
            }
            catch (Exception ex)
            {
                Log.Error("Unhandled Exception: " + ex.Message);
                Log.Error("StackTrace: " + ex.StackTrace);
            }

        }


        /// <summary>
        /// プッシュサーバーに非同期POSTします。
        /// </summary>
        /// <returns></returns>
        /// <param name="pushUrl">プッシュURL</param>
        /// <param name="xml">XML</param>
        /// <returns>タスク</returns>
        /// <exception cref="ApplicationException"></exception>
        private async Task PushServerPostAsync(string pushUrl, string xml)
        {

            StringContent content = new StringContent(xml, Encoding.UTF8, "application/xml");
            HttpResponseMessage response = await Client.PostAsync(pushUrl, content).ConfigureAwait(false);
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
            string originId = this.ServiceContext.ProgramId + "@" + this.ServiceContext.HanbaitenCd + dest.CdKaisya + dest.CdTenpo;
            string destId = dest.CdProgram + "@" + this.ServiceContext.HanbaitenCd + dest.CdKaisya + dest.CdTenpo;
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
            xml.AppendFormat("      <APNsPayload>{0}</APNsPayload>\r\n", CreateAPNsPayload(dest.CdKaisya, dest.CdTenpo, tutiCd, parameters));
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
        /// Pushサービスで通知します。 ※STEP1向け　STEP1では店内移動通知は通知しない
        /// </summary>
        /// <param name="dest">通知先</param>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="parameters">パラメータ</param>
        private string CreateAPNsPayload(string kaisyaCd, string tenpoCd, string tutiCd, Dictionary<string, string> parameters)
        {
            if (parameters == null)
            {
                return "";
            }

            PushAPNsNotificationTypes pushAPNsNotificationType = ConvertPushAPNsNotificationType(tutiCd, parameters);
            switch (pushAPNsNotificationType)
            {
                case PushAPNsNotificationTypes.None:
                case PushAPNsNotificationTypes.CustomerUpdate:
                    return "";
            }

            return CreateAPNsPayload(pushAPNsNotificationType, CreateAPNsPushParameters(kaisyaCd, tenpoCd, pushAPNsNotificationType, parameters), kaisyaCd, tenpoCd) ?? "";
        }

        /// <summary>
        /// Pushサービスで通知します。※STEP2向け
        /// </summary>
        /// <param name="dest">通知先</param>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="parameters">パラメータ</param>
        private void NotifyAPNs(string kaisyaCd, string tenpoCd, string tutiCd, Dictionary<string, string> parameters)
        {
            if (parameters == null)
            {
                return;
            }

            PushAPNsNotificationTypes pushAPNsNotificationType = ConvertPushAPNsNotificationType(tutiCd, parameters);
            if (pushAPNsNotificationType == PushAPNsNotificationTypes.None)
            {
                return;
            }

            List<PushAPNsUserDTO> pushAPNsTagetUserList = GetPushAPNsTargetUserList(kaisyaCd, tenpoCd, pushAPNsNotificationType, parameters);

            Log.Info(string.Format("NotifyAPNs Begin. kaisyaCd:{0}, tenpoCd:{1}, tutiCd:{2}, tagetUserList:[{3}]", kaisyaCd, tenpoCd, tutiCd, string.Join(",", pushAPNsTagetUserList.Select(x => x.CdSyain))));

            // APNs通知対象ユーザが0件でも、Watch設定にかかわらずインカム通知を行うため
            // ここでreturnせず、APNs送信処理のみをスキップする
            if (pushAPNsTagetUserList.Count > 0)
            {
                string apnsPayload = CreateAPNsPayload(pushAPNsNotificationType, CreateAPNsPushParameters(kaisyaCd, tenpoCd, pushAPNsNotificationType, parameters), kaisyaCd, tenpoCd);
                if (apnsPayload != null)
                {
                    string originId = ServiceContext.ProgramId + "@" + this.ServiceContext.HanbaitenCd + kaisyaCd + tenpoCd;
                    foreach (PushAPNsUserDTO targetUser in pushAPNsTagetUserList)
                    {
                        string destId = targetUser.CdSyain + "@" + this.ServiceContext.HanbaitenCd + kaisyaCd + tenpoCd;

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
                        xml.AppendFormat("      <APNsPayload>{0}</APNsPayload>\r\n", apnsPayload);
                        xml.AppendLine("      <IsTransmit>false</IsTransmit>");
                        xml.AppendLine("      <Root>server</Root>");
                        xml.AppendLine("    </TransferOptions>");
                        xml.AppendLine("  </Head>");
                        xml.AppendLine("  <Detail>");
                        xml.AppendLine("  </Detail>");
                        xml.AppendLine("</CommonCommunication>");

                        Log.Info("Notify APNs Post. UserID:" + destId);
                        PushServerPostAsync(_pushUrl, xml.ToString()).Wait();
                    }
                }
            }

            // 設定値マスタからインカム通知設定区分を取得
            var settingData = ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, L0Constant.TVWL003MConst.L0.CdGmBlock, L0Constant.TVWL003MConst.L0.IncomeSetKbn.CdSetting);

            // nullチェックまたはインカムが蓋閉めの場合
            if (settingData == null)
            {
                return;
            }

            // 蓋閉めの場合インカム通知を行わない
            if (settingData.SettingValue == "0")
            {
                return;
            }
            // インカム通知のパラメータ作成
            var incomParameter = GetIncomParameter(kaisyaCd, tenpoCd, tutiCd, parameters);

            if (!string.IsNullOrEmpty(incomParameter))
            {
                Log.Info("Notify Incom Post");

                try
                {
                    // インカム通知
                    IncomeNotificationPostAsync(kaisyaCd, tenpoCd, incomParameter, tutiCd).Wait();
                    Log.Info("Notify Income End");
                }
                catch (AggregateException ae)
                {
                    foreach (var inner in ae.InnerExceptions)
                    {
                        Log.Error("Inner exception: " + inner.GetType().Name + ": " + inner.Message);
                        Log.Error("Stack trace: " + inner.StackTrace);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("Unhandled Exception: " + ex.Message);
                    Log.Error("StackTrace: " + ex.StackTrace);
                }
            }
        }

        /// <summary>
        /// 通知IDをAPNs通知タイプに変換します。
        /// </summary>
        /// <param name="tutiCd">通知コード</param>
        /// <param name="parameters">パラメータ</param>
        /// <returns>結果</returns>
        private PushAPNsNotificationTypes ConvertPushAPNsNotificationType(string tutiCdString, Dictionary<string, string> parameters)
        {
            if (!(Enum.TryParse(tutiCdString, out TutiCds tutiCd) && Enum.IsDefined(typeof(TutiCds), tutiCd)))
            {
                return PushAPNsNotificationTypes.None;
            }

            switch (tutiCd)
            {
                case TutiCds.WelcomeInsert:
                    return PushAPNsNotificationTypes.WelcomeInsert;
                case TutiCds.SendOffInsert:
                    return PushAPNsNotificationTypes.SendOffInsert;
                case TutiCds.WorkInsert:

                    // 本日かどうか
                    if (!(DateTime.TryParseExact(parameters["KEIKOKUJIKOKU"], "yyyy/MM/dd HH:mm:ss.fff", CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime keikokuJikoku) && keikokuJikoku.Date == DateTime.Now.Date))
                    {
                        return PushAPNsNotificationTypes.None;
                    }

                    return PushAPNsNotificationTypes.WorkInsert;
                case TutiCds.CustomerUpdate:

                    // エリアが違えば処理を行う
                    if (parameters["FROMAREA"] == parameters["AREA"])
                    {
                        return PushAPNsNotificationTypes.None;
                    }

                    // 退店に移動(Toが空文字)の場合処理しない。
                    if (string.IsNullOrEmpty(GetText(parameters, "AREA")))
                    {
                        return PushAPNsNotificationTypes.None;
                    }

                    return PushAPNsNotificationTypes.CustomerUpdate;
                case TutiCds.BeforeCompleteNotify:
                    return PushAPNsNotificationTypes.BeforeCompleteNotify;
                default:
                    return PushAPNsNotificationTypes.None;
            }
        }

        /// <summary>
        /// APNｓ通知対象ユーザーリストを取得します。
        /// </summary>
        /// <returns>結果</returns>
        private List<PushAPNsUserDTO> GetPushAPNsTargetUserList(string kaisyaCd, string tenpoCd, PushAPNsNotificationTypes notificationType, Dictionary<string, string> parameters)
        {
            switch (notificationType)
            {
                case PushAPNsNotificationTypes.WelcomeInsert:
                    return DbContext.GeneralPurposeNotification.GetPushAPNsWelcomeInsertTargetUserList(kaisyaCd, tenpoCd, GetText(parameters, "TANTOCODE"), parameters["CAMERACODE"]);
                case PushAPNsNotificationTypes.SendOffInsert:
                    return DbContext.GeneralPurposeNotification.GetPushAPNsSendOffInsertTargetUserList(kaisyaCd, tenpoCd);
                case PushAPNsNotificationTypes.WorkInsert:
                    return DbContext.GeneralPurposeNotification.GetPushAPNsWorkInsertTargetUserList(kaisyaCd, tenpoCd, parameters["OTAIKBN"], parameters["AREA"], GetNotificationVisitPurposeTypes(parameters["OTAIKBN"], GetText(parameters, "MOKUTEKICODE")));
                case PushAPNsNotificationTypes.CustomerUpdate:
                    return DbContext.GeneralPurposeNotification.GetPushAPNsCustomerUpdateTargetUserList(kaisyaCd, tenpoCd, parameters["AREA"]);
                case PushAPNsNotificationTypes.BeforeCompleteNotify:
                    return DbContext.GeneralPurposeNotification.GetPushAPNsBeforeCompleteNotifyTargetUserList(kaisyaCd, tenpoCd, GetText(parameters, "TANTOCODE"));
                default:
                    return new List<PushAPNsUserDTO>();
            }
        }

        /// <summary>
        /// 来店目的タイプを取得します。
        /// </summary>
        /// <param name="noticeCode">作業通知コード</param>
        /// <param name="mokutekiCode">"/"区切りの来店目的配列テキスト</param>
        /// <returns>結果</returns>
        private NotificationVisitPurposeTypes GetNotificationVisitPurposeTypes(string noticeCode, string mokutekiCode)
        {
            if (TryParse(noticeCode, out WorkNoticeCodes workNoticeCode))
            {
                switch (workNoticeCode)
                {
                    case WorkNoticeCodes.Complete:
                    case WorkNoticeCodes.Delayed:
                    case WorkNoticeCodes.BeforeComplete: // 現行踏襲したが通らないはず

                        bool isService = false;
                        bool isWash = false;

                        string[] visitPurposeCodeArray = (mokutekiCode ?? "").Split('/');
                        foreach (string visitPurposeCode in visitPurposeCodeArray)
                        {
                            switch (visitPurposeCode)
                            {
                                case VISIT_PURPOSE_CODE.SmbService:
                                case VISIT_PURPOSE_CODE.InterruptService: // 現行踏襲したがサービス取り込みは誤りなはず
                                    isService = true;
                                    break;
                                case VISIT_PURPOSE_CODE.Wash:
                                    isWash = true;
                                    break;
                            }
                        }

                        // サービスが存在する場合は、洗車より優先する。
                        if (isService)
                        {
                            return NotificationVisitPurposeTypes.IncludeSmbService;
                        }

                        if (isWash)
                        {
                            return NotificationVisitPurposeTypes.ExclusionSmbServiceIncludeWash;
                        }

                        break;
                }
            }
            return NotificationVisitPurposeTypes.ExclusionSmbServiceWash;
        }

        /// <summary>
        /// APNs通知のパラメータを作成します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notificationType">通知ID</param>
        /// <param name="originalParameters">パラメータ</param>
        /// <returns>通知のAPNsPayload</returns>
        private Dictionary<string, string> CreateAPNsPushParameters(string kaisyaCd, string tenpoCd, PushAPNsNotificationTypes notificationType, Dictionary<string, string> originalParameters)
        {
            Dictionary<string, string> parameters;
            DateTime transDate = DateTime.Now;

            switch (notificationType)
            {
                case PushAPNsNotificationTypes.CustomerUpdate:

                    // LONotificationManager.mと、IC9L30329Service.csのPGを組み合わせ
                    string cdNotifyVisit = originalParameters["TUTI"];
                    string customerId = originalParameters["CUSTOMER"];

                    CustomerInfoDTO customerInfo = DbContext.GeneralPurposeNotification.GetCustomerInfo(kaisyaCd, tenpoCd, cdNotifyVisit, customerId);
                    if (customerInfo.CustomerID == null)
                    {
                        customerInfo = DbContext.GeneralPurposeNotification.GetCustomerInfoMeigi(kaisyaCd, tenpoCd, cdNotifyVisit, customerId);
                    }

                    if (customerInfo == null)
                    {
                        return null;
                    }

                    SettingMasterModel settingKbServiceDisp = ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, L3Constant.DB.CD_GMBLOCK.L01, L3Constant.CD_SETTING.KB_SERVICE_DISP);

                    parameters = new Dictionary<string, string>()
                    {
                        { "DATE", transDate.ToString(DATE_FORMAT)},
                        { "IMAGEURL", originalParameters["IMAGEURL"]},
                        { "CUSTOMERID", originalParameters["CUSTOMER"]},
                        { "CHIPNO", ""},
                        { "AREANAME", DbContext.GeneralPurposeNotification.GetBoothName(kaisyaCd, tenpoCd, originalParameters["AREA"]) },

                        {"TANTO", customerInfo.TantoSCMei ?? ""}, // Tanto
                        {"TANTOCODE", customerInfo.TantoSCCd ?? ""}, // TantoCode
                        {"TANTOTS",  settingKbServiceDisp.SettingValue != "0" ? customerInfo.TantoTSMei ?? "" : ""}, // TantoTS
                        {"MOKUTEKI", customerInfo.Mokuteki == L3Constant.DB_L2.CD_MOKUTEKI.NOTHING ? "" : CnvNullToString(customerInfo.MokutekiMei) }, // Mokuteki
                        {"TEAFAV", customerInfo.RTMemo}, // DrinkMemo < /CustomerInfo/DrinkInfo/Memo
                        {"TOKKI", customerInfo.TokkiJiko ?? ""}, // Tokki
                        {"RYUI", customerInfo.Ryui ?? ""}, // Ryuui
                        {"GOYOMEI", customerInfo.Goyomei ?? ""}, // Goyomei
                        {"MEMO", customerInfo.MjMemo ?? ""}, // Memo
                        {"SYASYU", GetShortenVehicleModelName(customerInfo.MjSyasyu ?? "")}, // CarName
                        {"IRO", customerInfo.MjColor  ?? ""}, // CarColor
                        {"SYABAN", customerInfo.NoNoseiri ?? ""}, // CarNumber
                        {"NYUKO", CnvNullToString(customerInfo.DtYoyaku + customerInfo.TmYoyaku)}, // WarehousingTime
                        {"KANRYO", CnvNullToString(customerInfo.DdSgyoend + customerInfo.TmSgyoend)}, // WorkCompletionTime
                        {"HIKYOTEI", ConvertHikyotei(customerInfo)}, // DeliveryTime

                        //IC9L30329Serviceでは詰めていないため、IC9L40000向けと判断
                        {"RAITENJIKOKU", ""}, // RaitenJikoku
                        {"FGCONNECTED", ""}, // FgConnected
                        {"FGWARNING", ""}, // FgWarning
                        {"WARNING", ""}, // Warning
                        {"BIRTHDAY", ""}, // Birthday
                        {"FGOWN", ""}, // FgOwn
                    };

                    List<CustomerVisitorDTO> teicyaCustomerList = DbContext.GeneralPurposeNotification.GetTeicyaCustomer(kaisyaCd, tenpoCd, cdNotifyVisit);
                    if (teicyaCustomerList.Count > 0)
                    {
                        DrinkInfoDataDTO drinkInfoDTO = DbContext.GeneralPurposeNotification.GetDrinkInfo(kaisyaCd, tenpoCd, cdNotifyVisit, teicyaCustomerList.First().CdCstmr).FirstOrDefault();
                        parameters.Add("TEADATE", drinkInfoDTO == null ? "" : drinkInfoDTO.TeicyaDate.ToString("yyyy/MM/dd HH:mm:ss")); // TeichaDate
                        parameters.Add("TEANAME", drinkInfoDTO == null ? "" : string.Join("/", new string[] { drinkInfoDTO.DrinkName, drinkInfoDTO.DrinkName2 }.Where(x => !string.IsNullOrEmpty(x)))); // DrinkName / DrinkName2
                    }

                    if (GetText(originalParameters, "TABLENAME") == null)
                    {
                        parameters.Add("TABLENAME", originalParameters[@"TABLE"]);
                    }

                    // オリジナルパラメータのキーが存在しないものはパラメータに移送
                    foreach (KeyValuePair<string, string> pair in originalParameters)
                    {
                        if (!parameters.ContainsKey(pair.Key))
                        {
                            parameters.Add(pair.Key, pair.Value);
                        }
                    }

                    return parameters;
                case PushAPNsNotificationTypes.WelcomeInsert:
                    parameters = new Dictionary<string, string>(originalParameters)
                    {
                        { "DATE", transDate.ToString(DATE_FORMAT)},
                        { "TIPSTATUS", ((int)(originalParameters.ContainsKey("OTAICODE") ? WelcomeNew.Unselectable : WelcomeNew.Selectable)).ToString()},
                        { "RECP_STATUS", "RECP_INCOMPLETE"}
                    };

                    return parameters;
                case PushAPNsNotificationTypes.SendOffInsert:
                    parameters = new Dictionary<string, string>(originalParameters)
                    {
                        { "DATE", transDate.ToString(DATE_FORMAT)},
                        { "TIPSTATUS", SendOffStatus.Create.ToString()}
                    };

                    return parameters;
                case PushAPNsNotificationTypes.WorkInsert:
                    parameters = new Dictionary<string, string>(originalParameters)
                    {
                        { "DATE", transDate.ToString(DATE_FORMAT)},
                        { "AREANAME", DbContext.GeneralPurposeNotification.GetBoothName(kaisyaCd, tenpoCd, originalParameters["AREA"]) }
                    };

                    return parameters;
                case PushAPNsNotificationTypes.BeforeCompleteNotify:
                    parameters = new Dictionary<string, string>(originalParameters)
                    {
                        { "DATE", transDate.ToString(DATE_FORMAT)},
                    };
                    return parameters;
                case PushAPNsNotificationTypes.None:
                    return null;
                default:
                    return null;
            }
        }

        /// <summary>
        /// 時間を戻します。
        /// </summary>
        /// <param name="customerInfo">顧客情報</param>
        /// <returns>結果</returns>
        private string ConvertHikyotei(CustomerInfoDTO customerInfo)
        {
            bool isModori;

            switch (customerInfo.KbUmatigaisyutu)
            {
                case KB_UMATIGAISYUTU.Wait:
                    isModori = customerInfo.FgKyukeigaisyutu == "1";
                    break;
                case KB_UMATIGAISYUTU.GoOut:
                    isModori = true;
                    break;
                default:
                    return " ";
            }

            return isModori ? CnvNullToString(customerInfo.DdUmodori + customerInfo.TmUmodori) : CnvNullToString(customerInfo.DdUHkyotei + customerInfo.TmUHkyotei);

        }

        /// <summary>
        /// 車名から短縮形車名の正規表現を使用し短縮形を取得
        /// </summary>
        /// <param name="longName">社名</param>
        /// <returns></returns>
        private string GetShortenVehicleModelName(string longName)
        {
            if (string.IsNullOrEmpty(longName))
            {
                return longName;
            }

            var match = new Regex("^[a-zA-Z]+").Match(longName);
            return match.Success ? match.Value : longName;
        }

        /// <summary>
        /// 対象データがnull または string.Emptyの時は半角スペースを入れる
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        private string CnvNullToString(string val)
        {
            return string.IsNullOrEmpty(val) ? " " : val;
        }

        /// <summary>
        /// 通知のAPNsPayloadを作成します。
        /// </summary>
        /// <param name="notificationType">通知ID</param>
        /// <param name="parameters">パラメータ</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>通知のAPNsPayload</returns>
        private string CreateAPNsPayload(PushAPNsNotificationTypes notificationType, Dictionary<string, string> parameters, string kaisyaCd, string tenpoCd)
        {
            string title;
            string body;
            string subtitle;
            string category;
            string order;
            string carNumber;
            string ltcFlg;

            string kanryo;
            string teityaDate;

            // 共通箇所
            switch (notificationType)
            {
                case PushAPNsNotificationTypes.WelcomeInsert:
                    category = "welcome";
                    title = $"{(TryGetText(parameters, "LTCFLG", out ltcFlg) && ltcFlg == LTC_FLG_ON ? "★" : "")}お出迎え";
                    break;
                case PushAPNsNotificationTypes.SendOffInsert:
                    category = "sendoff";
                    title = $"{(TryGetText(parameters, "LTCFLG", out ltcFlg) && ltcFlg == LTC_FLG_ON ? "★" : "")}お見送り";
                    break;
                case PushAPNsNotificationTypes.WorkInsert:
                    if (!(parameters.ContainsKey("OTAIKBN") && TryParse(parameters["OTAIKBN"], out WorkNoticeCodes workOtaiKbn) && new WorkNoticeCodes[] { WorkNoticeCodes.Complete, WorkNoticeCodes.Delayed, WorkNoticeCodes.PresentingTea }.Any(x => x == workOtaiKbn)))
                    {
                        return "";
                    }

                    switch (workOtaiKbn)
                    {
                        case WorkNoticeCodes.Complete:
                            category = "workComplate";
                            title = $"{(TryGetText(parameters, "LTCFLG", out ltcFlg) && ltcFlg == LTC_FLG_ON ? "★" : "")}作業完了";
                            break;
                        case WorkNoticeCodes.Delayed:
                            category = "workDelay";
                            title = $"{(TryGetText(parameters, "LTCFLG", out ltcFlg) && ltcFlg == LTC_FLG_ON ? "★" : "")}作業遅延";
                            break;
                        case WorkNoticeCodes.PresentingTea:
                            category = "workTea";
                            title = $"{(TryGetText(parameters, "LTCFLG", out ltcFlg) && ltcFlg == LTC_FLG_ON ? "★" : "")}再呈茶";
                            break;
                        default:
                            return "";
                    }

                    break;
                case PushAPNsNotificationTypes.CustomerUpdate:
                    // 店内移動通知のタイトルは蓋開けと蓋閉めで異なる
                    category = "FloorMove";
                    title = "";
                    CdTableDTO cdTareaDTO = DbContext.GeneralPurposeNotification.GetCdTable(kaisyaCd, tenpoCd, parameters["AREA"], parameters["TABLE"]);
                    parameters["TABLENAME"] = cdTareaDTO != null ? cdTareaDTO.MjTableno : "";
                    break;
                case PushAPNsNotificationTypes.BeforeCompleteNotify:
                    // 作業完了前通知のタイトルは蓋開けと蓋閉めで異なる
                    title = "";
                    category = "beforeNotifyComplete";
                    break;
                case PushAPNsNotificationTypes.None:
                    return "";
                default:
                    return "";
            }
            
            // 蓋開けと蓋閉めで異なる箇所
            var setValue = ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, L0Constant.TVWL003MConst.L0.CdGmBlock, L0Constant.TVWL003MConst.L0.KbFuta.CdSetting);

            if (setValue == null || (setValue.SettingValue != "0" && setValue.SettingValue != "1"))
            {
                Log.Error("蓋フラグ取得失敗");
                return null;
            }
            else if (setValue.SettingValue == "1")
            {
                // 通知CDの取得
                if (!(TryGetText(parameters, "TUTI", out string tuti)))
                {
                    // 存在しない場合は顧客IDを使用して取得
                    tuti = DbContext.GeneralPurposeNotification.GetCdRtt(kaisyaCd, tenpoCd, parameters["CUSTOMERID"]);
                    if (String.IsNullOrEmpty(tuti))
                    {
                        return null;
                    }
                }

                // ユーザー情報の取得
                ApnsCustomerInfoDTO customerInfo = DbContext.GeneralPurposeNotification.GetCustomerInfo(kaisyaCd, tenpoCd, tuti);

                // 名前の取得
                if (!TryGetText(parameters, "KANAMEI", out string kanaMei) || !TryGetText(parameters, "KANJIMEI", out string kanjiMei))
                {
                    subtitle = "新規お客様　／　シンキ";
                }
                else
                {
                    kanaMei = Strings.StrConv(kanaMei, VbStrConv.Wide);
                    subtitle = kanjiMei + "　／　" + kanaMei;
                }

                switch (notificationType)
                {
                    case PushAPNsNotificationTypes.WelcomeInsert:
                        body = CreateRaitenAndTantoSc(parameters);
                        break;
                    case PushAPNsNotificationTypes.SendOffInsert:
                        body = CreateRaitenAndTantoSc(parameters);
                        break;
                    case PushAPNsNotificationTypes.WorkInsert:

                        if (!(parameters.ContainsKey("OTAIKBN") && TryParse(parameters["OTAIKBN"], out WorkNoticeCodes workOtaiKbn) && new WorkNoticeCodes[] { WorkNoticeCodes.Complete, WorkNoticeCodes.Delayed, WorkNoticeCodes.PresentingTea }.Any(x => x == workOtaiKbn)))
                        {
                            return "";
                        }

                        switch (workOtaiKbn)
                        {
                            case WorkNoticeCodes.Complete:
                            case WorkNoticeCodes.Delayed:
                                body = CreateRaitenAndTantoSc(parameters);
                                kanryo = GetDayTime(GetText(parameters, "KANRYO"));

                                if (workOtaiKbn == WorkNoticeCodes.Delayed) 
                                {
                                    body += $"\n完了予定：{kanryo}　"; 
                                }
                                else if (workOtaiKbn == WorkNoticeCodes.Complete) 
                                {
                                    body += $"\n完了時刻：{kanryo}　";
                                }
                                break;
                            case WorkNoticeCodes.PresentingTea:
                                // 先回呈茶
                                teityaDate = GetDayTime(GetText(parameters, "TEADATE"));
                                body = $"先回呈茶：{teityaDate}";
                                // お好み
                                body += string.IsNullOrEmpty(parameters["TEANAME"]) ? "" : "　" + parameters["TEANAME"];
                                // 経過時間
                                DateTime nowTime = new DateTime(int.Parse(parameters["DATE"].Substring(0, 4)), int.Parse(parameters["DATE"].Substring(5, 2)),
                                                                    int.Parse(parameters["DATE"].Substring(8, 2)), int.Parse(parameters["DATE"].Substring(11, 2)),
                                                                    int.Parse(parameters["DATE"].Substring(14, 2)), 0);
                                DateTime beforeTime = new DateTime(int.Parse(parameters["TEADATE"].Substring(0, 4)), int.Parse(parameters["TEADATE"].Substring(4, 2)),
                                                                    int.Parse(parameters["TEADATE"].Substring(6, 2)), int.Parse(parameters["TEADATE"].Substring(8, 2)),
                                                                    int.Parse(parameters["TEADATE"].Substring(10, 2)), 0);
                                TimeSpan timeRange = nowTime - beforeTime;
                                string timeMinutes = (timeRange.Minutes + (timeRange.Hours * 60) + (timeRange.Days * 60 * 24)).ToString();
                                body += $"\n経過時間：{timeMinutes}分　";
                                break;
                            default:
                                return "";
                        }
                        body += parameters["AREANAME"] + parameters["TABLENAME"];
                        break;
                    case PushAPNsNotificationTypes.CustomerUpdate:
                        title = $"{(TryGetText(parameters, "LTCFLG", out ltcFlg) && ltcFlg == LTC_FLG_ON ? "★" : "")}店内移動";
                        body = CreateRaitenAndTantoSc(parameters);
                        body += "\n" + parameters["AREANAME"] + parameters["TABLENAME"];
                        break;
                    case PushAPNsNotificationTypes.BeforeCompleteNotify:
                        title = $"{(TryGetText(parameters, "LTCFLG", out ltcFlg) && ltcFlg == LTC_FLG_ON ? "★" : "")}作業完了前";
                        body = CreateRaitenAndTantoSc(parameters);
                        kanryo = GetDayTime(GetText(parameters, "HIKIWATASHI"));
                        body += $"\n完了予定：{kanryo}　";
                        string boothName = DbContext.GeneralPurposeNotification.GetBoothName(kaisyaCd, tenpoCd, parameters["AREA"]);
                        body += string.IsNullOrEmpty(boothName) ? "" : boothName;
                        body += parameters["TABLENAME"];
                        break;
                    case PushAPNsNotificationTypes.None:
                        return "";
                    default:
                        return "";
                }
                // 車両情報の出力
                string carInfo = !(string.IsNullOrEmpty(customerInfo.MjSyasyu)) ? $"{customerInfo.MjSyasyu}" : "";
                carInfo += TryGetText(parameters, "IRO", out string carColor) ? $"（{carColor}）" : "";
                carInfo += string.IsNullOrEmpty(carInfo) ? "" : "　";
                carInfo += $"{customerInfo.KjRikusim}{customerInfo.KbNosyasyu}";
                carInfo += string.IsNullOrEmpty(carInfo) ? "" : "　";
                carInfo += string.IsNullOrEmpty(customerInfo.CdNogyotai) ? "" : customerInfo.CdNogyotai;
                carInfo += string.IsNullOrEmpty(carInfo) ? "" : "　";
                carInfo += TryGetText(parameters, "SYABAN", out string syaban) ? syaban : "";
                body = string.IsNullOrEmpty(carInfo) ? body : carInfo + "\n" + body;
                // 留意事項の出力
                string[] ryuiParts = string.IsNullOrEmpty(customerInfo.MjRyuui)  ? new string[] { "" } : customerInfo.MjRyuui.Split(new[] { "," }, StringSplitOptions.None) ;
                string ryuiFirst = ryuiParts[0];
                body += string.IsNullOrEmpty(ryuiFirst) ? "" : "\n" + ryuiFirst;
            }
            else
            {
                if (!TryGetText(parameters, "KANAMEI", out subtitle) && !TryGetText(parameters, "KANJIMEI", out subtitle))
                {
                    subtitle = "新規お客様";
                }
                else if (notificationType == PushAPNsNotificationTypes.BeforeCompleteNotify && GetText(parameters, "FGSAMA") != "1")
                {
                    subtitle += " 様";
                }
                switch (notificationType)
                {
                    case PushAPNsNotificationTypes.WelcomeInsert:
                        category = "welcome";
                        title = $"{(TryGetText(parameters, "LTCFLG", out ltcFlg) && ltcFlg == LTC_FLG_ON ? "★" : "")}お出迎え";

                        if (!TryGetText(parameters, "MOKUTEKI", out order))
                        {
                            order = "予約なし";
                        }

                        body = TryGetText(parameters, "SYABAN", out carNumber) ? $"{order}\n{carNumber}" : order;
                        break;
                    case PushAPNsNotificationTypes.SendOffInsert:
                        category = "sendoff";
                        title = $"{(TryGetText(parameters, "LTCFLG", out ltcFlg) && ltcFlg == LTC_FLG_ON ? "★" : "")}お見送り";
                        if (!TryGetText(parameters, "SYABAN", out body))
                        {
                            body = " ";
                        }

                        break;
                    case PushAPNsNotificationTypes.WorkInsert:
                        if (!(parameters.ContainsKey("OTAIKBN") && TryParse(parameters["OTAIKBN"], out WorkNoticeCodes workOtaiKbn) && new WorkNoticeCodes[] { WorkNoticeCodes.Complete, WorkNoticeCodes.Delayed, WorkNoticeCodes.PresentingTea }.Any(x => x == workOtaiKbn)))
                        {
                            return "";
                        }

                        if (!TryGetText(parameters, "MOKUTEKI", out order))
                        {
                            order = "予約なし";
                        }

                        body = TryGetText(parameters, "SYABAN", out carNumber) ? $"{order}\n{carNumber}" : order;
                        break;
                    case PushAPNsNotificationTypes.CustomerUpdate:
                        title = $"{(TryGetText(parameters, "LTCFLG", out ltcFlg) && ltcFlg == LTC_FLG_ON ? "★" : "")}店内移動（{parameters["AREANAME"]}）";
                        if (!TryGetText(parameters, "MOKUTEKI", out order))
                        {
                            order = "予約なし";
                        }

                        body = TryGetText(parameters, "SYABAN", out carNumber) ? $"{order}\n{carNumber}" : order;
                        break;
                    case PushAPNsNotificationTypes.BeforeCompleteNotify:
                        title = $"{(TryGetText(parameters, "LTCFLG", out ltcFlg) && ltcFlg == LTC_FLG_ON ? "★" : "")}作業完了前通知";
                        body = $"{GetText(parameters, "KANJIMEI")}\n車番：{GetText(parameters, "SYABAN")}\n引渡：{GetScheduleTime(GetText(parameters, "HIKIWATASHI"))}";
                        break;
                    case PushAPNsNotificationTypes.None:
                        return "";
                    default:
                        return "";
                }
            }

            StringBuilder sb = new StringBuilder();

            sb.Append("{\"aps\":{");
            sb.Append("\"alert\":{");
            sb.AppendFormat("\"title\":\"{0}\",", JsonValueEscape(title));

            if (!string.IsNullOrEmpty(subtitle))
            {
                if (notificationType == PushAPNsNotificationTypes.WelcomeInsert)
                {
                    // 名前を明細の先頭に配置する
                    body = subtitle + "\n" + body;
                }
                else
                {
                    sb.AppendFormat("\"subtitle\":\"{0}\",", JsonValueEscape(subtitle));
                }
            }

            sb.AppendFormat("\"body\":\"{0}\"", JsonValueEscape(body));
            sb.Append("},");
            sb.AppendFormat("\"category\":\"{0}\",", JsonValueEscape(category));
            sb.Append("\"sound\":\"default\",");
            sb.Append("\"interruption-level\":\"active\"");
            sb.Append("},");
            sb.AppendFormat("\"execute\":\"{0}\",", (int)notificationType);
            sb.Append("\"userInfo\":{");

            foreach (string key in parameters.Keys)
            {
                sb.AppendFormat("\"{0}\":\"{1}\",", SecurityElement.Escape(key), JsonValueEscape(parameters[key]));
            }

            sb.Append("\"DISPLAYFLG\":\"134217727\"");
            sb.Append("}}");

            return sb.ToString();
        }

        /// <summary>
        /// 来店目的と担当SCの追加
        /// </summary>
        /// <param name="parameters">パラメーター</param>
        /// <returns>来店目的と担当SC</returns>
        private string CreateRaitenAndTantoSc(Dictionary<string, string> parameters)
        {
            string result;

            if (TryGetText(parameters, "MOKUTEKI", out string mokuteki))
            {
                result = mokuteki.Replace(",", "/");
            }
            else
            {
                result = "予約なし";
            }

            result += TryGetText(parameters, "TANTO", out string tanto) ? $"　{tanto}" : "";
            return result;
        }

        /// <summary>
        /// 予定日時をAppleWatchと同じ形式で確認する
        /// </summary>
        /// <param name="time">yyyyMMdd または、yyyyMMddHHmm</param>
        /// <returns>結果</returns>
        private string GetDayTime(string time)
        {
            if (DateTime.Now.ToString("dd") != time.Substring(6, 2))
            {
                return $"{time.Substring(4, 2)}/{time.Substring(6, 2)}";
            }
            return $"{time.Substring(8, 2)}:{time.Substring(10, 2)}";
        }

        /// <summary>
        /// Jsonの値のエスケープ処理を行います。
        /// </summary>
        /// <param name="text">テキスト</param>
        /// <returns>\ > \\ (pushサーバーのlibcurlから正しくAPNsサーバーに送信されないため)</returns>
        private string JsonValueEscape(string text)
        {
            if (text == null)
            {
                return null;
            }

            return SecurityElement.Escape(text).Replace("\\", "\\\\").Replace("\r", "\\r").Replace("\n", "\\n");
        }

        /// <summary>
        /// 予定日時を生成する。
        /// </summary>
        /// <param name="time">yyyyMMdd または、yyyyMMddHHmm</param>
        /// <returns>結果</returns>
        private string GetScheduleTime(string time)
        {
            if (time == null || time.Length < 8)
            {
                return "";
            }
            if (DateTime.Now.ToString("yyyyMMdd") != time.Substring(0, 8))
            {
                return $"{time.Substring(4, 2)}/{time.Substring(6, 2)}";
            }

            if (time.Length < 12)
            {
                return "";
            }

            return $"{time.Substring(8, 2)}:{time.Substring(10, 2)}";
        }

        /// <summary>
        /// 値を取得します。
        /// </summary>
        /// <param name="parameters">パラメータ</param>
        /// <param name="key">キー</param>
        /// <param name="text">取得したテキスト</param>
        /// <returns>結果</returns>
        private bool TryGetText(Dictionary<string, string> parameters, string key, out string text)
        {
            if (parameters.ContainsKey(key) && !string.IsNullOrEmpty(parameters[key]))
            {
                text = parameters[key];
                return true;
            }
            else
            {
                text = null;
                return false;
            }
        }

        /// <summary>
        /// 値を取得します。
        /// </summary>
        /// <param name="parameters">パラメータ</param>
        /// <param name="key">キー</param>
        /// <param name="text">取得したテキスト</param>
        /// <returns>結果</returns>
        private string GetText(Dictionary<string, string> parameters, string key)
        {
            return parameters.ContainsKey(key) ? parameters[key] : null;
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
            sb.AppendFormat("        <HanbaitenCD>{0}</HanbaitenCD>\r\n", this.ServiceContext.HanbaitenCd);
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

        /// <summary>
        /// 指定されたenumに変換します。
        /// </summary>
        /// <typeparam name="EnumT">変換値</typeparam>
        /// <param name="value">値</param>
        /// <param name="result">結果</param>
        /// <returns>成否</returns>
        /// <exception cref="Exception">enum以外を指定された場合</exception>
        private bool TryParse<EnumT>(string value, out EnumT result) where EnumT : struct
        {
            Type type = typeof(EnumT);
            if (!type.IsEnum)
            {
                throw new Exception();
            }

            return Enum.TryParse(value, out result) && Enum.IsDefined(type, result);
        }

        /// <summary>
        /// 重要メモの最初の１件を直列化します。
        /// </summary>
        /// <param name="list">リスト</param>
        /// <returns>直列化したテキスト</returns>
        public string ToParameterValue(List<ZyuyoMemoModel> list)
        {
            if (list.Count == 0)
            {
                return "";
            }

            ZyuyoMemoModel m = list.First();
            return $"{m.MjZyuyoMem?.Replace(",", "&#44;") ?? ""},{m.JymtkyMd}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="parameters">パラメータ</param>
        /// <returns></returns>
        /// <exception cref="ApplicationException"></exception>
        private async Task IncomeNotificationPostAsync(string cdKaisya, string cdTenpo, string parameters, string tutiCd)
        {
            StringContent content = new StringContent(parameters, Encoding.UTF8, "application/json");
            
            // システムURLマスタから車番認識端末URLを取得
            SystemUrlMasterModel url = this.ServiceContext.SystemUrlMaster.GetSystemUrlMaster(cdKaisya, cdTenpo,  L0Constant.TVWL037MConst.KB_URL.ShabanNinshikiTanmatuUrl);

            if (url == null)
            {
                Log.Error("システムURLマスタに車番認識端末URLがありません");
                return;
            }

            // 車番認識端末のURLがnullまたはブランクの場合
            if (string.IsNullOrEmpty(url.MjUrl))
            {
                Log.Error("車番認識端末のURLが設定されていません");
                return;
            }

            string incomeUrl = url.MjUrl + "/income";

            Log.Info(string.Format("IncomeUrl:{0}", incomeUrl));
            Log.Info(string.Format("インカム通知前パラメータ:{0}", parameters));

            HttpResponseMessage response = await Client.PostAsync(incomeUrl, content).ConfigureAwait(false);

            Log.Info(string.Format("会社コード:{0}, 店舗コード:{1}", cdKaisya, cdTenpo));
            Log.Info(string.Format("通知コード:{0}", tutiCd));
            Log.Info(string.Format("インカム通知後パラメータ:{0}", parameters));

            // レスポンス200の場合
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                Log.Info("IncomeNotification response .. " + response.StatusCode.ToString());
            }
            // レスポンス200以外の場合
            else
            {
                Log.Error("IncomeNotification response .. " + response.StatusCode.ToString());
                throw new ApplicationException(response.ToString());
            }
        }

        /// <summary>
        /// インカム通知で必要なパラメータ作成後Json形式で返す
        /// </summary>
        /// <returns></returns>
        private string GetIncomParameter(string kaisyaCd, string tenpoCd, string tutiCd, Dictionary<string, string> parameters)
        {

            PushAPNsNotificationTypes pushAPNsNotificationType = ConvertPushAPNsNotificationType(tutiCd, parameters);
            if (pushAPNsNotificationType == PushAPNsNotificationTypes.None)
            {
                return string.Empty;
            }

            // インカム通知情報
            IncomeInfo incomeTutiInfo;

            // インカムの通知コード
            string incomNotificationCode = string.Empty;

            // インカム通知マスタから通知情報を取得
            switch (pushAPNsNotificationType) { 
                // お出迎え
                case PushAPNsNotificationTypes.WelcomeInsert:
                    incomeTutiInfo = GetIncomeData(kaisyaCd, tenpoCd, ((int)IncomNotification.WelcomeInsert).ToString(), parameters["LTCFLG"]);
                    incomNotificationCode = IncomNotification.WelcomeInsert.ToString();
                    break;
                // お見送り
                case PushAPNsNotificationTypes.SendOffInsert:
                    incomeTutiInfo = GetIncomeData(kaisyaCd, tenpoCd, ((int)IncomNotification.SendOffInsert).ToString(), parameters["LTCFLG"]);
                    incomNotificationCode = IncomNotification.SendOffInsert.ToString();
                    break;
                // 作業通知
                case PushAPNsNotificationTypes.WorkInsert:
                    // string型からenum型に変換
                    if (!TryParse(parameters["OTAIKBN"], out WorkNoticeCodes workOtaiKbn))
                    {
                        Log.Error("作業通知機能でOTAIKBNが変換できません");
                        return string.Empty;
                    }
                    switch (workOtaiKbn)
                    {
                        // 作業完了
                        case WorkNoticeCodes.Complete:
                            incomeTutiInfo = GetIncomeData(kaisyaCd, tenpoCd, ((int)IncomNotification.Complete).ToString(), parameters["LTCFLG"]);
                            incomNotificationCode = IncomNotification.Complete.ToString();
                            break;
                        // 作業遅延
                        case WorkNoticeCodes.Delayed:
                            incomeTutiInfo = GetIncomeData(kaisyaCd, tenpoCd, ((int)IncomNotification.Delayed).ToString(), parameters["LTCFLG"]);
                            incomNotificationCode = IncomNotification.Delayed.ToString();
                            break;
                        // 再呈茶
                        case WorkNoticeCodes.PresentingTea:
                            incomeTutiInfo = GetIncomeData(kaisyaCd, tenpoCd, ((int)IncomNotification.PresentingTea).ToString(), parameters["LTCFLG"]);
                            incomNotificationCode = IncomNotification.PresentingTea.ToString();
                            break;
                        default:
                            return string.Empty;
                    }
                    break;
                // 店内移動通知
                case PushAPNsNotificationTypes.CustomerUpdate:
                    incomeTutiInfo = GetIncomeData(kaisyaCd, tenpoCd, ((int)IncomNotification.CustomerUpdate).ToString(), parameters["LTCFLG"]);
                    incomNotificationCode = IncomNotification.CustomerUpdate.ToString();
                    break;
                // 作業完了前
                case PushAPNsNotificationTypes.BeforeCompleteNotify:
                    incomeTutiInfo = GetIncomeData(kaisyaCd, tenpoCd, ((int)IncomNotification.BeforeCompleteNotify).ToString(), parameters["LTCFLG"]);
                    incomNotificationCode = IncomNotification.BeforeCompleteNotify.ToString();
                    break;
                default:
                    return string.Empty;
            }

            // 使用フラグが0の場合
            if (incomeTutiInfo.MjSiyo == "0")
            {
                return string.Empty;
            }

            // 顧客情報
            IncomeCustomerInfo incomeCustomerInfo;
            // インカム通知コードが1：お出迎えの場合
            if (IncomNotification.WelcomeInsert.ToString() == incomNotificationCode)
            {
                // 顧客情報を取得
                var customerInfo = DbContext.GeneralPurposeNotification.GetIncomeWelcomeCustomerInfo(kaisyaCd, tenpoCd, parameters["TUTI"], parameters["TANTOCODE"]);

                // お客様の名前を作成
                var okyakuName = CreateFullName(customerInfo.KnOkyakuse, customerInfo.KnOkyakume, customerInfo.KjOkyakum);

                string raitenMokuteki = string.Empty;
                // 未来来店予定目的がnull以外の場合、未来来店予定目的で来店目的カナを取得
                if (!String.IsNullOrEmpty(customerInfo.MjMiraiyotei))
                {
                    List<string> mokutekiList = customerInfo.MjMiraiyotei.Split(',').Select(x => x.Trim()).Where(x=> x.Length > 0).ToList();
                    raitenMokuteki = DbContext.GeneralPurposeNotification.GetKnMokutekiByName(kaisyaCd, tenpoCd, mokutekiList);

                } 
                // 受付時来店目的コード全部で来店目的カナを取得
                else
                {
                    List<string> mokutekiList = customerInfo.CdUmokutekiAll.Split(',').Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
                    raitenMokuteki = DbContext.GeneralPurposeNotification.GetKnMokutekiByCode(kaisyaCd, tenpoCd, mokutekiList);
                }
                
                string mjMokua;
                // パラメータに未来予約日付がある場合、カナ変換した日付と取得した顧客情報の来店目的を結合し設定
                if (parameters.ContainsKey("MIRAIDATE"))
                {
                    string miraiDate = string.Empty;
                    // 未来予約日付の日付（月・日）をカナ変換して連結
                    miraiDate = TimeKanaConverter.Convert(parameters["MIRAIDATE"].Substring(0, 2) + "月")
                              + TimeKanaConverter.Convert(parameters["MIRAIDATE"].Substring(2, 2) + "日");
                    raitenMokuteki = miraiDate + "ライテンヨテイ" + "　" + raitenMokuteki;
                }

                IncomeCustomerInfo incomeWelcomeCustomerInfo = new IncomeCustomerInfo()
                {
                    KjOkyakuName = okyakuName,
                    MjWtanto = customerInfo.MjWtanto,
                    // 陸支名は陸支名カナ、車両番号は数値カナにそれぞれ変換して連結
                    Syaban = RegionKanaConverter.Convert(customerInfo.KjRikusim)
                           + NumberKanaConverter.Convert(customerInfo.KbNosyasyu)
                           + customerInfo.CdNogyotai
                           + NumberKanaConverter.Convert(customerInfo.NoNoseiri),
                    NoNoseiri = NumberKanaConverter.Convert(customerInfo.NoNoseiri),
                    MjMokua = raitenMokuteki,
                    MjRyuui = customerInfo.MjRyuui,
                };

                incomeCustomerInfo = incomeWelcomeCustomerInfo;
            }
            // インカム通知コードが1：お出迎え以外の場合
            else
            {
                // 通知コードがお見送りかつパラメータに来店通知IDがない場合は来店通知IDを取得する
                if (pushAPNsNotificationType == PushAPNsNotificationTypes.SendOffInsert && !parameters.ContainsKey("TUTI"))
                {
                    var cdRtt = DbContext.GeneralPurposeNotification.GetCdRtt(kaisyaCd, tenpoCd, parameters["CUSTOMERID"]);
                    if (String.IsNullOrEmpty(cdRtt))
                    {
                        return string.Empty;
                    }
                    parameters.Add("TUTI", cdRtt);
                }

                // インカム通知用の顧客情報を取得
                var customerInfo = DbContext.GeneralPurposeNotification.GetIncomeNotWelcomeCustomerInfo(kaisyaCd, tenpoCd, parameters["TUTI"]);

                // お客様の名前を作成
                var okyakuName = CreateFullName(customerInfo.KnOkyakuse, customerInfo.KnOkyakume, customerInfo.KjOkyakum);

                // 受付時来店目的コード全部で来店目的カナを取得
                List<string> mokutekiList = customerInfo.CdUmokutekiAll.Split(',').Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
                string raitenMokuteki = DbContext.GeneralPurposeNotification.GetKnMokutekiByCode(kaisyaCd, tenpoCd, mokutekiList);

                TimeSpan time = new TimeSpan();

                if (customerInfo.DtTeicya != null)
                {
                    // 時間の計算(現時刻から最後の呈茶時間を引いて分表示する)
                    TimeSpan teicyaTime = new TimeSpan(customerInfo.DtTeicya.Value.Hour, customerInfo.DtTeicya.Value.Minute, 0);
                    time = DateTime.Now.TimeOfDay - teicyaTime;
                }

                string sagyoYotei = string.Empty;

                // 通知が作業遅延の場合
                if (IncomNotification.Delayed.ToString() == incomNotificationCode)
                {
                    // 完了予定が当日の場合は時刻（時・分）をカナ変換して連結
                    if (customerInfo.DdSgyoed == DateTime.Now.ToString("yyyyMMdd"))
                    {
                        sagyoYotei = TimeKanaConverter.Convert(customerInfo.TmSgyoed.Substring(0, 2) + "時")
                                   + TimeKanaConverter.Convert(customerInfo.TmSgyoed.Substring(2, 2) + "分");
                    }
                    // 完了予定が当日以外の場合は日付（月・日）をカナ変換して連結
                    else
                    {
                        sagyoYotei = TimeKanaConverter.Convert(customerInfo.DdSgyoed.Substring(4, 2) + "月")
                                   + TimeKanaConverter.Convert(customerInfo.DdSgyoed.Substring(6, 2) + "日");
                    }
                }

                // 通知が作業完了前の場合
                if (IncomNotification.BeforeCompleteNotify.ToString() == incomNotificationCode)
                {
                    // 引渡予定時刻が当日の場合は時刻（時・分）をカナ変換して連結
                    if (customerInfo.DdHkyotei == DateTime.Now.ToString("yyyyMMdd"))
                    {
                        sagyoYotei = TimeKanaConverter.Convert(customerInfo.TmGkyotei.Substring(0, 2) + "時")
                                   + TimeKanaConverter.Convert(customerInfo.TmGkyotei.Substring(2, 2) + "分");
                    }
                    // 引渡予定時刻が当日以外の場合は日付（月・日）をカナ変換して連結
                    else
                    {
                        sagyoYotei = TimeKanaConverter.Convert(customerInfo.DdHkyotei.Substring(4, 2) + "月")
                                   + TimeKanaConverter.Convert(customerInfo.DdHkyotei.Substring(6, 2) + "日");
                    }
                }

                IncomeCustomerInfo incomeWelcomeCustomerInfo = new IncomeCustomerInfo()
                {
                    KjOkyakuName = okyakuName,
                    MjWtanto = customerInfo.MjWtanto,
                    // 陸支名は陸支名カナ、車両番号は数値カナにそれぞれ変換して連結
                    Syaban = RegionKanaConverter.Convert(customerInfo.KjRikusim)
                           + NumberKanaConverter.Convert(customerInfo.KbNosyasyu)
                           + customerInfo.CdNogyotai
                           + NumberKanaConverter.Convert(customerInfo.NoNoseiri),
                    NoNoseiri = NumberKanaConverter.Convert(customerInfo.NoNoseiri),
                    MjMokua = raitenMokuteki,
                    MjRyuui = customerInfo.MjRyuui,
                    TmSgyoed = string.IsNullOrEmpty(sagyoYotei) ? string.Empty : sagyoYotei,
                    MjTaname = customerInfo.MjTaname + customerInfo.MjTableNo,
                    MjRtmemo = customerInfo.MjRtmemo,
                    // 呈茶経過分を「N分」形式に組み立てた上でカナ変換
                    DtTeicya = time.TotalMinutes != 0 ? TimeKanaConverter.Convert(Math.Floor(time.TotalMinutes).ToString() + "分") : string.Empty
                };

                incomeCustomerInfo = incomeWelcomeCustomerInfo;
            }

            string noticeText = incomeTutiInfo.NoticeText ?? string.Empty;
            string[] values = {
                incomeCustomerInfo.KjOkyakuName,
                incomeCustomerInfo.MjWtanto,
                incomeCustomerInfo.NoNoseiri,
                incomeCustomerInfo.Syaban,
                incomeCustomerInfo.MjMokua,
                incomeCustomerInfo.MjRyuui,
                incomeCustomerInfo.MjTaname,
                incomeCustomerInfo.TmSgyoed,
                incomeCustomerInfo.MjRtmemo,
                incomeCustomerInfo.DtTeicya
            };

            for (int i = 0; i < values.Length; i++)
            {
                // 各顧客情報がnullまたはブランクかつ読上げ音声テキスト置換対象の{i}がある場合
                if (string.IsNullOrEmpty(values[i]) && noticeText.Contains("{" + i + "}"))
                {
                    string pattern = $@"(\w+)\+?\{{{i}\}}\+?(\w+)?|\{{{i}\}}\+?(\w+)|(\w+)\+?\{{{i}\}}";
                    noticeText = Regex.Replace(noticeText, pattern, "");
                }
            }

            // 残った{i}に顧客情報を設定
            for (int i = 0; i < values.Length; i++)
            {
                string placeholder = "{" + i + "}";
                string replacement = values[i] ?? string.Empty;
                noticeText = noticeText.Replace(placeholder, replacement);
            }

            // +を削除
            noticeText = noticeText.Replace("+", string.Empty);

            // 末尾の全角スペースをすべて削除
            noticeText = Regex.Replace(noticeText, "　+$", "");

            // チャイムの情報
            string chime = string.Empty;

            // チャイムの形式を変更
            if (!string.IsNullOrEmpty(incomeTutiInfo.Chime))
            {
                chime = "chime" + incomeTutiInfo.Chime + ".wav";
            }
            else if (!string.IsNullOrEmpty(incomeTutiInfo.LtcChime))
            {
                chime = "chime" + incomeTutiInfo.LtcChime + ".wav";
            }

            var json = new { ChimeFile = chime, VoiceText = noticeText };
            return JsonConvert.SerializeObject(json);
        }

        /// <summary>
        ///  インカムの通知情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知コード</param>
        /// <param name="ltcFlg">LTCフラグ</param>
        /// <returns>インカムの通知情報</returns>
        private IncomeInfo GetIncomeData(string kaisyaCd, string tenpoCd, string tutiCd, string ltcFlg)
        {
            // インカムの通知情報を取得
            var incomeMaster = DbContext.GeneralPurposeNotification.GetIncomeMaster(kaisyaCd, tenpoCd, tutiCd, ltcFlg);
        
            IncomeInfo incomeInfo = new IncomeInfo
            {
                MjSiyo = incomeMaster.MjSiyo,
                Chime = incomeMaster.Chime,
                LtcChime = incomeMaster.ChimeLtc,
                NoticeText = incomeMaster.NoticeText,
            };
            return incomeInfo;
        }

        /// <summary>
        /// 読み上げ名の整形
        /// </summary>
        /// <param name="lastName">姓</param>
        /// <param name="firstName">名</param>
        /// <param name="kjOkyakum">お客さま名漢字</param>
        /// <returns>名前</returns>
        private string CreateFullName(string lastName, string firstName, string kjOkyakum)
        {
            if (string.IsNullOrEmpty(lastName) && string.IsNullOrEmpty(firstName) && string.IsNullOrEmpty(kjOkyakum))
            {
                return "シンキオキャクサマ";
            }
            else if (string.IsNullOrEmpty(lastName) && string.IsNullOrEmpty(firstName))
            {
                return kjOkyakum;
            }
            else
            {
                return lastName + firstName;
            }
        }

        
    }
}
