using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// eケアウォーニング通知IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L09902Response.xsd")]
    public class IC9L09902ResponseXmlData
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
            /// ResultInformationListタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultInformationList", IsNullable = false)]
            public RootResultInformationList ResultInformationList { get; set; }
        }

        /// <summary>
        /// ResultInformationListタグ用クラス
        /// </summary>
        public class RootResultInformationList
        {
            /// <summary>
            /// ResultInformationタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultInformation", IsNullable = false)]
            public List<RootResultInformation> ResultInformation { get; set; }
        }

        /// <summary>
        /// ResultInformationタグ用クラス
        /// </summary>
        public class RootResultInformation
        {
            /// <summary>
            /// NoYouKyuタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoYouKyu", IsNullable = false)]
            public string NoYouKyu { get; set; }

            /// <summary>
            /// ResultCodeタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultCode", IsNullable = false)]
            public string ResultCode { get; set; }

            /// <summary>
            /// Messageタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = false)]
            public string Message { get; set; }
        }
    }
}
