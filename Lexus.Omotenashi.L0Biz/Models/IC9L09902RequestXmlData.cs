using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// eケアウォーニング通知IFの要求を格納するクラス
    /// </summary>
    /// <remarks>XML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Request")]
    public class IC9L09902RequestXmlData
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
            /// Commonタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            public RootCommon Common { get; set; }

            /// <summary>
            /// ECareWarningInformationListタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ECareWarningInformationList", IsNullable = false)]
            public RootECareWarningInformationList ECareWarningInformationList { get; set; }
        }

        /// <summary>
        /// Commonタグ用クラス
        /// </summary>
        public class RootCommon
        {
            /// <summary>
            /// CdHanbaitenタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdHanbaiten", IsNullable = false)]
            public string CdHanbaiten { get; set; }

            /// <summary>
            /// CdTenpoタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdTenpo", IsNullable = false)]
            public string CdTenpo { get; set; }
        }

        /// <summary>
        /// ECareWarningInformationListタグ用クラス
        /// </summary>
        public class RootECareWarningInformationList
        {
            /// <summary>
            /// ECareWarningInformationタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ECareWarningInformation", IsNullable = false)]
            public List<RootECareWarningInformation> ECareWarningInformation { get; set; }
        }

        /// <summary>
        /// ECareWarningInformationタグ用クラス
        /// </summary>
        public class RootECareWarningInformation
        {
            /// <summary>
            /// NoYouKyuタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoYouKyu", IsNullable = false)]
            public string NoYouKyu { get; set; }

            /// <summary>
            /// KnOkyakumeiタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KnOkyakumei", IsNullable = false)]
            public string KnOkyakumei { get; set; }

            /// <summary>
            /// KjOkyakumei1タグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KjOkyakumei1", IsNullable = false)]
            public string KjOkyakumei1 { get; set; }

            /// <summary>
            /// KjOkyakumei2タグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KjOkyakumei2", IsNullable = false)]
            public string KjOkyakumei2 { get; set; }

            /// <summary>
            /// KjSyameiタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KjSyamei", IsNullable = false)]
            public string KjSyamei { get; set; }

            /// <summary>
            /// CdNoRikusiタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdNoRikusi", IsNullable = false)]
            public string CdNoRikusi { get; set; }

            /// <summary>
            /// KjNoRikusiタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KjNoRikusi", IsNullable = false)]
            public string KjNoRikusi { get; set; }

            /// <summary>
            /// KbNoSyasyuタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KbNoSyasyu", IsNullable = false)]
            public string KbNoSyasyu { get; set; }

            /// <summary>
            /// CdNoGyotaiタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdNoGyotai", IsNullable = false)]
            public string CdNoGyotai { get; set; }

            /// <summary>
            /// NoNoSeiriタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoNoSeiri", IsNullable = false)]
            public string NoNoSeiri { get; set; }
            
            /// <summary>
            /// WarningDetailListタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WarningDetailList", IsNullable = false)]
            public RootWarningDetailList WarningDetailList { get; set; }
        }
        
        /// <summary>
        /// WarningDetailListタグ用クラス
        /// </summary>
        public class RootWarningDetailList
        {
            /// <summary>
            /// WarningDetailタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WarningDetail", IsNullable = false)]
            public List<RootWarningDetail> WarningDetail { get; set; }
        }

        /// <summary>
        /// WarningDetailタグ用クラス
        /// </summary>
        public class RootWarningDetail
        {
            /// <summary>
            /// NoMeisaiタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoMeisai", IsNullable = false)]
            public string NoMeisai { get; set; }

            /// <summary>
            /// MjHanteiタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MjHantei", IsNullable = false)]
            public string MjHantei { get; set; }

            /// <summary>
            /// MjHanteiRankタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MjHanteiRank", IsNullable = false)]
            public string MjHanteiRank { get; set; }

            /// <summary>
            /// MjWarningタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MjWarning", IsNullable = false)]
            public string MjWarning { get; set; }
        }
    }
}
