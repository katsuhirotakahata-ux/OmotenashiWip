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
    /// 店内エリア別ウォッチ表示選択状態登録サービス
    /// </summary>
    class IC9L30328Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30328Service
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30328";

        /// <summary>
        /// 初期化処理を行います。
        /// </summary>
        /// <param name="context">サービスコンテキスト</param>
        public IC9L30328Service(L3ServiceContext context) : base(context)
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
            /// 店内エリアコード
            /// </summary>
            public static readonly string AreaCode = "005";

            /// <summary>
            /// 選択フラグ
            /// </summary>
            public static readonly string Selection = "006";

            /// <summary>
            /// 作業通知選択フラグ
            /// </summary>
            public static readonly string WorkNotiection = "007";

            /// <summary>
            /// 店内移動通知選択フラグ
            /// </summary>
            public static readonly string FlorMove = "008";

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
            /// 店内エリアコード
            /// </summary>
            public static readonly int AreaCode = 2;

            /// <summary>
            /// 選択フラグ
            /// </summary>
            public static readonly int Selection = 1;

            /// <summary>
            /// 作業通知選択フラグ
            /// </summary>
            public static readonly int WorkNotiection = 1;

            /// <summary>
            /// 店内移動通知選択フラグ
            /// </summary>
            public static readonly int FlorMove = 1;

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
        /// 店内エリア別ウォッチ表示選択状態登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="dataList">データリスト</param>
        public void RegisterInStoreAreaWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, List<IC9L30328RequestXmlData.InStoreAreaWatchDisplaySelection> dataList)
        {
            DbContext.IC9L30328.DeleteInStoreAreaWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd);

            if (dataList == null)
            {
                return;
            }

            foreach (IC9L30328RequestXmlData.InStoreAreaWatchDisplaySelection data in dataList)
            {
                DbContext.IC9L30328.InsertInStoreAreaWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd, data.AreaCode, data.Selection, data.WorkNotiection, data.FlorMove);
            }
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30328ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate)
        {
            return new IC9L30328ResponseXmlData
            {
                Head = new IC9L30328ResponseXmlData.RootHead()
                {
                    ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                    TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
                },
                Detail = new IC9L30328ResponseXmlData.RootDetail
                {
                    Common = new IC9L30328ResponseXmlData.DetailCommon()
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
        public void CheckXmlData(IC9L30328RequestXmlData xmlData)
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

            if (xmlData.Detail.InStoreAreaWatchDisplaySelectionListModel?.InStoreAreaWatchDisplaySelectionList != null)
            {
                foreach (IC9L30328RequestXmlData.InStoreAreaWatchDisplaySelection data in xmlData.Detail.InStoreAreaWatchDisplaySelectionListModel.InStoreAreaWatchDisplaySelectionList)
                {
                    WebServiceUtil.CheckItemValue(data.AreaCode, ItemID.AreaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.AreaCode, WebServiceUtil.ValueType.OTHER);
                    WebServiceUtil.CheckItemValue(data.Selection, ItemID.Selection, WebServiceUtil.ItemType.MANDATORY, ItemSize.Selection, WebServiceUtil.ValueType.RANGE, BOOL.Range);
                    WebServiceUtil.CheckItemValue(data.WorkNotiection, ItemID.WorkNotiection, WebServiceUtil.ItemType.MANDATORY, ItemSize.WorkNotiection, WebServiceUtil.ValueType.RANGE, BOOL.Range);
                    WebServiceUtil.CheckItemValue(data.FlorMove, ItemID.FlorMove, WebServiceUtil.ItemType.MANDATORY, ItemSize.FlorMove, WebServiceUtil.ValueType.RANGE, BOOL.Range);
                }
            }
        }
    }
}
