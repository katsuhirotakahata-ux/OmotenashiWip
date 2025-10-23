using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// IC9L09902_eケアウォーニング通知サービスクラス
    /// </summary>
    public class IC9L09902Service : BaseService<L0ServiceContext, L0DbAccessContext>, IIC9L09902Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public IC9L09902Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開定数

        /// <summary>
        /// 入力XML共通の属性項目ごとのエラーコード
        /// </summary>
        public static class ItemID
        {
            /// <summary>
            /// Headタグ
            /// </summary>
            public static readonly string Head = "001";
            /// <summary>
            /// 送信日時
            /// </summary>
            public static readonly string TransmissionDate = "002";
            /// <summary>
            /// Detailタグ
            /// </summary>
            public static readonly string Detail = "003";
            /// <summary>
            /// Commonタグ
            /// </summary>
            public static readonly string Common = "004";
            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string CdHanbaiten = "005";
            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly string CdTenpo = "006";
            /// <summary>
            /// ECareWarningInformationListタグ
            /// </summary>
            public static readonly string ECareWarningInformationList = "007";
            /// <summary>
            /// ECareWarningInformationタグ
            /// </summary>
            public static readonly string ECareWarningInformation = "008";
            /// <summary>
            /// 要求No
            /// </summary>
            public static readonly string NoYouKyu = "009";
            /// <summary>
            /// お客様名カナ
            /// </summary>
            public static readonly string KnOkyakumei = "010";
            /// <summary>
            /// お客様名漢字1
            /// </summary>
            public static readonly string KjOkyakumei1 = "011";
            /// <summary>
            /// お客様名漢字2
            /// </summary>
            public static readonly string KjOkyakumei2 = "012";
            /// <summary>
            /// 車名
            /// </summary>
            public static readonly string KjSyamei = "013";
            /// <summary>
            /// 登録No陸支コード
            /// </summary>
            public static readonly string CdNoRikusi = "014";
            /// <summary>
            /// 登録No陸支名称
            /// </summary>
            public static readonly string KjNoRikusi = "015";
            /// <summary>
            /// 登録No車種区分
            /// </summary>
            public static readonly string KbNoSyasyu = "016";
            /// <summary>
            /// 登録No業態コード
            /// </summary>
            public static readonly string CdNoGyotai = "017";
            /// <summary>
            /// 登録No整理番号
            /// </summary>
            public static readonly string NoNoSeiri = "018";
            /// <summary>
            /// WarningDetailListタグ
            /// </summary>
            public static readonly string WarningDetailList = "019";
            /// <summary>
            /// WarningDetailタグ
            /// </summary>
            public static readonly string WarningDetail = "020";
            /// <summary>
            /// WNG情報明細連番
            /// </summary>
            public static readonly string NoMeisai = "021";
            /// <summary>
            /// 判定
            /// </summary>
            public static readonly string MjHantei = "022";
            /// <summary>
            /// 判定ランク
            /// </summary>
            public static readonly string MjHanteiRank = "023";
            /// <summary>
            /// ワーニング内容
            /// </summary>
            public static readonly string MjWarning = "024";
        }

        /// <summary>
        /// 入力XML共通の属性項目ごとのサイズ
        /// </summary>
        public static class ItemSize
        {
            /// <summary>
            /// 送信日時
            /// </summary>
            public static readonly int TransmissionDate = 19;
            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly int CdHanbaiten = 5;
            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int CdTenpo = 3;
            /// <summary>
            /// 要求No
            /// </summary>
            public static readonly int NoYouKyu = 12;
            /// <summary>
            /// お客様名カナ
            /// </summary>
            public static readonly int KnOkyakumei = 120;
            /// <summary>
            /// お客様名漢字1
            /// </summary>
            public static readonly int KjOkyakumei1 = 60;
            /// <summary>
            /// お客様名漢字2
            /// </summary>
            public static readonly int KjOkyakumei2 = 60;
            /// <summary>
            /// 車名
            /// </summary>
            public static readonly int KjSyamei = 60;
            /// <summary>
            /// 登録No陸支コード
            /// </summary>
            public static readonly int CdNoRikusi = 5;
            /// <summary>
            /// 登録No陸支名称
            /// </summary>
            public static readonly int KjNoRikusi = 18;
            /// <summary>
            /// 登録No車種区分
            /// </summary>
            public static readonly int KbNoSyasyu = 3;
            /// <summary>
            /// 登録No業態コード
            /// </summary>
            public static readonly int CdNoGyotai = 3;
            /// <summary>
            /// 登録No整理番号
            /// </summary>
            public static readonly int NoNoSeiri = 4;
            /// <summary>
            /// WNG情報明細連番
            /// </summary>
            public static readonly int NoMeisai = 3;
            /// <summary>
            /// 判定
            /// </summary>
            public static readonly int MjHantei = 18;
            /// <summary>
            /// 判定ランク
            /// </summary>
            public static readonly int MjHanteiRank = 1;
            /// <summary>
            /// ワーニング内容
            /// </summary>
            public static readonly int MjWarning = 45;

        }

        /// <summary>
        /// 処理結果の項目を識別するID
        /// </summary>
        public static class ResultId
        {
            /// <summary>
            /// 終了コード
            /// </summary>
            public static readonly int ResultCode = 0;

            /// <summary>
            /// メッセージ
            /// </summary>
            public static readonly int Message = 1;
        }

        /// <summary>
        /// エラー発生時の処理終了コード
        /// </summary>
        public static class ItemError
        {
            /// <summary>
            /// 会社コードDB存在エラー
            /// </summary>
            public static readonly string KaisyaDbError = "1101";

            /// <summary>
            /// 送信設定になっている場合のエラー
            /// </summary>
            public static readonly string NotSendNotificationError = "5001";

            /// <summary>
            /// 前回通知を行ってからN分経過していない場合エラー
            /// </summary>
            public static readonly string NotifiedError = "5002";
        }

        /// <summary>
        /// エラー発生時の処理終了メッセージ
        /// </summary>
        public static class ItemErrorMessage
        {
            /// <summary>
            /// 会社コードDB存在エラー
            /// </summary>
            public static readonly string KaisyaDbError = "会社コードDB_" + WebServiceUtil.ErrorTypeMessage.Existence;

            /// <summary>
            /// 送信設定になっている場合のエラー
            /// </summary>
            public static readonly string NotSendNotificationError = "該当店舗非通知設定";

            /// <summary>
            /// 前回通知を行ってからN分経過していない場合エラー
            /// </summary>
            public static readonly string NotifiedError = "前回通知より規定時間未経過";
        }

        /// <summary>
        /// eケアウォーニング通知 パラメータ
        /// </summary>
        public static class ECareWngPushParam
        {
            /// <summary>
            /// 通知ID
            /// </summary>
            public static readonly string PushId = "9020";
            /// <summary>
            /// 要求No
            /// </summary>
            public static readonly string ReqNo = "REQNO";
            /// <summary>
            /// 顧客表示名称(カナ)
            /// </summary>
            public static readonly string KanaMei = "KANAMEI";
            /// <summary>
            /// 顧客表示名称(漢字)
            /// </summary>
            public static readonly string KanjiMei = "KANJIMEI";
            /// <summary>
            /// 車種
            /// </summary>
            public static readonly string Syasyu = "SYASYU";
            /// <summary>
            /// 車番
            /// </summary>
            public static readonly string Syaban = "SYABAN";
            /// <summary>
            /// 判定
            /// </summary>
            public static readonly string Hantei = "HANTEI";
            /// <summary>
            /// 判定ランク
            /// </summary>
            public static readonly string Lank = "LANK";
            /// <summary>
            /// ワーニング内容
            /// </summary>
            public static readonly string Wng = "WNG";
            /// <summary>
            /// 営業担当ＣＤ
            /// </summary>
            public static readonly string TantoCode = "TANTOCODE";
            /// <summary>
            /// 営業担当名
            /// </summary>
            public static readonly string TantoName = "TANTONAME";
            /// <summary>
            /// ワーニング総数
            /// </summary>
            public static readonly string WngTotalCount = "WNGTOTALCOUNT";
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックし、AppleWatchへ通知する
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>処理結果クラスのリスト</returns>
        public List<IC9L09902ResponseXmlData.RootResultInformation> CheckAndSendAppleWatch(IC9L09902RequestXmlData xmlData)
        {
            // Headタグチェック
            if (xmlData.Head == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.Head, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // 送信日付
            WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            // Detailタグチェック
            if (xmlData.Detail == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.Detail, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // Commonタグチェック
            if (xmlData.Detail.Common == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.Common, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // Commonタグの項目チェック
            CheckCommonItems(xmlData);

            // ECareWarningInformationListタグチェック
            if (xmlData.Detail.ECareWarningInformationList == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.ECareWarningInformationList, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // ECareWarningInformationタグチェック
            if (xmlData.Detail.ECareWarningInformationList.ECareWarningInformation == null 
                || xmlData.Detail.ECareWarningInformationList.ECareWarningInformation.Count == 0)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.ECareWarningInformation, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // 販売店コード設定
            // チェックから取得までをこのメソッドで実施で WebService 側で設定できないのでここで設定
            this.ServiceContext.SetCdHanbaitenFunc(() => xmlData.Detail.Common.CdHanbaiten);
            this.DbContext.SetCdHanbaitenFunc(() => xmlData.Detail.Common.CdHanbaiten);

            // 会社コード取得
            DataTable kaisyaDb = this.DbContext.IC9L09902.GetKaisyaCodeDb(xmlData.Detail.Common.CdHanbaiten);
            if (kaisyaDb == null || kaisyaDb.Rows.Count == 0)
            {
                throw new WebServiceException(ItemError.KaisyaDbError, ItemErrorMessage.KaisyaDbError);
            }
            string cdKaisya = kaisyaDb.Rows[0]["CD_KAISYA"].ToString();
            string cdTenpo = xmlData.Detail.Common.CdTenpo.PadRight(3, ' ');

            // 設定値マスタ取得APIを使用して「eケアWNG通知送信有無フラグ」を取得する
            string isPushSend = GetSetteingMasterValue(
                cdKaisya,
                cdTenpo,
                L0Constant.TVWL003MConst.L0.CdGmBlock,
                L0Constant.TVWL003MConst.L0.ECareWarningNotificationFlg.CdSetting,
                L0Constant.TVWL003MConst.L0.ECareWarningNotificationFlg.Off);

            if (!L0Constant.TVWL003MConst.L0.ECareWarningNotificationFlg.On.Equals(isPushSend))
            {
                // 送信する設定でない場合は処理終了
                throw new WebServiceException(ItemError.NotSendNotificationError, ItemErrorMessage.NotSendNotificationError);
            }

            // 設定値マスタ取得APIを使用して「eケアWNG通知再通知時間」を取得する
            string retryTimeSet = GetSetteingMasterValue(
                cdKaisya, 
                cdTenpo,
                L0Constant.TVWL003MConst.L0.CdGmBlock,
                L0Constant.TVWL003MConst.L0.ECareWarningNotificationReTryTime.CdSetting,
                "0");

            int retryTime = 0;
            if (!int.TryParse(retryTimeSet, out retryTime))
            {
                retryTime = 0;
            }
            string retry = DateTime.Now.AddMinutes(-retryTime).ToString("yyyy/MM/dd HH:mm:ss");

            List<IC9L09902ResponseXmlData.RootResultInformation> retList = new List<IC9L09902ResponseXmlData.RootResultInformation>();

            // ECareWarningInformation分処理を実施
            foreach (var eCareWngInfo in xmlData.Detail.ECareWarningInformationList.ECareWarningInformation)
            {
                IC9L09902ResponseXmlData.RootResultInformation info = new IC9L09902ResponseXmlData.RootResultInformation();

                try
                {
                    // 入力チェック
                    CheckWngInfoItems(eCareWngInfo);

                    // Push処理
                    SendPush(eCareWngInfo, cdKaisya, cdTenpo, retry);

                    info.NoYouKyu = eCareWngInfo.NoYouKyu;
                    info.ResultCode = WebServiceUtil.Succeed;
                }
                catch (WebServiceException wex)
                {
                    info.NoYouKyu = eCareWngInfo.NoYouKyu;
                    info.ResultCode = wex.ResultCode;
                    info.Message = wex.Message;
                }
                catch (Exception ex)
                {
                    info.NoYouKyu = eCareWngInfo.NoYouKyu;
                    info.ResultCode = WebServiceUtil.SystemError;
                    info.Message = ex.Message;
                }

                retList.Add(info);
            }

            return retList;
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="ret">処理結果クラスのリスト</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L09902ResponseXmlData CreateResponseXml(List<IC9L09902ResponseXmlData.RootResultInformation> ret, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L09902ResponseXmlData response = new IC9L09902ResponseXmlData();

            // Headerクラスに値をセット
            IC9L09902ResponseXmlData.RootHead head = new IC9L09902ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラスに値をセット
            IC9L09902ResponseXmlData.RootDetail detail = new IC9L09902ResponseXmlData.RootDetail();
            detail.ResultInformationList = new IC9L09902ResponseXmlData.RootResultInformationList();
            detail.ResultInformationList.ResultInformation = ret;

            // Header,Detailにセットした値をResponseに反映
            response.Head = head;
            response.Detail = detail;

            return response;
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// commonタグの各項目のチェックを行う
        /// </summary>
        /// <param name="xml">xmlデータ</param>
        private void CheckCommonItems(IC9L09902RequestXmlData xml)
        {
            // 販売店コード
            WebServiceUtil.CheckItemValue(xml.Detail.Common.CdHanbaiten, ItemID.CdHanbaiten, WebServiceUtil.ItemType.MANDATORY, ItemSize.CdHanbaiten, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(xml.Detail.Common.CdTenpo, ItemID.CdTenpo, WebServiceUtil.ItemType.MANDATORY, ItemSize.CdTenpo, WebServiceUtil.ValueType.OTHER);
        }

        /// <summary>
        /// commonタグの各項目のチェックを行う
        /// </summary>
        /// <param name="xml">xmlデータ</param>
        private void CheckWngInfoItems(IC9L09902RequestXmlData.RootECareWarningInformation info)
        {
            // 要求No
            WebServiceUtil.CheckItemValue(info.NoYouKyu, ItemID.NoYouKyu, WebServiceUtil.ItemType.MANDATORY, ItemSize.NoYouKyu, WebServiceUtil.ValueType.OTHER);

            // お客様名カナ
            WebServiceUtil.CheckItemValue(info.KnOkyakumei, ItemID.KnOkyakumei, WebServiceUtil.ItemType.MANDATORY, ItemSize.KnOkyakumei, WebServiceUtil.ValueType.OTHER);

            // お客様名漢字1
            WebServiceUtil.CheckItemValue(info.KjOkyakumei1, ItemID.KjOkyakumei1, WebServiceUtil.ItemType.MANDATORY, ItemSize.KjOkyakumei1, WebServiceUtil.ValueType.OTHER);

            // お客様名漢字2
            WebServiceUtil.CheckItemValue(info.KjOkyakumei2, ItemID.KjOkyakumei2, WebServiceUtil.ItemType.OPTIONAL, ItemSize.KjOkyakumei2, WebServiceUtil.ValueType.OTHER);

            // 車名
            WebServiceUtil.CheckItemValue(info.KjSyamei, ItemID.KjSyamei, WebServiceUtil.ItemType.MANDATORY, ItemSize.KjSyamei, WebServiceUtil.ValueType.OTHER);

            // 登録No陸支コード
            WebServiceUtil.CheckItemValue(info.CdNoRikusi, ItemID.CdNoRikusi, WebServiceUtil.ItemType.MANDATORY, ItemSize.CdNoRikusi, WebServiceUtil.ValueType.OTHER);

            // 登録No陸支名称
            WebServiceUtil.CheckItemValue(info.KjNoRikusi, ItemID.KjNoRikusi, WebServiceUtil.ItemType.MANDATORY, ItemSize.KjNoRikusi, WebServiceUtil.ValueType.OTHER);

            // 登録No車種区分
            WebServiceUtil.CheckItemValue(info.KbNoSyasyu, ItemID.KbNoSyasyu, WebServiceUtil.ItemType.MANDATORY, ItemSize.KbNoSyasyu, WebServiceUtil.ValueType.OTHER);

            // 登録No業態コード
            WebServiceUtil.CheckItemValue(info.CdNoGyotai, ItemID.CdNoGyotai, WebServiceUtil.ItemType.MANDATORY, ItemSize.CdNoGyotai, WebServiceUtil.ValueType.OTHER);

            // 登録No整理番号
            WebServiceUtil.CheckItemValue(info.NoNoSeiri, ItemID.NoNoSeiri, WebServiceUtil.ItemType.MANDATORY, ItemSize.NoNoSeiri, WebServiceUtil.ValueType.OTHER);

            // WarningDetailListタグが無い場合は、必須エラーとする
            if (info.WarningDetailList == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.WarningDetailList, WebServiceUtil.ErrorTypeMessage.Necessary);
	        }

            // WarningDetailタグが無い場合は、必須エラーとする
            if (info.WarningDetailList.WarningDetail == null
             || info.WarningDetailList.WarningDetail.Count() == 0)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.WarningDetail, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            foreach (var wngDetail in info.WarningDetailList.WarningDetail)
            {
                // WNG情報明細連番
                WebServiceUtil.CheckItemValue(wngDetail.NoMeisai, ItemID.NoMeisai, WebServiceUtil.ItemType.OPTIONAL, ItemSize.NoMeisai, WebServiceUtil.ValueType.OTHER);

                // 判定
                WebServiceUtil.CheckItemValue(wngDetail.MjHantei, ItemID.MjHantei, WebServiceUtil.ItemType.OPTIONAL, ItemSize.MjHantei, WebServiceUtil.ValueType.OTHER);

                // 判定ランク
                WebServiceUtil.CheckItemValue(wngDetail.MjHanteiRank, ItemID.MjHanteiRank, WebServiceUtil.ItemType.OPTIONAL, ItemSize.MjHanteiRank, WebServiceUtil.ValueType.OTHER);

                // ワーニング内容
                WebServiceUtil.CheckItemValue(wngDetail.MjWarning, ItemID.MjWarning, WebServiceUtil.ItemType.OPTIONAL, ItemSize.MjWarning, WebServiceUtil.ValueType.OTHER);
            }
        }

        /// <summary>
        /// 設定値マスタより値を取得
        /// </summary>
        /// <param name="cdGmBlock">業務ブロックコード</param>
        /// <param name="cdSetting">設定値コード</param>
        /// <param name="defaultValue">デフォルト値(値未設定時等に指定する)</param>
        /// <returns></returns>
        private string GetSetteingMasterValue(string cdKaisya, string cdTempo, string cdGmBlock, string cdSetting, string defaultValue)
        {
            var settingData = this.ServiceContext.SettingMaster.GetSettingMaster(cdKaisya, cdTempo, cdGmBlock, cdSetting);

            if (settingData == null || string.IsNullOrWhiteSpace(settingData.SettingValue))
            {
                Log.Warn(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK={1}, CD_SETTING={2}]",
                    MethodBase.GetCurrentMethod().Name, cdGmBlock, cdSetting));

                return defaultValue;
            }

            return settingData.SettingValue.Trim();
        }

        /// <summary>
        /// AppleWatchへの通知を実施する
        /// </summary>
        /// <param name="info">xmlデータ</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTempo">店舗コード</param>
        /// <param name="retryTime">再通知判定時間</param>
        private void SendPush(IC9L09902RequestXmlData.RootECareWarningInformation info, string cdKaisya, string cdTempo, string retryTime) 
        { 
            // 通知対象か判定
            DataTable wngRireki = this.DbContext.IC9L09902.GetECareWarningRireki(cdKaisya, cdTempo, info.NoYouKyu, retryTime);
            if (wngRireki != null && wngRireki.Rows.Count > 0)
            {
                throw new WebServiceException(ItemError.NotifiedError, ItemErrorMessage.NotifiedError);
            }

            // 担当営業取得
            string tantoCode = string.Empty;
            string tantoName = string.Empty;
            DataTable tanto = this.DbContext.IC9L09902.GetTantoEigyo(cdKaisya, info.CdNoRikusi, info.KbNoSyasyu, info.CdNoGyotai, info.NoNoSeiri);
            if (tanto != null && tanto.Rows.Count > 0)
            {
                tantoCode = tanto.Rows[0]["CD_HANSTAFF"].ToString();
                tantoName = tanto.Rows[0]["KJ_SYAINMEI"].ToString().TrimEnd();
            }

            // eケアウォーニング通知履歴の作成/更新
            this.DbContext.IC9L09902.CreateOrUpdateECareWarningRireki(cdKaisya, cdTempo, info.NoYouKyu);

            // AppleWatchへの通知
            Log.Info("eCareWarning通知 共通PushAPI Call Start");
            Dictionary<string, string> parma = CreatePushParameter(info, tantoCode, tantoName);
            this.ServiceContext.GeneralPurposeNotification.Notify(cdKaisya, cdTempo.PadRight(3, ' '), ECareWngPushParam.PushId, parma);
            Log.Info("eCareWarning通知 共通PushAPI Call End");
        }

        /// <summary>
        /// Push用パラメータ作成
        /// </summary>
        /// <param name="info">xmlデータ</param>
        /// <param name="cdTanto">営業担当ＣＤ</param>
        /// <param name="mjTanto">営業担当名</param>
        /// <returns>Push用パラメータ</returns>
        private Dictionary<string, string> CreatePushParameter(IC9L09902RequestXmlData.RootECareWarningInformation info, string cdTanto, string mjTanto)
        {
            // パラメータ配列
            Dictionary<string, string> param = new Dictionary<string, string>();

            // 要求No
            param[ECareWngPushParam.ReqNo] = info.NoYouKyu;
            
            // 顧客表示名称(カナ)
            param[ECareWngPushParam.KanaMei] = info.KnOkyakumei;

            // 顧客表示名称(漢字)
            string kanji1 = string.IsNullOrWhiteSpace(info.KjOkyakumei1) ? string.Empty : info.KjOkyakumei1;
            string kanji2 = string.IsNullOrWhiteSpace(info.KjOkyakumei2) ? string.Empty : info.KjOkyakumei2;
            param[ECareWngPushParam.KanjiMei] = info.KjOkyakumei1 + info.KjOkyakumei2;

            // 車種
            param[ECareWngPushParam.Syasyu] = info.KjSyamei;
            
            // 車番
            param[ECareWngPushParam.Syaban] = info.NoNoSeiri.PadLeft(4, '0');

            string suffix = string.Empty;
            for (int i = 0; i < info.WarningDetailList.WarningDetail.Count(); i++)
            {
                suffix = (i + 1).ToString();
                // 判定
                param[ECareWngPushParam.Hantei + suffix] =
                    string.IsNullOrWhiteSpace(info.WarningDetailList.WarningDetail[i].MjHantei) ? string.Empty : info.WarningDetailList.WarningDetail[i].MjHantei;
                // 判定ランク
                param[ECareWngPushParam.Lank + suffix] =
                    string.IsNullOrWhiteSpace(info.WarningDetailList.WarningDetail[i].MjHanteiRank) ? string.Empty : info.WarningDetailList.WarningDetail[i].MjHanteiRank;
                // ワーニング内容
                param[ECareWngPushParam.Wng + suffix] =
                    string.IsNullOrWhiteSpace(info.WarningDetailList.WarningDetail[i].MjWarning) ? string.Empty : info.WarningDetailList.WarningDetail[i].MjWarning;
            }

            // ワーニング総数
            param[ECareWngPushParam.WngTotalCount] = info.WarningDetailList.WarningDetail.Count().ToString();

            // 営業担当ＣＤ
            param[ECareWngPushParam.TantoCode] = cdTanto;
            
            // 営業担当名
            param[ECareWngPushParam.TantoName] = mjTanto;

            return param;
        }

        #endregion
    }
}
