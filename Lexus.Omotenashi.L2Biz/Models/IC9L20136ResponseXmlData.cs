using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// IC9L20136_顔認証紐付結果取得IFの応答用XMLのIFクラス
    /// </summary>
    /// /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L20136Response.xsd")]
    public class IC9L20136ResponseXmlData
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
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
        private RootDetail outDetail;

        /// <summary>
        /// Headerタグ用プロパティ
        /// </summary>
        public RootHead Head
        {
            get { return outHead; }
            set { outHead = value; }
        }

        /// <summary>
        /// Detailタグ用プロパティ
        /// </summary>
        public RootDetail Detail
        {
            get { return outDetail; }
            set { outDetail = value; }
        }

        /// <summary>
        /// Headタグ用クラス
        /// </summary>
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
            /// ReceivedDateタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
            public string ReceivedDate
            {
                get { return outReceivedDate; }
                set { outReceivedDate = value; }
            }

            /// <summary>
            /// TransmissionDateタグ用のプロパティ
            /// </summary>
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
        public class RootDetail
        {
            /// <summary>
            /// Commonタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            private DetailCommon outCommon;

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
            /// ResultLinkingKaoImageListの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultLinkingKaoImageList", IsNullable = false)]
            private DetailResultLinkingKaoImageList outResultLinkingKaoImageList;

            /// <summary>
            /// ResultLinkingKaoImageListタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultLinkingKaoImageList", IsNullable = false)]
            public DetailResultLinkingKaoImageList ResultLinkingKaoImageList
            {
                get { return outResultLinkingKaoImageList; }
                set { outResultLinkingKaoImageList = value; }
            }
        }

        /// <summary>
        /// Commonタグ用クラス
        /// </summary>
        public class DetailCommon
        {
            /// <summary>
            /// ResultCodeタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultCode", IsNullable = false)]
            private string outResultCode;

            /// <summary>
            /// Messageタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = false)]
            private string outMessage;

            /// <summary>
            /// ResultCodeタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultCode", IsNullable = false)]
            public string ResultCode
            {
                get { return outResultCode; }
                set { outResultCode = value; }
            }

            /// <summary>
            /// Messageタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = false)]
            public string Message
            {
                get { return outMessage; }
                set { outMessage = value; }
            }
        }

        /// <summary>
        /// ResultLinkingKaoImageListタグ用クラス
        /// </summary>
        public class DetailResultLinkingKaoImageList
        {
            /// <summary>
            /// ResultLinkingInfomationタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultLinkingInfomation", IsNullable = false)]
            private List<ResultLinkingInfomation> outResultLinkingInfomation;

            /// <summary>
            /// ResultLinkingInfomationタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultLinkingInfomation", IsNullable = false)]
            public List<ResultLinkingInfomation> ResultLinkingInfomation
            {
                get { return outResultLinkingInfomation; }
                set { outResultLinkingInfomation = value; }
            }
        }

        /// <summary>
        /// ResultLinkingInfomationタグ用クラス
        /// </summary>
        public class ResultLinkingInfomation
        {
            /// <summary>
            /// IdKaoTourokuタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "IdKaoTouroku", IsNullable = false)]
            private string outIdKaoTouroku;

            /// <summary>
            /// IdCustomerタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "IdCustomer", IsNullable = false)]
            private string outIdCustomer;

            /// <summary>
            /// MjKaoImageSPathタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MjKaoImageSPath", IsNullable = false)]
            private string outMjKaoImageSPath;

            /// <summary>
            /// MjKaoImageLPathタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MjKaoImageLPath", IsNullable = false)]
            private string outMjKaoImageLPath;

            /// <summary>
            /// IdKaoTourokuタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "IdKaoTouroku", IsNullable = false)]
            public string IdKaoTouroku
            {
                get { return outIdKaoTouroku; }
                set { outIdKaoTouroku = value; }
            }

            /// <summary>
            /// IdCustomerタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "IdCustomer", IsNullable = false)]
            public string IdKaoTouroku
            {
                get { return outIdCustomer; }
                set { outIdCustomer = value; }
            }

            /// <summary>
            /// MjKaoImageSPathタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MjKaoImageSPath", IsNullable = false)]
            public string IdKaoTouroku
            {
                get { return outMjKaoImageSPath; }
                set { outMjKaoImageSPath = value; }
            }

            /// <summary>
            /// MjKaoImageLPathタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MjKaoImageLPath", IsNullable = false)]
            public string MjKaoImageLPath
            {
                get { return outMjKaoImageLPath; }
                set { outMjKaoImageLPath = value; }
            }
        }
    }
}
