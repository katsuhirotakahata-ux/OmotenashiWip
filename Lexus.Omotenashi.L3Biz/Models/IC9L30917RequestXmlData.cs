using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9L30917_洗車実績登録IFを格納するクラス
    /// </summary>
    /// <remarks>解析用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Request")]
    public class IC9L30917RequestXmlData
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
            /// CdHanbaitenタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdHanbaiten", IsNullable = false)]
            private String outCdHanbaiten;

            /// <summary>
            /// CdHanbaitenタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdHanbaiten", IsNullable = false)]
            public String CdHanbaiten
            {
                get { return outCdHanbaiten; }
                set { outCdHanbaiten = value; }
            }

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
            /// KbnWashタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KbnWash", IsNullable = false)]
            private String outKbnWash;

            /// <summary>
            /// KbnWashタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KbnWash", IsNullable = false)]
            public String KbnWash
            {
                get { return outKbnWash; }
                set { outKbnWash = value; }
            }

            /// <summary>
            /// KbnWashWorkタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KbnWashWork", IsNullable = false)]
            private String outKbnWashWork;

            /// <summary>
            /// KbnWashWorkタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KbnWashWork", IsNullable = false)]
            public String KbnWashWork
            {
                get { return outKbnWashWork; }
                set { outKbnWashWork = value; }
            }

            /// <summary>
            /// CdRikushタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdRikush", IsNullable = false)]
            private String outCdRikush;

            /// <summary>
            /// CdRikushタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdRikush", IsNullable = false)]
            public String CdRikush
            {
                get { return outCdRikush; }
                set { outCdRikush = value; }
            }

            /// <summary>
            /// KbnSyasyuタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KbnSyasyu", IsNullable = false)]
            private String outKbnSyasyu;

            /// <summary>
            /// KbnSyasyuタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KbnSyasyu", IsNullable = false)]
            public String KbnSyasyu
            {
                get { return outKbnSyasyu; }
                set { outKbnSyasyu = value; }
            }

            /// <summary>
            /// CdGyotaiタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdGyotai", IsNullable = false)]
            private String outCdGyotai;

            /// <summary>
            /// CdGyotaiタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdGyotai", IsNullable = false)]
            public String CdGyotai
            {
                get { return outCdGyotai; }
                set { outCdGyotai = value; }
            }

            /// <summary>
            /// NoSeiriタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoSeiri", IsNullable = false)]
            private String outNoSeiri;

            /// <summary>
            /// NoSeiriタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoSeiri", IsNullable = false)]
            public String NoSeiri
            {
                get { return outNoSeiri; }
                set { outNoSeiri = value; }
            }

            /// <summary>
            /// MjRFIDTagタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MjRFIDTag", IsNullable = false)]
            private String outMjRFIDTag;

            /// <summary>
            /// MjRFIDTagタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MjRFIDTag", IsNullable = false)]
            public String MjRFIDTag
            {
                get { return outMjRFIDTag; }
                set { outMjRFIDTag = value; }
            }
        }
    }
}
