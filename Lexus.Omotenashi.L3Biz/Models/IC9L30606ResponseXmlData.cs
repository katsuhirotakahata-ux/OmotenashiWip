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
    /// IC9L30606_回送指示リスト取得IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L30606Response.xsd")]
    public class IC9L30606ResponseXmlData
    {
        /// <summary>
        /// Headタグの定義
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        private RootHead outHead;

        /// <summary>
        /// Headerタグプロパティ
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
        /// Detailタグプロパティ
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
            /// ForwardingListタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ForwardingList", IsNullable = false)]
            private ForwardingList outForwardingList;

            /// <summary>
            /// ForwardingListタグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ForwardingList", IsNullable = false)]
            public ForwardingList ForwardingList
            {
                get { return outForwardingList; }
                set { outForwardingList = value; }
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
        /// ForwardingListタグ用クラス
        /// </summary>
        public class ForwardingList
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
            /// ForwardingInfoタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ForwardingInfo", IsNullable = false)]
            private List<ForwardingInfo> outForwardingInfo;

            /// <summary>
            /// ForwardingInfoタグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ForwardingInfo", IsNullable = false)]
            public List<ForwardingInfo> ForwardingInfo
            {
                get { return outForwardingInfo; }
                set { outForwardingInfo = value; }
            }
        }

        /// <summary>
        /// ForwardingInfoタグ用クラス
        /// </summary>
        public class ForwardingInfo
        {
            #region コンストラクタ
            public ForwardingInfo()
            {
            }
            public ForwardingInfo(string transmissionDate, string tutiID, IEnumerable<XElement> nodeList)
            {
                TransmissionDate = transmissionDate;
                TutiID = tutiID;

                foreach (XElement node in nodeList)
                {
                    switch (WebServiceUtil.Track(node, "key").Value)
                    {
                        case "VCLID":
                            VCLID = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "RTTID":
                            RTTID = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "JIKOKU":
                            JIKOKU = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "RIKUSI":
                            RIKUSI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "SYASYUKBN":
                            SYASYUKBN = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "GYOTAICODE":
                            GYOTAICODE = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "SEIRI":
                            SEIRI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "SYAMEI":
                            SYAMEI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "IRO":
                            IRO = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "MOTO":
                            MOTO = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "SAKI":
                            SAKI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "RYUI":
                            RYUI = WebServiceUtil.Track(node, "value").Value;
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
            /// 車両ID(VCLID)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "VCLID", IsNullable = false)]
            private String outVCLID;

            /// <summary>
            /// 車両ID(VCLID)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "VCLID", IsNullable = false)]
            public String VCLID
            {
                get { return outVCLID; }
                set { outVCLID = value; }
            }

            /// <summary>
            /// 来店通知ID(RTTID)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RTTID", IsNullable = false)]
            private String outRTTID;

            /// <summary>
            /// 来店通知ID(RTTID)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RTTID", IsNullable = false)]
            public String RTTID
            {
                get { return outRTTID; }
                set { outRTTID = value; }
            }

            /// <summary>
            /// 回送指示時間(JIKOKU)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "JIKOKU", IsNullable = false)]
            private String outJIKOKU;

            /// <summary>
            /// 回送指示時間(JIKOKU)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "JIKOKU", IsNullable = false)]
            public String JIKOKU
            {
                get { return outJIKOKU; }
                set { outJIKOKU = value; }
            }

            /// <summary>
            /// 陸支名称(RIKUSI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RIKUSI", IsNullable = false)]
            private String outRIKUSI;

            /// <summary>
            /// 陸支名称(RIKUSI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RIKUSI", IsNullable = false)]
            public String RIKUSI
            {
                get { return outRIKUSI; }
                set { outRIKUSI = value; }
            }

            /// <summary>
            /// 車種区分(SYASYUKBN)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYASYUKBN", IsNullable = false)]
            private String outSYASYUKBN;

            /// <summary>
            /// 車種区分(SYASYUKBN)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYASYUKBN", IsNullable = false)]
            public String SYASYUKBN
            {
                get { return outSYASYUKBN; }
                set { outSYASYUKBN = value; }
            }

            /// <summary>
            /// 業態コード(GYOTAICODE)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GYOTAICODE", IsNullable = false)]
            private String outGYOTAICODE;

            /// <summary>
            /// 業態コード(GYOTAICODE)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GYOTAICODE", IsNullable = false)]
            public String GYOTAICODE
            {
                get { return outGYOTAICODE; }
                set { outGYOTAICODE = value; }
            }

            /// <summary>
            /// 整理番号(SEIRI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SEIRI", IsNullable = false)]
            private String outSEIRI;

            /// <summary>
            /// 整理番号(SEIRI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SEIRI", IsNullable = false)]
            public String SEIRI
            {
                get { return outSEIRI; }
                set { outSEIRI = value; }
            }

            /// <summary>
            /// 車名(SYAMEI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYAMEI", IsNullable = false)]
            private String outSYAMEI;

            /// <summary>
            /// 車名(SYAMEI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYAMEI", IsNullable = false)]
            public String SYAMEI
            {
                get { return outSYAMEI; }
                set { outSYAMEI = value; }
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
            /// 車両位置名(MOTO)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOTO", IsNullable = false)]
            private String outMOTO;

            /// <summary>
            /// 車両位置名(MOTO)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOTO", IsNullable = false)]
            public String MOTO
            {
                get { return outMOTO; }
                set { outMOTO = value; }
            }

            /// <summary>
            /// 回送先名(SAKI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SAKI", IsNullable = false)]
            private String outSAKI;

            /// <summary>
            /// 回送先名(SAKI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SAKI", IsNullable = false)]
            public String SAKI
            {
                get { return outSAKI; }
                set { outSAKI = value; }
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