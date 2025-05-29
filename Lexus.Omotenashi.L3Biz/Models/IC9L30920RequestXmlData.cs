using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9L30320_セルフ洗車／洗車有無切替（カルテレス連携）を格納するクラス
    /// </summary>
    /// <remarks>解析用のXML情報を格納するクラス</remarks>
    [XmlRoot("Request")]
    public class IC9L30920RequestXmlData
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
            /// TransmissionDateタグ用のプロパティ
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
            /// CdHanbaitenタグ用のプロパティ
            /// </summary>
            [XmlElementAttribute(ElementName = "CdHanbaiten", IsNullable = false)]
            public String CdHanbaiten { get; set; }

            /// <summary>
            /// CdKaisyaタグ用のプロパティ
            /// </summary>
            [XmlElementAttribute(ElementName = "CdKaisya", IsNullable = false)]
            public String CdKaisya { get; set; }

            /// <summary>
            /// CdTenpoタグ用のプロパティ
            /// </summary>
            [XmlElementAttribute(ElementName = "CdTenpo", IsNullable = false)]
            public String CdTenpo { get; set; }

            /// <summary>
            /// noYoyakuIdタグ用のプロパティ
            /// </summary>
            [XmlElementAttribute(ElementName = "NoYoyakuId", IsNullable = false)]
            public String NoYoyakuId { get; set; }

            /// <summary>
            /// isDisabledタグ用のプロパティ
            /// </summary>
            [XmlElementAttribute(ElementName = "IsDisabled", IsNullable = false)]
            public String IsDisabled { get; set; }
        }
    }
}
