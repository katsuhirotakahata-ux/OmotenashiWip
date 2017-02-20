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
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
            private string outReceivedDate;

            /// <summary>
            /// TransmissionDateタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            private string outTransmissionDate;

            /// <summary>
            /// ReceivedDateタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
            public string ReceivedDate
            {
                get { return outReceivedDate; }
                set { outReceivedDate = value; }
            }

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
            /// Commonタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            private Common outCommon;

            /// <summary>
            /// Commonタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Common", IsNullable = false)]
            public Common Common
            {
                get { return outCommon; }
                set { outCommon = value; }
            }

            /// <summary>
            /// ForwardingListタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ForwardingList", IsNullable = false)]
            private ForwardingList outForwardingList;

            /// <summary>
            /// ForwardingListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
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
        /// <remarks></remarks>
        public class Common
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
        /// ForwardingListタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class ForwardingList
        {
            /// <summary>
            /// Countタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Count", IsNullable = false)]
            private int outCount;

            /// <summary>
            /// Countタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "Count", IsNullable = false)]
            public int Count
            {
                get { return outCount; }
                set { outCount = value; }
            }

            /// <summary>
            /// FowardingInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FowardingInfo", IsNullable = false)]
            private List<FowardingInfo> outFowardingInfo;

            /// <summary>
            /// WelcomeInfoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FowardingInfo", IsNullable = false)]
            public List<FowardingInfo> FowardingInfo
            {
                get { return outFowardingInfo; }
                set { outFowardingInfo = value; }
            }
        }

        /// <summary>
        /// FowardingInfoタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class FowardingInfo
        {
            #region コンストラクタ
            public FowardingInfo()
            {
            }
            public FowardingInfo(IEnumerable<XElement> nodeList)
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
                        case "VCLID":
                            VCLID = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "RTTID":
                            RTTID = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "JIKOKU":
                            JIKOKU = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "RIKUSI":
                            RIKUSI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "SYASYUKBN":
                            SYASYUKBN = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "GYOTAICODE":
                            GYOTAICODE = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "SEIRI":
                            SEIRI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "SYAMEI":
                            SYAMEI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "IRO":
                            IRO = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "MOTO":
                            MOTO = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "SAKI":
                            SAKI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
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
            /// TransmissionDateタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            private String outTransmissionDate;

            /// <summary>
            /// TransmissionDateタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            public String TransmissionDate
            {
                get { return outTransmissionDate; }
                set { outTransmissionDate = value; }
            }

            /// <summary>
            /// TutiIDタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TutiID", IsNullable = false)]
            private String outTutiID;

            /// <summary>
            /// TutiIDタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TutiID", IsNullable = false)]
            public String TutiID
            {
                get { return outTutiID; }
                set { outTutiID = value; }
            }

            /// <summary>
            /// VCLIDタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "VCLID", IsNullable = false)]
            private String outVCLID;

            /// <summary>
            /// VCLIDタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "VCLID", IsNullable = false)]
            public String VCLID
            {
                get { return outVCLID; }
                set { outVCLID = value; }
            }

            /// <summary>
            /// RTTIDタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RTTID", IsNullable = false)]
            private String outRTTID;

            /// <summary>
            /// RTTIDタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RTTID", IsNullable = false)]
            public String RTTID
            {
                get { return outRTTID; }
                set { outRTTID = value; }
            }

            /// <summary>
            /// JIKOKUタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "JIKOKU", IsNullable = false)]
            private String outJIKOKU;

            /// <summary>
            /// JIKOKUタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "JIKOKU", IsNullable = false)]
            public String JIKOKU
            {
                get { return outJIKOKU; }
                set { outJIKOKU = value; }
            }

            /// <summary>
            /// RIKUSIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RIKUSI", IsNullable = false)]
            private String outRIKUSI;

            /// <summary>
            /// RIKUSIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RIKUSI", IsNullable = false)]
            public String RIKUSI
            {
                get { return outRIKUSI; }
                set { outRIKUSI = value; }
            }

            /// <summary>
            /// SYASYUKBNタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYASYUKBN", IsNullable = false)]
            private String outSYASYUKBN;

            /// <summary>
            /// SYASYUKBNタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYASYUKBN", IsNullable = false)]
            public String SYASYUKBN
            {
                get { return outSYASYUKBN; }
                set { outSYASYUKBN = value; }
            }

            /// <summary>
            /// GYOTAICODEタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GYOTAICODE", IsNullable = false)]
            private String outGYOTAICODE;

            /// <summary>
            /// GYOTAICODEタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "GYOTAICODE", IsNullable = false)]
            public String GYOTAICODE
            {
                get { return outGYOTAICODE; }
                set { outGYOTAICODE = value; }
            }

            /// <summary>
            /// SEIRIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SEIRI", IsNullable = false)]
            private String outSEIRI;

            /// <summary>
            /// SEIRIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SEIRI", IsNullable = false)]
            public String SEIRI
            {
                get { return outSEIRI; }
                set { outSEIRI = value; }
            }

            /// <summary>
            /// SYAMEIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYAMEI", IsNullable = false)]
            private String outSYAMEI;

            /// <summary>
            /// SYAMEIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYAMEI", IsNullable = false)]
            public String SYAMEI
            {
                get { return outSYAMEI; }
                set { outSYAMEI = value; }
            }

            /// <summary>
            /// IROタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "IRO", IsNullable = false)]
            private String outIRO;

            /// <summary>
            /// IROタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "IRO", IsNullable = false)]
            public String IRO
            {
                get { return outIRO; }
                set { outIRO = value; }
            }

            /// <summary>
            /// MOTOタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOTO", IsNullable = false)]
            private String outMOTO;

            /// <summary>
            /// MOTOタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOTO", IsNullable = false)]
            public String MOTO
            {
                get { return outMOTO; }
                set { outMOTO = value; }
            }

            /// <summary>
            /// SAKIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SAKI", IsNullable = false)]
            private String outSAKI;

            /// <summary>
            /// SAKIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SAKI", IsNullable = false)]
            public String SAKI
            {
                get { return outSAKI; }
                set { outSAKI = value; }
            }

            /// <summary>
            /// RYUIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RYUI", IsNullable = false)]
            private String outRYUI;

            /// <summary>
            /// RYUIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "RYUI", IsNullable = false)]
            public String RYUI
            {
                get { return outRYUI; }
                set { outRYUI = value; }
            }
        }
    }
}