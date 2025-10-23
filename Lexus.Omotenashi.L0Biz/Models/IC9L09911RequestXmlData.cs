using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Util;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// IC9L09911_ai21運用情報連携登録IFの要求用XMLのIFクラス
    /// </summary>
    [System.Xml.Serialization.XmlRoot("Request", Namespace = "http://tempuri.org/IC9L09911Request.xsd")]
    public class IC9L09911RequestXmlData
    {
        #region 公開プロパティ

        /// <summary>
        /// 送信日付
        /// </summary>
        public string TransmissionDate { get; private set; }

        /// <summary>
        /// 接続状態
        /// </summary>
        public string ConnectionStatus { get; private set; }

        /// <summary>
        /// 結果更新時間
        /// </summary>
        public string UpdateDate { get; private set; }

        /// <summary>
        /// 販売店コード
        /// </summary>
        public string CdHanbaiten { get; private set; }

        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// XMLオブジェクトを受け取り、値のチェック・抽出を行い、プロパティに保持する。
        /// </summary>
        public IC9L09911RequestXmlData(XDocument xmlDocument)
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
            /// 接続状態
            /// </summary>
            public static readonly string ConnectionStatus = "002";

            /// <summary>
            /// 結果更新時間
            /// </summary>
            public static readonly string UpdateDate = "003";

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string CdHanbaiten = "004";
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
            /// 接続状態
            /// </summary>
            public static readonly int ConnectionStatus = 1;

            /// <summary>
            /// 結果更新時間
            /// </summary>
            public static readonly int UpdateDate = 19;

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly int CdHanbaiten = 5;
        }

        /// <summary>
        /// 接続状態区分
        /// </summary>
        public static class ConnectionStatusKbn
        {
            /// <summary>
            /// 接続状態　疎通OK
            /// </summary>
            public static readonly string Connect = "0";

            /// <summary>
            /// 接続状態　疎通NG
            /// </summary>
            public static readonly string UnConnect = "1";

            /// <summary>
            /// 接続状態区分の取りうる値の範囲
            /// </summary>
            public static string[] Range
            {
                get
                {
                    return new string[] { Connect, UnConnect };
                }
            }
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
            ConnectionStatus = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "ConnectionStatus"));
            UpdateDate = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "UpdateDate"));
            CdHanbaiten = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "CdHanbaiten"));
        }

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする。
        /// </summary>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        private void CheckData()
        {
            // 送信日付
            WebServiceUtil.CheckItemValue(TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            // 接続状態
            WebServiceUtil.CheckItemValue(ConnectionStatus, ItemID.ConnectionStatus, WebServiceUtil.ItemType.MANDATORY, ItemSize.ConnectionStatus, WebServiceUtil.ValueType.RANGE, ConnectionStatusKbn.Range);

            // 結果更新時間
            WebServiceUtil.CheckItemValue(UpdateDate, ItemID.UpdateDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.UpdateDate, WebServiceUtil.ValueType.DATETIME);

            // 販売店コード
            WebServiceUtil.CheckItemValue(CdHanbaiten, ItemID.CdHanbaiten, WebServiceUtil.ItemType.MANDATORY, ItemSize.CdHanbaiten, WebServiceUtil.ValueType.OTHER);
        }

        #endregion
    }
}
