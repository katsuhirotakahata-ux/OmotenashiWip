using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9L30330_近辺エリア顧客情報一覧取得IFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L30330Response.xsd")]
    public class IC9L30330ResponseXmlData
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
            /// AreaListタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaList", IsNullable = false)]
            private List<AreaList> outAreaList;

            /// <summary>
            /// AreaListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaList", IsNullable = false)]
            public List<AreaList> AreaList
            {
                get { return outAreaList; }
                set { outAreaList = value; }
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
        /// AreaListタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class AreaList
        {
            /// <summary>
            /// AreaCodeタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaCode", IsNullable = false)]
            private string outAreaCode;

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
            /// AreaNameタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaName", IsNullable = false)]
            private string outAreaName;

            /// <summary>
            /// AreaNameタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaName", IsNullable = false)]
            public string AreaName
            {
                get { return outAreaName; }
                set { outAreaName = value; }
            }

            /// <summary>
            /// TableListタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TableList", IsNullable = false)]
            private List<TableList> outTableList;

            /// <summary>
            /// TableListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TableList", IsNullable = false)]
            public List<TableList> TableList
            {
                get { return outTableList; }
                set { outTableList = value; }
            }
        }


        /// <summary>
        /// TableListタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class TableList
        {
            /// <summary>
            /// TableNoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TableNo", IsNullable = false)]
            private string outTableNo;

            /// <summary>
            /// TableNoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TableNo", IsNullable = false)]
            public string TableNo
            {
                get { return outTableNo; }
                set { outTableNo = value; }
            }

            /// <summary>
            /// CustomerInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CustomerInfo", IsNullable = false)]
            private List<CustomerInfo> outCustomerInfo;

            /// <summary>
            /// CustomerInfoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CustomerInfo", IsNullable = false)]
            public List<CustomerInfo> CustomerInfo
            {
                get { return outCustomerInfo; }
                set { outCustomerInfo = value; }
            }
        }

        /// <summary>
        /// CustomerInfoタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class CustomerInfo
        {
            /// <summary>
            /// CdNotifyVisitタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdNotifyVisit", IsNullable = false)]
            private string outCdNotifyVisit;

            /// <summary>
            /// CdNotifyVisitタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdNotifyVisit", IsNullable = false)]
            public string CdNotifyVisit
            {
                get { return outCdNotifyVisit; }
                set { outCdNotifyVisit = value; }
            }

            /// <summary>
            /// CustomerIdタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CustomerId", IsNullable = false)]
            private string outCustomerId;

            /// <summary>
            /// CustomerIdタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CustomerId", IsNullable = false)]
            public string CustomerId
            {
                get { return outCustomerId; }
                set { outCustomerId = value; }
            }

            /// <summary>
            /// TipNoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TipNo", IsNullable = false)]
            private string outTipNo;

            /// <summary>
            /// TipNoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TipNo", IsNullable = false)]
            public string TipNo
            {
                get { return outTipNo; }
                set { outTipNo = value; }
            }

            /// <summary>
            /// TipKbnタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TipKbn", IsNullable = false)]
            private string outTipKbn;

            /// <summary>
            /// TipNoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TipKbn", IsNullable = false)]
            public string TipKbn
            {
                get { return outTipKbn; }
                set { outTipKbn = value; }
            }

            /// <summary>
            /// Kanameiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Kanamei", IsNullable = false)]
            private string outKanamei;

            /// <summary>
            /// Kanameiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Kanamei", IsNullable = false)]
            public string Kanamei
            {
                get { return outKanamei; }
                set { outKanamei = value; }
            }

            /// <summary>
            /// Kanjimeiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Kanjimei", IsNullable = false)]
            private string outKanjimei;

            /// <summary>
            /// Kanjimeiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Kanjimei", IsNullable = false)]
            public string Kanjimei
            {
                get { return outKanjimei; }
                set { outKanjimei = value; }
            }

            /// <summary>
            /// ImageUrlタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ImageUrl", IsNullable = false)]
            private string outImageUrl;

            /// <summary>
            /// ImageUrlタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ImageUrl", IsNullable = false)]
            public string ImageUrl
            {
                get { return outImageUrl; }
                set { outImageUrl = value; }
            }

            /// <summary>
            /// RyuuiFlagタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RyuuiFlag", IsNullable = false)]
            private string outRyuuiFlag;

            /// <summary>
            /// RyuuiFlagタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RyuuiFlag", IsNullable = false)]
            public string RyuuiFlag
            {
                get { return outRyuuiFlag; }
                set { outRyuuiFlag = value; }
            }
        }

    }
}
