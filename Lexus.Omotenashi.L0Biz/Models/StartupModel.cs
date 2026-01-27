
namespace Lexus.Omotenashi.L0Biz.Models
{
    public class StartupModel
    {
        /// <summary>
        /// 応答用XMLのIFクラス
        /// </summary>
        /// <remarks>応答用のXML情報を格納するクラス</remarks>
        [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/StartupResponse.xsd")]
        public class StartupResponseXmlData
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
                public string ResultCode { get; set; }

                /// <summary>
                /// Tokenタグ
                /// </summary>
                [System.Xml.Serialization.XmlElementAttribute(ElementName = "Token", IsNullable = false)]
                public string Token { get; set; }

                /// <summary>
                /// Cookiesタグ
                /// </summary>
                [System.Xml.Serialization.XmlElementAttribute(ElementName = "Cookies", IsNullable = false)]
                public string Cookies { get; set; }
            }
        }
    }
}
