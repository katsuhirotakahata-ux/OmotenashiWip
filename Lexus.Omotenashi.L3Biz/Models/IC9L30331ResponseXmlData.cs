using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 作業通知別ウォッチ表示選択状態取得IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L30331Response.xsd")]
    public class IC9L30331ResponseXmlData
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
            /// ReceivedDateタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
            private string outReceivedDate;

            /// <summary>
            /// TransmissionDateタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            private string outTransmissionDate;

            /// <summary>
            /// ReceivedDateタグ用プロパティ
            /// </summary>
            public string ReceivedDate
            {
                get { return outReceivedDate; }
                set { outReceivedDate = value; }
            }

            /// <summary>
            /// Transmissionタグ用プロパティ
            /// </summary>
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
            /// Commonタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            private DetailCommon outCommon;

            /// <summary>
            /// Commonタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            public DetailCommon Common
            {
                get { return outCommon; }
                set { outCommon = value; }
            }

            /// <summary>
            /// WorkNotificationWatchDisplaySelectionListタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkNotificationWatchDisplaySelectionList", IsNullable = false)]
            private WorkNotificationWatchDisplaySelectionList outWorkNotificationWatchDisplaySelectionList;

            /// <summary>
            /// WorkNotificationWatchDisplaySelectionListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkNotificationWatchDisplaySelectionList", IsNullable = false)]
            public WorkNotificationWatchDisplaySelectionList WorkNotificationWatchDisplaySelectionList
            {
                get { return outWorkNotificationWatchDisplaySelectionList; }
                set { outWorkNotificationWatchDisplaySelectionList = value; }
            }
        }

        /// <summary>
        /// Commonタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class DetailCommon
        {
            /// <summary>
            /// ResultCodeタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultCode", IsNullable = false)]
            private string outResultCode;

            /// <summary>
            /// Messageタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = true)]
            private string outMessage;

            /// <summary>
            /// ResultCodeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultCode", IsNullable = false)]
            public string ResultCode
            {
                get { return outResultCode; }
                set { outResultCode = value; }
            }

            /// <summary>
            /// Messageタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = true)]
            public string Message
            {
                get { return outMessage; }
                set { outMessage = value; }
            }
        }


        /// <summary>
        /// WorkNotificationWatchDisplaySelectionListタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class WorkNotificationWatchDisplaySelectionList
        {
            /// <summary>
            /// WorkNotificationWatchDisplaySelectionListタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkNotificationWatchDisplaySelection", IsNullable = false)]
            private List<WorkNotificationWatchDisplaySelection> outWorkNotificationWatchDisplaySelection;

            /// <summary>
            /// WorkNotificationWatchDisplaySelectionListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkNotificationWatchDisplaySelection", IsNullable = false)]
            public List<WorkNotificationWatchDisplaySelection> WorkNotificationWatchDisplaySelection
            {
                get { return outWorkNotificationWatchDisplaySelection; }
                set { outWorkNotificationWatchDisplaySelection = value; }
            }
        }


        /// <summary>
        /// WorkNotificationWatchDisplaySelectionタグ用クラス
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
