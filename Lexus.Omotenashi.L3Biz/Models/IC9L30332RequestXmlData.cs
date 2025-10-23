using System;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 作業通知別ウォッチ表示選択状態登録情報を格納するクラス
    /// </summary>
    /// <remarks>解析用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Request")]
    public class IC9L30332RequestXmlData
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
            /// WorkNotificationWatchDisplaySelectionListタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkNotificationWatchDisplaySelectionList", IsNullable = false)]
            private WorkNotificationWatchDisplaySelectionListModel outWorkNotificationWatchDisplaySelectionListModel;

            /// <summary>
            /// WorkNotificationWatchDisplaySelectionListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkNotificationWatchDisplaySelectionList", IsNullable = false)]
            public WorkNotificationWatchDisplaySelectionListModel WorkNotificationWatchDisplaySelectionListModel
            {
                get { return outWorkNotificationWatchDisplaySelectionListModel; }
                set { outWorkNotificationWatchDisplaySelectionListModel = value; }
            }
        }

        /// <summary>
        /// WorkNotificationWatchDisplaySelectionタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class WorkNotificationWatchDisplaySelectionListModel
        {
            /// <summary>
            /// ProcessWatchDisplaySelectionタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkNotificationWatchDisplaySelection", IsNullable = false)]
            private List<WorkNotificationWatchDisplaySelection> outWorkNotificationWatchDisplaySelectionList;

            /// <summary>
            /// ProcessWatchDisplaySelectionタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkNotificationWatchDisplaySelection", IsNullable = false)]
            public List<WorkNotificationWatchDisplaySelection> WorkNotificationWatchDisplaySelectionList
            {
                get { return outWorkNotificationWatchDisplaySelectionList; }
                set { outWorkNotificationWatchDisplaySelectionList = value; }
            }
        }


        /// <summary>
        /// WorkNotificationWatchDisplaySelectionListタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class WorkNotificationWatchDisplaySelection
        {
            /// <summary>
            /// WorkNotificationCodeタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkNotificationCode", IsNullable = false)]
            private string outWorkNotificationCode;

            /// <summary>
            /// Selectionタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Selection", IsNullable = true)]
            private string outSelection;

            /// <summary>
            /// SmbServiceNotificationタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SmbServiceNotification", IsNullable = true)]
            private string outSmbServiceNotification;

            /// <summary>
            /// WashNotificationタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WashNotification", IsNullable = true)]
            private string outWashNotification;

            /// <summary>
            /// OwnAssignedOnlyNotificationタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OwnAssignedOnlyNotification", IsNullable = true)]
            private string outOwnAssignedOnlyNotification;

            /// <summary>
            /// WorkNotificationCodeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkNotificationCode", IsNullable = false)]
            public string WorkNotificationCode
            {
                get { return outWorkNotificationCode; }
                set { outWorkNotificationCode = value; }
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
            /// SmbServiceNotificationタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SmbServiceNotification", IsNullable = true)]
            public string SmbServiceNotification
            {
                get { return outSmbServiceNotification; }
                set { outSmbServiceNotification = value; }
            }

            /// <summary>
            /// WashNotificationタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WashNotification", IsNullable = true)]
            public string WashNotification
            {
                get { return outWashNotification; }
                set { outWashNotification = value; }
            }

            /// <summary>
            /// OwnAssignedOnlyNotificationタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OwnAssignedOnlyNotification", IsNullable = true)]
            public string OwnAssignedOnlyNotification
            {
                get { return outOwnAssignedOnlyNotification; }
                set { outOwnAssignedOnlyNotification = value; }
            }
        }
    }
}
