using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9L30326_エリア情報一覧取得IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L30327Response.xsd")]
    public class IC9L30327ResponseXmlData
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
            /// CustomerListタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CustomerList", IsNullable = false)]
            private CustomerList outAreaList;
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
            /// CustomerListタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CustomerList", IsNullable = false)]
            public CustomerList CustomerList
            {
                get { return outAreaList; }
                set { outAreaList = value; }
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
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = true)]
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
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = true)]
            public string Message
            {
                get { return outMessage; }
                set { outMessage = value; }
            }

            #endregion
        }

        /// <summary>
        /// CustomerListタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class CustomerList
        {
            #region コンストラクタ
            public CustomerList()
            {
                outCustomerInfo = new List<CustomerInfo>();
            }
            #endregion

            #region 変数
            /// <summary>
            /// Countタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Count", IsNullable = false)]
            private string outCount;

            /// <summary>
            /// Indexタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Index", IsNullable = false)]
            private string outIndex;


            /// <summary>
            /// CustomerInfoタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CustomerInfo", IsNullable = false)]
            private List<CustomerInfo> outCustomerInfo;

            #endregion

            #region プロパティ
            /// <summary>
            /// Countタグ用のプロパティ
            /// </summary>
            /// <value></value>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Count", IsNullable = false)]
            public string Count
            {
                get { return outCount; }
                set { outCount = value; }
            }

            /// <summary>
            /// Indexタグ用のプロパティ
            /// </summary>
            /// <value></value>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Index", IsNullable = false)]
            public string Index
            {
                get { return outIndex; }
                set { outIndex = value; }
            }


            /// <summary>
            /// outCustomerInfoタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CustomerInfo", IsNullable = false)]
            public List<CustomerInfo> CustomerInfo
            {
                get { return outCustomerInfo; }
                set { outCustomerInfo = value; }
            }

            #endregion
        }


        /// <summary>
        /// CustomerInfoクラス
        /// </summary>
        public class CustomerInfo
        {
            #region 変数
            /// <summary>
            /// CdNotifyVisitタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdNotifyVisit", IsNullable = false)]
            private string outCdNotifyVisit;

            /// <summary>
            /// CustomerIdタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CustomerId", IsNullable = false)]
            private string outCustomerId;

            /// <summary>
            /// TipNoタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TipNo", IsNullable = false)]
            private string outTipNo;

            /// <summary>
            /// TipKbnタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TipKbn", IsNullable = false)]
            private string outTipKbn;

            /// <summary>
            /// Kanameiタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Kanamei", IsNullable = false)]
            private string outKanamei;

            /// <summary>
            /// Kanjimeiタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Kanjimei", IsNullable = false)]
            private string outKanjimei;

            /// <summary>
            /// ImageUrlタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ImageUrl", IsNullable = false)]
            private string outImageUrl;

            /// <summary>
            /// RyuuiFlagタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RyuuiFlag", IsNullable = false)]
            private string outRyuuiFlag;

            #endregion

            #region プロパティ
            /// <summary>
            /// CdNotifyVisitタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdNotifyVisit", IsNullable = false)]
            public string CdNotifyVisit
            {
                get { return outCdNotifyVisit; }
                set { outCdNotifyVisit = value; }
            }

            /// <summary>
            /// CustomerIdタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CustomerId", IsNullable = false)]
            public string CustomerId
            {
                get { return outCustomerId; }
                set { outCustomerId = value; }
            }

            /// <summary>
            /// TipNoタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TipNo", IsNullable = false)]
            public string TipNo
            {
                get { return outTipNo; }
                set { outTipNo = value; }
            }

            /// <summary>
            /// TipKbnタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TipKbn", IsNullable = false)]
            public string TipKbn
            {
                get { return outTipKbn; }
                set { outTipKbn = value; }
            }

            /// <summary>
            /// Kanameiタグ用のプロパティ 
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Kanamei", IsNullable = false)]
            public string Kanamei
            {
                get { return outKanamei; }
                set { outKanamei = value; }
            }

            /// <summary>
            /// Kanjimeiタグ用のプロパティ 
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Kanjimei", IsNullable = false)]
            public string Kanjimei
            {
                get { return outKanjimei; }
                set { outKanjimei = value; }
            }

            /// <summary>
            /// ImageUrlタグ用のプロパティ 
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ImageUrl", IsNullable = false)]
            public string ImageUrl
            {
                get { return outImageUrl; }
                set { outImageUrl = value; }
            }

            /// <summary>
            /// RyuuiFlagタグ用のプロパティ 
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RyuuiFlag", IsNullable = false)]
            public string RyuuiFlag
            {
                get { return outRyuuiFlag; }
                set { outRyuuiFlag = value; }
            }

            #endregion
        }


    }
}
