using System;
using System.Xml.Serialization;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9L30605 回送応対登録IF
    /// </summary>
    [XmlRoot("Request")]
    public class IC9L30605RequestXmlData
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
            /// TransmissionDateタグの定義
            /// </summary>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            private string outTransmissionDate;

            /// <summary>
            /// TransmissionDateタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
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
            [XmlElementAttribute(ElementName = "CdKaisya", IsNullable = false)]
            private String outCdKaisya;

            /// <summary>
            /// CdKaisyaタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CdKaisya", IsNullable = false)]
            public String CdKaisya
            {
                get { return outCdKaisya; }
                set { outCdKaisya = value; }
            }

            /// <summary>
            /// CdTenpoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CdTenpo", IsNullable = false)]
            private String outCdTenpo;

            /// <summary>
            /// CdTenpoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CdTenpo", IsNullable = false)]
            public String CdTenpo
            {
                get { return outCdTenpo; }
                set { outCdTenpo = value; }
            }

            /// <summary>
            /// KbnOperationタグの定義
            /// </summary>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "KbnOperation", IsNullable = false)]
            private String outKbnOperation;

            /// <summary>
            /// KbnOperationタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "KbnOperation", IsNullable = false)]
            public String KbnOperation
            {
                get { return outKbnOperation; }
                set { outKbnOperation = value; }
            }

            /// <summary>
            /// CdVehicleタグの定義
            /// </summary>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CdVehicle", IsNullable = false)]
            private String outCdVehicle;

            /// <summary>
            /// CdVehicleタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CdVehicle", IsNullable = false)]
            public String CdVehicle
            {
                get { return outCdVehicle; }
                set { outCdVehicle = value; }
            }

            /// <summary>
            /// CdNotifyVisitタグの定義
            /// </summary>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CdNotifyVisit", IsNullable = false)]
            private String outCdNotifyVisit;

            /// <summary>
            /// CdNotifyVisitタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CdNotifyVisit", IsNullable = false)]
            public String CdNotifyVisit
            {
                get { return outCdNotifyVisit; }
                set { outCdNotifyVisit = value; }
            }

            /// <summary>
            /// CdStaffタグの定義
            /// </summary>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CdStaff", IsNullable = false)]
            private String outCdStaff;

            /// <summary>
            /// CdStaffタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [XmlElementAttribute(ElementName = "CdStaff", IsNullable = false)]
            public String CdStaff
            {
                get { return outCdStaff; }
                set { outCdStaff = value; }
            }        
        }
    }
}
