using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Lexus.Omotenashi.L0Biz.Util;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// IC9L30804_お見送り指示リスト取得IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L30804Response.xsd")]
    public class IC9L30804ResponseXmlData
    {
        /// <summary>
        /// Headタグの定義
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        private RootHead outHead;

        /// <summary>
        /// Headerタグのプロパティ
        /// </summary>
        public RootHead Head
        {
            get { return outHead; }
            set { outHead = value; }
        }

        /// <summary>
        /// Detailタグの定義
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
        private RootDetail outDetail;

        /// <summary>
        /// Detailタグのプロパティ
        /// </summary>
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
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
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
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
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
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Common", IsNullable = false)]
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
            /// SendOffListタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SendOffList", IsNullable = false)]
            private SendOffList outSendOffList;

            /// <summary>
            /// SendOffListタグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SendOffList", IsNullable = false)]
            public SendOffList SendOffList
            {
                get { return outSendOffList; }
                set { outSendOffList = value; }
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
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultCode", IsNullable = false)]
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
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = true)]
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
        /// SendOffListタグ用クラス
        /// </summary>
        public class SendOffList
        {
            /// <summary>
            /// 総数(Count)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Count", IsNullable = false)]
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
            /// SendOffInfoタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SendOffInfo", IsNullable = false)]
            private List<SendOffInfo> outSendOffInfo;

            /// <summary>
            /// SendOffInfoタグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SendOffInfo", IsNullable = false)]
            public List<SendOffInfo> SendOffInfo
            {
                get { return outSendOffInfo; }
                set { outSendOffInfo = value; }
            }
        }

        /// <summary>
        /// SendOffInfoタグ用クラス
        /// </summary>
        public class SendOffInfo
        {
            #region コンストラクタ
            public SendOffInfo()
            {
            }
            public SendOffInfo(string transmissionDate, string tutiID, IEnumerable<XElement> nodeList)
            {
                TransmissionDate = transmissionDate;
                TutiID = tutiID;

                foreach (XElement node in nodeList)
                {
                    switch (WebServiceUtil.Track(node, "key").Value)
                    {
                        case "CUSTOMERID":
                            CUSTOMERID = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "IMAGEURL":
                            IMAGEURL = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "KANAMEI":
                            KANAMEI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "KANJIMEI":
                            KANJIMEI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "FGSAMA":
                            FGSAMA = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "JIKOKU":
                            JIKOKU = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "MOKUTEKI":
                            MOKUTEKI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "SYASYU":
                            SYASYU = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "IRO":
                            IRO = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "SYABAN":
                            SYABAN = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "RYUI":
                            RYUI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "TOKKI":
                            TOKKI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "MOUSIOKURI":
                            MOUSIOKURI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        default:
                            break;
                    }
                }
            }
            #endregion

            /// <summary>
            /// 送信日時(TransmissionDate)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            private String outTransmissionDate;

            /// <summary>
            /// 送信日時(TransmissionDate)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            public String TransmissionDate
            {
                get { return outTransmissionDate; }
                set { outTransmissionDate = value; }
            }

            /// <summary>
            /// 通知ID(TutiID)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TutiID", IsNullable = false)]
            private String outTutiID;

            /// <summary>
            /// 通知ID(TutiID)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TutiID", IsNullable = false)]
            public String TutiID
            {
                get { return outTutiID; }
                set { outTutiID = value; }
            }

            /// <summary>
            /// 顧客ID(CUSTOMERID)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CUSTOMERID", IsNullable = false)]
            private String outCUSTOMERID;

            /// <summary>
            /// 顧客ID(CUSTOMERID)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CUSTOMERID", IsNullable = false)]
            public String CUSTOMERID
            {
                get { return outCUSTOMERID; }
                set { outCUSTOMERID = value; }
            }

            /// <summary>
            /// 画像URL(IMAGEURL)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "IMAGEURL", IsNullable = false)]
            private String outIMAGEURL;

            /// <summary>
            /// 画像URL(IMAGEURL)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "IMAGEURL", IsNullable = false)]
            public String IMAGEURL
            {
                get { return outIMAGEURL; }
                set { outIMAGEURL = value; }
            }

            /// <summary>
            /// 顧客表示名称(ｶﾅ)(KANAMEI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KANAMEI", IsNullable = false)]
            private String outKANAMEI;

            /// <summary>
            /// 顧客表示名称(ｶﾅ)(KANAMEI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KANAMEI", IsNullable = false)]
            public String KANAMEI
            {
                get { return outKANAMEI; }
                set { outKANAMEI = value; }
            }

            /// <summary>
            /// 顧客表示名称(漢字)(KANJIMEI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KANJIMEI", IsNullable = false)]
            private String outKANJIMEI;

            /// <summary>
            /// 顧客表示名称(漢字)(KANJIMEI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KANJIMEI", IsNullable = false)]
            public String KANJIMEI
            {
                get { return outKANJIMEI; }
                set { outKANJIMEI = value; }
            }

            /// <summary>
            /// 様不要フラグ(FGSAMA)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGSAMA", IsNullable = false)]
            private String outFGSAMA;

            /// <summary>
            /// 様不要フラグ(FGSAMA)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGSAMA", IsNullable = false)]
            public String FGSAMA
            {
                get { return outFGSAMA; }
                set { outFGSAMA = value; }
            }

            /// <summary>
            /// 来店時刻(JIKOKU)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "JIKOKU", IsNullable = false)]
            private String outJIKOKU;

            /// <summary>
            /// 来店時刻(JIKOKU)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "JIKOKU", IsNullable = false)]
            public String JIKOKU
            {
                get { return outJIKOKU; }
                set { outJIKOKU = value; }
            }

            /// <summary>
            /// 来店目的(MOKUTEKI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOKUTEKI", IsNullable = false)]
            private String outMOKUTEKI;

            /// <summary>
            /// 来店目的(MOKUTEKI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOKUTEKI", IsNullable = false)]
            public String MOKUTEKI
            {
                get { return outMOKUTEKI; }
                set { outMOKUTEKI = value; }
            }

            /// <summary>
            /// 車種(SYASYU)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYASYU", IsNullable = false)]
            private String outSYASYU;

            /// <summary>
            /// 車種(SYASYU)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYASYU", IsNullable = false)]
            public String SYASYU
            {
                get { return outSYASYU; }
                set { outSYASYU = value; }
            }

            /// <summary>
            /// 車色(IRO)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "IRO", IsNullable = false)]
            private String outIRO;

            /// <summary>
            /// 車色(IRO)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "IRO", IsNullable = false)]
            public String IRO
            {
                get { return outIRO; }
                set { outIRO = value; }
            }

            /// <summary>
            /// 車番(SYABAN)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYABAN", IsNullable = false)]
            private String outSYABAN;

            /// <summary>
            /// 車番(SYABAN)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYABAN", IsNullable = false)]
            public String SYABAN
            {
                get { return outSYABAN; }
                set { outSYABAN = value; }
            }

            /// <summary>
            /// 留意事項(RYUI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RYUI", IsNullable = false)]
            private String outRYUI;

            /// <summary>
            /// 留意事項(RYUI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RYUI", IsNullable = false)]
            public String RYUI
            {
                get { return outRYUI; }
                set { outRYUI = value; }
            }

            /// <summary>
            /// 特記事項(TOKKI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TOKKI", IsNullable = false)]
            private String outTOKKI;

            /// <summary>
            /// 特記事項(TOKKI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TOKKI", IsNullable = false)]
            public String TOKKI
            {
                get { return outTOKKI; }
                set { outTOKKI = value; }
            }

            /// <summary>
            /// 申し送り(MOUSIOKURI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOUSIOKURI", IsNullable = false)]
            private String outMOUSIOKURI;

            /// <summary>
            /// 申し送り(MOUSIOKURI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOUSIOKURI", IsNullable = false)]
            public String MOUSIOKURI
            {
                get { return outMOUSIOKURI; }
                set { outMOUSIOKURI = value; }
            }
        }
    }
}