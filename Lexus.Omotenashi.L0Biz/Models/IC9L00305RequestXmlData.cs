using System;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 工程別ウォッチ表示選択状態登録情報を格納するクラス
    /// </summary>
    /// <remarks>解析用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Request")]
    public class IC9L00305RequestXmlData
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
            /// ProcessWatchDisplaySelectionListタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ProcessWatchDisplaySelectionList", IsNullable = false)]
            private ProcessWatchDisplaySelectionListModel outProcessWatchDisplaySelectionListModel;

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
            /// ProcessWatchDisplaySelectionListタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ProcessWatchDisplaySelectionList", IsNullable = false)]
            public ProcessWatchDisplaySelectionListModel ProcessWatchDisplaySelectionListModel
            {
                get { return outProcessWatchDisplaySelectionListModel; }
                set { outProcessWatchDisplaySelectionListModel = value; }
            }
        }

        /// <summary>
        /// ProcessWatchDisplaySelectionタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class ProcessWatchDisplaySelectionListModel
        {
            /// <summary>
            /// ProcessWatchDisplaySelectionタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ProcessWatchDisplaySelection", IsNullable = false)]
            private List<ProcessWatchDisplaySelection> outProcessWatchDisplaySelectionList;

            /// <summary>
            /// ProcessWatchDisplaySelectionタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ProcessWatchDisplaySelection", IsNullable = false)]
            public List<ProcessWatchDisplaySelection> ProcessWatchDisplaySelectionList
            {
                get { return outProcessWatchDisplaySelectionList; }
                set { outProcessWatchDisplaySelectionList = value; }
            }
        }

        /// <summary>
        /// ProcessWatchDisplaySelectionクラス
        /// </summary>
        public class ProcessWatchDisplaySelection
        {
            /// <summary>
            /// ProcessCodeタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ProcessCode", IsNullable = false)]
            private string outProcessCode;

            /// <summary>
            /// Selectionタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Selection", IsNullable = true)]
            private string outSelection;

            /// <summary>
            /// Notificationタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Notification", IsNullable = true)]
            private string outNotification;

            /// <summary>
            /// OwnAssignedOnlyタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OwnAssignedOnly", IsNullable = true)]
            private string outOwnAssignedOnly;

            /// <summary>
            /// ProcessCodeタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ProcessCode", IsNullable = false)]
            public string ProcessCode
            {
                get { return outProcessCode; }
                set { outProcessCode = value; }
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
            /// Notificationタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Notification", IsNullable = true)]
            public string Notification
            {
                get { return outNotification; }
                set { outNotification = value; }
            }

            /// <summary>
            /// OwnAssignedOnlyタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OwnAssignedOnly", IsNullable = true)]
            public string OwnAssignedOnly
            {
                get { return outOwnAssignedOnly; }
                set { outOwnAssignedOnly = value; }
            }
        }
    }
}
