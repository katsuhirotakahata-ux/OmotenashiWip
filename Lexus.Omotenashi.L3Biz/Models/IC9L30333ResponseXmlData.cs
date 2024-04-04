using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9L30333_エリア情報一覧取得IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L30333Response.xsd")]
    public class IC9L30333ResponseXmlData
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
            private AreaList outAreaList;

            /// <summary>
            /// AreaListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaList", IsNullable = false)]
            public AreaList AreaList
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
            /// AreaInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaInfo", IsNullable = false)]
            private List<AreaInfo> outAreaInfo;

            /// <summary>
            /// AreaListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaInfo", IsNullable = false)]
            public List<AreaInfo> AreaInfo
            {
                get { return outAreaInfo; }
                set { outAreaInfo = value; }
            }
        }


        /// <summary>
        /// AreaInfoタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class AreaInfo
        {
            /// <summary>
            /// AreaCodeタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaCode", IsNullable = false)]
            private string outAreaCode;

            /// <summary>
            /// AreaKbnタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaKbn", IsNullable = false)]
            private string outAreaKbn;

            /// <summary>
            /// AreaNameタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaName", IsNullable = true)]
            private string outAreaName;

            /// <summary>
            /// DisplayOrderタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DisplayOrder", IsNullable = true)]
            private string outDisplayOrder;

            /// <summary>
            /// Capacityタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Capacity", IsNullable = true)]
            private string outCapacity;

            /// <summary>
            /// Spaceタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Space", IsNullable = true)]
            private string outSpace;

            /// <summary>
            /// Mansekiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Manseki", IsNullable = true)]
            private string outManseki;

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
            /// AreaKbnタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaKbn", IsNullable = false)]
            public string AreaKbn
            {
                get { return outAreaKbn; }
                set { outAreaKbn = value; }
            }

            /// <summary>
            /// AreaNameタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AreaName", IsNullable = true)]
            public string AreaName
            {
                get { return outAreaName; }
                set { outAreaName = value; }
            }

            /// <summary>
            /// DisplayOrderタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DisplayOrder", IsNullable = true)]
            public string DisplayOrder
            {
                get { return outDisplayOrder; }
                set { outDisplayOrder = value; }
            }

            /// <summary>
            /// Capacityタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Capacity", IsNullable = true)]
            public string Capacity
            {
                get { return outCapacity; }
                set { outCapacity = value; }
            }

            /// <summary>
            /// Spaceタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Space", IsNullable = true)]
            public string Space
            {
                get { return outSpace; }
                set { outSpace = value; }
            }

            /// <summary>
            /// Mansekiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Manseki", IsNullable = true)]
            public string Manseki
            {
                get { return outManseki; }
                set { outManseki = value; }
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
