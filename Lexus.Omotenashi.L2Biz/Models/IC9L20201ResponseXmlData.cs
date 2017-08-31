using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Lexus.Omotenashi.L0Biz.Util;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// IC9L20201_お出迎え指示リスト取得IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L20201Response.xsd")]
    public class IC9L20201ResponseXmlData
    {
        /// <summary>
        /// Headタグの定義
        /// </summary>
        private RootHead outHead;

        /// <summary>
        /// Headerタグのプロパティ
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        public RootHead Head
        {
            get { return outHead; }
            set { outHead = value; }
        }

        /// <summary>
        /// Detailタグの定義
        /// </summary>
        private RootDetail outDetail;

        /// <summary>
        /// Detailタグのプロパティ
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
        public class RootHead
        {
            /// <summary>
            /// 受信日時(ReceivedDate)タグの定義
            /// </summary>
            private string outReceivedDate;

            /// <summary>
            /// 受信日時(ReceivedDate)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
            public string ReceivedDate
            {
                get { return outReceivedDate; }
                set { outReceivedDate = value; }
            }

            /// <summary>
            /// 送信日時(TransmissionDate)タグの定義
            /// </summary>
            private string outTransmissionDate;

            /// <summary>
            /// 送信日時(TransmissionDate)タグのプロパティ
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
        public class RootDetail
        {
            /// <summary>
            /// Commonタグの定義
            /// </summary>
            private Common outCommon;

            /// <summary>
            /// Commonタグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            public Common Common
            {
                get { return outCommon; }
                set { outCommon = value; }
            }

            /// <summary>
            /// WelcomeInfoListタグの定義
            /// </summary>
            private WelcomeInfoList outWelcomeInfoList;

            /// <summary>
            /// WelcomeInfoListタグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WelcomeInfoList", IsNullable = false)]
            public WelcomeInfoList WelcomeInfoList
            {
                get { return outWelcomeInfoList; }
                set { outWelcomeInfoList = value; }
            }

        }

        /// <summary>
        /// Commonタグ用クラス
        /// </summary>
        public class Common
        {
            /// <summary>
            /// 終了コード(ResultCode)タグの定義
            /// </summary>
            private string outResultCode;

            /// <summary>
            /// 終了コード(ResultCode)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultCode", IsNullable = false)]
            public string ResultCode
            {
                get { return outResultCode; }
                set { outResultCode = value; }
            }

            /// <summary>
            /// メッセージ(Message)タグの定義
            /// </summary>
            private string outMessage;

            /// <summary>
            /// メッセージ(Message)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = true)]
            public string Message
            {
                get { return outMessage; }
                set { outMessage = value; }
            }

        }

        /// <summary>
        /// WelcomeInfoListタグ用クラス
        /// </summary>
        public class WelcomeInfoList
        {
            /// <summary>
            /// 総数(Count)タグの定義
            /// </summary>
            private int outCount;

            /// <summary>
            /// 総数(Count)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Count", IsNullable = false)]
            public int Count
            {
                get { return outCount; }
                set { outCount = value; }
            }

            /// <summary>
            /// WelcomeInfoタグの定義
            /// </summary>
            private List<XElement> outWelcomeInfo;
            
            /// <summary>
            /// WelcomeInfoタグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlAnyElement]
            public List<XElement> WelcomeInfo
            {
                get { return outWelcomeInfo; }
                set { outWelcomeInfo = value; }
            }
        }
    }
}