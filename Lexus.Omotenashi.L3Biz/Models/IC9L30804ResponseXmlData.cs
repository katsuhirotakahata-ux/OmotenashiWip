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
            /// <remarks></remarks>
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
            public SendOffInfo(IEnumerable<XElement> nodeList)
            {
                foreach (XElement node in nodeList)
                {
                    switch (WebServiceUtil.Value(WebServiceUtil.Track(node, "key")))
                    {
                        case "TransmissionDate":
                            TransmissionDate = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "TutiID":
                            TutiID = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "CUSTOMERID":
                            CUSTOMERID = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "IMAGEURL":
                            IMAGEURL = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "OKYAKUSEI":
                            OKYAKUSEI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "OKYAKUMEI":
                            OKYAKUMEI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "SHIYOUSYASEI":
                            SHIYOUSYASEI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "SHIYOUSYAMEI":
                            SHIYOUSYAMEI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "JIKOKU":
                            JIKOKU = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "MOKUTEKI":
                            MOKUTEKI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "SYASYU":
                            SYASYU = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "IRO":
                            IRO = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "SYABAN":
                            SYABAN = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "RYUI":
                            RYUI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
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
            /// お客様姓(カナ)(OKYAKUSEI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OKYAKUSEI", IsNullable = false)]
            private String outOKYAKUSEI;

            /// <summary>
            /// お客様姓(カナ)(OKYAKUSEI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OKYAKUSEI", IsNullable = false)]
            public String OKYAKUSEI
            {
                get { return outOKYAKUSEI; }
                set { outOKYAKUSEI = value; }
            }

            /// <summary>
            /// お客様名(カナ)(OKYAKUMEI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OKYAKUMEI", IsNullable = false)]
            private String outOKYAKUMEI;

            /// <summary>
            /// お客様名(カナ)(OKYAKUMEI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OKYAKUMEI", IsNullable = false)]
            public String OKYAKUMEI
            {
                get { return outOKYAKUMEI; }
                set { outOKYAKUMEI = value; }
            }

            /// <summary>
            /// 使用者姓(カナ)(SHIYOUSYASEI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SHIYOUSYASEI", IsNullable = false)]
            private String outSHIYOUSYASEI;

            /// <summary>
            /// 使用者姓(カナ)(SHIYOUSYASEI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SHIYOUSYASEI", IsNullable = false)]
            public String SHIYOUSYASEI
            {
                get { return outSHIYOUSYASEI; }
                set { outSHIYOUSYASEI = value; }
            }

            /// <summary>
            /// 使用者名(カナ)(SHIYOUSYAMEI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SHIYOUSYAMEI", IsNullable = false)]
            private String outSHIYOUSYAMEI;

            /// <summary>
            /// 使用者名(カナ)(SHIYOUSYAMEI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SHIYOUSYAMEI", IsNullable = false)]
            public String SHIYOUSYAMEI
            {
                get { return outSHIYOUSYAMEI; }
                set { outSHIYOUSYAMEI = value; }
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
        }
    }
}