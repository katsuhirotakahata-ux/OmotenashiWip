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
    /// IC9L30807_作業通知指示リスト取得IFの応答用XMLのIFクラス
    /// </summary>
    /// <remarks>応答用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9L30807Response.xsd")]
    public class IC9L30807ResponseXmlData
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
            /// WorkListタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkList", IsNullable = false)]
            private WorkList outWorkList;

            /// <summary>
            /// WorkListタグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkList", IsNullable = false)]
            public WorkList WorkList
            {
                get { return outWorkList; }
                set { outWorkList = value; }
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
        /// WorkListタグ用クラス
        /// </summary>
        public class WorkList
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
            /// WorkInfoタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkInfo", IsNullable = false)]
            private List<WorkInfo> outWorkInfo;

            /// <summary>
            /// WorkInfoタグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "WorkInfo", IsNullable = false)]
            public List<WorkInfo> WorkInfo
            {
                get { return outWorkInfo; }
                set { outWorkInfo = value; }
            }
        }

        /// <summary>
        /// WorkInfoタグ用クラス
        /// </summary>
        public class WorkInfo
        {
            #region コンストラクタ
            public WorkInfo()
            {
            }
            public WorkInfo(string transmissionDate, string tutiID, IEnumerable<XElement> nodeList)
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
                        case "CUSTOMERID":
                            CUSTOMERID = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "TIPNO":
                            TIPNO = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "TIPKBN":
                            TIPKBN = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "JIKOKU":
                            JIKOKU = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "OTAIKBN":
                            OTAIKBN = WebServiceUtil.Track(node, "value").Value;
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
                        case "TANTO":
                            TANTO = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "TANTOCODE":
                            TANTOCODE = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "FGOWN":
                            FGOWN = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "MOKUTEKI":
                            MOKUTEKI = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "KANRYO":
                            KANRYO = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "AREA":
                            AREA = WebServiceUtil.Track(node, "value").Value;
                            break;
                        case "TABLE":
                            TABLE = WebServiceUtil.Track(node, "value").Value;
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
            /// チップ番号(TIPNO)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TIPNO", IsNullable = false)]
            private String outTIPNO;

            /// <summary>
            /// チップ番号(TIPNO)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TIPNO", IsNullable = false)]
            public String TIPNO
            {
                get { return outTIPNO; }
                set { outTIPNO = value; }
            }

            /// <summary>
            /// チップ区分(TIPKBN)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TIPKBN", IsNullable = false)]
            private String outTIPKBN;

            /// <summary>
            /// チップ区分(TIPKBN)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TIPKBN", IsNullable = false)]
            public String TIPKBN
            {
                get { return outTIPKBN; }
                set { outTIPKBN = value; }
            }

            /// <summary>
            /// 作業発生日時(JIKOKU)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "JIKOKU", IsNullable = false)]
            private String outJIKOKU;

            /// <summary>
            /// 作業発生日時(JIKOKU)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "JIKOKU", IsNullable = false)]
            public String JIKOKU
            {
                get { return outJIKOKU; }
                set { outJIKOKU = value; }
            }

            /// <summary>
            /// 作業警告区分(OTAIKBN)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OTAIKBN", IsNullable = false)]
            private String outOTAIKBN;

            /// <summary>
            /// 作業警告区分(OTAIKBN)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "OTAIKBN", IsNullable = false)]
            public String OTAIKBN
            {
                get { return outOTAIKBN; }
                set { outOTAIKBN = value; }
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
            /// 自店舗客フラグ(FGOWN)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGOWN", IsNullable = false)]
            private String outFGOWN;

            /// <summary>
            /// 自店舗客フラグ(FGOWN)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FGOWN", IsNullable = false)]
            public String FGOWN
            {
                get { return outFGOWN; }
                set { outFGOWN = value; }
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
            /// 店内エリアコード(AREA)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AREA", IsNullable = false)]
            private String outAREA;

            /// <summary>
            /// 店内エリアコード(AREA)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "AREA", IsNullable = false)]
            public String AREA
            {
                get { return outAREA; }
                set { outAREA = value; }
            }

            /// <summary>
            /// テーブルNo(TABLE)タグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TABLE", IsNullable = false)]
            private String outTABLE;

            /// <summary>
            /// テーブルNo(TABLE)タグのプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TABLE", IsNullable = false)]
            public String TABLE
            {
                get { return outTABLE; }
                set { outTABLE = value; }
            }
        }
    }
}