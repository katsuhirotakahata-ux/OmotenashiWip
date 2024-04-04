using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// IC9L00307_工程情報取得IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L00307Response.xsd")]
    public class IC9L00307ResponseXmlData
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
            #region 変数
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
            #endregion

            #region プロパティ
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
            #endregion
        }

        /// <summary>
        /// Detailタグ用クラス
        /// </summary>
        public class RootDetail
        {
            #region 変数
            /// <summary>
            /// Commonタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            private DetailCommon outCommon;

            /// <summary>
            /// ProcessListタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ProcessList", IsNullable = false)]
            private List<ProcessList> outProcessList;
            #endregion

            #region プロパティ
            /// <summary>
            /// Commonタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            public DetailCommon Common
            {
                get { return outCommon; }
                set { outCommon = value; }
            }

            /// <summary>
            /// BeaconSettingModelListタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ProcessList", IsNullable = false)]
            public List<ProcessList> ProcessList
            {
                get { return outProcessList; }
                set { outProcessList = value; }
            }
            #endregion
        }

        /// <summary>
        /// Commonタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class DetailCommon
        {
            #region 変数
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
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = false)]
            private string outMessage;
            #endregion

            #region プロパティ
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
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = false)]
            public string Message
            {
                get { return outMessage; }
                set { outMessage = value; }
            }
            #endregion
        }

        /// <summary>
        /// ProcessListクラス
        /// </summary>
        public class ProcessList
        {
            #region コンストラクタ
            public ProcessList()
            {
            }

            public ProcessList(IC9L00307DTO dto)
            {
                ProcessCode = dto.CdProcess;
                ProcessName = dto.MjProcess;
                DisplayOrder = dto.NoDispodr ?? string.Empty;
                NoticeFlag = dto.KbNotice;
                Selection = dto.FlSelection;
                Notification = dto.FlNotification;
                OwnAssignedOnly = dto.FlOwnAssignedOnly;
            }
            #endregion

            #region 変数
            /// <summary>
            /// ProcessCodeタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ProcessCode", IsNullable = false)]
            private string outProcessCode;

            /// <summary>
            /// ProcessNameタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ProcessName", IsNullable = false)]
            private string outProcessName;

            /// <summary>
            /// DisplayOrderタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DisplayOrder", IsNullable = false)]
            private string outDisplayOrder;

            /// <summary>
            /// NoticeFlagタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoticeFlag", IsNullable = false)]
            private string outNoticeFlag;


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

            #endregion

            #region プロパティ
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
            /// ProcessNameタグ用のプロパティ 
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ProcessName", IsNullable = false)]
            public string ProcessName
            {
                get { return outProcessName; }
                set { outProcessName = value; }
            }

            /// <summary>
            /// DisplayOrderタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DisplayOrder", IsNullable = false)]
            public string DisplayOrder
            {
                get { return outDisplayOrder; }
                set { outDisplayOrder = value; }
            }

            /// <summary>
            /// NoticeFlagタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoticeFlag", IsNullable = false)]
            public string NoticeFlag
            {
                get { return outNoticeFlag; }
                set { outNoticeFlag = value; }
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

            #endregion
        }


    }
}
