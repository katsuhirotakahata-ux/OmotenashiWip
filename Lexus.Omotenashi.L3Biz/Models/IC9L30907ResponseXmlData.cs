using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9L30907_洗車拭上リスト取得IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>洗車拭上リスト取得IFのXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L30907Response.xsd")]
    public class IC9L30907ResponseXmlData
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
            /// CarWashListタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CarWashList", IsNullable = false)]
            private CarWashList outCarWashList;

            /// <summary>
            /// CarWashListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CarWashList", IsNullable = false)]
            public CarWashList CarWashList
            {
                get { return outCarWashList; }
                set { outCarWashList = value; }
            }

            /// <summary>
            /// WipeUpListタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WipeUpList", IsNullable = false)]
            private WipeUpList outWipeUpList;

            /// <summary>
            /// AreaListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WipeUpList", IsNullable = false)]
            public WipeUpList WipeUpList
            {
                get { return outWipeUpList; }
                set { outWipeUpList = value; }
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
        /// CarWashInfoタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class CarWashList
        {
            /// <summary>
            /// AreaInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CarWashInfo", IsNullable = false)]
            private List<CarWashInfo> outCarWashInfo;

            /// <summary>
            /// AreaListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CarWashInfo", IsNullable = false)]
            public List<CarWashInfo> CarWashInfo
            {
                get { return outCarWashInfo; }
                set { outCarWashInfo = value; }
            }
        }

        /// <summary>
        /// CarWashInfoタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class CarWashInfo
        {
            /// <summary>
            /// CdVehicleタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdVehicle", IsNullable = false)]
            private string outCdVehicle;

            /// <summary>
            /// CdNotifyVisitタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdNotifyVisit", IsNullable = false)]
            private string outCdNotifyVisit;

            /// <summary>
            /// CdStatusタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdStatus", IsNullable = true)]
            private string outCdStatus;

            /// <summary>
            /// Okyakuseiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Okyakusei", IsNullable = true)]
            private string outOkyakusei;

            /// <summary>
            /// Okyakumeiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Okyakumei", IsNullable = true)]
            private string outOkyakumei;

            /// <summary>
            /// Siyouseiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Siyousei", IsNullable = true)]
            private string outSiyousei;

            /// <summary>
            /// Siyoumeiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Siyoumei", IsNullable = true)]
            private string outSiyoumei;

            /// <summary>
            /// TmKaishiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TmKaishi", IsNullable = true)]
            private string outTmKaishi;

            /// <summary>
            /// TmKanryoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TmKanryo", IsNullable = true)]
            private string outTmKanryo;

            /// <summary>
            /// Syasyuタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Syasyu", IsNullable = true)]
            private string outSyasyu;

            /// <summary>
            /// Iroタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Iro", IsNullable = true)]
            private string outIro;

            /// <summary>
            /// Syabanタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Syaban", IsNullable = true)]
            private string outSyaban;

            /// <summary>
            /// Ryuiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Ryui", IsNullable = true)]
            private string outRyui;

            /// <summary>
            /// Sntagymeタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Sntagyme", IsNullable = true)]
            private string outSntagyme;

            /// <summary>
            /// FgSeisoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FgSeiso", IsNullable = true)]
            private string outFgSeiso;

            /// <summary>
            /// FgServiceタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FgService", IsNullable = true)]
            private string outFgService;

            /// <summary>
            /// CdVehicleタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdVehicle", IsNullable = false)]
            public string CdVehicle
            {
                get { return outCdVehicle; }
                set { outCdVehicle = value; }
            }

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
            /// CdStatusタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdStatus", IsNullable = false)]
            public string CdStatus
            {
                get { return outCdStatus; }
                set { outCdStatus = value; }
            }

            /// <summary>
            /// Okyakuseiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Okyakusei", IsNullable = true)]
            public string Okyakusei
            {
                get { return outOkyakusei; }
                set { outOkyakusei = value; }
            }

            /// <summary>
            /// Okyakumeiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Okyakumei", IsNullable = true)]
            public string Okyakumei
            {
                get { return outOkyakumei; }
                set { outOkyakumei = value; }
            }

            /// <summary>
            /// Siyouseiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Siyousei", IsNullable = true)]
            public string Siyousei
            {
                get { return outSiyousei; }
                set { outSiyousei = value; }
            }

            /// <summary>
            /// Siyoumeiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Siyoumei", IsNullable = true)]
            public string Siyoumei
            {
                get { return outSiyoumei; }
                set { outSiyoumei = value; }
            }

            /// <summary>
            /// TmKaishiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TmKaishi", IsNullable = true)]
            public string TmKaishi
            {
                get { return outTmKaishi; }
                set { outTmKaishi = value; }
            }

            /// <summary>
            /// TmKanryoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TmKanryo", IsNullable = true)]
            public string TmKanryo
            {
                get { return outTmKanryo; }
                set { outTmKanryo = value; }
            }

            /// <summary>
            /// Syasyuタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Syasyu", IsNullable = true)]
            public string Syasyu
            {
                get { return outSyasyu; }
                set { outSyasyu = value; }
            }

            /// <summary>
            /// Iroタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Iro", IsNullable = true)]
            public string Iro
            {
                get { return outIro; }
                set { outIro = value; }
            }

            /// <summary>
            /// Syabanタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Syaban", IsNullable = true)]
            public string Syaban
            {
                get { return outSyaban; }
                set { outSyaban = value; }
            }

            /// <summary>
            /// Ryuiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Ryui", IsNullable = true)]
            public string Ryui
            {
                get { return outRyui; }
                set { outRyui = value; }
            }

            /// <summary>
            /// Sntagymeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Sntagyme", IsNullable = true)]
            public string Sntagyme
            {
                get { return outSntagyme; }
                set { outSntagyme = value; }
            }

            /// <summary>
            /// FgSeisoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FgSeiso", IsNullable = true)]
            public string FgSeiso
            {
                get { return outFgSeiso; }
                set { outFgSeiso = value; }
            }

            /// <summary>
            /// FgServiceタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FgService", IsNullable = true)]
            public string FgService
            {
                get { return outFgService; }
                set { outFgService = value; }
            }
        }

        /// <summary>
        /// WipeUpListタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class WipeUpList
        {
            /// <summary>
            /// AreaInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WipeUpInfo", IsNullable = false)]
            private List<WipeUpInfo> outWipeUpInfo;

            /// <summary>
            /// AreaListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WipeUpInfo", IsNullable = false)]
            public List<WipeUpInfo> WipeUpInfo
            {
                get { return outWipeUpInfo; }
                set { outWipeUpInfo = value; }
            }
        }

        /// <summary>
        /// WipeUpInfoタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class WipeUpInfo
        {
            /// <summary>
            /// CdVehicleタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdVehicle", IsNullable = false)]
            private string outCdVehicle;

            /// <summary>
            /// CdNotifyVisitタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdNotifyVisit", IsNullable = false)]
            private string outCdNotifyVisit;

            /// <summary>
            /// CdStatusタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdStatus", IsNullable = true)]
            private string outCdStatus;

            /// <summary>
            /// Okyakuseiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Okyakusei", IsNullable = true)]
            private string outOkyakusei;

            /// <summary>
            /// Okyakumeiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Okyakumei", IsNullable = true)]
            private string outOkyakumei;

            /// <summary>
            /// Siyouseiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Siyousei", IsNullable = true)]
            private string outSiyousei;

            /// <summary>
            /// Siyoumeiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Siyoumei", IsNullable = true)]
            private string outSiyoumei;

            /// <summary>
            /// TmKaishiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TmKaishi", IsNullable = true)]
            private string outTmKaishi;

            /// <summary>
            /// TmKanryoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TmKanryo", IsNullable = true)]
            private string outTmKanryo;

            /// <summary>
            /// Syasyuタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Syasyu", IsNullable = true)]
            private string outSyasyu;

            /// <summary>
            /// Iroタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Iro", IsNullable = true)]
            private string outIro;

            /// <summary>
            /// Syabanタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Syaban", IsNullable = true)]
            private string outSyaban;

            /// <summary>
            /// Ryuiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Ryui", IsNullable = true)]
            private string outRyui;

            /// <summary>
            /// Sntagymeタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Sntagyme", IsNullable = true)]
            private string outSntagyme;

            /// <summary>
            /// FgServiceタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FgService", IsNullable = true)]
            private string outFgService;

            /// <summary>
            /// CdVehicleタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdVehicle", IsNullable = false)]
            public string CdVehicle
            {
                get { return outCdVehicle; }
                set { outCdVehicle = value; }
            }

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
            /// CdStatusタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdStatus", IsNullable = false)]
            public string CdStatus
            {
                get { return outCdStatus; }
                set { outCdStatus = value; }
            }

            /// <summary>
            /// Okyakuseiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Okyakusei", IsNullable = true)]
            public string Okyakusei
            {
                get { return outOkyakusei; }
                set { outOkyakusei = value; }
            }

            /// <summary>
            /// Okyakumeiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Okyakumei", IsNullable = true)]
            public string Okyakumei
            {
                get { return outOkyakumei; }
                set { outOkyakumei = value; }
            }

            /// <summary>
            /// Capacityタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Siyousei", IsNullable = true)]
            public string Siyousei
            {
                get { return outSiyousei; }
                set { outSiyousei = value; }
            }

            /// <summary>
            /// Siyoumeiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Siyoumei", IsNullable = true)]
            public string Siyoumei
            {
                get { return outSiyoumei; }
                set { outSiyoumei = value; }
            }

            /// <summary>
            /// TmKaishiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TmKaishi", IsNullable = true)]
            public string TmKaishi
            {
                get { return outTmKaishi; }
                set { outTmKaishi = value; }
            }

            /// <summary>
            /// TmKanryoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TmKanryo", IsNullable = true)]
            public string TmKanryo
            {
                get { return outTmKanryo; }
                set { outTmKanryo = value; }
            }

            /// <summary>
            /// Syasyuタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Syasyu", IsNullable = true)]
            public string Syasyu
            {
                get { return outSyasyu; }
                set { outSyasyu = value; }
            }

            /// <summary>
            /// Iroタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Iro", IsNullable = true)]
            public string Iro
            {
                get { return outIro; }
                set { outIro = value; }
            }

            /// <summary>
            /// Syabanタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Syaban", IsNullable = true)]
            public string Syaban
            {
                get { return outSyaban; }
                set { outSyaban = value; }
            }

            /// <summary>
            /// Ryuiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Ryui", IsNullable = true)]
            public string Ryui
            {
                get { return outRyui; }
                set { outRyui = value; }
            }

            /// <summary>
            /// Sntagymeタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Sntagyme", IsNullable = true)]
            public string Sntagyme
            {
                get { return outSntagyme; }
                set { outSntagyme = value; }
            }

            /// <summary>
            /// FgServiceタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FgService", IsNullable = true)]
            public string FgService
            {
                get { return outFgService; }
                set { outFgService = value; }
            }
        }
    }
}
