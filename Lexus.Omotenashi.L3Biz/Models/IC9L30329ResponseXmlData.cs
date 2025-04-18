using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9L30329_顧客情報一覧取得IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [XmlRoot("Response", Namespace = "http://tempuri.org/IC9L30329Response.xsd")]
    public class IC9L30329ResponseXmlData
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
            /// CustomerInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            private CustomerInfo outCustomerInfo;

            /// <summary>
            /// CustomerInfoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CustomerInfo", IsNullable = false)]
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
        /// CustomerInfoタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class CustomerInfo
        {
            /// <summary>
            /// CustomerIdタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outCustomerId;

            /// <summary>
            /// CustomerIdタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CustomerId", IsNullable = false)]
            public string CustomerId
            {
                get { return outCustomerId; }
                set { outCustomerId = value; }
            }

            /// <summary>
            /// Kanameiタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outKanamei;

            /// <summary>
            /// Kanameiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Kanamei", IsNullable = false)]
            public string Kanamei
            {
                get { return outKanamei; }
                set { outKanamei = value; }
            }

            /// <summary>
            /// Kanjimeiタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outKanjimei;

            /// <summary>
            /// Kanjimeiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Kanjimei", IsNullable = false)]
            public string Kanjimei
            {
                get { return outKanjimei; }
                set { outKanjimei = value; }
            }

            /// <summary>
            /// SamaFlagタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outSamaFlag;

            /// <summary>
            /// SamaFlagタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "SamaFlag", IsNullable = false)]
            public string SamaFlag
            {
                get { return outSamaFlag; }
                set { outSamaFlag = value; }
            }

            /// <summary>
            /// Tantoタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outTanto;

            /// <summary>
            /// Tantoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Tanto", IsNullable = false)]
            public string Tanto
            {
                get { return outTanto; }
                set { outTanto = value; }
            }

            /// <summary>
            /// TantoCodeタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outTantoCode;

            /// <summary>
            /// TantoCodeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "TantoCode", IsNullable = false)]
            public string TantoCode
            {
                get { return outTantoCode; }
                set { outTantoCode = value; }
            }
            /// <summary>
            /// TantoTSタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outTantoTS;

            /// <summary>
            /// TantoTSタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "TantoTS", IsNullable = false)]
            public string TantoTS
            {
                get { return outTantoTS; }
                set { outTantoTS = value; }
            }

            /// <summary>
            /// Pairタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outPair;

            /// <summary>
            /// Pairタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Pair", IsNullable = false)]
            public string Pair
            {
                get { return outPair; }
                set { outPair = value; }
            }

            /// <summary>
            /// Imageタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outImage;

            /// <summary>
            /// Imageタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Image", IsNullable = false)]
            public string Image
            {
                get { return outImage; }
                set { outImage = value; }
            }

            /// <summary>
            /// Tokkiタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outTokki;

            /// <summary>
            /// Tokkiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Tokki", IsNullable = false)]
            public string Tokki
            {
                get { return outTokki; }
                set { outTokki = value; }
            }

            /// <summary>
            /// Ryuuiタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outRyuui;

            /// <summary>
            /// Ryuuiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Ryuui", IsNullable = false)]
            public string Ryuui
            {
                get { return outRyuui; }
                set { outRyuui = value; }
            }

            /// <summary>
            /// Goyomeiタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outGoyomei;

            /// <summary>
            /// Goyomeiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Goyomei", IsNullable = false)]
            public string Goyomei
            {
                get { return outGoyomei; }
                set { outGoyomei = value; }
            }

            /// <summary>
            /// Memoタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outMemo;
            [XmlElementAttribute(ElementName = "Memo", IsNullable = false)]
            public string Memo
            {
                get { return outMemo; }
                set { outMemo = value; }
            }

            /// <summary>
            /// Mokutekiタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outMokuteki;
            [XmlElementAttribute(ElementName = "Mokuteki", IsNullable = false)]
            public string Mokuteki
            {
                get { return outMokuteki; }
                set { outMokuteki = value; }
            }

            /// <summary>
            /// FgMokutekiColorタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outFgMokutekiColor;
            [XmlElementAttribute(ElementName = "FgMokutekiColor", IsNullable = false)]
            public string FgMokutekiColor
            {
                get { return outFgMokutekiColor; }
                set { outFgMokutekiColor = value; }
            }

            /// <summary>
            /// 代車
            /// </summary>
            /// <remarks></remarks>
            private string outDaisya;
            [XmlElementAttribute(ElementName = "Daisya", IsNullable = false)]
            public string Daisya
            {
                get { return outDaisya; }
                set { outDaisya = value; }
            }

            /// <summary>
            /// DrinkInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            private DrinkInfo outDrinkInfo;
            [XmlElementAttribute(ElementName = "DrinkInfo", IsNullable = false)]
            public DrinkInfo DrinkInfo
            {
                get { return outDrinkInfo; }
                set { outDrinkInfo = value; }
            }

            /// <summary>
            /// CarInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            private CarInfo outCarInfo;

            /// <summary>
            /// CarInfoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CarInfo", IsNullable = false)]
            public CarInfo CarInfo
            {
                get { return outCarInfo; }
                set { outCarInfo = value; }
            }

            /// <summary>
            /// BusinessInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            private BusinessInfo outBusinessInfo;

            /// <summary>
            /// BusinessInfoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "BusinessInfo", IsNullable = false)]
            public BusinessInfo BusinessInfo
            {
                get { return outBusinessInfo; }
                set { outBusinessInfo = value; }
            }

            /// <summary>
            /// LTCフラグ
            /// </summary>
            private string outLtcFlg;

            /// <summary>
            /// LTCフラグ
            /// </summary>
            [XmlElementAttribute(ElementName = "LtcFlg", IsNullable = false)]
            public string LtcFlg
            {
                get { return outLtcFlg; }
                set { outLtcFlg = value; }
            }

            /// <summary>
            /// 重要メモ
            /// </summary>
            private string outJuyoMemo;

            /// <summary>
            /// 重要メモ
            /// </summary>
            [XmlElementAttribute(ElementName = "JuyoMemo", IsNullable = false)]
            public string JuyoMemo
            {
                get { return outJuyoMemo; }
                set { outJuyoMemo = value; }
            }

            /// <summary>
            /// 重要メモ複数存在フラグ
            /// </summary>
            private string outFgJms;

            /// <summary>
            /// 重要メモ複数存在フラグ
            /// </summary>
            [XmlElementAttribute(ElementName = "FgJms", IsNullable = false)]
            public string FgJms
            {
                get { return outFgJms; }
                set { outFgJms = value; }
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
            private string outTeichaDate;

            /// <summary>
            /// TeichaDateタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "TeichaDate", IsNullable = true)]
            public string TeichaDate
            {
                get { return outTeichaDate; }
                set { outTeichaDate = value; }
            }

            /// <summary>
            /// Memoタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outMemo;

            /// <summary>
            /// Memoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Memo", IsNullable = false)]
            public string Memo
            {
                get { return outMemo; }
                set { outMemo = value; }
            }

            /// <summary>
            /// DrinkCustomerタグの定義
            /// </summary>
            /// <remarks></remarks>
            private List<DrinkCustomer> outDrinkCustomer;

            /// <summary>
            /// DrinkCustomerタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "DrinkCustomer", IsNullable = false)]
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
            private string outCarId;

            /// <summary>
            /// CarIdタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CarId", IsNullable = true)]
            public string CarId
            {
                get { return outCarId; }
                set { outCarId = value; }
            }

            /// <summary>
            /// CarNameタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outCarName;

            /// <summary>
            /// CarNameタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CarName", IsNullable = false)]
            public string CarName
            {
                get { return outCarName; }
                set { outCarName = value; }
            }

            /// <summary>
            /// CarColorタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outCarColor;

            /// <summary>
            /// CarColorタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CarColor", IsNullable = false)]
            public string CarColor
            {
                get { return outCarColor; }
                set { outCarColor = value; }
            }

            /// <summary>
            /// CarNumberタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outCarNumber;

            /// <summary>
            /// CarNumberタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CarNumber", IsNullable = false)]
            public string CarNumber
            {
                get { return outCarNumber; }
                set { outCarNumber = value; }
            }

            /// <summary>
            /// WarehousingTimeタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outWarehousingTime;

            /// <summary>
            /// WarehousingTimeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "WarehousingTime", IsNullable = false)]
            public string WarehousingTime
            {
                get { return outWarehousingTime; }
                set { outWarehousingTime = value; }
            }

            /// <summary>
            /// WorkSituationタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outWorkSituation;

            /// <summary>
            /// WorkSituationタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "WorkSituation", IsNullable = false)]
            public string WorkSituation
            {
                get { return outWorkSituation; }
                set { outWorkSituation = value; }
            }

            /// <summary>
            /// WorkCompletionBeforeTimeタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outWorkCompletionBeforeTime;

            /// <summary>
            /// WorkCompletionBeforeTimeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "WorkCompletionBeforeTime", IsNullable = false)]
            public string WorkCompletionBeforeTime
            {
                get { return outWorkCompletionBeforeTime; }
                set { outWorkCompletionBeforeTime = value; }
            }

            /// <summary>
            /// WorkCompletionTimeタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outWorkCompletionTime;

            /// <summary>
            /// WorkCompletionTimeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "WorkCompletionTime", IsNullable = false)]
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
            public string DeliveryTime
            {
                get { return outDeliveryTime; }
                set { outDeliveryTime = value; }
            }

            /// <summary>
            /// DeliveryTimeタグの定義
            /// </summary>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "DeliveryTime", IsNullable = false)]
            private string outDeliveryTime;

            /// <summary>
            /// ParkingAreaタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outParkingArea;

            /// <summary>
            /// ParkingAreaタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "ParkingArea", IsNullable = false)]
            public string ParkingArea
            {
                get { return outParkingArea; }
                set { outParkingArea = value; }
            }

            /// <summary>
            /// CarLocationタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outCarLocation;

            /// <summary>
            /// CarLocationタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CarLocation", IsNullable = false)]
            public string CarLocation
            {
                get { return outCarLocation; }
                set { outCarLocation = value; }
            }

            /// <summary>
            /// SelfCarWashFlgタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outSelfCarWashFlg;

            /// <summary>
            /// SelfCarWashFlgタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "SelfCarWashFlg", IsNullable = false)]
            public string SelfCarWashFlg
            {
                get { return outSelfCarWashFlg; }
                set { outSelfCarWashFlg = value; }
            }

            /// <summary>
            /// Imageタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outVclImage;

            /// <summary>
            /// Imageタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "VclImage", IsNullable = false)]
            public string VclImage
            {
                get { return outVclImage; }
                set { outVclImage = value; }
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
            private string outKanamei;

            /// <summary>
            /// Kanameiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Kanamei", IsNullable = false)]
            public string Kanamei
            {
                get { return outKanamei; }
                set { outKanamei = value; }
            }

            /// <summary>
            /// Kanjimeiタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outKanjimei;

            /// <summary>
            /// Kanameiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Kanjimei", IsNullable = false)]
            public string Kanjimei
            {
                get { return outKanjimei; }
                set { outKanjimei = value; }
            }

            /// <summary>
            /// ImageUrlタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outImageUrl;

            /// <summary>
            /// Kanameiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "ImageUrl", IsNullable = false)]
            public string ImageUrl
            {
                get { return outImageUrl; }
                set { outImageUrl = value; }
            }

            /// <summary>
            /// Resultsタグの定義
            /// </summary>
            /// <remarks></remarks>
            private List<Results> outResults;

            /// <summary>
            /// Resultsタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Results", IsNullable = false)]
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
            private string outTeichaDate;

            /// <summary>
            /// TeichaDateタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "TeichaDate", IsNullable = false)]
            public string TeichaDate
            {
                get { return outTeichaDate; }
                set { outTeichaDate = value; }
            }

            /// <summary>
            /// DrinkNameタグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outDrinkName;

            /// <summary>
            /// DrinkNameタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "DrinkName", IsNullable = false)]
            public string DrinkName
            {
                get { return outDrinkName; }
                set { outDrinkName = value; }
            }

            /// <summary>
            /// DrinkName2タグの定義
            /// </summary>
            /// <remarks></remarks>
            private string outDrinkName2;

            /// <summary>
            /// DrinkNameタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "DrinkName2", IsNullable = false)]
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
            private string outMemo;

            /// <summary>
            /// Memoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "Memo", IsNullable = false)]
            public string Memo
            {
                get { return outMemo; }
                set { outMemo = value; }
            }
        }
    }
}
