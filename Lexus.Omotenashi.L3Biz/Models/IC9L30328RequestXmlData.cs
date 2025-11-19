using System;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 店内エリア別ウォッチ表示選択状態登録情報を格納するクラス
    /// </summary>
    /// <remarks>解析用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Request")]
    public class IC9L30328RequestXmlData
    {
        /// <summary>
        /// Headタグの定義
        /// </summary>
        /// <remarks></remarks>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        private RootHead outHead;

        /// <summary>
        /// Detailタグの定義
        /// </summary>
        /// <remarks></remarks>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
        private RootDetail outDetail;

        /// <summary>
        /// Headerタグ用プロパティ
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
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
            /// TransmissionDateタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            private string outTransmissionDate;

            /// <summary>
            /// TransmissionDateタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            public string TransmissionDate
            {
                get { return outTransmissionDate; }
                set { outTransmissionDate = value; }
            }
        }

        /// <summary>
        /// Detailタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class RootDetail
        {
            /// <summary>
            /// CdHanbaitenタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdHanbaiten", IsNullable = false)]
            private String outCdHanbaiten;

            /// <summary>
            /// CdHanbaitenタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdHanbaiten", IsNullable = false)]
            public String CdHanbaiten
            {
                get { return outCdHanbaiten; }
                set { outCdHanbaiten = value; }
            }

            /// <summary>
            /// CdKaisyaタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdKaisya", IsNullable = false)]
            private String outCdKaisya;

            /// <summary>
            /// CdKaisyaタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdKaisya", IsNullable = false)]
            public String CdKaisya
            {
                get { return outCdKaisya; }
                set { outCdKaisya = value; }
            }

            /// <summary>
            /// CdTenpoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdTenpo", IsNullable = false)]
            private String outCdTenpo;

            /// <summary>
            /// CdTenpoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdTenpo", IsNullable = false)]
            public String CdTenpo
            {
                get { return outCdTenpo; }
                set { outCdTenpo = value; }
            }

            /// <summary>
            /// CdShainタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdShain", IsNullable = false)]
            private String outCdShain;

            /// <summary>
            /// CdShainタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdShain", IsNullable = false)]
            public String CdShain
            {
                get { return outCdShain; }
                set { outCdShain = value; }
            }

            /// <summary>
            /// InStoreAreaWatchDisplaySelectionListタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "InStoreAreaWatchDisplaySelectionList", IsNullable = false)]
            private InStoreAreaWatchDisplaySelectionListModel outInStoreAreaWatchDisplaySelectionListModel;

            /// <summary>
            /// InStoreAreaWatchDisplaySelectionListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "InStoreAreaWatchDisplaySelectionList", IsNullable = false)]
            public InStoreAreaWatchDisplaySelectionListModel InStoreAreaWatchDisplaySelectionListModel
            {
                get { return outInStoreAreaWatchDisplaySelectionListModel; }
                set { outInStoreAreaWatchDisplaySelectionListModel = value; }
            }
        }

        /// <summary>
        /// InStoreAreaWatchDisplaySelectionタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class InStoreAreaWatchDisplaySelectionListModel
        {
            /// <summary>
            /// GateCameraWatchDisplaySelectionタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "InStoreAreaWatchDisplaySelection", IsNullable = false)]
            private List<InStoreAreaWatchDisplaySelection> outInStoreAreaWatchDisplaySelectionList;

            /// <summary>
            /// GateCameraWatchDisplaySelectionタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "InStoreAreaWatchDisplaySelection", IsNullable = false)]
            public List<InStoreAreaWatchDisplaySelection> InStoreAreaWatchDisplaySelectionList
            {
                get { return outInStoreAreaWatchDisplaySelectionList; }
                set { outInStoreAreaWatchDisplaySelectionList = value; }
            }
        }

        /// <summary>
        /// InStoreAreaWatchDisplaySelectionListタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class InStoreAreaWatchDisplaySelection
        {
            /// <summary>
            /// AreaCodeタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaCode", IsNullable = false)]
            private string outAreaCode;

            /// <summary>
            /// Selectionタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Selection", IsNullable = true)]
            private string outSelection;

            /// <summary>
            /// WorkNotiectionタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkNotiection", IsNullable = true)]
            private string outWorkNotiection;

            /// <summary>
            /// FlorMoveタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FlorMove", IsNullable = true)]
            private string outFlorMove;

            /// <summary>
            /// AreaCodeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaCode", IsNullable = false)]
            public string AreaCode
            {
                get { return outAreaCode; }
                set { outAreaCode = value; }
            }

            /// <summary>
            /// Selectionタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Selection", IsNullable = true)]
            public string Selection
            {
                get { return outSelection; }
                set { outSelection = value; }
            }

            /// <summary>
            /// WorkNotiectionタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkNotiection", IsNullable = true)]
            public string WorkNotiection
            {
                get { return outWorkNotiection; }
                set { outWorkNotiection = value; }
            }

            /// <summary>
            /// FlorMoveタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FlorMove", IsNullable = true)]
            public string FlorMove
            {
                get { return outFlorMove; }
                set { outFlorMove = value; }
            }
        }

    }
}
