using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Threading;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L0Biz.Util
{
    /// <summary>
    /// 入力/応答XMLを構築・解析する場合に使用するユーティリティクラス
    /// </summary>
    public static class WebServiceUtil
    {
        #region 公開定数

        #region エラー関連
        /// <summary>
        /// エラーコード：正常終了
        /// </summary>
        public static readonly string Succeed = "0";

        /// <summary>
        /// エラーコード：システムエラー
        /// </summary>
        public static readonly string SystemError = "9999";

        /// <summary>
        /// エラーコード：XML不正
        /// </summary>
        public static readonly string XmlError = "-1";

        /// <summary>
        /// エラー種類ごとのエラーコード
        /// </summary>
        public static class ErrorType
        {
            /// <summary>
            /// 項目必須エラー
            /// </summary>
            public static readonly string Necessary = "1";

            /// <summary>
            /// 項目型エラー
            /// </summary>
            public static readonly string Type = "2";

            /// <summary>
            /// 項目サイズエラー
            /// </summary>
            public static readonly string Length = "3";

            /// <summary>
            /// 値チェックエラー
            /// </summary>
            public static readonly string Check = "4";

            /// <summary>
            /// データ存在エラー
            /// </summary>
            public static readonly string Existence = "11";

            /// <summary>
            /// データ更新エラー
            /// </summary>
            public static readonly string Update = "90";

            /// <summary>
            /// データ重複エラー
            /// </summary>
            public static readonly string Duplicate = "91";

            /// <summary>
            /// シーケンスチェックエラー
            /// </summary>
            public static readonly string Sequence = "93";
        }

        /// <summary>
        /// エラー種類ごとのメッセージ
        /// </summary>
        public static class ErrorTypeMessage
        {
            /// <summary>
            /// 項目必須エラー
            /// </summary>
            public static readonly string Necessary = "項目必須エラー";

            /// <summary>
            /// 項目型エラー
            /// </summary>
            public static readonly string Type = "項目型エラー";

            /// <summary>
            /// 項目サイズエラー
            /// </summary>
            public static readonly string Length = "項目サイズエラー";

            /// <summary>
            /// 値チェックエラー
            /// </summary>
            public static readonly string Check = "値チェックエラー";

            /// <summary>
            /// モジュール固有エラー
            /// </summary>
            public static readonly string Module = "モジュール固有エラー";

            /// <summary>
            /// データ存在エラー
            /// </summary>
            public static readonly string Existence = "データ存在エラー";

            /// <summary>
            /// データ更新エラー
            /// </summary>
            public static readonly string Update = "データ更新エラー";

            /// <summary>
            /// データ重複エラー
            /// </summary>
            public static readonly string Duplicate = "データ重複エラー";

            /// <summary>
            /// シーケンスチェックエラー
            /// </summary>
            public static readonly string Sequence = "シーケンスチェックエラー";
        }

        #endregion

        #region 項目チェック関連

        /// <summary>
        /// 項目種類
        /// </summary>
        public enum ItemType
        {
            /// <summary>
            /// 必須項目
            /// </summary>
            MANDATORY,
            /// <summary>
            /// オプション項目
            /// </summary>
            OPTIONAL
        }

        /// <summary>
        /// 値チェックタイプ
        /// </summary>
        public enum ValueType
        {
            /// <summary>
            /// 日時
            /// </summary>
            DATETIME,
            /// <summary>
            /// 時間
            /// </summary>
            TIME,
            /// <summary>
            /// 数値
            /// </summary>
            NUMERIC,
            /// <summary>
            /// 全角
            /// </summary>
            FULLWIDTH,
            /// <summary>
            /// 半角英数字(ゼロ埋めなし)
            /// </summary>
            HALFWIDTHALPHANUMERIC,
            /// <summary>
            /// 半角数字(ゼロ埋め無)
            /// </summary>
            HALFWIDTHNUMBERS,
            /// <summary>
            /// チェック対象が指定した範囲の文字列に一致するかどうかを判定
            /// </summary>
            RANGE,
            /// <summary>
            /// その他
            /// </summary>
            OTHER
        }

        #endregion

        #region フォーマット関連

        /// <summary>
        /// 日時フォーマット：yyyy/mm/dd hh24:mi:ss
        /// </summary>
        public static readonly string DTFormatYMD_HMS = "yyyy/MM/dd HH:mm:ss";

        #endregion

        #endregion

        #region 公開関数

        #region XML解析関連

        /// <summary>
        /// 文字列配列でXContainerを辿り、辿った先のXElementを返す。
        /// </summary>
        /// <param name="root">辿るXMLの要素</param>
        /// <param name="elements">辿る要素の順番。複数個の要素が見つかる場合は、そのうちの最初の要素を辿ります。</param>
        /// <returns>辿った先のXElement。途中で要素が見つからない場合は、nullを返す。</returns>
        public static XElement Track(XContainer root, params string[] elements)
        {
            if (null == root)
            {
                return null;
            }

            XNamespace ns = root.Document != null ? root.Document.Root.Name.Namespace : string.Empty;

            XContainer now = root;

            foreach (string element in elements)
            {
                now = now.Descendants(ns + element).FirstOrDefault();

                if (null == now)
                {
                    return null;
                }
            }

            return now as XElement;
        }

        /// <summary>
        /// 文字列配列でXContainerを辿り、辿った先のXElementを返す（複数ノード返却用）。
        /// </summary>
        /// <param name="root">辿るXMLの要素</param>
        /// <param name="elements">辿る要素の順番。複数個の要素が見つかる場合は、そのうちの最初の要素を辿ります。</param>
        /// <returns>辿った先のXElement。途中で要素が見つからない場合は、nullを返す。</returns>
        public static IEnumerable<XElement> TrackList(XContainer root, params string[] elements)
        {
            if (null == root)
            {
                return null;
            }

            XNamespace ns = root.Document != null ? root.Document.Root.Name.Namespace : string.Empty;

            XContainer now = root;
            IEnumerable<XElement> result = null;

            foreach (string element in elements)
            {
                if (element == elements.Last())
                {
                    result = now.Descendants(ns + element);
                }
                else
                {
                    now = now.Descendants(ns + element).FirstOrDefault();

                    if (null == now)
                    {
                        return null;
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// XML要素が存在するならば、その値を取得する。
        /// </summary>
        /// <param name="element">値を取得するXML要素</param>
        /// <returns>
        /// XML要素が存在するならば、その値の前後からホワイトスペースを取り除いたものを返却する。
        /// XML要素がnullであるならば、空文字を返却する。
        /// </returns>
        public static string Value(XElement element)
        {
            return element == null ? string.Empty : element.Value;
        }

        #endregion

        #region 入力チェック関連

        /// <summary>
        /// 項目の入力チェックを行う
        /// </summary>
        /// <param name="target">チェックする項目</param>
        /// <param name="itemCode">項目コード</param>
        /// <param name="itemType">項目種類</param>
        /// <param name="size">項目サイズ</param>
        /// <param name="valueType">値タイプ</param>
        /// <param name="expects">一致すべき文字列のコレクション</param>
        /// <exception cref="WebServiceException">チェックに違反した場合に送出する。</exception>
        public static void CheckItemValue(string target, string itemCode, ItemType itemType, int size, ValueType valueType, string[] expects = null)
        {
            try
            {
                // 必須チェックを実施
                NecessaryCheck(target, itemCode);
            }
            catch (WebServiceException webEx)
            {
                // 任意項目の場合
                if (ItemType.OPTIONAL.Equals(itemType))
                {
                    // 任意項目の為、入力値が空の場合は正常として処理
                    return;
                }

                Log.Error(string.Format(ErrorTypeMessage.Necessary + "<Target:{0}, ItemCode:{1}>", target, itemCode));
                // 必須項目の場合は、エラー
                throw webEx;
            }

            // サイズチェックを実施
            SizeCheck(target, itemCode, size);

            // 型チェックを実施
            TypeCheck(target, itemCode, valueType);

            // 値チェックを実施
            ValueCheck(target, itemCode, valueType, expects);
        }

        /// <summary>
        /// 必須チェック
        /// </summary>
        /// <param name="target">チェックする項目</param>
        /// <param name="itemCode">項目コード</param>
        /// <exception cref="WebServiceException">チェックに違反した場合に送出する。</exception>
        public static void NecessaryCheck(string target, string itemCode)
        {
            if (string.IsNullOrEmpty(target))
            {
                throw new WebServiceException(ErrorType.Necessary + itemCode, ErrorTypeMessage.Necessary);
            }
        }

        /// <summary>
        /// サイズチェック
        /// </summary>
        /// <param name="target">チェックする項目</param>
        /// <param name="itemCode">項目コード</param>
        /// <param name="size">項目サイズ</param>
        /// <exception cref="WebServiceException">チェックに違反した場合に送出する。</exception>
        public static void SizeCheck(string target, string itemCode, int size)
        {
            if (target.Length > size)
            {
                // おもてなし-1183 sh.ka 2019/07/29 START
                Log.Error(string.Format(ErrorTypeMessage.Length + "<Target:{0}, ItemCode:{1}, Actual:{2}, Expected:{3}>", target, itemCode, target.Length, size));
                throw new WebServiceException(ErrorType.Length + itemCode, ErrorTypeMessage.Length);
                // おもてなし-1183 sh.ka 2019/07/29 END
            }
        }

        /// <summary>
        /// 型チェック
        /// </summary>
        /// <param name="target">チェックする項目</param>
        /// <param name="itemCode">項目コード</param>
        /// <param name="valueType">値タイプ</param>
        /// <exception cref="WebServiceException">チェックに違反した場合に送出する。</exception>
        public static void TypeCheck(string target, string itemCode, ValueType valueType)
        {
            // 日付型の場合
            if (ValueType.DATETIME.Equals(valueType))
            {
                DateTime result = new DateTime();
                if (!DateTime.TryParse(target, out result))
                {
                    Log.Error(string.Format(ErrorTypeMessage.Type + "<Target:{0}, ItemCode:{1}, ValueType:{2}>", target, itemCode, valueType));
                    throw new WebServiceException(ErrorType.Type + itemCode, ErrorTypeMessage.Type);
                }
            }
            // 数値型の場合
            else if (ValueType.NUMERIC.Equals(valueType))
            {
                decimal result;
                if (!decimal.TryParse(target, out result))
                {
                    Log.Error(string.Format(ErrorTypeMessage.Type + "<Target:{0}, ItemCode:{1}, ValueType:{2}>", target, itemCode, valueType));
                    throw new WebServiceException(ErrorType.Type + itemCode, ErrorTypeMessage.Type);
                }
            }
        }

        /// <summary>
        /// 値チェック
        /// </summary>
        /// <param name="target">チェックする項目</param>
        /// <param name="itemCode">項目コード</param>
        /// <param name="valueType">値タイプ</param>
        /// <param name="expects">一致すべき文字列のコレクション</param>
        /// <exception cref="WebServiceException">チェックに違反した場合に送出する。</exception>
        public static void ValueCheck(string target, string itemCode, ValueType valueType, string[] expects = null)
        {
            bool result;
            switch (valueType)
            {
                case ValueType.DATETIME:
                    // 日付のフォーマット
                    DateTime date;
                    result = DateTime.TryParseExact(target, WebServiceUtil.DTFormatYMD_HMS, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None, out date);
                    break;

                case ValueType.FULLWIDTH:
                    // 全角
                    result = (target.Length * 2) == (Encoding.GetEncoding("Shift-JIS").GetByteCount(target));
                    break;

                case ValueType.HALFWIDTHALPHANUMERIC:
                    // 半角英数字
                    result = Regex.IsMatch(target, @"^[0-9a-zA-Z]+$");
                    break;

                case ValueType.HALFWIDTHNUMBERS:
                    // 半角数字(ゼロ埋め無)
                    result = Regex.IsMatch(target, @"^[0-9]+$");
                    break;

                case ValueType.RANGE:
                    // 範囲チェック
                    ContainCheck(target, itemCode, expects);
                    result = true;
                    break;

                default:
                    // その他の場合
                    result = true;
                    break;
            }

            // 値エラーの場合、例外送出する
            if (!result)
            {
                Log.Error(string.Format(ErrorTypeMessage.Check + "<Target:{0}, ItemCode:{1}, ValueType:{2}>", target, itemCode, valueType));
                throw new WebServiceException(ErrorType.Check + itemCode, ErrorTypeMessage.Check);
            }
        }

        /// <summary>
        /// チェック対象が指定した範囲の文字列に一致するかどうかを判定する。
        /// ただし、対象文字列がnullまたは空文字列の場合は、判定を成功させます。
        /// </summary>
        /// <param name="target">チェックする項目</param>
        /// <param name="itemCode">項目コード</param>
        /// <param name="expects">一致すべき文字列のコレクション</param>
        /// <exception cref="WebServiceException">チェックに違反した場合に送出する。</exception>
        public static void ContainCheck(string target, string itemCode, ICollection<string> expects)
        {
            if (!expects.Contains(target))
            {
                Log.Error(string.Format(ErrorTypeMessage.Check + "<Target:{0}, ItemCode:{1}, ValueType:{2}>", target, itemCode, ValueType.RANGE));
                throw new WebServiceException(ErrorType.Check + itemCode, ErrorTypeMessage.Check);
            }
        }

        #endregion

        #region エビデンス関連

        /// <summary>
        /// エビデンス出力
        /// </summary>
        /// <param name="appId">プログラムID</param>
        /// <param name="rcvDate">受信日時</param>
        /// <param name="fileType">ファイルタイプ(true:IN false:OUT)</param>
        /// <param name="content">出力文字列</param>
        public static void OutputEvidencdLog(string appId, DateTime rcvDate, bool fileType, string content)
        {
            try
            {
                // 出力フォルダ
                var folderPath = ConfigurationManager.AppSettings["Lexus.Omotenashi.Common.EvidenceLog.Path"];
                if (folderPath == null || folderPath.Equals(""))  
                {
                    return;
                }

                //出力対象アプリID
                string targetAppIdStr = ConfigurationManager.AppSettings["Lexus.Omotenashi.Common.EvidenceLog.appIds"];

                if (string.IsNullOrEmpty(targetAppIdStr))
                {
                    return;
                }
                
                string[] targetAppIds = targetAppIdStr.Split(',');

                // web.configに定義されたIDでないと出力しない
                if (-1 == Array.IndexOf(targetAppIds, appId))
                    return;

                folderPath = Path.Combine(folderPath, rcvDate.ToString("yyyyMMdd"), appId);

                // フォルダがない場合は作成する
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(@folderPath);
                }

                // ファイル名
                var inOut = fileType ? "IN" : "OUT";
                var id = Thread.CurrentThread.ManagedThreadId;
                var fileName = string.Format("{0:yyyyMMddHHmmssffff}_{1}_{2}.txt", rcvDate, inOut, id);

                var filePath = Path.Combine(folderPath, fileName);
                using (var evidence = new StreamWriter(filePath))
                {
                    evidence.Write(content);
                }
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
            }
        }
        
        #endregion

        #endregion
    }
}
