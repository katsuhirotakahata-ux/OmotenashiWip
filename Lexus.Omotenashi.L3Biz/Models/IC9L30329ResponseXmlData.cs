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
            /// SamaFlagタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SamaFlag", IsNullable = false)]
            private string outSamaFlag;

            /// <summary>
            /// SamaFlagタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SamaFlag", IsNullable = false)]
            public string SamaFlag
            {
                get { return outSamaFlag; }
                set { outSamaFlag = value; }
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
            /// Tokkiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Tokki", IsNullable = false)]
            private string outTokki;

            /// <summary>
            /// Tokkiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Tokki", IsNullable = false)]
            public string Tokki
            {
                get { return outTokki; }
                set { outTokki = value; }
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
            /// Mousiokuriタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mousiokuri", IsNullable = false)]
            private string outMousiokuri;

            /// <summary>
            /// Mousiokuriタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Mousiokuri", IsNullable = false)]
            public string Mousiokuri
            {
                get { return outMousiokuri; }
                set { outMousiokuri = value; }
            }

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
            /// FgMokutekiColorタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FgMokutekiColor", IsNullable = false)]
            private string outFgMokutekiColor;
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FgMokutekiColor", IsNullable = false)]
            public string FgMokutekiColor
            {
                get { return outFgMokutekiColor; }
                set { outFgMokutekiColor = value; }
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
            /// DrinkCustomerタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DrinkCustomer", IsNullable = false)]
            private List<DrinkCustomer> outDrinkCustomer;

            /// <summary>
            /// DrinkCustomerタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DrinkCustomer", IsNullable = false)]
            public List<DrinkCustomer> DrinkCustomer
            {
                get { return outDrinkCustomer; }
                set { outDrinkCustomer = value; }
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
            /// WarehousingTimeタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WarehousingTime", IsNullable = false)]
            private string outWarehousingTime;

            /// <summary>
            /// WarehousingTimeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WarehousingTime", IsNullable = false)]
            public string WarehousingTime
            {
                get { return outWarehousingTime; }
                set { outWarehousingTime = value; }
            }

            /// <summary>
            /// WorkSituationタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkSituation", IsNullable = false)]
            private string outWorkSituation;

            /// <summary>
            /// WorkSituationタグ用のプロパティ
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
            /// DeliveryTimeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DeliveryTime", IsNullable = false)]
            public string DeliveryTime
            {
                get { return outDeliveryTime; }
                set { outDeliveryTime = value; }
            }

            /// <summary>
            /// DeliveryTimeタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DeliveryTime", IsNullable = false)]
            private string outDeliveryTime;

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
        /// DrinkCustomerタグ用クラス
        /// </summary>
        public class DrinkCustomer
        {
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
            /// Kanameiタグ用のプロパティ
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
            /// Kanameiタグ用のプロパティ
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

            /// <summary>
            /// DrinkName2タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DrinkName2", IsNullable = false)]
            private string outDrinkName2;

            /// <summary>
            /// DrinkNameタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DrinkName2", IsNullable = false)]
            public string DrinkName2
            {
                get { return outDrinkName2; }
                set { outDrinkName2 = value; }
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
