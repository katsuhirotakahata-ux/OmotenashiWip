using System;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// ゲートカメラ別ウォッチ表示選択状態登録情報を格納するクラス
    /// </summary>
    /// <remarks>解析用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Request")]
    public class IC9L20133RequestXmlData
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
            /// GateCameraWatchDisplaySelectionListタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GateCameraWatchDisplaySelectionList", IsNullable = false)]
            private GateCameraWatchDisplaySelectionListModel outGateCameraWatchDisplaySelectionListModel;

            /// <summary>
            /// GateCameraWatchDisplaySelectionListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GateCameraWatchDisplaySelectionList", IsNullable = false)]
            public GateCameraWatchDisplaySelectionListModel GateCameraWatchDisplaySelectionListModel
            {
                get { return outGateCameraWatchDisplaySelectionListModel; }
                set { outGateCameraWatchDisplaySelectionListModel = value; }
            }
        }

        /// <summary>
        /// GateCameraWatchDisplaySelectionタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class GateCameraWatchDisplaySelectionListModel
        {
            /// <summary>
            /// GateCameraWatchDisplaySelectionタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GateCameraWatchDisplaySelection", IsNullable = false)]
            private List<GateCameraWatchDisplaySelection> outGateCameraWatchDisplaySelectionList;

            /// <summary>
            /// GateCameraWatchDisplaySelectionタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GateCameraWatchDisplaySelection", IsNullable = false)]
            public List<GateCameraWatchDisplaySelection> GateCameraWatchDisplaySelectionList
            {
                get { return outGateCameraWatchDisplaySelectionList; }
                set { outGateCameraWatchDisplaySelectionList = value; }
            }
        }

        /// <summary>
        /// GateCameraWatchDisplaySelectionListタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class GateCameraWatchDisplaySelection
        {
            /// <summary>
            /// GateCameraCodeタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GateCameraCode", IsNullable = false)]
            private string outGateCameraCode;

            /// <summary>
            /// Selectionタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Selection", IsNullable = true)]
            private string outSelection;

            /// <summary>
            /// GateCameraCodeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GateCameraCode", IsNullable = false)]
            public string GateCameraCode
            {
                get { return outGateCameraCode; }
                set { outGateCameraCode = value; }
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
        }
    }
}
