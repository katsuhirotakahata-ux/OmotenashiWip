using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// IC9L20153_その他ご用命情報取得IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L20153Response.xsd")]
    public class IC9L20153ResponseXmlData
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
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
            private string outReceivedDate;

            /// <summary>
            /// TransmissionDateタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            private string outTransmissionDate;

            /// <summary>
            /// ReceivedDateタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
            public string ReceivedDate
            {
                get { return outReceivedDate; }
                set { outReceivedDate = value; }
            }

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
            /// Commonタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            private Common outCommon;

            /// <summary>
            /// Commonタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            public Common Common
            {
                get { return outCommon; }
                set { outCommon = value; }
            }

            /// <summary>
            /// GoyomeiListタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GoyomeiList", IsNullable = false)]
            private GoyomeiList outGoyomeiList;

            /// <summary>
            /// GoyomeiListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GoyomeiList", IsNullable = false)]
            public GoyomeiList GoyomeiList
            {
                get { return outGoyomeiList; }
                set { outGoyomeiList = value; }
            }

        }

        /// <summary>
        /// Commonタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class Common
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
        /// GoyomeiListタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class GoyomeiList
        {
            /// <summary>
            /// Goyomeiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Goyomei", IsNullable = false)]
            private List<Goyomei> outGoyomei;

            /// <summary>
            /// Goyomeiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Goyomei", IsNullable = false)]
            public List<Goyomei> Goyomei
            {
                get { return outGoyomei; }
                set { outGoyomei = value; }
            }

        }

        /// <summary>
        /// Goyomeiタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class Goyomei
        {
            /// <summary>
            /// GoyomeiCodeタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GoyomeiCode", IsNullable = false)]
            private String outGoyomeiCode;

            /// <summary>
            /// GoyomeiCodeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GoyomeiCode", IsNullable = false)]
            public String GoyomeiCode
            {
                get { return outGoyomeiCode; }
                set { outGoyomeiCode = value; }
            }

            /// <summary>
            /// GoyomeiTextタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GoyomeiText", IsNullable = false)]
            private String outGoyomeiText;

            /// <summary>
            /// GoyomeiTextタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GoyomeiText", IsNullable = false)]
            public String GoyomeiText
            {
                get { return outGoyomeiText; }
                set { outGoyomeiText = value; }
            }

            /// <summary>
            /// DisplayOrderタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DisplayOrder", IsNullable = false)]
            private String outDisplayOrder;

            /// <summary>
            /// DisplayOrderタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DisplayOrder", IsNullable = false)]
            public String DisplayOrder
            {
                get { return outDisplayOrder; }
                set { outDisplayOrder = value; }
            }

        }
    }
}
