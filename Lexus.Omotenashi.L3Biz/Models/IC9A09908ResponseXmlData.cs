using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9A09908_ロケ情報取得IFの応答用XMLのIFクラス
    /// HTTP://10.160.92.28:11000/A0/08/IC9A09908.asmx/GetLocationInfo																
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [XmlRoot("Response")]
    public class IC9A09908ResponseXmlData
    {
        /// <summary>
        /// Headタグの定義
        /// </summary>
        /// <remarks></remarks>
        private RootHead outHead;

        /// <summary>
        /// Detailタグの定義
        /// </summary>
        /// <remarks></remarks>
        private RootDetail outDetail;

        /// <summary>
        /// Headerタグ用プロパティ
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        [XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        public RootHead Head
        {
            get { return outHead; }
            set { outHead = value; }
        }

        /// <summary>
        /// Detailタグ用プロパティ
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        [XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
        public RootDetail Detail
        {
            get { return outDetail; }
            set { outDetail = value; }
        }

        /// <summary>
        /// Headタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class RootHead
        {
            /// <summary>
            /// ReceivedDateタグの定義
            /// </summary>
            [XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
            public string ReceivedDate { get; set; }

            /// <summary>
            /// TransmissionDateタグの定義
            /// </summary>
            [XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            public string TransmissionDate { get; set; }
        }

        /// <summary>
        /// Detailタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class RootDetail
        {
            /// <summary>
            /// Commonタグの定義
            /// </summary>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            public DetailCommon Common { get; set; }

            /// <summary>
            /// LocationInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "LocationInfo", IsNullable = false)]
            public LocationInfo LocationInfo { get; set; }
        }

        /// <summary>
        /// Commonタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class DetailCommon
        {
            /// <summary>
            /// ResultIdタグの定義
            /// </summary>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "ResultId", IsNullable = false)]
            public string ResultId { get; set; }

            /// <summary>
            /// Messageタグの定義
            /// </summary>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Message", IsNullable = true)]
            public string Message { get; set; }
        }

        /// <summary>
        /// LocationInfoタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class LocationInfo
        {
            /// <summary>
            /// CdKaisyaタグの定義
            /// </summary>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CdKaisya", IsNullable = false)]
            private string CdKaisya { get; set; }

            /// <summary>
            /// CdTenpoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CdTenpo", IsNullable = false)]
            private string CdTenpo { get; set; }

            /// <summary>
            /// NoYoyakuIdタグの定義
            /// </summary>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "NoYoyakuId", IsNullable = false)]
            public string NoYoyakuId { get; set; }

            /// <summary>
            /// Locationタグの定義
            /// </summary>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Location", IsNullable = false)]
            public string Location { get; set; }
        }

        /// <summary>
        /// リターンコード定義
        /// </summary>
        public enum IC9A09908ResultId
        {
            /// <summary>
            /// 正常終了
            /// </summary>
            SUCCESS = 0,

            /// <summary>
            /// XMLエラー
            /// </summary>
            ERR_XML = 1000,

            /// <summary>
            /// 項目必須エラー 
            /// </summary>
            ERR_ARG = 2000,

            /// <summary>
            /// 0件エラー 
            /// </summary>
            ERR_NOT_FOUND = 3000,

            /// <summary>
            /// システムエラー
            /// </summary>
            ERR_SYSTEM = 9999
        }

        /// <summary>
        /// ロケ情報取得結果なし
        /// </summary>
        public static readonly string LOCATION_NOT_FOND = "-";

        /// <summary>
        /// ロケ情報取得エラー
        /// </summary>
        public static readonly string LOCATION_ERROR = "?";
    }
}
