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
            /// WelcomeInfoListタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WelcomeInfoList", IsNullable = false)]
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
        /// WelcomeInfoListタグ用クラス
        /// </summary>
        public class WelcomeInfoList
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
            /// WelcomeInfoタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WelcomeInfo", IsNullable = false)]
            private List<WelcomeInfo> outWelcomeInfo;

            /// <summary>
            /// WelcomeInfoタグのプロパティ
            /// </summary>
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
        public class WelcomeInfo
        {
            #region コンストラクタ
            public WelcomeInfo()
            {
            }
            public WelcomeInfo(string transmissionDate, string tutiID, IEnumerable<XElement> nodeList)
            {
                TransmissionDate = transmissionDate;
                TutiID = tutiID;

                foreach (XElement node in nodeList)
                {
                    switch (WebServiceUtil.Track(node, "key").Value)
                    {
                        case "TUTI":
                            TUTI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "CAMERACODE":
                            CAMERACODE = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "JIKOKU":
                            JIKOKU = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "IMAGEURL":
                            IMAGEURL = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "OKAKUSEI":
                            OKAKUSEI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "OKAKUMEI":
                            OKAKUMEI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "SHIYOUSYASEI":
                            SHIYOUSYASEI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "SHIYOUSYAMEI":
                            SHIYOUSYAMEI = WebServiceUtil.Track(node, "value").Value;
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
                        case "KONYUTEMPO":
                            KONYUTEMPO = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "TANTOCODE":
                            TANTOCODE = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "TANTOMEI":
                            TANTOMEI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "OTAICODE":
                            OTAICODE = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "OTAI":
                            OTAI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "FGCANCEL":
                            FGCANCEL = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "FGSAI":
                            FGSAI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "FGMOSI":
                            FGMOSI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "MAXYOTEI":
                            MAXYOTEI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "MOKUTEKI":
                            MOKUTEKI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "KATUDO":
                            KATUDO = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "YOTEI":
                            YOTEI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "HIKYOTEI":
                            HIKYOTEI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "MEM":
                            MEM = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "DAISYA":
                            DAISYA = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "MOKUTEKI2":
                            MOKUTEKI2 = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "KATUDO2":
                            KATUDO2 = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "YOTEI2":
                            YOTEI2 = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "HIKYOTEI2":
                            HIKYOTEI2 = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "MEM2":
                            MEM2 = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "DAISYA2":
                            DAISYA2 = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "MOKUTEKI3":
                            MOKUTEKI3 = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "KATUDO3":
                            KATUDO3 = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "YOTEI3":
                            YOTEI3 = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "HIKYOTEI3":
                            HIKYOTEI3 = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "MEM3":
                            MEM3 = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "DAISYA3":
                            DAISYA3 = WebServiceUtil.Track(node, "value").Value;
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
            /// 来店通知ID(TUTI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TUTI", IsNullable = false)]
            private String outTUTI;

            /// <summary>
            /// 来店通知ID(TUTI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TUTI", IsNullable = false)]
            public String TUTI
            {
                get { return outTUTI; }
                set { outTUTI = value; }
            }

            /// <summary>
            /// カメラコード(CAMERACODE)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CAMERACODE", IsNullable = false)]
            private String outCAMERACODE;

            /// <summary>
            /// カメラコード(CAMERACODE)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CAMERACODE", IsNullable = false)]
            public String CAMERACODE
            {
                get { return outCAMERACODE; }
                set { outCAMERACODE = value; }
            }

            /// <summary>
            /// 来店時間(JIKOKU)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "JIKOKU", IsNullable = false)]
            private String outJIKOKU;

            /// <summary>
            /// 来店時間(JIKOKU)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "JIKOKU", IsNullable = false)]
            public String JIKOKU
            {
                get { return outJIKOKU; }
                set { outJIKOKU = value; }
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
            /// お客様姓(カナ)(OKAKUSEI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OKAKUSEI", IsNullable = false)]
            private String outOKAKUSEI;

            /// <summary>
            /// お客様姓(カナ)(OKAKUSEI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OKAKUSEI", IsNullable = false)]
            public String OKAKUSEI
            {
                get { return outOKAKUSEI; }
                set { outOKAKUSEI = value; }
            }

            /// <summary>
            /// お客様名(カナ)(OKAKUMEI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OKAKUMEI", IsNullable = false)]
            private String outOKAKUMEI;

            /// <summary>
            /// お客様名(カナ)(OKAKUMEI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OKAKUMEI", IsNullable = false)]
            public String OKAKUMEI
            {
                get { return outOKAKUMEI; }
                set { outOKAKUMEI = value; }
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
            /// 購入店舗(KONYUTEMPO)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KONYUTEMPO", IsNullable = false)]
            private String outKONYUTEMPO;

            /// <summary>
            /// 購入店舗(KONYUTEMPO)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KONYUTEMPO", IsNullable = false)]
            public String KONYUTEMPO
            {
                get { return outKONYUTEMPO; }
                set { outKONYUTEMPO = value; }
            }

            /// <summary>
            /// 担当SCコード(TANTOCODE)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TANTOCODE", IsNullable = false)]
            private String outTANTOCODE;

            /// <summary>
            /// 担当SCコード(TANTOCODE)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TANTOCODE", IsNullable = false)]
            public String TANTOCODE
            {
                get { return outTANTOCODE; }
                set { outTANTOCODE = value; }
            }

            /// <summary>
            /// 担当SC名(TANTOMEI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TANTOMEI", IsNullable = false)]
            private String outTANTOMEI;

            /// <summary>
            /// 担当SC名(TANTOMEI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TANTOMEI", IsNullable = false)]
            public String TANTOMEI
            {
                get { return outTANTOMEI; }
                set { outTANTOMEI = value; }
            }

            /// <summary>
            /// 応対スタッフコード(OTAICODE)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OTAICODE", IsNullable = false)]
            private String outOTAICODE;

            /// <summary>
            /// 応対スタッフコード(OTAICODE)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OTAICODE", IsNullable = false)]
            public String OTAICODE
            {
                get { return outOTAICODE; }
                set { outOTAICODE = value; }
            }

            /// <summary>
            /// 応対スタッフ名(OTAI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OTAI", IsNullable = false)]
            private String outOTAI;

            /// <summary>
            /// 応対スタッフ名(OTAI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OTAI", IsNullable = false)]
            public String OTAI
            {
                get { return outOTAI; }
                set { outOTAI = value; }
            }

            /// <summary>
            /// 応対キャンセルフラグ(FGCANCEL)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGCANCEL", IsNullable = false)]
            private String outFGCANCEL;

            /// <summary>
            /// 応対キャンセルフラグ(FGCANCEL)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGCANCEL", IsNullable = false)]
            public String FGCANCEL
            {
                get { return outFGCANCEL; }
                set { outFGCANCEL = value; }
            }

            /// <summary>
            /// 再来店フラグ(FGSAI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGSAI", IsNullable = false)]
            private String outFGSAI;

            /// <summary>
            /// 再来店フラグ(FGSAI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGSAI", IsNullable = false)]
            public String FGSAI
            {
                get { return outFGSAI; }
                set { outFGSAI = value; }
            }

            /// <summary>
            /// もしかしてフラグ(FGMOSI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGMOSI", IsNullable = false)]
            private String outFGMOSI;

            /// <summary>
            /// もしかしてフラグ(FGMOSI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGMOSI", IsNullable = false)]
            public String FGMOSI
            {
                get { return outFGMOSI; }
                set { outFGMOSI = value; }
            }

            /// <summary>
            /// 複数来店の最大値(MAXYOTEI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MAXYOTEI", IsNullable = false)]
            private String outMAXYOTEI;

            /// <summary>
            /// 複数来店の最大値(MAXYOTEI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MAXYOTEI", IsNullable = false)]
            public String MAXYOTEI
            {
                get { return outMAXYOTEI; }
                set { outMAXYOTEI = value; }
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
            /// 活動名称(KATUDO)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KATUDO", IsNullable = false)]
            private String outKATUDO;

            /// <summary>
            /// 活動名称(KATUDO)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KATUDO", IsNullable = false)]
            public String KATUDO
            {
                get { return outKATUDO; }
                set { outKATUDO = value; }
            }

            /// <summary>
            /// 予定時間(YOTEI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "YOTEI", IsNullable = false)]
            private String outYOTEI;

            /// <summary>
            /// 予定時間(YOTEI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "YOTEI", IsNullable = false)]
            public String YOTEI
            {
                get { return outYOTEI; }
                set { outYOTEI = value; }
            }

            /// <summary>
            /// 引渡時間(HIKYOTEI)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "HIKYOTEI", IsNullable = false)]
            private String outHIKYOTEI;

            /// <summary>
            /// 引渡時間(HIKYOTEI)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "HIKYOTEI", IsNullable = false)]
            public String HIKYOTEI
            {
                get { return outHIKYOTEI; }
                set { outHIKYOTEI = value; }
            }

            /// <summary>
            /// メモ(MEM)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MEM", IsNullable = false)]
            private String outMEM;

            /// <summary>
            /// メモ(MEM)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MEM", IsNullable = false)]
            public String MEM
            {
                get { return outMEM; }
                set { outMEM = value; }
            }

            /// <summary>
            /// 代車/試乗車(DAISYA)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DAISYA", IsNullable = false)]
            private String outDAISYA;

            /// <summary>
            /// 代車/試乗車(DAISYA)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DAISYA", IsNullable = false)]
            public String DAISYA
            {
                get { return outDAISYA; }
                set { outDAISYA = value; }
            }

            /// <summary>
            /// 来店目的2(MOKUTEKI2)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOKUTEKI2", IsNullable = false)]
            private String outMOKUTEKI2;

            /// <summary>
            /// 来店目的2(MOKUTEKI2)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOKUTEKI2", IsNullable = false)]
            public String MOKUTEKI2
            {
                get { return outMOKUTEKI2; }
                set { outMOKUTEKI2 = value; }
            }

            /// <summary>
            /// 活動名称2(KATUDO2)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KATUDO2", IsNullable = false)]
            private String outKATUDO2;

            /// <summary>
            /// 活動名称2(KATUDO2)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KATUDO2", IsNullable = false)]
            public String KATUDO2
            {
                get { return outKATUDO2; }
                set { outKATUDO2 = value; }
            }

            /// <summary>
            /// 予定時間2(YOTEI2)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "YOTEI2", IsNullable = false)]
            private String outYOTEI2;

            /// <summary>
            /// 予定時間2(YOTEI2)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "YOTEI2", IsNullable = false)]
            public String YOTEI2
            {
                get { return outYOTEI2; }
                set { outYOTEI2 = value; }
            }

            /// <summary>
            /// 引渡時間2(HIKYOTEI2)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "HIKYOTEI2", IsNullable = false)]
            private String outHIKYOTEI2;

            /// <summary>
            /// 引渡時間2(HIKYOTEI2)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "HIKYOTEI2", IsNullable = false)]
            public String HIKYOTEI2
            {
                get { return outHIKYOTEI2; }
                set { outHIKYOTEI2 = value; }
            }

            /// <summary>
            /// メモ2(MEM2)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MEM2", IsNullable = false)]
            private String outMEM2;

            /// <summary>
            /// メモ2(MEM2)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MEM2", IsNullable = false)]
            public String MEM2
            {
                get { return outMEM2; }
                set { outMEM2 = value; }
            }

            /// <summary>
            /// 代車/試乗車2(DAISYA2)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DAISYA2", IsNullable = false)]
            private String outDAISYA2;

            /// <summary>
            /// 代車/試乗車2(DAISYA2)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DAISYA2", IsNullable = false)]
            public String DAISYA2
            {
                get { return outDAISYA2; }
                set { outDAISYA2 = value; }
            }

            /// <summary>
            /// 来店目的3(MOKUTEKI3)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOKUTEKI3", IsNullable = false)]
            private String outMOKUTEKI3;

            /// <summary>
            /// 来店目的3(MOKUTEKI3)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOKUTEKI3", IsNullable = false)]
            public String MOKUTEKI3
            {
                get { return outMOKUTEKI3; }
                set { outMOKUTEKI3 = value; }
            }

            /// <summary>
            /// 活動名称3(KATUDO3)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KATUDO3", IsNullable = false)]
            private String outKATUDO3;

            /// <summary>
            /// 活動名称3(KATUDO3)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KATUDO3", IsNullable = false)]
            public String KATUDO3
            {
                get { return outKATUDO3; }
                set { outKATUDO3 = value; }
            }

            /// <summary>
            /// 予定時間3(YOTEI3)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "YOTEI3", IsNullable = false)]
            private String outYOTEI3;

            /// <summary>
            /// 予定時間3(YOTEI3)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "YOTEI3", IsNullable = false)]
            public String YOTEI3
            {
                get { return outYOTEI3; }
                set { outYOTEI3 = value; }
            }

            /// <summary>
            /// 引渡時間3(HIKYOTEI3)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "HIKYOTEI3", IsNullable = false)]
            private String outHIKYOTEI3;

            /// <summary>
            /// 引渡時間3(HIKYOTEI3)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "HIKYOTEI3", IsNullable = false)]
            public String HIKYOTEI3
            {
                get { return outHIKYOTEI3; }
                set { outHIKYOTEI3 = value; }
            }

            /// <summary>
            /// メモ3(MEM3)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MEM3", IsNullable = false)]
            private String outMEM3;

            /// <summary>
            /// メモ3(MEM3)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MEM3", IsNullable = false)]
            public String MEM3
            {
                get { return outMEM3; }
                set { outMEM3 = value; }
            }

            /// <summary>
            /// 代車/試乗車3(DAISYA3)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DAISYA3", IsNullable = false)]
            private String outDAISYA3;

            /// <summary>
            /// 代車/試乗車3(DAISYA3)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DAISYA3", IsNullable = false)]
            public String DAISYA3
            {
                get { return outDAISYA3; }
                set { outDAISYA3 = value; }
            }
        }
    }
}
