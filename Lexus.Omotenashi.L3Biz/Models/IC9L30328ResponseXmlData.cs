using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9L30328_顧客情報一覧取得IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L30328Response.xsd")]
    public class IC9L30328ResponseXmlData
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
            /// CustomerInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CustomerInfo", IsNullable = false)]
            private CustomerInfo outCustomerInfo;

            /// <summary>
            /// CustomerInfoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CustomerInfo", IsNullable = false)]
            public CustomerInfo CustomerInfo
            {
                get { return outCustomerInfo; }
                set { outCustomerInfo = value; }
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
        /// CustomerInfoタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class CustomerInfo
        {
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
            /// Okyakuseiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Okyakusei", IsNullable = false)]
            private string outOkyakusei;

            /// <summary>
            /// Okyakuseiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Okyakusei", IsNullable = false)]
            public string Okyakusei
            {
                get { return outOkyakusei; }
                set { outOkyakusei = value; }
            }

            /// <summary>
            /// Okyakumeiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Okyakumei", IsNullable = false)]
            private string outOkyakumei;

            /// <summary>
            /// Okyakumeiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Okyakumei", IsNullable = false)]
            public string Okyakumei
            {
                get { return outOkyakumei; }
                set { outOkyakumei = value; }
            }

            /// <summary>
            /// Siyouseiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Siyousei", IsNullable = false)]
            private string outSiyousei;

            /// <summary>
            /// Siyouseiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Siyousei", IsNullable = false)]
            public string Siyousei
            {
                get { return outSiyousei; }
                set { outSiyousei = value; }
            }

            /// <summary>
            /// Siyoumeiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Siyoumei", IsNullable = false)]
            private string outSiyoumei;

            /// <summary>
            /// Siyoumeiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Siyoumei", IsNullable = false)]
            public string Siyoumei
            {
                get { return outSiyoumei; }
                set { outSiyoumei = value; }
            }

            /// <summary>
            /// Tantoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Tanto", IsNullable = false)]
            private string outTanto;

            /// <summary>
            /// Tantoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Tanto", IsNullable = false)]
            public string Tanto
            {
                get { return outTanto; }
                set { outTanto = value; }
            }

            /// <summary>
            /// Pairタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Pair", IsNullable = false)]
            private string outPair;

            /// <summary>
            /// Pairタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Pair", IsNullable = false)]
            public string Pair
            {
                get { return outPair; }
                set { outPair = value; }
            }

            /// <summary>
            /// DisplayOrderタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DisplayOrder", IsNullable = false)]
            private string outDisplayOrder;

            /// <summary>
            /// DisplayOrderタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DisplayOrder", IsNullable = false)]
            public string DisplayOrder
            {
                get { return outDisplayOrder; }
                set { outDisplayOrder = value; }
            }

            /// <summary>
            /// Imageタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Image", IsNullable = false)]
            private string outImage;

            /// <summary>
            /// Imageタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Image", IsNullable = false)]
            public string Image
            {
                get { return outImage; }
                set { outImage = value; }
            }

            /// <summary>
            /// Ryuuiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Ryuui", IsNullable = false)]
            private string outRyuui;

            /// <summary>
            /// Ryuuiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Ryuui", IsNullable = false)]
            public string Ryuui
            {
                get { return outRyuui; }
                set { outRyuui = value; }
            }

            /// <summary>
            /// DrinkInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DrinkInfo", IsNullable = false)]
            private DrinkInfo outDrinkInfo;

            /// <summary>
            /// DrinkInfoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DrinkInfo", IsNullable = false)]
            public DrinkInfo DrinkInfo
            {
                get { return outDrinkInfo; }
                set { outDrinkInfo = value; }
            }

            /// <summary>
            /// BusinessInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "BusinessInfo", IsNullable = false)]
            private BusinessInfo outBusinessInfo;

            /// <summary>
            /// BusinessInfoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "BusinessInfo", IsNullable = false)]
            public BusinessInfo BusinessInfo
            {
                get { return outBusinessInfo; }
                set { outBusinessInfo = value; }
            }
        }

        /// <summary>
        /// DrinkInfoタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class DrinkInfo
        {
            /// <summary>
            /// TeichaDateタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TeichaDate", IsNullable = false)]
            private DateTime outTeichaDate;

            /// <summary>
            /// TeichaDateタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TeichaDate", IsNullable = false)]
            public DateTime TeichaDate
            {
                get { return outTeichaDate; }
                set { outTeichaDate = value; }
            }

            /// <summary>
            /// Memoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Memo", IsNullable = false)]
            private string outMemo;

            /// <summary>
            /// Memoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Memo", IsNullable = false)]
            public string Memo
            {
                get { return outMemo; }
                set { outMemo = value; }
            }

            /// <summary>
            /// Resultsタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Results", IsNullable = false)]
            private List<Results> outResults;

            /// <summary>
            /// Resultsタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Results", IsNullable = false)]
            public List<Results> Results
            {
                get { return outResults; }
                set { outResults = value; }
            }
        }

        /// <summary>
        /// Resultsタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class Results
        {
            /// <summary>
            /// TaichaDateタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TaichaDate", IsNullable = false)]
            private DateTime outTaichaDate;

            /// <summary>
            /// TaichaDateタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TaichaDate", IsNullable = false)]
            public DateTime TaichaDate
            {
                get { return outTaichaDate; }
                set { outTaichaDate = value; }
            }

            /// <summary>
            /// DrinkNameタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DrinkName", IsNullable = false)]
            private string outDrinkName;

            /// <summary>
            /// DrinkNameタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DrinkName", IsNullable = false)]
            public string DrinkName
            {
                get { return outDrinkName; }
                set { outDrinkName = value; }
            }
        }

        /// <summary>
        /// BusinessInfoタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class BusinessInfo
        {
            /// <summary>
            /// Memoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Memo", IsNullable = false)]
            private string outMemo;

            /// <summary>
            /// Memoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Memo", IsNullable = false)]
            public string Memo
            {
                get { return outMemo; }
                set { outMemo = value; }
            }
        }
    }
}
