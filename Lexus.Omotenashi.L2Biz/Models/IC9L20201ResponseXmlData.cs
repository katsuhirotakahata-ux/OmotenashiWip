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
                        case "KANAMEI":
                            KANAMEI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "KANJIMEI":
                            KANJIMEI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "FGSAMA":
                            FGSAMA = WebServiceUtil.Track(node, "value").Value;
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
                        case "KONYUTEMPO":
                            KONYUTEMPO = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "TANTO":
                            TANTO = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "TANTOCODE":
                            TANTOCODE = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "FGOWN":
                            FGOWN = WebServiceUtil.Track(node, "value").Value;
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
                        case "MOKUTEKI":
                            MOKUTEKI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "MOKUTEKICODE":
                            MOKUTEKICODE = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "KATUDO":
                            KATUDO = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "YOTEI":
                            YOTEI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "NYUKO":
                            NYUKO = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "KANRYO":
                            KANRYO = WebServiceUtil.Track(node, "value").Value;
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
            /// 担当(TANTO)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TANTO", IsNullable = false)]
            private String outTANTO;

            /// <summary>
            /// 担当(TANTO)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TANTO", IsNullable = false)]
            public String TANTO
            {
                get { return outTANTO; }
                set { outTANTO = value; }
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
            /// 自店顧客フラグ(FGOWN)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGOWN", IsNullable = false)]
            private String outFGOWN;

            /// <summary>
            /// 自店顧客フラグ(FGOWN)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGOWN", IsNullable = false)]
            public String FGOWN
            {
                get { return outFGOWN; }
                set { outFGOWN = value; }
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
            /// 来店目的コード(MOKUTEKICODE)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOKUTEKICODE", IsNullable = false)]
            private String outMOKUTEKICODE;

            /// <summary>
            /// 来店目的コード(MOKUTEKICODE)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MOKUTEKICODE", IsNullable = false)]
            public String MOKUTEKICODE
            {
                get { return outMOKUTEKICODE; }
                set { outMOKUTEKICODE = value; }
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
            /// 入庫時間(NYUKO)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NYUKO", IsNullable = false)]
            private String outNYUKO;

            /// <summary>
            /// 入庫時間(NYUKO)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "NYUKO", IsNullable = false)]
            public String NYUKO
            {
                get { return outNYUKO; }
                set { outNYUKO = value; }
            }

            /// <summary>
            /// 作業完了時間(KANRYO)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KANRYO", IsNullable = false)]
            private String outKANRYO;

            /// <summary>
            /// 作業完了時間(KANRYO)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KANRYO", IsNullable = false)]
            public String KANRYO
            {
                get { return outKANRYO; }
                set { outKANRYO = value; }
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
        }
    }
}
