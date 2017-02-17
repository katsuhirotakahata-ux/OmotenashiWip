using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9L30329_顧客情報一覧取得IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L30329Response.xsd")]
    public class IC9L30329ResponseXmlData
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
            /// MaxYoteiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MaxYotei", IsNullable = false)]
            private string outMaxYotei;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MaxYotei", IsNullable = false)]
            public string MaxYotei
            {
                get { return outMaxYotei; }
                set { outMaxYotei = value; }
            }

            #region 活動目的1
            /// <summary>
            /// Mokutekiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki", IsNullable = false)]
            private string outMokuteki;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki", IsNullable = false)]
            public string Mokuteki
            {
                get { return outMokuteki; }
                set { outMokuteki = value; }
            }

            /// <summary>
            /// Katudoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo", IsNullable = false)]
            private string outKatudo;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo", IsNullable = false)]
            public string Katudo
            {
                get { return outKatudo; }
                set { outKatudo = value; }
            }

            /// <summary>
            /// Yoteiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei", IsNullable = false)]
            private string outYotei;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei", IsNullable = false)]
            public string Yotei
            {
                get { return outYotei; }
                set { outYotei = value; }
            }

            /// <summary>
            /// Hikyoteiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei", IsNullable = false)]
            private string outHikyotei;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei", IsNullable = false)]
            public string Hikyotei
            {
                get { return outHikyotei; }
                set { outHikyotei = value; }
            }

            /// <summary>
            /// Memoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem", IsNullable = false)]
            private string outMem;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem", IsNullable = false)]
            public string Mem
            {
                get { return outMem; }
                set { outMem = value; }
            }

            /// <summary>
            /// 代車
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya", IsNullable = false)]
            private string outDaisya;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya", IsNullable = false)]
            public string Daisya
            {
                get { return outDaisya; }
                set { outDaisya = value; }
            }

            /// <summary>
            /// ステータスコード
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd", IsNullable = false)]
            private string outStatusCd;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd", IsNullable = false)]
            public string StatusCd
            {
                get { return outStatusCd; }
                set { outStatusCd = value; }
            }
            #endregion

            #region 活動目的2
            /// <summary>
            /// Mokuteki2タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki2", IsNullable = false)]
            private string outMokuteki2;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki2", IsNullable = false)]
            public string Mokuteki2
            {
                get { return outMokuteki2; }
                set { outMokuteki2 = value; }
            }

            /// <summary>
            /// Katudo2タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo2", IsNullable = false)]
            private string outKatudo2;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo2", IsNullable = false)]
            public string Katudo2
            {
                get { return outKatudo2; }
                set { outKatudo2 = value; }
            }

            /// <summary>
            /// Yotei2タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei2", IsNullable = false)]
            private string outYotei2;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei2", IsNullable = false)]
            public string Yotei2
            {
                get { return outYotei2; }
                set { outYotei2 = value; }
            }

            /// <summary>
            /// Hikyotei2タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei2", IsNullable = false)]
            private string outHikyotei2;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei2", IsNullable = false)]
            public string Hikyotei2
            {
                get { return outHikyotei2; }
                set { outHikyotei2 = value; }
            }

            /// <summary>
            /// Memo2タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem2", IsNullable = false)]
            private string outMem2;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem2", IsNullable = false)]
            public string Mem2
            {
                get { return outMem2; }
                set { outMem2 = value; }
            }
            /// <summary>
            /// 代車2
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya2", IsNullable = false)]
            private string outDaisya2;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya2", IsNullable = false)]
            public string Daisya2
            {
                get { return outDaisya2; }
                set { outDaisya2 = value; }
            }

            /// <summary>
            /// ステータスコード2
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd2", IsNullable = false)]
            private string outStatusCd2;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd2", IsNullable = false)]
            public string StatusCd2
            {
                get { return outStatusCd2; }
                set { outStatusCd2 = value; }
            }
            #endregion

            #region 活動目的3
            /// <summary>
            /// Mokuteki3タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki3", IsNullable = false)]
            private string outMokuteki3;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki3", IsNullable = false)]
            public string Mokuteki3
            {
                get { return outMokuteki3; }
                set { outMokuteki3 = value; }
            }

            /// <summary>
            /// Katudo3タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo3", IsNullable = false)]
            private string outKatudo3;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo3", IsNullable = false)]
            public string Katudo3
            {
                get { return outKatudo3; }
                set { outKatudo3 = value; }
            }

            /// <summary>
            /// Yotei3タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei3", IsNullable = false)]
            private string outYotei3;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei3", IsNullable = false)]
            public string Yotei3
            {
                get { return outYotei3; }
                set { outYotei3 = value; }
            }

            /// <summary>
            /// Hikyotei3タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei3", IsNullable = false)]
            private string outHikyotei3;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei3", IsNullable = false)]
            public string Hikyotei3
            {
                get { return outHikyotei3; }
                set { outHikyotei3 = value; }
            }

            /// <summary>
            /// Memo3タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem3", IsNullable = false)]
            private string outMem3;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem3", IsNullable = false)]
            public string Mem3
            {
                get { return outMem3; }
                set { outMem3 = value; }
            }

            /// <summary>
            /// 代車3
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya3", IsNullable = false)]
            private string outDaisya3;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya3", IsNullable = false)]
            public string Daisya3
            {
                get { return outDaisya3; }
                set { outDaisya3 = value; }
            }

            /// <summary>
            /// ステータスコード3
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd3", IsNullable = false)]
            private string outStatusCd3;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd3", IsNullable = false)]
            public string StatusCd3
            {
                get { return outStatusCd3; }
                set { outStatusCd3 = value; }
            }
            #endregion

            #region 活動目的4
            /// <summary>
            /// Mokuteki4タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki4", IsNullable = false)]
            private string outMokuteki4;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki4", IsNullable = false)]
            public string Mokuteki4
            {
                get { return outMokuteki4; }
                set { outMokuteki4 = value; }
            }

            /// <summary>
            /// Katudo4タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo4", IsNullable = false)]
            private string outKatudo4;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo4", IsNullable = false)]
            public string Katudo4
            {
                get { return outKatudo4; }
                set { outKatudo4 = value; }
            }

            /// <summary>
            /// Yotei4タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei4", IsNullable = false)]
            private string outYotei4;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei4", IsNullable = false)]
            public string Yotei4
            {
                get { return outYotei4; }
                set { outYotei4 = value; }
            }

            /// <summary>
            /// Hikyotei4タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei4", IsNullable = false)]
            private string outHikyotei4;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei4", IsNullable = false)]
            public string Hikyotei4
            {
                get { return outHikyotei4; }
                set { outHikyotei4 = value; }
            }

            /// <summary>
            /// Memo4タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem4", IsNullable = false)]
            private string outMem4;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem4", IsNullable = false)]
            public string Mem4
            {
                get { return outMem4; }
                set { outMem4 = value; }
            }

            /// <summary>
            /// 代車4
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya4", IsNullable = false)]
            private string outDaisya4;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya4", IsNullable = false)]
            public string Daisya4
            {
                get { return outDaisya4; }
                set { outDaisya4 = value; }
            }

            /// <summary>
            /// ステータスコード4
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd4", IsNullable = false)]
            private string outStatusCd4;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd4", IsNullable = false)]
            public string StatusCd4
            {
                get { return outStatusCd4; }
                set { outStatusCd4 = value; }
            }

            #endregion

            #region 活動目的5
            /// <summary>
            /// Mokuteki5タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki5", IsNullable = false)]
            private string outMokuteki5;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki5", IsNullable = false)]
            public string Mokuteki5
            {
                get { return outMokuteki5; }
                set { outMokuteki5 = value; }
            }

            /// <summary>
            /// Katudo5タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo5", IsNullable = false)]
            private string outKatudo5;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo5", IsNullable = false)]
            public string Katudo5
            {
                get { return outKatudo5; }
                set { outKatudo5 = value; }
            }

            /// <summary>
            /// Yotei5タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei5", IsNullable = false)]
            private string outYotei5;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei5", IsNullable = false)]
            public string Yotei5
            {
                get { return outYotei5; }
                set { outYotei5 = value; }
            }

            /// <summary>
            /// Hikyotei5タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei5", IsNullable = false)]
            private string outHikyotei5;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei5", IsNullable = false)]
            public string Hikyotei5
            {
                get { return outHikyotei5; }
                set { outHikyotei5 = value; }
            }

            /// <summary>
            /// Memo5タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem5", IsNullable = false)]
            private string outMem5;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem5", IsNullable = false)]
            public string Mem5
            {
                get { return outMem5; }
                set { outMem5 = value; }
            }

            /// <summary>
            /// 代車5
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya5", IsNullable = false)]
            private string outDaisya5;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya5", IsNullable = false)]
            public string Daisya5
            {
                get { return outDaisya5; }
                set { outDaisya5 = value; }
            }

            /// <summary>
            /// ステータスコード5
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd5", IsNullable = false)]
            private string outStatusCd5;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd5", IsNullable = false)]
            public string StatusCd5
            {
                get { return outStatusCd5; }
                set { outStatusCd5 = value; }
            }
            #endregion

            #region 活動目的6
            /// <summary>
            /// Mokuteki6タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki6", IsNullable = false)]
            private string outMokuteki6;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki6", IsNullable = false)]
            public string Mokuteki6
            {
                get { return outMokuteki6; }
                set { outMokuteki6 = value; }
            }

            /// <summary>
            /// Katudo6タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo6", IsNullable = false)]
            private string outKatudo6;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo6", IsNullable = false)]
            public string Katudo6
            {
                get { return outKatudo6; }
                set { outKatudo6 = value; }
            }

            /// <summary>
            /// Yotei6タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei6", IsNullable = false)]
            private string outYotei6;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei6", IsNullable = false)]
            public string Yotei6
            {
                get { return outYotei6; }
                set { outYotei6 = value; }
            }

            /// <summary>
            /// Hikyotei6タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei6", IsNullable = false)]
            private string outHikyotei6;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei6", IsNullable = false)]
            public string Hikyotei6
            {
                get { return outHikyotei6; }
                set { outHikyotei6 = value; }
            }

            /// <summary>
            /// Memo6タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem6", IsNullable = false)]
            private string outMem6;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem6", IsNullable = false)]
            public string Mem6
            {
                get { return outMem6; }
                set { outMem6 = value; }
            }

            /// <summary>
            /// 代車6
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya6", IsNullable = false)]
            private string outDaisya6;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya6", IsNullable = false)]
            public string Daisya6
            {
                get { return outDaisya6; }
                set { outDaisya6 = value; }
            }

            /// <summary>
            /// ステータスコード6
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd6", IsNullable = false)]
            private string outStatusCd6;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd6", IsNullable = false)]
            public string StatusCd6
            {
                get { return outStatusCd6; }
                set { outStatusCd6 = value; }
            }
            #endregion

            #region 活動目的7
            /// <summary>
            /// Mokuteki7タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki7", IsNullable = false)]
            private string outMokuteki7;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki7", IsNullable = false)]
            public string Mokuteki7
            {
                get { return outMokuteki7; }
                set { outMokuteki7 = value; }
            }

            /// <summary>
            /// Katudo7タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo7", IsNullable = false)]
            private string outKatudo7;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo7", IsNullable = false)]
            public string Katudo7
            {
                get { return outKatudo7; }
                set { outKatudo7 = value; }
            }

            /// <summary>
            /// Yotei7タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei7", IsNullable = false)]
            private string outYotei7;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei7", IsNullable = false)]
            public string Yotei7
            {
                get { return outYotei7; }
                set { outYotei7 = value; }
            }

            /// <summary>
            /// Hikyotei7タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei7", IsNullable = false)]
            private string outHikyotei7;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei7", IsNullable = false)]
            public string Hikyotei7
            {
                get { return outHikyotei7; }
                set { outHikyotei7 = value; }
            }

            /// <summary>
            /// Memo7タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem7", IsNullable = false)]
            private string outMem7;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem7", IsNullable = false)]
            public string Mem7
            {
                get { return outMem7; }
                set { outMem7 = value; }
            }

            /// <summary>
            /// 代車7
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya7", IsNullable = false)]
            private string outDaisya7;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya7", IsNullable = false)]
            public string Daisya7
            {
                get { return outDaisya7; }
                set { outDaisya7 = value; }
            }

            /// <summary>
            /// ステータスコード7
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd7", IsNullable = false)]
            private string outStatusCd7;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd7", IsNullable = false)]
            public string StatusCd7
            {
                get { return outStatusCd7; }
                set { outStatusCd7 = value; }
            }
            #endregion

            #region 活動目的8
            /// <summary>
            /// Mokuteki8タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki8", IsNullable = false)]
            private string outMokuteki8;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki8", IsNullable = false)]
            public string Mokuteki8
            {
                get { return outMokuteki8; }
                set { outMokuteki8 = value; }
            }

            /// <summary>
            /// Katudo8タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo8", IsNullable = false)]
            private string outKatudo8;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo8", IsNullable = false)]
            public string Katudo8
            {
                get { return outKatudo8; }
                set { outKatudo8 = value; }
            }

            /// <summary>
            /// Yotei8タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei8", IsNullable = false)]
            private string outYotei8;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei8", IsNullable = false)]
            public string Yotei8
            {
                get { return outYotei8; }
                set { outYotei8 = value; }
            }

            /// <summary>
            /// Hikyotei8タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei8", IsNullable = false)]
            private string outHikyotei8;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei8", IsNullable = false)]
            public string Hikyotei8
            {
                get { return outHikyotei8; }
                set { outHikyotei8 = value; }
            }

            /// <summary>
            /// Memo8タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem8", IsNullable = false)]
            private string outMem8;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem8", IsNullable = false)]
            public string Mem8
            {
                get { return outMem8; }
                set { outMem8 = value; }
            }

            /// <summary>
            /// 代車8
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya8", IsNullable = false)]
            private string outDaisya8;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya8", IsNullable = false)]
            public string Daisya8
            {
                get { return outDaisya8; }
                set { outDaisya8 = value; }
            }

            /// <summary>
            /// ステータスコード8
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd8", IsNullable = false)]
            private string outStatusCd8;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd8", IsNullable = false)]
            public string StatusCd8
            {
                get { return outStatusCd8; }
                set { outStatusCd8 = value; }
            }
            #endregion

            #region 活動目的9
            /// <summary>
            /// Mokuteki9タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki9", IsNullable = false)]
            private string outMokuteki9;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mokuteki9", IsNullable = false)]
            public string Mokuteki9
            {
                get { return outMokuteki9; }
                set { outMokuteki9 = value; }
            }

            /// <summary>
            /// Katudo9タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo9", IsNullable = false)]
            private string outKatudo9;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Katudo9", IsNullable = false)]
            public string Katudo9
            {
                get { return outKatudo9; }
                set { outKatudo9 = value; }
            }

            /// <summary>
            /// Yotei9タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei9", IsNullable = false)]
            private string outYotei9;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Yotei9", IsNullable = false)]
            public string Yotei9
            {
                get { return outYotei9; }
                set { outYotei9 = value; }
            }

            /// <summary>
            /// Hikyotei9タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei9", IsNullable = false)]
            private string outHikyotei9;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Hikyotei9", IsNullable = false)]
            public string Hikyotei9
            {
                get { return outHikyotei9; }
                set { outHikyotei9 = value; }
            }

            /// <summary>
            /// Memo9タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem9", IsNullable = false)]
            private string outMem9;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mem9", IsNullable = false)]
            public string Mem9
            {
                get { return outMem9; }
                set { outMem9 = value; }
            }

            /// <summary>
            /// 代車9
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya9", IsNullable = false)]
            private string outDaisya9;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Daisya9", IsNullable = false)]
            public string Daisya9
            {
                get { return outDaisya9; }
                set { outDaisya9 = value; }
            }
            
            /// <summary>
            /// ステータスコード9
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd9", IsNullable = false)]
            private string outStatusCd9;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "StatusCd9", IsNullable = false)]
            public string StatusCd9
            {
                get { return outStatusCd9; }
                set { outStatusCd9 = value; }
            }
            #endregion

            /// <summary>
            /// DrinkInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DrinkInfo", IsNullable = false)]
            private DrinkInfo outDrinkInfo;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DrinkInfo", IsNullable = false)]
            public DrinkInfo DrinkInfo
            {
                get { return outDrinkInfo; }
                set { outDrinkInfo = value; }
            }

            /// <summary>
            /// CarInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CarInfo", IsNullable = false)]
            private CarInfo outCarInfo;
            /// <summary>
            /// CarInfoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CarInfo", IsNullable = false)]
            public CarInfo CarInfo
            {
                get { return outCarInfo; }
                set { outCarInfo = value; }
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
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TeichaDate", IsNullable = true)]
            private string outTeichaDate;

            /// <summary>
            /// TeichaDateタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TeichaDate", IsNullable = true)]
            public string TeichaDate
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
        /// CarInfoタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class CarInfo
        {
            /// <summary>
            /// CarIdタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CarId", IsNullable = true)]
            private string outCarId;

            /// <summary>
            /// CarIdタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CarId", IsNullable = true)]
            public string CarId
            {
                get { return outCarId; }
                set { outCarId = value; }
            }

            /// <summary>
            /// CarNameタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CarName", IsNullable = false)]
            private string outCarName;

            /// <summary>
            /// CarNameタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CarName", IsNullable = false)]
            public string CarName
            {
                get { return outCarName; }
                set { outCarName = value; }
            }

            /// <summary>
            /// CarColorタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CarColor", IsNullable = false)]
            private string outCarColor;

            /// <summary>
            /// CarColorタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CarColor", IsNullable = false)]
            public string CarColor
            {
                get { return outCarColor; }
                set { outCarColor = value; }
            }

            /// <summary>
            /// CarNumberタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CarNumber", IsNullable = false)]
            private string outCarNumber;

            /// <summary>
            /// CarNumberタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CarNumber", IsNullable = false)]
            public string CarNumber
            {
                get { return outCarNumber; }
                set { outCarNumber = value; }
            }

            /// <summary>
            /// WorkCompletionTimeタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkCompletionTime", IsNullable = false)]
            private string outWorkCompletionTime;

            /// <summary>
            /// WorkCompletionTimeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkCompletionTime", IsNullable = false)]
            public string WorkCompletionTime
            {
                get { return outWorkCompletionTime; }
                set { outWorkCompletionTime = value; }
            }

            /// <summary>
            /// CarColorタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkSituation", IsNullable = false)]
            private string outWorkSituation;

            /// <summary>
            /// CarColorタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkSituation", IsNullable = false)]
            public string WorkSituation
            {
                get { return outWorkSituation; }
                set { outWorkSituation = value; }
            }

            /// <summary>
            /// DeliveryDateタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DeliveryDate", IsNullable = false)]
            private string outDeliveryDate;

            /// <summary>
            /// DeliveryDateタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DeliveryDate", IsNullable = false)]
            public string DeliveryDate
            {
                get { return outDeliveryDate; }
                set { outDeliveryDate = value; }
            }

            /// <summary>
            /// ParkingAreaタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ParkingArea", IsNullable = false)]
            private string outParkingArea;

            /// <summary>
            /// ParkingAreaタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ParkingArea", IsNullable = false)]
            public string ParkingArea
            {
                get { return outParkingArea; }
                set { outParkingArea = value; }
            }
        }

        /// <summary>
        /// Resultsタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class Results
        {
            /// <summary>
            /// TeichaDateタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TeichaDate", IsNullable = false)]
            private string outTeichaDate;

            /// <summary>
            /// TeichaDateタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TeichaDate", IsNullable = false)]
            public string TeichaDate
            {
                get { return outTeichaDate; }
                set { outTeichaDate = value; }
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
