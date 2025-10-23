using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Lexus.Omotenashi.L0Biz.Util;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// お出迎え回答受信IFの要求XMLをチェックし、有効な値を抽出して保持するデータクラス。
    /// </summary>
    public class IC9L20134RequestXmlData
    {
        #region 公開プロパティ

        /// <summary>
        /// 送信日付
        /// </summary>
        public string TransmissionDate { get; private set; }

        /// <summary>
        /// 販売店コード
        /// </summary>
        public string HanbaitenCode { get; private set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string KaisyaCode { get; private set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string TenpoCode { get; private set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public string NotifyVisitId { get; private set; }

        /// <summary>
        /// お出迎えスタッフコード
        /// </summary>
        public string WelcomeStaffCode { get; private set; }

        /// <summary>
        /// お出迎えスタッフ名
        /// </summary>
        public string WelcomeStaffName { get; private set; }

        /// <summary>
        /// キャンセルフラグ
        /// </summary>
        public string FgCancel { get; private set; }

        #endregion
        
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// XMLオブジェクトを受け取り、値のチェック・抽出を行い、プロパティに保持する。
        /// </summary>
        public IC9L20134RequestXmlData(XDocument xmlDocument)
        {
            LoadData(xmlDocument);
            CheckData();
        }

        #endregion

        #region 公開定数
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
            /// 来店通知ID
            /// </summary>
            public static readonly string NotifyVisitId = "004";

            /// <summary>
            /// お出迎えスタッフコード
            /// </summary>
            public static readonly string WelcomeStaffCode = "005";

            /// <summary>
            /// お出迎えスタッフ名
            /// </summary>
            public static readonly string WelcomeStaffName = "006";

            /// <summary>
            /// キャンセルフラグ
            /// </summary>
            public static readonly string FgCancel = "007";

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "008";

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
            /// 販売店コード
            /// </summary>
            public static readonly int HanbaitenCode = 5;

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly int KaisyaCode = 2;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int TenpoCode = 3;

            /// <summary>
            /// 来店通知ID
            /// </summary>
            public static readonly int NotifyVisitId = 10;

            /// <summary>
            /// お出迎えスタッフコード
            /// </summary>
            public static readonly int WelcomeStaffCode = 6;

            /// <summary>
            /// お出迎えスタッフ名
            /// </summary>
            public static readonly int WelcomeStaffName = 45;

            /// <summary>
            /// キャンセルフラグ
            /// </summary>
            public static readonly int FgCancel = 1;
        }
        #endregion

        #region 非公開関数

        /// <summary>
        /// XMLオブジェクトからプロパティに値を設定する。
        /// </summary>
        /// <param name="dataXml">XMLオブジェクト</param>
        private void LoadData(XDocument dataXml)
        {
            // Headノードの値設定
            XElement headNode = WebServiceUtil.Track(dataXml, "Request", "Head");
            TransmissionDate = WebServiceUtil.Value(WebServiceUtil.Track(headNode, "TransmissionDate"));

            // Detailノードの値設定
            XElement detailNode = WebServiceUtil.Track(dataXml, "Request", "Detail");
            KaisyaCode = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "CdKaisya"));
            HanbaitenCode = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "CdHanbaiten"));
            TenpoCode = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "CdTenpo"));
            NotifyVisitId = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "CdNotifyVisit"));
            WelcomeStaffCode = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "CdWelcomeStaff"));
            WelcomeStaffName = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "MjWelcomeStaff"));
            FgCancel = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "FgCancel"));
        }

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする。
        /// </summary>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        private void CheckData()
        {
            // 送信日付
            WebServiceUtil.CheckItemValue(TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            // 販売店コード
            WebServiceUtil.CheckItemValue(HanbaitenCode, ItemID.HanbaitenCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.HanbaitenCode, WebServiceUtil.ValueType.OTHER);

            // 会社コード
            WebServiceUtil.CheckItemValue(KaisyaCode, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(TenpoCode, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            // 来店通知ID
            WebServiceUtil.CheckItemValue(NotifyVisitId, ItemID.NotifyVisitId, WebServiceUtil.ItemType.MANDATORY, ItemSize.NotifyVisitId, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);

            // お出迎えスタッフコード
            WebServiceUtil.CheckItemValue(WelcomeStaffCode, ItemID.WelcomeStaffCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.WelcomeStaffCode, WebServiceUtil.ValueType.OTHER);

            // お出迎えスタッフ名
            WebServiceUtil.CheckItemValue(WelcomeStaffName, ItemID.WelcomeStaffName, WebServiceUtil.ItemType.MANDATORY, ItemSize.WelcomeStaffName, WebServiceUtil.ValueType.OTHER);

            // キャンセルフラグ
            WebServiceUtil.CheckItemValue(FgCancel, ItemID.FgCancel, WebServiceUtil.ItemType.OPTIONAL, ItemSize.FgCancel, WebServiceUtil.ValueType.OTHER);
        }

        #endregion
    }
}
