using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 工程別ウォッチ表示選択状態登録サービス
    /// </summary>
    class IC9L00305Service : BaseService<L0ServiceContext, L0DbAccessContext>, IIC9L00305Service
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L00305";

        /// <summary>
        /// 初期化処理を行います。
        /// </summary>
        /// <param name="context">サービスコンテキスト</param>
        public IC9L00305Service(L0ServiceContext context) : base(context)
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
            /// 工程コード
            /// </summary>
            public static readonly string ProcessCode = "005";

            /// <summary>
            /// 選択フラグ
            /// </summary>
            public static readonly string Selection = "006";

            /// <summary>
            /// 通知選択フラグ
            /// </summary>
            public static readonly string Notification = "007";

            /// <summary>
            /// 担当顧客のみ通知選択フラグ
            /// </summary>
            public static readonly string OwnAssignedOnly = "008";

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "009";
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
            /// 工程コード
            /// </summary>
            public static readonly int ProcessCode = 2;

            /// <summary>
            /// 選択フラグ
            /// </summary>
            public static readonly int Selection = 1;

            /// <summary>
            /// 通知選択フラグ
            /// </summary>
            public static readonly int Notification = 1;

            /// <summary>
            /// 担当顧客のみ通知選択フラグ
            /// </summary>
            public static readonly int OwnAssignedOnly = 1;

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
        /// 工程別ウォッチ表示選択状態登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="dataList">データリスト</param>
        public void RegisterProcessWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, List<IC9L00305RequestXmlData.ProcessWatchDisplaySelection> dataList)
        {
            DbContext.IC9L00305Repository.DeleteProcessWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd);

            if (dataList == null)
            {
                return;
            }

            foreach (IC9L00305RequestXmlData.ProcessWatchDisplaySelection data in dataList)
            {
                DbContext.IC9L00305Repository.InsertProcessWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd, data.ProcessCode, data.Selection, data.Notification, data.OwnAssignedOnly);
            }
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L00305ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate)
        {
            return new IC9L00305ResponseXmlData
            {
                Head = new IC9L00305ResponseXmlData.RootHead()
                {
                    ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                    TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
                },
                Detail = new IC9L00305ResponseXmlData.RootDetail
                {
                    Common = new IC9L00305ResponseXmlData.DetailCommon()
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
        public void CheckXmlData(IC9L00305RequestXmlData xmlData)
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

            if (xmlData.Detail.ProcessWatchDisplaySelectionListModel?.ProcessWatchDisplaySelectionList != null)
            {
                foreach (IC9L00305RequestXmlData.ProcessWatchDisplaySelection data in xmlData.Detail.ProcessWatchDisplaySelectionListModel.ProcessWatchDisplaySelectionList)
                {
                    WebServiceUtil.CheckItemValue(data.ProcessCode, ItemID.ProcessCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.ProcessCode, WebServiceUtil.ValueType.OTHER);
                    WebServiceUtil.CheckItemValue(data.Selection, ItemID.Selection, WebServiceUtil.ItemType.MANDATORY, ItemSize.Selection, WebServiceUtil.ValueType.RANGE, BOOL.Range);
                    WebServiceUtil.CheckItemValue(data.Notification, ItemID.Notification, WebServiceUtil.ItemType.MANDATORY, ItemSize.Notification, WebServiceUtil.ValueType.RANGE, BOOL.Range);
                    WebServiceUtil.CheckItemValue(data.OwnAssignedOnly, ItemID.OwnAssignedOnly, WebServiceUtil.ItemType.MANDATORY, ItemSize.OwnAssignedOnly, WebServiceUtil.ValueType.RANGE, BOOL.Range);
                }
            }
        }

    }
}
