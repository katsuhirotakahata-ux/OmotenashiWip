using Lexus.Omotenashi.Common.Util;
using System;
using System.Text;
using System.Web.Services;
using System.Xml;

namespace Lexus.Omotenashi.L2Web.WebService
{
    /// <summary>
    /// ナンバー通知API
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    [System.Web.Script.Services.ScriptService]
    public class WebServices : System.Web.Services.WebService
    {
        #region 定数
        /// <summary>
        /// 終了コード(正常終了)
        /// </summary>
        private const int NO_ERROR_CODE = 0;
        #endregion

        #region プロパティ
        /// <summary>
        /// 日付のフォーマット
        /// </summary>
        private string FMT_DT
        {
            get { return "yyyy/mm/dd hh24:mi:ss"; }
        }
        /// <summary>
        /// データ型
        /// </summary>
        enum DataType
        {
            /// <summary>
            /// DateTime
            /// </summary>
            DATETIME,
            /// <summary>
            /// String
            /// </summary>
            STRING
        }
        /// <summary>
        /// データサイズ型
        /// </summary>
        enum DataSizeType
        {
            /// <summary>
            /// char
            /// </summary>
            CHAR,
            /// <summary>
            /// varchar2
            /// </summary>
            VARCHAR2
        }
        /// <summary>
        /// 値チェックタイプ
        /// </summary>
        enum ValueType
        {
            /// <summary>
            /// 日付
            /// </summary>
            DATE,
            /// <summary>
            /// 全角
            /// </summary>
            FULLWIDTH,
            /// <summary>
            /// 全角ひらがな
            /// </summary>
            HIRAGANA,
            /// <summary>
            /// 半角数字(ゼロ埋め無)
            /// </summary>
            HALFWIDTHNUMBERS,
            /// <summary>
            /// 車種区分
            /// </summary>
            KBSYASYU,
            /// <summary>
            /// 入出区分
            /// </summary>
            KBINOUT
        }
        /// <summary>
        /// 車種区分
        /// </summary>
        enum KBSyasyu
        {
            /// <summary>
            /// 不明
            /// </summary>
            UNKNOWN = 0,
            /// <summary>
            /// 自家用車
            /// </summary>
            PRIVATE,
            /// <summary>
            /// 事業用
            /// </summary>
            BUSINESS
        }
        /// <summary>
        /// 入出区分
        /// </summary>
        enum KBInOut
        {
            /// <summary>
            /// IN
            /// </summary>
            IN = 1,
            /// <summary>
            /// OUT
            /// </summary>
            OUT,
            /// <summary>
            /// 不明
            /// </summary>
            UNKNOWN
        }
        #endregion

        #region メソッド
        /// <summary>
        /// ナンバー通知のレスポンス
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果Xml</returns>
        [WebMethod]
        public string ResponceNotification(string paraXml)
        {
            // 終了コード
            int resultCode = NO_ERROR_CODE;

            // 結果Xmlストリングビルダ
            StringBuilder sb = new StringBuilder();

            Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "] ナンバー通知処理 開始");

            // 開始時間
            DateTime startDt = DateTime.Now;
            string message = null;
            
            try
            {
                // パラメータXMLをロードする
                XmlDocument xml = new XmlDocument();
                xml.LoadXml(paraXml);

                // 受信データをエビデンスフォルダに出力
                Log.Trace(paraXml);

                // 入力チェック
                resultCode = CheckInputData(xml);
                if (resultCode != NO_ERROR_CODE)
                {
                    // 処理を終了
                    return null;
                }

                // 非通知設定のチェック
                // 来店予定情報を取得
                // 車両情報を取得
                // 顧客情報を取得
                // eケアウォーニング情報を取得
                // 「来店通知」APIを用いて情報登録と各種通知
            }
            catch (Exception e)
            {
                message = e.Message;
                Log.Error(e.Message);
            }
            finally
            {
                // 結果Xmlストリングビルダ
                sb.AppendLine("<Response>");
                sb.AppendLine("<Head>");
                sb.AppendLine(string.Format("<ReceivedDate>{0}</ReceivedDate>", 
                    startDt.ToString(FMT_DT)));
                sb.AppendLine(string.Format("<TransmissionDate>{0}</TransmissionDate>",
                    DateTime.Now.ToString(FMT_DT)));
                sb.AppendLine("</Head>");
                sb.AppendLine("<Detail>");
                sb.AppendLine(string.Format("<ResultCode>{0}</ResultCode>", resultCode));
                if (!string.IsNullOrEmpty(message))
                {
                    sb.AppendLine(string.Format("<Message>{0}</Message>", message));
                }
                sb.AppendLine("</Detail>");
                sb.AppendLine("</Response>");

                Log.Info("[" + DateTime.Now.ToString() + "] " + sb.ToString());
                Log.Info("[" + DateTime.Now.ToString() + "] ナンバー通知処理 終了");
            }
            return sb.ToString();
        }

