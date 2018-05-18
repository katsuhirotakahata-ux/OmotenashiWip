using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9L30319_セルフ洗車／サービス洗車一覧（カルテレス連携）IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [XmlRoot("Response", Namespace = "http://tempuri.org/IC9L30919Response.xsd")]
    public class IC9L30919ResponseXmlData
    {
        /// <summary>
        /// Headタグの定義
        /// </summary>
        /// <remarks></remarks>
        [XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        private RootHead outHead;

        /// <summary>
        /// Detailタグの定義
        /// </summary>
        /// <remarks></remarks>
        [XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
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
            [XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
            private string outReceivedDate;

            /// <summary>
            /// TransmissionDateタグの定義
            /// </summary>
            [XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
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
            private DetailCommon outCommon;

            /// <summary>
            /// Commonタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            public DetailCommon Common
            {
                get { return outCommon; }
                set { outCommon = value; }
            }

            /// <summary>
            /// WashListタグの定義
            /// </summary>
            /// <remarks></remarks>
            private WashList outWashList;

            /// <summary>
            /// WashListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "WashList", IsNullable = false)]
            public WashList WashList
            {
                get { return outWashList; }
                set { outWashList = value; }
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
            private string outResultCode;

            /// <summary>
            /// ResultCodeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "ResultCode", IsNullable = false)]
            public string ResultCode
            {
                get { return outResultCode; }
                set { outResultCode = value; }
            }

            /// <summary>
            /// Messageタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outMessage;

            /// <summary>
            /// Messageタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Message", IsNullable = true)]
            public string Message
            {
                get { return outMessage; }
                set { outMessage = value; }
            }

        }


        /// <summary>
        /// WashListタグ用クラス
        /// </summary>
        public class WashList
        {
            public WashList()
            {
                outWashInfo = new List<WashInfo>();
            }

            /// <summary>
            /// WashInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            private List<WashInfo> outWashInfo;

            /// <summary>
            /// WashInfoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "WashInfo", IsNullable = false)]
            public List<WashInfo> WashInfo
            {
                get { return outWashInfo; }
                set { outWashInfo = value; }
            }
        }
        /// <summary>
        /// WashInfoタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class WashInfo
        {
            /// <summary>
            /// RFタグNoタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outRFTagNo;

            /// <summary>
            /// RFタグNoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "RFTagNo", IsNullable = false)]
            public string RFTagNo
            {
                get { return outRFTagNo; }
                set { outRFTagNo = value; }
            }

            /// <summary>
            /// Sgyoedタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outSgyoed;

            /// <summary>
            /// Sgyoedタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Sgyoed", IsNullable = false)]
            public string Sgyoed
            {
                get { return outSgyoed; }
                set { outSgyoed = value; }
            }

            /// <summary>
            /// SMBStatusタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outSMBStatus;

            /// <summary>
            /// SMBStatusタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "SMBStatus", IsNullable = false)]
            public string SMBStatus
            {
                get { return outSMBStatus; }
                set { outSMBStatus = value; }
            }

            /// <summary>
            /// mjWashChipタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outmjWashChip;

            /// <summary>
            /// mjWashChipタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "mjWashChip", IsNullable = false)]
            public string mjWashChip
            {
                get { return outmjWashChip; }
                set { outmjWashChip = value; }
            }

            /// <summary>
            /// kbWashChipタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outkbWashChip;

            /// <summary>
            /// kbWashChipタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "kbWashChip", IsNullable = false)]
            public string kbWashChip
            {
                get { return outkbWashChip; }
                set { outkbWashChip = value; }
            }

            /// <summary>
            /// noWaitTimeタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outnoWaitTime;

            /// <summary>
            /// noWaitTimeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "noWaitTime", IsNullable = false)]
            public string noWaitTime
            {
                get { return outnoWaitTime; }
                set { outnoWaitTime = value; }
            }

            /// <summary>
            /// noOrderタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outnoOrder;

            /// <summary>
            /// noOrderタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "noOrder", IsNullable = false)]
            public string noOrder
            {
                get { return outnoOrder; }
                set { outnoOrder = value; }
            }
        }
    }
}
