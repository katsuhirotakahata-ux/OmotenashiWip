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
            /// AreaListタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaList", IsNullable = false)]
            private List<AreaList> outAreaList;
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
            /// AreaListタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaList", IsNullable = false)]
            public List<AreaList> AreaList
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
        /// AreaListタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class AreaList
        {
            #region コンストラクタ
            public AreaList()
            {
                outTableListInfo = new List<TableListInfo>();
            }
            #endregion

            #region 変数
            /// <summary>
            /// AreaCodeタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaCode", IsNullable = false)]
            private string outAreaCode;

            /// <summary>
            /// AreaNameタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaName", IsNullable = false)]
            private string outAreaName;


            /// <summary>
            /// TableListタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TableList", IsNullable = false)]
            private List<TableListInfo> outTableListInfo;

            #endregion

            #region プロパティ
            /// <summary>
            /// AreaCodeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaCode", IsNullable = false)]
            public string AreaCode
            {
                get { return outAreaCode; }
                set { outAreaCode = value; }
            }

            /// <summary>
            /// AreaNameタグ用のプロパティ
            /// </summary>
            /// <value></value>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaName", IsNullable = false)]
            public string AreaName
            {
                get { return outAreaName; }
                set { outAreaName = value; }
            }


            /// <summary>
            /// TableListタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TableList", IsNullable = false)]
            public List<TableListInfo> TableListInfo
            {
                get { return outTableListInfo; }
                set { outTableListInfo = value; }
            }

            #endregion
        }

        /// <summary>
        /// AreaListタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class TableListInfo
        {
            #region コンストラクタ
            public TableListInfo()
            {
                outCustomerInfo = new List<CustomerInfo>();
            }
            #endregion

            #region 変数
            /// <summary>
            /// TableNoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TableNo", IsNullable = false)]
            private string outTableNo;

            /// <summary>
            /// TableNameタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TableName", IsNullable = false)]
            private string outTableName;


            /// <summary>
            /// CustomerInfoタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CustomerInfo", IsNullable = false)]
            private List<CustomerInfo> outCustomerInfo;

            #endregion

            #region プロパティ
            /// <summary>
            /// TableNoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TableNo", IsNullable = false)]
            public string TableNo
            {
                get { return outTableNo; }
                set { outTableNo = value; }
            }

            /// <summary>
            /// TableNameタグ用のプロパティ
            /// </summary>
            /// <value></value>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TableName", IsNullable = false)]
            public string TableName
            {
                get { return outTableName; }
                set { outTableName = value; }
            }


            /// <summary>
            /// CustomerInfoタグ用のプロパティ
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

            /// <summary>
            /// RyuuiFlagタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MousiFlag", IsNullable = false)]
            private string outMousiFlag;

            /// <summary>
            /// InformationMarkFlagタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "InformationMarkFlag", IsNullable = false)]
            private string outInformationMarkFlag;

            /// <summary>
            /// LtcFlgタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "LtcFlg", IsNullable = false)]
            private string outLtcFlg;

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

            /// <summary>
            /// RyuuiFlagタグ用のプロパティ 
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MousiFlag", IsNullable = false)]
            public string MousiFlag
            {
                get { return outMousiFlag; }
                set { outMousiFlag = value; }
            }

            /// <summary>
            /// InformationMarkFlagタグ用のプロパティ 
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "InformationMarkFlag", IsNullable = false)]
            public string InformationMarkFlag
            {
                get { return outInformationMarkFlag; }
                set { outInformationMarkFlag = value; }
            }

            /// <summary>
            /// LtcFlgタグ用のプロパティ 
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "LtcFlg", IsNullable = false)]
            public string LtcFlg
            {
                get { return outLtcFlg; }
                set { outLtcFlg = value; }
            }

            #endregion
        }


    }
}
