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
            /// WelcomeInfoListタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WelcomeInfoList", IsNullable = false)]
            private WelcomeInfoList outWelcomeInfoList;

            /// <summary>
            /// WelcomeInfoListタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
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
        /// WelcomeInfoListタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class WelcomeInfoList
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
            /// WelcomeInfoタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WelcomeInfo", IsNullable = false)]
            private List<WelcomeInfo> outWelcomeInfo;

            /// <summary>
            /// WelcomeInfoタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WelcomeInfo", IsNullable = false)]
            public List<WelcomeInfo> WelcomeInfo
            {
                get { return outWelcomeInfo; }
                set { outWelcomeInfo = value; }
            }
        }

        /// <summary>
        /// WelcomeInfoタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class WelcomeInfo
        {
            #region コンストラクタ
            public WelcomeInfo()
            {
            }
            public WelcomeInfo(IEnumerable<XElement> nodeList)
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
                        case "TUTI":
                            TUTI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "CAMERACODE":
                            CAMERACODE = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "JIKOKU":
                            JIKOKU = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "IMAGEURL":
                            IMAGEURL = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "OKAKUSEI":
                            OKAKUSEI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "OKAKUMEI":
                            OKAKUMEI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "SHIYOUSYASEI":
                            SHIYOUSYASEI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "SHIYOUSYAMEI":
                            SHIYOUSYAMEI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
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
                        case "KONYUTEMPO":
                            KONYUTEMPO = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "TANTOCODE":
                            TANTOCODE = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "TANTOMEI":
                            TANTOMEI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "OTAICODE":
                            OTAICODE = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "OTAI":
                            OTAI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "FGCANCEL":
                            FGCANCEL = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "FGSAI":
                            FGSAI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "FGMOSI":
                            FGMOSI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "MAXYOTEI":
                            MAXYOTEI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "MOKUTEKI":
                            MOKUTEKI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "KATUDO":
                            KATUDO = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "YOTEI":
                            YOTEI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "HIKYOTEI":
                            HIKYOTEI = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "MEM":
                            MEM = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "DAISYA":
                            DAISYA = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "MOKUTEKI2":
                            MOKUTEKI2 = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "KATUDO2":
                            KATUDO2 = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "YOTEI2":
                            YOTEI2 = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "HIKYOTEI2":
                            HIKYOTEI2 = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "MEM2":
                            MEM2 = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "DAISYA2":
                            DAISYA2 = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "MOKUTEKI3":
                            MOKUTEKI3 = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "KATUDO3":
                            KATUDO3 = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "YOTEI3":
                            YOTEI3 = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "HIKYOTEI3":
                            HIKYOTEI3 = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "MEM3":
                            MEM3 = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
                            break;
                        case "DAISYA3":
                            DAISYA3 = WebServiceUtil.Value(WebServiceUtil.Track(node, "value"));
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
            /// TUTIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TUTI", IsNullable = false)]
            private String outTUTI;

            /// <summary>
            /// TUTIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TUTI", IsNullable = false)]
            public String TUTI
            {
                get { return outTUTI; }
                set { outTUTI = value; }
            }

            /// <summary>
            /// CAMERACODEタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CAMERACODE", IsNullable = false)]
            private String outCAMERACODE;

            /// <summary>
            /// CAMERACODEタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CAMERACODE", IsNullable = false)]
            public String CAMERACODE
            {
                get { return outCAMERACODE; }
                set { outCAMERACODE = value; }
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
            /// IMAGEURLタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "IMAGEURL", IsNullable = false)]
            private String outIMAGEURL;

            /// <summary>
            /// IMAGEURLタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "IMAGEURL", IsNullable = false)]
            public String IMAGEURL
            {
                get { return outIMAGEURL; }
                set { outIMAGEURL = value; }
            }

            /// <summary>
            /// OKAKUSEIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OKAKUSEI", IsNullable = false)]
            private String outOKAKUSEI;

            /// <summary>
            /// OKAKUSEIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OKAKUSEI", IsNullable = false)]
            public String OKAKUSEI
            {
                get { return outOKAKUSEI; }
                set { outOKAKUSEI = value; }
            }

            /// <summary>
            /// OKAKUMEIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OKAKUMEI", IsNullable = false)]
            private String outOKAKUMEI;

            /// <summary>
            /// OKAKUMEIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OKAKUMEI", IsNullable = false)]
            public String OKAKUMEI
            {
                get { return outOKAKUMEI; }
                set { outOKAKUMEI = value; }
            }

            /// <summary>
            /// SHIYOUSYASEIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SHIYOUSYASEI", IsNullable = false)]
            private String outSHIYOUSYASEI;

            /// <summary>
            /// SHIYOUSYASEIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SHIYOUSYASEI", IsNullable = false)]
            public String SHIYOUSYASEI
            {
                get { return outSHIYOUSYASEI; }
                set { outSHIYOUSYASEI = value; }
            }

            /// <summary>
            /// SHIYOUSYAMEIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SHIYOUSYAMEI", IsNullable = false)]
            private String outSHIYOUSYAMEI;

            /// <summary>
            /// SHIYOUSYAMEIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SHIYOUSYAMEI", IsNullable = false)]
            public String SHIYOUSYAMEI
            {
                get { return outSHIYOUSYAMEI; }
                set { outSHIYOUSYAMEI = value; }
            }

            /// <summary>
            /// SYASYUタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYASYU", IsNullable = false)]
            private String outSYASYU;

            /// <summary>
            /// SYASYUタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYASYU", IsNullable = false)]
            public String SYASYU
            {
                get { return outSYASYU; }
                set { outSYASYU = value; }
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
            /// SYABANタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYABAN", IsNullable = false)]
            private String outSYABAN;

            /// <summary>
            /// SYABANタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "SYABAN", IsNullable = false)]
            public String SYABAN
            {
                get { return outSYABAN; }
                set { outSYABAN = value; }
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

            /// <summary>
            /// KONYUTEMPOタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KONYUTEMPO", IsNullable = false)]
            private String outKONYUTEMPO;

            /// <summary>
            /// KONYUTEMPOタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KONYUTEMPO", IsNullable = false)]
            public String KONYUTEMPO
            {
                get { return outKONYUTEMPO; }
                set { outKONYUTEMPO = value; }
            }

            /// <summary>
            /// TANTOCODEタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TANTOCODE", IsNullable = false)]
            private String outTANTOCODE;

            /// <summary>
            /// TANTOCODEタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TANTOCODE", IsNullable = false)]
            public String TANTOCODE
            {
                get { return outTANTOCODE; }
                set { outTANTOCODE = value; }
            }

            /// <summary>
            /// TANTOMEIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TANTOMEI", IsNullable = false)]
            private String outTANTOMEI;

            /// <summary>
            /// TANTOMEIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TANTOMEI", IsNullable = false)]
            public String TANTOMEI
            {
                get { return outTANTOMEI; }
                set { outTANTOMEI = value; }
            }

            /// <summary>
            /// OTAICODEタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OTAICODE", IsNullable = false)]
            private String outOTAICODE;

            /// <summary>
            /// OTAICODEタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OTAICODE", IsNullable = false)]
            public String OTAICODE
            {
                get { return outOTAICODE; }
                set { outOTAICODE = value; }
            }

            /// <summary>
            /// OTAIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OTAI", IsNullable = false)]
            private String outOTAI;

            /// <summary>
            /// OTAIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OTAI", IsNullable = false)]
            public String OTAI
            {
                get { return outOTAI; }
                set { outOTAI = value; }
            }

            /// <summary>
            /// FGCANCELタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGCANCEL", IsNullable = false)]
            private String outFGCANCEL;

            /// <summary>
            /// FGCANCELタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGCANCEL", IsNullable = false)]
            public String FGCANCEL
            {
                get { return outFGCANCEL; }
                set { outFGCANCEL = value; }
            }

            /// <summary>
            /// FGSAIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGSAI", IsNullable = false)]
            private String outFGSAI;

            /// <summary>
            /// FGSAIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGSAI", IsNullable = false)]
            public String FGSAI
            {
                get { return outFGSAI; }
                set { outFGSAI = value; }
            }

            /// <summary>
            /// FGMOSIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGMOSI", IsNullable = false)]
            private String outFGMOSI;

            /// <summary>
            /// FGMOSIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGMOSI", IsNullable = false)]
            public String FGMOSI
            {
                get { return outFGMOSI; }
                set { outFGMOSI = value; }
            }

            /// <summary>
            /// MAXYOTEIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MAXYOTEI", IsNullable = false)]
            private String outMAXYOTEI;

            /// <summary>
            /// MAXYOTEIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MAXYOTEI", IsNullable = false)]
            public String MAXYOTEI
            {
                get { return outMAXYOTEI; }
                set { outMAXYOTEI = value; }
            }

            /// <summary>
            /// MOKUTEKIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOKUTEKI", IsNullable = false)]
            private String outMOKUTEKI;

            /// <summary>
            /// MOKUTEKIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOKUTEKI", IsNullable = false)]
            public String MOKUTEKI
            {
                get { return outMOKUTEKI; }
                set { outMOKUTEKI = value; }
            }

            /// <summary>
            /// KATUDOタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KATUDO", IsNullable = false)]
            private String outKATUDO;

            /// <summary>
            /// KATUDOタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KATUDO", IsNullable = false)]
            public String KATUDO
            {
                get { return outKATUDO; }
                set { outKATUDO = value; }
            }

            /// <summary>
            /// YOTEIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "YOTEI", IsNullable = false)]
            private String outYOTEI;

            /// <summary>
            /// YOTEIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "YOTEI", IsNullable = false)]
            public String YOTEI
            {
                get { return outYOTEI; }
                set { outYOTEI = value; }
            }

            /// <summary>
            /// HIKYOTEIタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "HIKYOTEI", IsNullable = false)]
            private String outHIKYOTEI;

            /// <summary>
            /// HIKYOTEIタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "HIKYOTEI", IsNullable = false)]
            public String HIKYOTEI
            {
                get { return outHIKYOTEI; }
                set { outHIKYOTEI = value; }
            }

            /// <summary>
            /// MEMタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MEM", IsNullable = false)]
            private String outMEM;

            /// <summary>
            /// MEMタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MEM", IsNullable = false)]
            public String MEM
            {
                get { return outMEM; }
                set { outMEM = value; }
            }

            /// <summary>
            /// DAISYAタグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DAISYA", IsNullable = false)]
            private String outDAISYA;

            /// <summary>
            /// DAISYAタグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DAISYA", IsNullable = false)]
            public String DAISYA
            {
                get { return outDAISYA; }
                set { outDAISYA = value; }
            }

            /// <summary>
            /// MOKUTEKI2タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOKUTEKI2", IsNullable = false)]
            private String outMOKUTEKI2;

            /// <summary>
            /// MOKUTEKI2タグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOKUTEKI2", IsNullable = false)]
            public String MOKUTEKI2
            {
                get { return outMOKUTEKI2; }
                set { outMOKUTEKI2 = value; }
            }

            /// <summary>
            /// KATUDO2タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KATUDO2", IsNullable = false)]
            private String outKATUDO2;

            /// <summary>
            /// KATUDO2タグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KATUDO2", IsNullable = false)]
            public String KATUDO2
            {
                get { return outKATUDO2; }
                set { outKATUDO2 = value; }
            }

            /// <summary>
            /// YOTEI2タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "YOTEI2", IsNullable = false)]
            private String outYOTEI2;

            /// <summary>
            /// YOTEI2タグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "YOTEI2", IsNullable = false)]
            public String YOTEI2
            {
                get { return outYOTEI2; }
                set { outYOTEI2 = value; }
            }

            /// <summary>
            /// HIKYOTEI2タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "HIKYOTEI2", IsNullable = false)]
            private String outHIKYOTEI2;

            /// <summary>
            /// HIKYOTEI2タグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "HIKYOTEI2", IsNullable = false)]
            public String HIKYOTEI2
            {
                get { return outHIKYOTEI2; }
                set { outHIKYOTEI2 = value; }
            }

            /// <summary>
            /// MEM2タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MEM2", IsNullable = false)]
            private String outMEM2;

            /// <summary>
            /// MEM2タグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MEM2", IsNullable = false)]
            public String MEM2
            {
                get { return outMEM2; }
                set { outMEM2 = value; }
            }

            /// <summary>
            /// DAISYA2タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DAISYA2", IsNullable = false)]
            private String outDAISYA2;

            /// <summary>
            /// DAISYA2タグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DAISYA2", IsNullable = false)]
            public String DAISYA2
            {
                get { return outDAISYA2; }
                set { outDAISYA2 = value; }
            }

            /// <summary>
            /// MOKUTEKI3タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOKUTEKI3", IsNullable = false)]
            private String outMOKUTEKI3;

            /// <summary>
            /// MOKUTEKI3タグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOKUTEKI3", IsNullable = false)]
            public String MOKUTEKI3
            {
                get { return outMOKUTEKI3; }
                set { outMOKUTEKI3 = value; }
            }

            /// <summary>
            /// KATUDO3タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KATUDO3", IsNullable = false)]
            private String outKATUDO3;

            /// <summary>
            /// KATUDO3タグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KATUDO3", IsNullable = false)]
            public String KATUDO3
            {
                get { return outKATUDO3; }
                set { outKATUDO3 = value; }
            }

            /// <summary>
            /// YOTEI3タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "YOTEI3", IsNullable = false)]
            private String outYOTEI3;

            /// <summary>
            /// YOTEI3タグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "YOTEI3", IsNullable = false)]
            public String YOTEI3
            {
                get { return outYOTEI3; }
                set { outYOTEI3 = value; }
            }

            /// <summary>
            /// HIKYOTEI3タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "HIKYOTEI3", IsNullable = false)]
            private String outHIKYOTEI3;

            /// <summary>
            /// HIKYOTEI3タグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "HIKYOTEI3", IsNullable = false)]
            public String HIKYOTEI3
            {
                get { return outHIKYOTEI3; }
                set { outHIKYOTEI3 = value; }
            }

            /// <summary>
            /// MEM3タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MEM3", IsNullable = false)]
            private String outMEM3;

            /// <summary>
            /// MEM3タグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MEM3", IsNullable = false)]
            public String MEM3
            {
                get { return outMEM3; }
                set { outMEM3 = value; }
            }

            /// <summary>
            /// DAISYA3タグの定義
            /// </summary>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DAISYA3", IsNullable = false)]
            private String outDAISYA3;

            /// <summary>
            /// DAISYA3タグ用のプロパティ
            /// </summary>
            /// <value></value>
            /// <returns></returns>
            /// <remarks></remarks>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DAISYA3", IsNullable = false)]
            public String DAISYA3
            {
                get { return outDAISYA3; }
                set { outDAISYA3 = value; }
            }
        }
    }
}
