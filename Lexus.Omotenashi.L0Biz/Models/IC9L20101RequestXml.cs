using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// IC9L20101_ナンバー通知IFのXMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Request")]
    public class IC9L20101RequestXml
    {
        /// <summary>
        /// Headタグの定義
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        private RootHead outHead;

        /// <summary>
        /// Detailタグの定義
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
        private RootDetail outDetail;

        /// <summary>
        /// Headタグ用プロパティ
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        public RootHead Head
        {
            get { return outHead; }
            set { outHead = value; }
        }

        /// <summary>
        /// Detailタグ用プロパティ
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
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
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            private string outTransmissionDate;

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
        /// <remarks></remarks>
        public class RootDetail
        {
            #region 非公開変数

            /// <summary>
            /// DdKenchiタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DdKenchi", IsNullable = false)]
            private string outDdKenchi;

            /// <summary>
            /// CdKaisyaタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdKaisya", IsNullable = false)]
            private string outCdKaisya;

            /// <summary>
            /// CdTenpoタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdTenpo", IsNullable = false)]
            private string outCdTenpo;

            /// <summary>
            /// CdHanbaitnタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdHanbaitn", IsNullable = false)]
            private string outCdHanbaitn;

            /// <summary>
            /// CdKameraタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdKamera", IsNullable = false)]
            private string outCdKamera;

            /// <summary>
            /// NoRikushタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoRikush", IsNullable = false)]
            private string outNoRikush;

            /// <summary>
            /// NoSyasyuタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoSyasyu", IsNullable = false)]
            private string outNoSyasyu;

            /// <summary>
            /// NoGyotaiタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoGyotai", IsNullable = false)]
            private string outNoGyotai;

            /// <summary>
            /// NoSeiriタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoSeiri", IsNullable = false)]
            private string outNoSeiri;

            /// <summary>
            /// KbSyasyuタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KbSyasyu", IsNullable = false)]
            private string outKbSyasyu;

            /// <summary>
            /// KbInOutタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KbInOut", IsNullable = false)]
            private string outKbInOut;

            /// <summary>
            /// VclPicNmタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "VclPicNm", IsNullable = false)]
            private string outVclPicNm;

            #endregion

            #region 公開プロパティ

            /// <summary>
            /// DdKenchiタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DdKenchi", IsNullable = false)]
            public string DdKenchi
            {
                get { return outDdKenchi; }
                set { outDdKenchi = value; }
            }

            /// <summary>
            /// CdKaisyaタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdKaisya", IsNullable = false)]
            public string CdKaisya
            {
                get { return outCdKaisya; }
                set { outCdKaisya = value; }
            }

            /// <summary>
            /// CdTenpoタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdTenpo", IsNullable = false)]
            public string CdTenpo
            {
                get { return outCdTenpo; }
                set { outCdTenpo = value; }
            }

            /// <summary>
            /// CdHanbaitnタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdHanbaitn", IsNullable = false)]
            public string CdHanbaitn
            {
                get { return outCdHanbaitn; }
                set { outCdHanbaitn = value; }
            }

            /// <summary>
            /// CdKameraタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdKamera", IsNullable = false)]
            public string CdKamera
            {
                get { return outCdKamera; }
                set { outCdKamera = value; }
            }

            /// <summary>
            /// NoRikushタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoRikush", IsNullable = false)]
            public string NoRikush
            {
                get { return outNoRikush; }
                set { outNoRikush = value; }
            }

            /// <summary>
            /// NoSyasyuタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoSyasyu", IsNullable = false)]
            public string NoSyasyu
            {
                get { return outNoSyasyu; }
                set { outNoSyasyu = value; }
            }

            /// <summary>
            /// NoGyotaiタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoGyotai", IsNullable = false)]
            public string NoGyotai
            {
                get { return outNoGyotai; }
                set { outNoGyotai = value; }
            }

            /// <summary>
            /// NoSeiriタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NoSeiri", IsNullable = false)]
            public string NoSeiri
            {
                get { return outNoSeiri; }
                set { outNoSeiri = value; }
            }

            /// <summary>
            /// KbSyasyuタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KbSyasyu", IsNullable = false)]
            public string KbSyasyu
            {
                get { return outKbSyasyu; }
                set { outKbSyasyu = value; }
            }

            /// <summary>
            /// KbInOutタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KbInOut", IsNullable = false)]
            public string KbInOut
            {
                get { return outKbInOut; }
                set { outKbInOut = value; }
            }

            /// <summary>
            /// VclPicNmタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "VclPicNm", IsNullable = false)]
            public string VclPicNm
            {
                get { return outVclPicNm; }
                set { outVclPicNm = value; }
            }

            #endregion
        }

    }
}
