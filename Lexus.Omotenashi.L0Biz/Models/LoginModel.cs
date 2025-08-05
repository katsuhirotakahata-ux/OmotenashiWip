using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class LoginModel
    {
        public string Id { get; set; }
        public string Password { get; set; }
        public string ReturnUrl { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// iPhone_ログインAPIの要求を格納するクラス
    /// </summary>
    /// <remarks>XML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Request")]
    public class AC9L09902RequestXmlData
    {
        /// <summary>
        /// HEADタグ
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        public RootHead Head { get; set; }

        /// <summary>
        /// DETAILタグ
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
        public RootDetail Detail { get; set; }

        /// <summary>
        /// Headタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class RootHead
        {
            /// <summary>
            /// TransmissionDateタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            public string TransmissionDate { get; set; }
        }

        /// <summary>
        /// Detailタグ用クラス
        /// </summary>
        public class RootDetail
        {
            /// <summary>
            /// UserIdタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "UserId", IsNullable = false)]
            public string UserId { get; set; }
        }
    }

    /// <summary>
    /// iPhone_ログインAPIの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/AC9L09902Response.xsd")]
    public class AC9L09902ResponseXmlData
    {
        /// <summary>
        /// HEADタグ
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        public RootHead Head { get; set; }

        /// <summary>
        /// DETAILタグ
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
        public RootDetail Detail { get; set; }

        /// <summary>
        /// Headタグ用クラス
        /// </summary>
        public class RootHead
        {
            /// <summary>
            /// ReceivedDateタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
            public string ReceivedDate { get; set; }

            /// <summary>
            /// TransmissionDateタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            public string TransmissionDate { get; set; }
        }

        /// <summary>
        /// Detailタグ用クラス
        /// </summary>
        public class RootDetail
        {
            /// <summary>
            /// ResultCodeタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultCode", IsNullable = false)]
            public int ResultCode { get; set; }

            /// <summary>
            /// Messageタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = false)]
            public string Message { get; set; }
            /// <summary>
            /// CdKaisyaタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdKaisya", IsNullable = false)]
            public string CdKaisya { get; set; }

            /// <summary>
            /// CdSyainタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdSyain", IsNullable = false)]
            public string CdSyain { get; set; }
            /// <summary>
            /// KjSyainmeiタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KjSyainmei", IsNullable = false)]
            public string KjSyainMei { get; set; }

            /// <summary>
            /// CdSyozokuTenpoタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdSyozokuTenpo", IsNullable = false)]
            public string CdSyozoTen { get; set; }
            /// <summary>
            /// CdDealerタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdDealer", IsNullable = false)]
            public string CdDealer { get; set; }

            /// <summary>
            /// CdHanbaitenタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdHanbaiten", IsNullable = false)]
            public string CdHanbaiten { get; set; }

            /// <summary>
            /// FgFutaタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FgFuta", IsNullable = false)]
            public string FgFuta { get; set; }

            /// <summary>
            /// MenuUrlタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MenuUrl", IsNullable = false)]
            public string MenuUrl { get; set; }

            /// <summary>
            /// TutiListUrlタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TutiListUrl", IsNullable = false)]
            public string TutiListUrl { get; set; }

            /// <summary>
            /// TutiConfigUrlタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TutiConfigUrl", IsNullable = false)]
            public string TutiConfigUrl { get; set; }
        }
    }
}
