using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9L30320_セルフ洗車／洗車有無切替（カルテレス連携）IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [XmlRoot("Response", Namespace = "http://tempuri.org/IC9L30920Response.xsd")]
    public class IC9L30920ResponseXmlData
    {
        /// <summary>
        /// Headerタグ用プロパティ
        /// </summary>
        [XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        public RootHead Head { get; set; }

        /// <summary>
        /// Detailタグ用プロパティ
        /// </summary>
        [XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
        public RootDetail Detail { get; set; }

        /// <summary>
        /// Headタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class RootHead
        {
            /// <summary>
            /// ReceivedDateタグ用プロパティ
            /// </summary>
            [XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
            public string ReceivedDate { get; set; }

            /// <summary>
            /// Transmissionタグ用プロパティ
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
            /// Commonタグ用のプロパティ
            /// </summary>
            [XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            public DetailCommon Common { get; set; }
        }

        /// <summary>
        /// Commonタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class DetailCommon
        {
            /// <summary>
            /// ResultCodeタグ用のプロパティ
            /// </summary>
            [XmlElementAttribute(ElementName = "ResultCode", IsNullable = false)]
            public string ResultCode { get; set; }

            /// <summary>
            /// Messageタグ用のプロパティ
            /// </summary>
            [XmlElementAttribute(ElementName = "Message", IsNullable = true)]
            public string Message { get; set; }
        }
    }
}
