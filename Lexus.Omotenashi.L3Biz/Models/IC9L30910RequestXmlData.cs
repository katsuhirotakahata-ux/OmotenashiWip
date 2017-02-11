using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9L30910_洗車拭上作業予約IFを格納するクラス
    /// </summary>
    /// <remarks>解析用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Request")]
    public class IC9L30910RequestXmlData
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
            /// TransmissionDateタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            private string outTransmissionDate;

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
            /// CdKaisyaタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdKaisya", IsNullable = false)]
            private String outCdKaisya;

            /// <summary>
            /// CdKaisyaタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdKaisya", IsNullable = false)]
            public String CdKaisya
            {
                get { return outCdKaisya; }
                set { outCdKaisya = value; }
            }

            /// <summary>
            /// CdTenpoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdTenpo", IsNullable = false)]
            private String outCdTenpo;

            /// <summary>
            /// CdTenpoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdTenpo", IsNullable = false)]
            public String CdTenpo
            {
                get { return outCdTenpo; }
                set { outCdTenpo = value; }
            }

            /// <summary>
            /// CdVehicleタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdVehicle", IsNullable = false)]
            private String outCdVehicle;

            /// <summary>
            /// CdVehicleタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdVehicle", IsNullable = false)]
            public String CdVehicle
            {
                get { return outCdVehicle; }
                set { outCdVehicle = value; }
            }

            /// <summary>
            /// NotifyVisitタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdNotifyVisit", IsNullable = false)]
            private String outCdNotifyVisit;

            /// <summary>
            /// NotifyVisitタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdNotifyVisit", IsNullable = false)]
            public String CdNotifyVisit
            {
                get { return outCdNotifyVisit; }
                set { outCdNotifyVisit = value; }
            }

            /// <summary>
            /// DtWashWishedタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DtWashWished", IsNullable = false)]
            private String outDtWashWished;

            /// <summary>
            /// DtWashWishedタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DtWashWished", IsNullable = false)]
            public String DtWashWished
            {
                get { return outDtWashWished; }
                set { outDtWashWished = value; }
            }

            /// <summary>
            /// KbWashReservationタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KbWashReservation", IsNullable = false)]
            private String outKbWashReservation;

            /// <summary>
            /// KbWashReservationタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KbWashReservation", IsNullable = false)]
            public String KbWashReservation
            {
                get { return outKbWashReservation; }
                set { outKbWashReservation = value; }
            }
        }
    }
}
