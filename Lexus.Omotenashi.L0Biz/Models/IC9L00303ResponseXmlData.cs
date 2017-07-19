using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// IC9L00303_iBeacon設定取得IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L00303Response.xsd")]
    public class IC9L00303ResponseXmlData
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
            #region 変数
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

            #endregion

            #region プロパティ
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
            #endregion
        }

        /// <summary>
        /// Detailタグ用クラス
        /// </summary>
        public class RootDetail
        {
            #region 変数
            /// <summary>
            /// Commonタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            private DetailCommon outCommon;

            /// <summary>
            /// BeaconSettingModelListタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "BeaconSettingModelList", IsNullable = false)]
            private List<BeaconSettingModelList> outBeaconSettingModelList;
            #endregion

            #region プロパティ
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
            /// BeaconSettingModelListタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "BeaconSettingModelList", IsNullable = false)]
            public List<BeaconSettingModelList> BeaconSettingModelList
            {
                get { return outBeaconSettingModelList; }
                set { outBeaconSettingModelList = value; }
            }
            #endregion
        }

        /// <summary>
        /// Commonタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class DetailCommon
        {
            #region 変数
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
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = false)]
            private string outMessage;

            #endregion

            #region プロパティ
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
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = false)]
            public string Message
            {
                get { return outMessage; }
                set { outMessage = value; }
            }

            #endregion
        }

        /// <summary>
        /// BeaconSettingModelListクラス
        /// </summary>
        public class BeaconSettingModelList
        {
            #region 変数
            /// <summary>
            /// beaconNumberタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "beaconNumber", IsNullable = false)]
            private int outBeaconNumber;

            /// <summary>
            /// CdUuidタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdUuid", IsNullable = false)]
            private string outCdUuid;

            /// <summary>
            /// CdMajorタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdMajor", IsNullable = false)]
            private int outCdMajor;

            /// <summary>
            /// CdMinorタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdMinor", IsNullable = false)]
            private int outCdMinor;

            /// <summary>
            /// MjRssiタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MjRssi", IsNullable = false)]
            private int outMjRssi;

            /// <summary>
            /// CdTareaタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdTarea", IsNullable = false)]
            private string outCdTarea;

            /// <summary>
            /// CdTablenoタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdTableno", IsNullable = false)]
            private string outCdTableno;

            #endregion

            #region プロパティ
            /// <summary>
            /// beaconNumberタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "beaconNumber", IsNullable = false)]
            public int beaconNumber
            {
                get { return outBeaconNumber; }
                set { outBeaconNumber = value; }
            }

            /// <summary>
            /// CdUuidタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdUuid", IsNullable = false)]
            public string CdUuid
            {
                get { return outCdUuid; }
                set { outCdUuid = value; }
            }


            /// <summary>
            /// CdMajorタグ用のプロパティ 
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdMajor", IsNullable = false)]
            public int CdMajor
            {
                get { return outCdMajor; }
                set { outCdMajor = value; }
            }

            /// <summary>
            /// CdMinorタグ用のプロパティ 
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdMinor", IsNullable = false)]
            public int CdMinor
            {
                get { return outCdMinor; }
                set { outCdMinor = value; }
            }

            /// <summary>
            /// MjRssiタグ用のプロパティ 
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MjRssi", IsNullable = false)]
            public int MjRssi
            {
                get { return outMjRssi; }
                set { outMjRssi = value; }
            }

            /// <summary>
            /// CdTareaタグ用のプロパティ 
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdTarea", IsNullable = false)]
            public string CdTarea
            {
                get { return outCdTarea; }
                set { outCdTarea = value; }
            }

            /// <summary>
            /// CdTablenoタグ用のプロパティ 
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdTableno", IsNullable = false)]
            public string CdTableno
            {
                get { return outCdTableno; }
                set { outCdTableno = value; }
            }

            #endregion
        }


    }
}