        /// <summary>
        /// 入力チェック
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <returns>終了コード</returns>
        private int CheckInputData(XmlDocument xml)
        {
            // 項目必須エラー
            try
            {
                // 送信日時がない場合
                if (!CheckFieldRequired(xml, "TransmissionDate"))
                {
                    return 1001;
                }
                // 検知日時がない場合
                if (!CheckFieldRequired(xml, "DdKenchi"))
                {
                    return 1002;
                }
                // 会社コードがない場合
                if (!CheckFieldRequired(xml, "CdKaisya"))
                {
                    return 1003;
                }
                // 店舗コードがない場合
                if (!CheckFieldRequired(xml, "CdTenpo"))
                {
                    return 1004;
                }
                // 販売店コードがない場合
                if (!CheckFieldRequired(xml, "CdHanbaitn"))
                {
                    return 1005;
                }
                // カメラコードがない場合
                if (!CheckFieldRequired(xml, "CdKamera"))
                {
                    return 1006;
                }
                // 車番エンジン認識陸支名称がない場合
                if (!CheckFieldRequired(xml, "NoRikush"))
                {
                    return 1007;
                }
                // 車番エンジン認識車種区分がない場合
                if (!CheckFieldRequired(xml, "NoSyasyu"))
                {
                    return 1008;
                }
                // 車番エンジン認識業態コードがない場合
                if (!CheckFieldRequired(xml, "NoGyotai"))
                {
                    return 1009;
                }
                // 車番エンジン認識整理番号がない場合
                if (!CheckFieldRequired(xml, "NoSeiri"))
                {
                    return 1010;
                }

                // 項目型エラー
                // 送信日時がData型でない場合
                if (!CheckItemType(xml, "TransmissionDate", DataType.DATETIME))
                {
                    return 2001;
                }
                // 検知日時がDataでない場合
                if (!CheckItemType(xml, "DdKenchi", DataType.DATETIME))
                {
                    return 2002;
                }
                // 会社コードがStringでない場合
                if (!CheckItemType(xml, "CdKaisya", DataType.STRING))
                {
                    return 2003;
                }
                // 店舗コードがStringでない場合
                if (!CheckItemType(xml, "CdTenpo", DataType.STRING))
                {
                    return 2004;
                }
                // 販売店コードがStringでない場合
                if (!CheckItemType(xml, "CdHanbaitn", DataType.STRING))
                {
                    return 2005;
                }
                // カメラコードがStringでない場合
                if (!CheckItemType(xml, "CdKamera", DataType.STRING))
                {
                    return 2006;
                }
                // 車番エンジン認識陸支名称がStringでない場合
                if (!CheckItemType(xml, "NoRikush", DataType.STRING))
                {
                    return 2007;
                }
                // 車番エンジン認識車種区分がStringでない場合
                if (!CheckItemType(xml, "NoSyasyu", DataType.STRING))
                {
                    return 2008;
                }
                // 車番エンジン認識業態コードがStringでない場合
                if (!CheckItemType(xml, "NoGyotai", DataType.STRING))
                {
                    return 2009;
                }
                // 車番エンジン認識整理番号がStringでない場合
                if (!CheckItemType(xml, "NoSeiri", DataType.STRING))
                {
                    return 2010;
                }
                // 車種区分がStringでない場合
                if (!CheckItemType(xml, "KbSyasyu", DataType.STRING))
                {
                    return 2011;
                }
                // 入出区分がStringでない場合
                if (!CheckItemType(xml, "KbInOut", DataType.STRING))
                {
                    return 2012;
                }

                // 項目サイズエラー
                // 送信日時のが19桁でない場合
                if (!CheckItemSize(xml, "TransmissionDate", DataSizeType.CHAR, 19))
                {
                    return 3001;
                }
                // 検知日時が19桁でない場合
                if (!CheckItemSize(xml, "DdKenchi", DataSizeType.CHAR, 19))
                {
                    return 3002;
                }
                // 会社コードが2桁でない場合
                if (!CheckItemSize(xml, "CdKaisya", DataSizeType.CHAR, 2))
                {
                    return 3003;
                }
                // 店舗コードが3桁でない場合
                if (!CheckItemSize(xml, "CdTenpo", DataSizeType.CHAR, 3))
                {
                    return 3004;
                }
                // 販売店コードが5桁でない場合
                if (!CheckItemSize(xml, "CdHanbaitn", DataSizeType.CHAR, 5))
                {
                    return 3005;
                }
                // カメラコードが128桁より大きい場合
                if (!CheckItemSize(xml, "CdKamera", DataSizeType.VARCHAR2, 128))
                {
                    return 3006;
                }
                // 車番エンジン認識陸支名称が5桁より大きい場合
                if (!CheckItemSize(xml, "NoRikush", DataSizeType.VARCHAR2, 5))
                {
                    return 3007;
                }
                // 車番エンジン認識車種区分が3桁より大きい場合
                if (!CheckItemSize(xml, "NoSyasyu", DataSizeType.VARCHAR2, 3))
                {
                    return 3008;
                }
                // 車番エンジン認識業態コードが3桁より大きい場合
                if (!CheckItemSize(xml, "NoGyotai", DataSizeType.VARCHAR2, 3))
                {
                    return 3009;
                }
                // 車番エンジン認識整理番号が4桁より大きい場合
                if (!CheckItemSize(xml, "NoSeiri", DataSizeType.VARCHAR2, 4))
                {
                    return 3010;
                }
                // 車種区分が1桁でない場合
                if (!CheckItemSize(xml, "KbSyasyu", DataSizeType.CHAR, 1))
                {
                    return 3011;
                }
                // 入出区分が1桁でない場合
                if (!CheckItemSize(xml, "KbInOut", DataSizeType.CHAR, 1))
                {
                    return 3012;
                }

                // 値チェックエラー
                // 送信日時のフォーマットが"yyyy/mm/dd hh24:mi:ss"でない場合
                if (!CheckValue(xml, "TransmissionDate", ValueType.DATE))
                {
                    return 4001;
                }
                // 検知日時のフォーマットが"yyyy/mm/dd hh24:mi:ss"でない場合
                if (!CheckValue(xml, "DdKenchi", ValueType.DATE))
                {
                    return 4001;
                }

                // 車番エンジン認識陸支名称が全角でない場合
                if (!CheckValue(xml, "NoRikush", ValueType.FULLWIDTH))
                {
                    return 4006;
                }

                // 車番エンジン認識車種区分が半角数字(ゼロ埋め無)でない場合
                if (!CheckValue(xml, "NoSyasyu", ValueType.HALFWIDTHNUMBERS))
                {
                    return 4007;
                }

                // 車番エンジン認識業態コードが全角ひらがなでない場合
                if (!CheckValue(xml, "NoGyotai", ValueType.HIRAGANA))
                {
                    return 4008;
                }

                // 車番エンジン認識整理番号が半角数字(ゼロ埋め無)でない場合
                if (!CheckValue(xml, "NoSyasyu", ValueType.HALFWIDTHNUMBERS))
                {
                    return 4009;
                }

                // 車種区分が正しくない場合
                if (!CheckValue(xml, "KbSyasyu", ValueType.KBSYASYU))
                {
                    return 4011;
                }
                // 入出区分が正しくない場合
                if (!CheckValue(xml, "KbInOut", ValueType.KBINOUT))
                {
                    return 4012;
                }
            }
            catch
            {
                // XML不正
                return -1;
            }

            // 正常終了
            return NO_ERROR_CODE;
        }

