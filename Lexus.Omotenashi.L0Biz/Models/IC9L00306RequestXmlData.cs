using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 設定情報要求を格納するクラス
    /// </summary>
    /// <remarks>XML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Request")]
    public class IC9L00306RequestXmlData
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
            /// CdHanbaitenタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdHanbaiten", IsNullable = false)]
            public String CdHanbaiten { get; set; }

            /// <summary>
            /// CdKaisyaタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdKaisya", IsNullable = false)]
            public String CdKaisya { get; set; }

            /// <summary>
            /// CdTenpoタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdTenpo", IsNullable = false)]
            public String CdTenpo { get; set; }
        }
    }
}
