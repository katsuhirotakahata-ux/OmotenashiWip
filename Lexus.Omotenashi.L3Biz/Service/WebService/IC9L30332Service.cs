using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz;         
using Lexus.Omotenashi.L0Biz.Util;   
using Lexus.Omotenashi.L3Biz.Models; 
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;

namespace Lexus.Omotenashi.L3Biz.Service
{
    /// <summary>
    /// 作業通知別ウォッチ表示選択状態登録サービス
    /// </summary>
    class IC9L30332Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30332Service
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30332";

        /// <summary>
        /// 初期化処理を行います。
        /// </summary>
        /// <param name="context">サービスコンテキスト</param>
        public IC9L30332Service(L3ServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 入力XML共通の属性項目ごとのエラーコード
        /// </summary>
        public static class ItemID
        {
            /// <summary>
            /// 送信日付
            /// </summary>
            public static readonly string TransmissionDate = "001";

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly string KaisyaCode = "002";

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly string TenpoCode = "003";

            /// <summary>
            /// 社員コード
            /// </summary>
            public static readonly string ShainCode = "004";

            /// <summary>
            /// 作業通知コード
            /// </summary>
            public static readonly string WorkNotificationCode = "005";

            /// <summary>
            /// 選択フラグ
            /// </summary>
            public static readonly string Selection = "006";

            /// <summary>
            /// SMBサービス通知選択フラグ
            /// </summary>
            public static readonly string SmbServiceNotification = "007";

            /// <summary>
            /// 洗車通知選択フラグ
            /// </summary>
            public static readonly string WashNotification = "008";

            /// <summary>
            /// 担当顧客のみ通知選択フラグ
            /// </summary>
            public static readonly string OwnAssignedOnlyNotification = "009";

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "010";
        }

        /// <summary>
        /// 入力XML共通の属性項目ごとのサイズ
        /// </summary>
        public static class ItemSize
        {
            /// <summary>
            /// 送信日付
            /// </summary>
            public static readonly int TransmissionDate = 19;

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly int KaisyaCode = 2;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int TenpoCode = 3;

            /// <summary>
            /// 社員コード
            /// </summary>
            public static readonly int ShainCode = 6;

            /// <summary>
            /// 作業通知コード
            /// </summary>
            public static readonly int WorkNotificationCode = 2;

            /// <summary>
            /// 選択フラグ
            /// </summary>
            public static readonly int Selection = 1;

            /// <summary>
            /// SMBサービス通知選択フラグ
            /// </summary>
            public static readonly int SmbServiceNotification = 1;

            /// <summary>
            /// 洗車通知選択フラグ
            /// </summary>
            public static readonly int WashNotification = 1;

            /// <summary>
            /// 担当顧客のみ通知選択フラグ
            /// </summary>
            public static readonly int OwnAssignedOnlyNotification = 1;

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly int HanbaitenCode = 5;
        }

        /// <summary>
        /// 成否を表す定数
        /// </summary>
        public static class BOOL
        {
            /// <summary>
            /// False
            /// </summary>
            public static readonly string False = "0";

            /// <summary>
            /// True
            /// </summary>
            public static readonly string True = "1";

            /// <summary>
            /// 成否の取りうる値の範囲
            /// </summary>
            public static string[] Range
            {
                get
                {
                    return new string[] { False, True };
                }
            }
        }

        /// <summary>
        /// 作業通知コード
        /// </summary>
        private static class WORK_NOTICE_CODE
        {
            /// <summary>
            /// 作業完了
            /// </summary>
            public const string Complete = "1";

            /// <summary>
            /// 作業遅延
            /// </summary>
            public const string Delayed = "2";

            /// <summary>
            /// 再呈茶
            /// </summary>
            public const string PresentingTea = "3";

            /// <summary>
            /// 作業完了前
            /// </summary>
            public const string BeforeComplete = "4";

            /// <summary>
            /// すべて
            /// </summary>
            public static string[] AllArray { get; } = new string[] { Complete, Delayed, PresentingTea, BeforeComplete };
        }


        /// <summary>
        /// 作業通知別ウォッチ表示選択状態登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="dataList">データリスト</param>
        public void RegisterWorkNotificationWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, List<IC9L30332RequestXmlData.WorkNotificationWatchDisplaySelection> dataList)
        {
            DbContext.IC9L30332.DeleteWorkNotificationWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd);

            if (dataList == null)
            {
                return;
            }

            foreach (IC9L30332RequestXmlData.WorkNotificationWatchDisplaySelection data in dataList)
            {
                DbContext.IC9L30332.InsertWorkNotificationWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd, data.WorkNotificationCode, data.Selection, data.SmbServiceNotification, data.WashNotification, data.OwnAssignedOnlyNotification);
            }
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30332ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate)
        {
            return new IC9L30332ResponseXmlData
            {
                Head = new IC9L30332ResponseXmlData.RootHead()
                {
                    ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                    TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
                },
                Detail = new IC9L30332ResponseXmlData.RootDetail
                {
                    Common = new IC9L30332ResponseXmlData.DetailCommon()
                    {
                        ResultCode = retCode,
                        Message = msg
                    }
                }
            };
        }

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckXmlData(IC9L30332RequestXmlData xmlData)
        {
            if (xmlData.Head == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.TransmissionDate, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            if (xmlData.Detail == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.KaisyaCode, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            WebServiceUtil.CheckItemValue(xmlData.Detail.CdHanbaiten, ItemID.HanbaitenCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.HanbaitenCode, WebServiceUtil.ValueType.OTHER);
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdShain, ItemID.ShainCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.ShainCode, WebServiceUtil.ValueType.OTHER);

            if (xmlData.Detail.WorkNotificationWatchDisplaySelectionListModel?.WorkNotificationWatchDisplaySelectionList != null)
            {
                foreach (IC9L30332RequestXmlData.WorkNotificationWatchDisplaySelection data in xmlData.Detail.WorkNotificationWatchDisplaySelectionListModel.WorkNotificationWatchDisplaySelectionList)
                {
                    WebServiceUtil.CheckItemValue(data.WorkNotificationCode, ItemID.WorkNotificationCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.WorkNotificationCode, WebServiceUtil.ValueType.RANGE, WORK_NOTICE_CODE.AllArray);
                    WebServiceUtil.CheckItemValue(data.Selection, ItemID.Selection, WebServiceUtil.ItemType.MANDATORY, ItemSize.Selection, WebServiceUtil.ValueType.RANGE, BOOL.Range);
                    WebServiceUtil.CheckItemValue(data.SmbServiceNotification, ItemID.SmbServiceNotification, WebServiceUtil.ItemType.MANDATORY, ItemSize.SmbServiceNotification, WebServiceUtil.ValueType.RANGE, BOOL.Range);
                    WebServiceUtil.CheckItemValue(data.WashNotification, ItemID.WashNotification, WebServiceUtil.ItemType.MANDATORY, ItemSize.WashNotification, WebServiceUtil.ValueType.RANGE, BOOL.Range);
                    WebServiceUtil.CheckItemValue(data.OwnAssignedOnlyNotification, ItemID.OwnAssignedOnlyNotification, WebServiceUtil.ItemType.MANDATORY, ItemSize.OwnAssignedOnlyNotification, WebServiceUtil.ValueType.RANGE, BOOL.Range);
                }
            }
        }

    }
}