        /// <summary>
        /// 項目必須チェック
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <param name="data">チェック項目</param>
        /// <returns>チェック結果(true:項目あり, false:項目なし)</returns>
        private bool CheckFieldRequired(XmlDocument xml, string data)
        {
            if (xml.GetElementsByTagName(data).Count == 0 ||
                (xml.GetElementsByTagName(data).Count > 0 &&
                string.IsNullOrEmpty(xml.GetElementsByTagName(data)[0].InnerText)))
            {
                // 項目なしの場合
                return false;
            }

            // 項目ありの場合
            return true;
        }

        /// <summary>
        /// 項目型チェック
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <param name="dataItem">チェック項目</param>
        /// <param name="dataType">チェック対象型</param>
        /// <returns>チェック結果(true:型が一致する, false:型が一致しない)</returns>
        private bool CheckItemType(XmlDocument xml, string dataItem, DataType dataType)
        {
            // チェック不要の場合
            if (!CheckYesNo(xml, dataItem))
            {
                return true;
            }
            
            switch (dataType)
            {
                case DataType.DATETIME:
                    // DateTimeの場合
                    if (xml.GetElementsByTagName(dataItem).GetType() != typeof(DateTime))
                    {
                        return false;
                    }
                    break;
                case DataType.STRING:
                    // stringの場合
                    if (xml.GetElementsByTagName(dataItem).GetType() != typeof(string))
                    {
                        return false;
                    }
                    break;
                default:
                    // その他の場合
                    return false;
            }

            // 型一致
            return true;
        }

        /// <summary>
        /// 項目サイズチェック
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <param name="dataItem">チェック項目</param>
        /// <param name="dataType">チェック対象型</param>
        /// <param name="size">チェック対象サイズ</param>
        /// <returns>チェック結果(true:サイズ異常なし, false:サイズ異常あり)</returns>
        private bool CheckItemSize(XmlDocument xml, string dataItem, DataSizeType dataType, int size)
        {
            // チェック不要の場合
            if (!CheckYesNo(xml, dataItem))
            {
                return true;
            }

            switch (dataType)
            {
                case DataSizeType.CHAR:
                    // charの場合
                    if (xml.GetElementsByTagName(dataItem)[0].InnerText.Length != size)
                    {
                        return false;
                    }
                    break;
                case DataSizeType.VARCHAR2:
                    // varchar2の場合
                    if (xml.GetElementsByTagName(dataItem)[0].InnerText.Length > size)
                    {
                        return false;
                    }
                    break;
                default:
                    // その他の場合
                    return false;
            }

            // サイズ異常なし
            return true;
        }

        /// <summary>
        /// 値チェック
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <param name="dataItem">チェック項目</param>
        /// <param name="dataType">値チェックタイプ</param>
        /// <returns>チェック結果(true:値に異常なし, false:値に異常あり)</returns>
        private bool CheckValue(XmlDocument xml, string dataItem, ValueType dataType)
        {
            // チェック不要の場合
            if (!CheckYesNo(xml, dataItem))
            {
                return true;
            }

            switch (dataType)
            {
                case ValueType.DATE:
                    // 日付のフォーマット
                    try
                    {
                        DateTime.ParseExact(xml.GetElementsByTagName(dataItem)[0].InnerText,
                                            FMT_DT, null);
                    }
                    catch (Exception)
                    {
                        return false;
                    }
                    break;
                case ValueType.FULLWIDTH:
                    // 全角
                    if ((xml.GetElementsByTagName(dataItem)[0].InnerText.Length * 2)
                        != Encoding.GetEncoding("Shift-JIS")
                        .GetByteCount(xml.GetElementsByTagName(dataItem)[0].InnerText))
                    {
                        return false;
                    }
                    break;
                case ValueType.HIRAGANA:
                    // 全角ひらがな
                    if (System.Text.RegularExpressions.Regex.IsMatch(
                        xml.GetElementsByTagName(dataItem)[0].InnerText,
                        @"^\p{IsHiragana}+$"))
                    {
                        return false;
                    }
                    break;
                case ValueType.HALFWIDTHNUMBERS:
                    // 半角数字(ゼロ埋め無)
                    if (System.Text.RegularExpressions.Regex.IsMatch(
                        xml.GetElementsByTagName(dataItem)[0].InnerText,
                        @"^[0-9]+$"))
                    {
                        return false;
                    }
                    break;
                case ValueType.KBSYASYU:
                    // 車種区分
                    foreach (int syasyu in Enum.GetValues(typeof(KBSyasyu)))
                    {
                        if (int.Parse(xml.GetElementsByTagName(dataItem)[0].InnerText) == syasyu)
                        {
                            // 正しい値が設定されている
                            break;
                        }
                    }
                    return false;
                case ValueType.KBINOUT:
                    // 入出区分
                    foreach (int inout in Enum.GetValues(typeof(KBInOut)))
                    {
                        if (int.Parse(xml.GetElementsByTagName(dataItem)[0].InnerText) == inout)
                        {
                            // 正しい値が設定されている
                            break;
                        }
                    }
                    return false;
                default:
                    // その他の場合
                    return false;
            }
            // 値に異常なし
            return true;
        }

        /// <summary>
        /// チェックの要不要を判断する
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <param name="data">チェック項目</param>
        /// <returns>チェック要不要(true:チェックが必要, false:チェック不要)</returns>
        private bool CheckYesNo(XmlDocument xml, string data)
        {
            // チェック項目が車種区分と入出区分の場合
            if (data == "KbSyasyu" || data == "KbInOut")
            {
                // 項目必須チェック
                return CheckYesNo(xml, data);
            }

            // チェック対象
            return true;
        }
        #endregion
    }
}
