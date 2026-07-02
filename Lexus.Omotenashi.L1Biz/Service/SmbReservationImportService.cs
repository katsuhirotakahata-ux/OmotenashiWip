using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L1Biz.Service.Interface;
using Lexus.Omotenashi.L1DbAccess;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1Biz.Service
{
    /// <summary>
    /// SMB予約に紐づく顧客情報の腹持ちDB更新サービス（BC9L10104向け）
    /// ふりわけくんAPI経由でai側DBからデータを取得し、おもてなし腹持ちテーブルへMERGEする。
    /// </summary>
    public class SmbReservationImportService : BaseService<L1ServiceContext, L1DbAccessContext>, ISmbReservationImportService
    {
        // =====================================================================
        //  テーブルメタデータ（PK・DATE列定義）
        //  ※ おもてなし腹持ちテーブル（DDL.sql）の定義に基づく
        //  ※ CD_HANBAITEN は全テーブルPKの先頭に付加されるため必ず含める
        // =====================================================================

        /// <summary>テーブル別 PRIMARY KEY 列名リスト</summary>
        private static readonly Dictionary<string, string[]> TablePKs =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            // 予約・商品
            { "TBSA001G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_TENPO", "NO_YOYAKUID" } },
            { "TBSA005G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_TENPO", "NO_YOYAKUID", "CD_YOYKMSAI" } },
            { "TBSA006M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_SVKATEGR" } },
            { "TBSA014M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_TEITENSB", "KB_DUO" } },
            { "TBSA015M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_TENPO", "NO_SYOHIN" } },
            // 顧客
            { "TBAZ000M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU" } },
            { "TBAZ001M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU" } },
            { "TBAZ006M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "KB_TANTOBUN" } },
            { "TBAZ015M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU" } },
            { "TBAZ016M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "NO_TABLE" } },
            // 車両
            { "TBAZ017M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "CD_NORIKUSI", "KB_NOSYASYU", "CD_NOGYOTAI", "NO_NOSEIRI" } },
            { "TBAZ018M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "CD_NORIKUSI", "KB_NOSYASYU", "CD_NOGYOTAI", "NO_NOSEIRI" } },
            { "TBAZ020M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "CD_NORIKUSI", "KB_NOSYASYU", "CD_NOGYOTAI", "NO_NOSEIRI" } },
            { "TBAZ082M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "CD_NORIKUSI", "KB_NOSYASYU", "CD_NOGYOTAI", "NO_NOSEIRI" } },
            { "TBAZ086M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "CD_NORIKUSI", "KB_NOSYASYU", "CD_NOGYOTAI", "NO_NOSEIRI", "NO_CYUMON" } },
            { "TBFY222M", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_TEITENSB", "KB_DUO" } },
            // リコール
            { "TBFJ001G", new[] { "CD_HANBAITEN", "CD_KAISYA", "NO_SEIRI", "MJ_FRAMEKAT", "NO_FRAME" } },
            { "TBFJ002G", new[] { "CD_HANBAITEN", "CD_KAISYA", "NO_SEIRI" } },
            { "TBFY205M", new[] { "CD_HANBAITEN", "CD_KAISYA", "NO_SEIRI", "KB_SIHARAI", "MJ_FRAMEKAT" } },
            // TECシステム
            { "TBTEC00G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "CD_ZYUYOMEM" } },
            { "TBTEC04G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU" } },
            { "TBTEC05G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "CD_NORIKUSI", "KB_NOSYASYU", "CD_NOGYOTAI", "NO_NOSEIRI" } },
            { "TBTEC08G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU" } },
            { "TBTEC10G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "NO_TABLE" } },
            { "TBTEC12G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU", "CD_NORIKUSI", "KB_NOSYASYU", "CD_NOGYOTAI", "NO_NOSEIRI" } },
            { "TBTEC13G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_OKYAKU" } },
            { "TBTLC41G", new[] { "CD_HANBAITEN", "CD_KAISYA", "CD_NORIKUSI", "KB_NOSYASYU", "CD_NOGYOTAI", "NO_NOSEIRI", "CD_ZYUYOMEM" } },
        };

        /// <summary>テーブル別 DATE/TIMESTAMP 型列名セット（TM_JIKKOU / TM_TORIKOMI は含まない ※BuildLiteralで個別処理）</summary>
        private static readonly Dictionary<string, HashSet<string>> TableDateCols =
            new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase)
        {
            { "TBSA001G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_NYUUKOYT", "DT_SYUKOYT", "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBSA005G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SIYOST", "DT_SIYOED", "DT_NYUKJISK", "DT_SESNJISK", "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBSA006M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBSA014M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBSA015M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBAZ000M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_MASENCYO", "DT_JOHOSAKU", "DT_KOSIN" } },
            { "TBAZ001M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_KYASAISI", "DT_KOSIN" } },
            { "TBAZ006M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_KOSIN" } },
            { "TBAZ015M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_KOSIN" } },
            { "TBAZ016M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_KOSIN" } },
            { "TBAZ017M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_SYODOTOR", "DD_SYKNMANR", "DD_MASENCYO", "DT_JOHOSAKU", "DT_KOSIN" } },
            { "TBAZ018M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_CYUTOROK", "DD_SYASAISI", "DT_KOSIN", "DD_SAISINNK", "DD_NOUSYA" } },
            { "TBAZ020M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_KOSIN" } },
            { "TBAZ082M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_TOUROKU", "DD_SYKNMANR", "DD_NOXPMKIG", "DT_KOSIN" } },
            { "TBAZ086M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_KOSIN" } },
            { "TBFY222M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_SAISINUP" } },
            { "TBFJ001G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_JISIDATE", "DD_SYSKOSIN" } },
            { "TBFJ002G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_RECALLST", "DD_RECALLDT", "DD_WARNINGS", "DD_SYSKOSIN" } },
            { "TBFY205M", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_TEKKIKST", "DD_TEKKIKED", "DD_TEKKIKS2", "DD_TEKKIKE2", "DD_TEKKIKS3", "DD_TEKKIKE3", "DD_WARNINGS", "DD_PRINTSTR", "DD_SAISINUP" } },
            { "TBTEC00G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBTEC04G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBTEC05G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DD_CHUKOTRK", "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBTEC08G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBTEC10G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBTEC12G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBTEC13G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
            { "TBTLC41G", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DT_SAKUSEI", "DT_KOSIN" } },
        };

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SmbReservationImportService(L1ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        // =====================================================================
        //  共通部品：データ解析
        // =====================================================================

        /// <summary>
        /// ふりわけくんAPIの取得結果JSON を全行のディクショナリリストに変換する。
        /// キーは "TABLEALIAS_COLNAME" 形式の大文字文字列。
        /// </summary>
        /// <param name="json">ふりわけくんAPIレスポンスJSON</param>
        /// <returns>
        /// 全行・全カラムのリスト。各要素は「エイリアス付きカラム名（大文字）→値」のディクショナリ。
        /// データなし（"[ ]"等）の場合は空リストを返す。
        /// </returns>
        private List<Dictionary<string, string>> ParseFuriwakeResult(string json)
        {
            var result = new List<Dictionary<string, string>>();
            if (string.IsNullOrWhiteSpace(json))
                return result;

            string trimmed = json.Trim();
            if (trimmed == "[ ]" || trimmed == "[]")
                return result;

            JArray rows;
            try
            {
                rows = JArray.Parse(trimmed);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("ParseFuriwakeResult: JSONパースエラー: {0}", ex.Message));
                return result;
            }

            foreach (JToken token in rows)
            {
                var obj = token as JObject;
                if (obj == null) continue;

                var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (JProperty prop in obj.Properties())
                {
                    if (prop.Name == null) continue;
                    string key = prop.Name.ToUpperInvariant();
                    string val = (prop.Value == null || prop.Value.Type == JTokenType.Null)
                        ? null
                        : prop.Value.ToString();
                    dict[key] = val;
                }
                result.Add(dict);
            }
            return result;
        }

        /// <summary>
        /// 1行分の全カラムデータから、指定テーブルプレフィックスに対応する列を抽出する。
        /// <para>
        /// 例: prefix="TBSA001G" のとき "TBSA001G_CD_KAISYA" → キー "CD_KAISYA" で返す。
        /// </para>
        /// <para>
        /// 特殊エイリアス（"FJ1_AZ", "FJ2_AZ", "FY2_AZ", "FJ1_TC", "FJ2_TC", "FY2_TC"）にも対応。
        /// 例: prefix="FJ1_AZ" のとき "FJ1_AZ_NO_SEIRI" → キー "NO_SEIRI" で返す。
        /// </para>
        /// </summary>
        /// <param name="allColumns">1行分の全カラムデータ（大文字キー）</param>
        /// <param name="prefix">
        /// テーブルプレフィックス文字列。通常テーブル名（例: "TBSA001G"）か
        /// 特殊エイリアス（例: "FJ1_AZ"）を指定する。
        /// </param>
        /// <returns>
        /// カラム名（プレフィックス除去後、大文字）→値 のディクショナリ。
        /// 該当列が1件もない場合は空ディクショナリを返す。
        /// </returns>
        private Dictionary<string, string> ExtractColumnsForPrefix(
            Dictionary<string, string> allColumns,
            string prefix)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (allColumns == null || string.IsNullOrWhiteSpace(prefix))
                return result;

            string searchPrefix = prefix.ToUpperInvariant() + "_";

            foreach (var kv in allColumns)
            {
                if (kv.Key.StartsWith(searchPrefix, StringComparison.Ordinal))
                {
                    string colName = kv.Key.Substring(searchPrefix.Length);
                    result[colName] = kv.Value;
                }
            }
            return result;
        }

        // =====================================================================
        //  共通部品：腹持ち更新処理
        // =====================================================================

        /// <summary>
        /// 腹持ちテーブルへのMERGE処理。
        /// テーブルメタデータ（PK・DATE列）を参照してMERGE SQLを動的生成し実行する。
        /// </summary>
        /// <param name="tableName">MERGE対象テーブル名（例: "TBAZ000M"）</param>
        /// <param name="colValues">
        /// カラム名（プレフィックス除去済み、大文字）→値 のディクショナリ。
        /// CD_HANBAITEN は呼び出し元で付加済みであること。
        /// </param>
        private void MergeHaramochiTable(string tableName, Dictionary<string, string> colValues)
        {
            // データなしは何もしない
            if (colValues == null || colValues.Count == 0) return;

            // PK情報が未定義のテーブルは処理しない
            if (!TablePKs.ContainsKey(tableName))
            {
                Log.Error(string.Format("MergeHaramochiTable: テーブルメタデータ未定義 [{0}]", tableName));
                return;
            }

            // PK列がすべて存在かつ非NULLであることを確認
            // （LEFT JOIN不一致行や cross-prefix 補完漏れ行をスキップ）
            foreach (string pk in TablePKs[tableName])
            {
                string pkVal;
                if (!colValues.TryGetValue(pk, out pkVal) || pkVal == null)
                {
                    Log.Info(string.Format("MergeHaramochiTable: PKがNULLのためスキップ [{0}] PK={1}", tableName, pk));
                    return;
                }
            }

            string sql = BuildMergeSql(tableName, colValues);
            this.DbContext.SmbReservationImport.MergeTable(sql);
        }

        /// <summary>
        /// 指定テーブルへの MERGE SQL 文を動的生成する。
        /// <para>
        /// 生成パターン:
        /// <code>
        /// MERGE INTO {tableName} T
        /// USING (SELECT {literal AS col, ...} FROM DUAL) S
        /// ON ({PK条件})
        /// WHEN MATCHED THEN UPDATE SET {非PK列の更新}
        /// WHEN NOT MATCHED THEN INSERT ({列}) VALUES ({S.列})
        /// </code>
        /// </para>
        /// <para>
        /// TM_JIKKOU / TM_TORIKOMI は常に SYSDATE を設定する。
        /// DATE/TIMESTAMP 型列は TO_DATE() でラップする。
        /// NULL 値は NULL リテラルに変換する。
        /// </para>
        /// </summary>
        /// <param name="tableName">MERGE対象テーブル名</param>
        /// <param name="colValues">カラム名（大文字）→値 のディクショナリ</param>
        /// <returns>MERGE SQL 文字列</returns>
        private string BuildMergeSql(string tableName, Dictionary<string, string> colValues)
        {
            string[] pks = TablePKs[tableName];
            HashSet<string> dateCols = TableDateCols.ContainsKey(tableName)
                ? TableDateCols[tableName]
                : new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var pkSet = new HashSet<string>(pks, StringComparer.OrdinalIgnoreCase);

            // USING SELECT 句：colValues の列順で生成
            var columns = colValues.Keys.ToList();
            var usingSb = new StringBuilder();
            usingSb.AppendLine("    SELECT");
            for (int i = 0; i < columns.Count; i++)
            {
                string col = columns[i];
                string literal = BuildLiteral(col, colValues, dateCols);
                usingSb.Append("        ");
                usingSb.Append(literal);
                usingSb.Append(" AS ");
                usingSb.Append(col);
                usingSb.AppendLine(i < columns.Count - 1 ? "," : "");
            }
            usingSb.AppendLine("    FROM DUAL");

            // ON 句：PK列の一致条件
            var onSb = new StringBuilder();
            for (int i = 0; i < pks.Length; i++)
            {
                if (i > 0) onSb.AppendLine("    AND");
                onSb.AppendFormat("        T.{0} = S.{0}", pks[i]);
                onSb.AppendLine();
            }

            // UPDATE SET 句：PK以外の全列
            var setSb = new StringBuilder();
            bool firstSet = true;
            foreach (string col in columns)
            {
                if (pkSet.Contains(col)) continue;
                if (!firstSet) setSb.AppendLine(",");
                setSb.AppendFormat("        T.{0} = S.{0}", col);
                firstSet = false;
            }

            // INSERT / VALUES 句
            string insertCols = string.Join(", ", columns);
            string insertVals = string.Join(", ", columns.Select(c => "S." + c));

            var sb = new StringBuilder();
            sb.AppendFormat("MERGE INTO {0} T", tableName);
            sb.AppendLine();
            sb.AppendLine("USING (");
            sb.Append(usingSb);
            sb.AppendLine(") S");
            sb.AppendLine("ON (");
            sb.Append(onSb);
            sb.AppendLine(")");
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");
            sb.AppendLine(setSb.ToString());
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");
            sb.AppendLine("        " + insertCols);
            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");
            sb.AppendLine("        " + insertVals);
            sb.Append("    )");

            return sb.ToString();
        }

        // =====================================================================
        //  ふりわけくんAPI呼び出しヘルパー
        // =====================================================================

        /// <summary>
        /// ふりわけくんAPI（IC9L09914Service）を呼び出し、レスポンスJSON文字列を返す。
        /// </summary>
        /// <param name="sql">ai側DBで実行するSQL文字列（パラメータ埋め込み済み）</param>
        /// <returns>APIレスポンスJSON文字列</returns>
        /// <exception cref="Exception">API呼び出し失敗時</exception>
        private string GetFuriwakeData(string sql)
        {
            IC9L09914Service furiwakeService = new IC9L09914Service(
                new AppSettingsProvider(), new HttpClient());

            IC9L09914RequestModel furiwakeRequest = new IC9L09914RequestModel
            {
                Sql = sql,
                CdHanbaiten = this.DbContext.HanbaitenCd
            };

            IC9L09914ResponseModel furiwakeResponse =
                Task.Run(() => furiwakeService.ExecuteAsync(furiwakeRequest)).Result;

            if (furiwakeResponse.StatusCode != (int)HttpStatusCode.OK)
            {
                throw new Exception(string.Format(
                    "ふりわけくんデータ取得API失敗 StatusCode:{0}", furiwakeResponse.StatusCode));
            }

            return furiwakeResponse.Data;
        }

        // =====================================================================
        //  SQL値リテラル生成ヘルパー
        // =====================================================================

        /// <summary>
        /// カラム値をOracleリテラル文字列に変換する。
        /// DATE型カラムは TO_DATE('...', 'YYYY/MM/DD HH24:MI:SS')、
        /// NULL は NULL リテラル、それ以外はシングルクォートで囲む。
        /// </summary>
        /// <param name="colName">カラム名（大文字）</param>
        /// <param name="values">カラム名→値のディクショナリ</param>
        /// <param name="dateColumns">DATE型カラム名のセット</param>
        /// <returns>Oracleリテラル文字列</returns>
        private string BuildLiteral(
            string colName,
            Dictionary<string, string> values,
            HashSet<string> dateColumns)
        {
            string raw;
            values.TryGetValue(colName, out raw);

            if (colName.Equals("TM_JIKKOU", StringComparison.OrdinalIgnoreCase) ||
                colName.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
            {
                // 実行時間・取込時間は常に SYSDATE
                return "SYSDATE";
            }

            if (dateColumns.Contains(colName))
            {
                if (string.IsNullOrWhiteSpace(raw))
                    return "NULL";
                string norm = NormalizeDate(raw).Replace("'", "''");
                return "TO_DATE('" + norm + "', 'YYYY/MM/DD HH24:MI:SS')";
            }
            else
            {
                if (raw == null)
                    return "NULL";
                return "'" + raw.Replace("'", "''") + "'";
            }
        }

        /// <summary>
        /// 日付文字列を 'YYYY/MM/DD HH:mm:ss' 形式に正規化する。
        /// </summary>
        private string NormalizeDate(string raw)
        {
            string s = Regex.Replace((raw ?? string.Empty).Trim(), @"\s+", " ");
            DateTime dt;
            if (DateTime.TryParse(s, out dt))
                return dt.ToString("yyyy/MM/dd HH:mm:ss");
            return s;
        }

        // =====================================================================
        //  SQL①の実装
        // =====================================================================

        /// <summary>
        /// SQL①：予約・顧客・車両の主要テーブル群を腹持ちDBへMERGEする。
        /// 対象: TBSA001G/TBSA005G/TBSA015M/TBSA006M/TBSA014M/TBFY222M/
        ///       TBAZ000M/TBAZ001M/TBAZ015M/TBAZ017M/TBAZ018M/TBAZ020M/TBAZ082M/
        ///       TBTEC04G/TBTEC08G/TBTEC13G/TBTEC05G/TBTEC12G/
        ///       TBFJ001G・TBFJ002G（AZ17経由 および TC05経由）
        /// </summary>
        private void ExecuteSql1(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string sql = BuildSql1(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);
            string json = GetFuriwakeData(sql);
            var rows = ParseFuriwakeResult(json);

            string hanbaitenCd = this.DbContext.HanbaitenCd;

            foreach (var row in rows)
            {
                // ── 標準プレフィックスのテーブル（テーブル名＝プレフィックス）──
                MergeWithHanbaitenCd("TBSA001G", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBSA005G", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBSA015M", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBSA006M", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBSA014M", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBFY222M", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBAZ000M", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBAZ001M", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBAZ015M", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBAZ017M", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBAZ018M", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBAZ020M", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBAZ082M", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBTEC04G", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBTEC08G", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBTEC13G", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBTEC05G", row, hanbaitenCd);
                MergeWithHanbaitenCd("TBTEC12G", row, hanbaitenCd);

                // ── TBFJ001G（AZ17経由）: PK の MJ_FRAMEKAT/NO_FRAME を TBAZ017M から補完 ──
                {
                    var cols = ExtractColumnsForPrefix(row, "FJ1_AZ");
                    if (cols.Count > 0)
                    {
                        cols["CD_HANBAITEN"] = hanbaitenCd;
                        cols["CD_KAISYA"] = GetVal(row, "TBSA001G_CD_KAISYA");
                        cols["MJ_FRAMEKAT"] = GetVal(row, "TBAZ017M_MJ_FRAMEKAT");
                        cols["NO_FRAME"] = GetVal(row, "TBAZ017M_NO_FRAME");
                        MergeHaramochiTable("TBFJ001G", cols);
                    }
                }

                // ── TBFJ002G（AZ17経由）: PK の NO_SEIRI を FJ1_AZ_NO_SEIRI から補完 ──
                {
                    var cols = ExtractColumnsForPrefix(row, "FJ2_AZ");
                    if (cols.Count > 0)
                    {
                        cols["CD_HANBAITEN"] = hanbaitenCd;
                        cols["CD_KAISYA"] = GetVal(row, "TBSA001G_CD_KAISYA");
                        cols["NO_SEIRI"] = GetVal(row, "FJ1_AZ_NO_SEIRI");
                        MergeHaramochiTable("TBFJ002G", cols);
                    }
                }


                // ── TBFJ001G（TC05経由）: PK の MJ_FRAMEKAT/NO_FRAME を TBTEC05G から補完 ──
                {
                    var cols = ExtractColumnsForPrefix(row, "FJ1_TC");
                    if (cols.Count > 0)
                    {
                        cols["CD_HANBAITEN"] = hanbaitenCd;
                        cols["CD_KAISYA"] = GetVal(row, "TBSA001G_CD_KAISYA");
                        cols["MJ_FRAMEKAT"] = GetVal(row, "TBTEC05G_MJ_FRAMEKAT");
                        cols["NO_FRAME"] = GetVal(row, "TBTEC05G_NO_FRAME");
                        MergeHaramochiTable("TBFJ001G", cols);
                    }
                }

                // ── TBFJ002G（TC05経由）: PK の NO_SEIRI を FJ1_TC_NO_SEIRI から補完 ──
                {
                    var cols = ExtractColumnsForPrefix(row, "FJ2_TC");
                    if (cols.Count > 0)
                    {
                        cols["CD_HANBAITEN"] = hanbaitenCd;
                        cols["CD_KAISYA"] = GetVal(row, "TBSA001G_CD_KAISYA");
                        cols["NO_SEIRI"] = GetVal(row, "FJ1_TC_NO_SEIRI");
                        MergeHaramochiTable("TBFJ002G", cols);
                    }
                }

            }
        }

        /// <summary>
        /// SQL①クエリを構築する。
        /// 変更点（原本 SQL①.sql からの差分）:
        ///   - TBAZ086M の SELECT列・LEFT JOIN を除外（SQL⑦で別途取得）
        ///   - TBFY205M の SELECT列・LEFT JOIN を除外（SQL⑧で別途取得）
        /// </summary>
        private string BuildSql1(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string template = @"SELECT
    -- ■ TBSA001G（S）全列
    S.CD_KAISYA         AS TBSA001G_CD_KAISYA
    , S.CD_TENPO        AS TBSA001G_CD_TENPO
    , S.NO_YOYAKUID     AS TBSA001G_NO_YOYAKUID
    , S.NO_YOYKEDMX     AS TBSA001G_NO_YOYKEDMX
    , S.CD_OKYAKU       AS TBSA001G_CD_OKYAKU
    , S.CD_YOYAKUST     AS TBSA001G_CD_YOYAKUST
    , S.KB_CANCEL       AS TBSA001G_KB_CANCEL
    , S.KB_NOUSYA       AS TBSA001G_KB_NOUSYA
    , S.KB_SENSHA       AS TBSA001G_KB_SENSHA
    , S.KB_DAISYA       AS TBSA001G_KB_DAISYA
    , S.KB_HSYOURI      AS TBSA001G_KB_HSYOURI
    , S.KB_JCJYOUTA     AS TBSA001G_KB_JCJYOUTA
    , S.DT_NYUUKOYT     AS TBSA001G_DT_NYUUKOYT
    , S.DT_SYUKOYT      AS TBSA001G_DT_SYUKOYT
    , S.NO_SAGJUCYU     AS TBSA001G_NO_SAGJUCYU
    , S.NO_AIJUTYU      AS TBSA001G_NO_AIJUTYU
    , S.KB_YOYKHSMT     AS TBSA001G_KB_YOYKHSMT
    , S.NO_SENSHSEQ     AS TBSA001G_NO_SENSHSEQ
    , S.TM_ENJSENSH     AS TBSA001G_TM_ENJSENSH
    , S.CD_NORIKUSI     AS TBSA001G_CD_NORIKUSI
    , S.KB_NOSYASYU     AS TBSA001G_KB_NOSYASYU
    , S.CD_NOGYOTAI     AS TBSA001G_CD_NOGYOTAI
    , S.NO_NOSEIRI      AS TBSA001G_NO_NOSEIRI
    , S.MJ_ICHKKKJ      AS TBSA001G_MJ_ICHKKKJ
    , S.MJ_ICHKKKN      AS TBSA001G_MJ_ICHKKKN
    , S.NO_ICHKKTEL     AS TBSA001G_NO_ICHKKTEL
    , S.NO_ICHKKKET     AS TBSA001G_NO_ICHKKKET
    , S.MJ_ICHSHSYM     AS TBSA001G_MJ_ICHSHSYM
    , S.KB_IVTSBURA     AS TBSA001G_KB_IVTSBURA
    , S.MJ_YOYKMEMO     AS TBSA001G_MJ_YOYKMEMO
    , S.CD_KYUOKYAK     AS TBSA001G_CD_KYUOKYAK
    , S.DT_SAKUSEI      AS TBSA001G_DT_SAKUSEI
    , S.DT_KOSIN        AS TBSA001G_DT_KOSIN
    , S.CD_SKSISYA      AS TBSA001G_CD_SKSISYA
    , S.CD_KSNSYA       AS TBSA001G_CD_KSNSYA
    , S.CD_SKSIKINO     AS TBSA001G_CD_SKSIKINO
    , S.CD_KSNKINO      AS TBSA001G_CD_KSNKINO
    , S.MJ_SAKUJYO      AS TBSA001G_MJ_SAKUJYO

    -- ■ TBSA005G（SR）全列
    , SR.CD_KAISYA      AS TBSA005G_CD_KAISYA
    , SR.CD_TENPO       AS TBSA005G_CD_TENPO
    , SR.NO_YOYAKUID    AS TBSA005G_NO_YOYAKUID
    , SR.CD_YOYKMSAI    AS TBSA005G_CD_YOYKMSAI
    , SR.NO_MSAIEDMX    AS TBSA005G_NO_MSAIEDMX
    , SR.NO_SYOHIN      AS TBSA005G_NO_SYOHIN
    , SR.CD_TEITENSB    AS TBSA005G_CD_TEITENSB
    , SR.NO_STALL       AS TBSA005G_NO_STALL
    , SR.KB_DUO         AS TBSA005G_KB_DUO
    , SR.MJ_GYME        AS TBSA005G_MJ_GYME
    , SR.KB_KOUTEI      AS TBSA005G_KB_KOUTEI
    , SR.NO_SAGYJUN     AS TBSA005G_NO_SAGYJUN
    , SR.DT_SIYOST      AS TBSA005G_DT_SIYOST
    , SR.DT_SIYOED      AS TBSA005G_DT_SIYOED
    , SR.TM_SIYOTIME    AS TBSA005G_TM_SIYOTIME
    , SR.KB_NYUUKO      AS TBSA005G_KB_NYUUKO
    , SR.CD_JISEKIST    AS TBSA005G_CD_JISEKIST
    , SR.NO_GENJSEKI    AS TBSA005G_NO_GENJSEKI
    , SR.CD_RESTCROS    AS TBSA005G_CD_RESTCROS
    , SR.SU_SGYNINZ     AS TBSA005G_SU_SGYNINZ
    , SR.DT_NYUKJISK    AS TBSA005G_DT_NYUKJISK
    , SR.DT_SESNJISK    AS TBSA005G_DT_SESNJISK
    , SR.KB_YOYKHYJI    AS TBSA005G_KB_YOYKHYJI
    , SR.KB_SESNHYJI    AS TBSA005G_KB_SESNHYJI
    , SR.NO_WARIKMID    AS TBSA005G_NO_WARIKMID
    , SR.CD_WARIMSAI    AS TBSA005G_CD_WARIMSAI
    , SR.KB_IDOKAHI     AS TBSA005G_KB_IDOKAHI
    , SR.DT_SAKUSEI     AS TBSA005G_DT_SAKUSEI
    , SR.DT_KOSIN       AS TBSA005G_DT_KOSIN
    , SR.CD_SKSISYA     AS TBSA005G_CD_SKSISYA
    , SR.CD_KSNSYA      AS TBSA005G_CD_KSNSYA
    , SR.CD_SKSIKINO    AS TBSA005G_CD_SKSIKINO
    , SR.CD_KSNKINO     AS TBSA005G_CD_KSNKINO
    , SR.MJ_SAKUJYO     AS TBSA005G_MJ_SAKUJYO

    -- ■ TBSA015M（TSM）全列
    , TSM.CD_KAISYA     AS TBSA015M_CD_KAISYA
    , TSM.CD_TENPO      AS TBSA015M_CD_TENPO
    , TSM.NO_SYOHIN     AS TBSA015M_NO_SYOHIN
    , TSM.CD_SVKATEGR   AS TBSA015M_CD_SVKATEGR
    , TSM.SU_HYOJIJUN   AS TBSA015M_SU_HYOJIJUN
    , TSM.KJ_SYOHINM    AS TBSA015M_KJ_SYOHINM
    , TSM.TM_SVSYOYO    AS TBSA015M_TM_SVSYOYO
    , TSM.SU_SGYNINZ    AS TBSA015M_SU_SGYNINZ
    , TSM.CD_TEITENSB   AS TBSA015M_CD_TEITENSB
    , TSM.KB_DUO        AS TBSA015M_KB_DUO
    , TSM.KB_NYUUKO     AS TBSA015M_KB_NYUUKO
    , TSM.MJ_CHIPICON   AS TBSA015M_MJ_CHIPICON
    , TSM.MJ_CHIPDITI   AS TBSA015M_MJ_CHIPDITI
    , TSM.KB_AI21RNKE   AS TBSA015M_KB_AI21RNKE
    , TSM.DT_SAKUSEI    AS TBSA015M_DT_SAKUSEI
    , TSM.DT_KOSIN      AS TBSA015M_DT_KOSIN
    , TSM.CD_SKSISYA    AS TBSA015M_CD_SKSISYA
    , TSM.CD_KSNSYA     AS TBSA015M_CD_KSNSYA
    , TSM.CD_SKSIKINO   AS TBSA015M_CD_SKSIKINO
    , TSM.CD_KSNKINO    AS TBSA015M_CD_KSNKINO
    , TSM.MJ_SAKUJYO    AS TBSA015M_MJ_SAKUJYO

    -- ■ TBSA006M（TSA）全列
    , TSA.CD_KAISYA     AS TBSA006M_CD_KAISYA
    , TSA.CD_SVKATEGR   AS TBSA006M_CD_SVKATEGR
    , TSA.CD_TENPO      AS TBSA006M_CD_TENPO
    , TSA.MJ_KATEGRME   AS TBSA006M_MJ_KATEGRME
    , TSA.MJ_TENTOU     AS TBSA006M_MJ_TENTOU
    , TSA.MJ_TENGAI     AS TBSA006M_MJ_TENGAI
    , TSA.MJ_MATI       AS TBSA006M_MJ_MATI
    , TSA.MJ_AZUKARI    AS TBSA006M_MJ_AZUKARI
    , TSA.MJ_HIKITORI   AS TBSA006M_MJ_HIKITORI
    , TSA.MJ_HIKINO     AS TBSA006M_MJ_HIKINO
    , TSA.MJ_NOSYA      AS TBSA006M_MJ_NOSYA
    , TSA.MJ_YOYKRNKE   AS TBSA006M_MJ_YOYKRNKE
    , TSA.MJ_SENSHUMU   AS TBSA006M_MJ_SENSHUMU
    , TSA.SU_HYOJIJUN   AS TBSA006M_SU_HYOJIJUN
    , TSA.CD_MOTOKTGR   AS TBSA006M_CD_MOTOKTGR
    , TSA.KB_KENGNTOU   AS TBSA006M_KB_KENGNTOU
    , TSA.DT_SAKUSEI    AS TBSA006M_DT_SAKUSEI
    , TSA.DT_KOSIN      AS TBSA006M_DT_KOSIN
    , TSA.CD_SKSISYA    AS TBSA006M_CD_SKSISYA
    , TSA.CD_KSNSYA     AS TBSA006M_CD_KSNSYA
    , TSA.CD_SKSIKINO   AS TBSA006M_CD_SKSIKINO
    , TSA.CD_KSNKINO    AS TBSA006M_CD_KSNKINO
    , TSA.MJ_SAKUJYO    AS TBSA006M_MJ_SAKUJYO

    -- ■ TBSA014M（TSA14）全列
    , TSA14.CD_KAISYA   AS TBSA014M_CD_KAISYA
    , TSA14.CD_TEITENSB AS TBSA014M_CD_TEITENSB
    , TSA14.KB_DUO      AS TBSA014M_KB_DUO
    , TSA14.CD_SVKATEGR AS TBSA014M_CD_SVKATEGR
    , TSA14.SU_HYOJIJUN AS TBSA014M_SU_HYOJIJUN
    , TSA14.KB_NYUUKO   AS TBSA014M_KB_NYUUKO
    , TSA14.MJ_CHIPICON AS TBSA014M_MJ_CHIPICON
    , TSA14.MJ_CHIPDITI AS TBSA014M_MJ_CHIPDITI
    , TSA14.TM_SVSYOYO  AS TBSA014M_TM_SVSYOYO
    , TSA14.SU_SGYNINZ  AS TBSA014M_SU_SGYNINZ
    , TSA14.DT_SAKUSEI  AS TBSA014M_DT_SAKUSEI
    , TSA14.DT_KOSIN    AS TBSA014M_DT_KOSIN
    , TSA14.CD_SKSISYA  AS TBSA014M_CD_SKSISYA
    , TSA14.CD_KSNSYA   AS TBSA014M_CD_KSNSYA
    , TSA14.CD_SKSIKINO AS TBSA014M_CD_SKSIKINO
    , TSA14.CD_KSNKINO  AS TBSA014M_CD_KSNKINO
    , TSA14.MJ_SAKUJYO  AS TBSA014M_MJ_SAKUJYO

    -- ■ TBFY222M（TFY）全列
    , TFY.CD_KAISYA     AS TBFY222M_CD_KAISYA
    , TFY.CD_TEITENSB   AS TBFY222M_CD_TEITENSB
    , TFY.KB_DUO        AS TBFY222M_KB_DUO
    , TFY.KJ_SEIBIMEI   AS TBFY222M_KJ_SEIBIMEI
    , TFY.KB_GIJYUTUS   AS TBFY222M_KB_GIJYUTUS
    , TFY.KB_BUDAISET   AS TBFY222M_KB_BUDAISET
    , TFY.KI_SETGIJYU   AS TBFY222M_KI_SETGIJYU
    , TFY.KI_SETBUHIN   AS TBFY222M_KI_SETBUHIN
    , TFY.NU_GINEBIKI   AS TBFY222M_NU_GINEBIKI
    , TFY.NU_BUNEBIKI   AS TBFY222M_NU_BUNEBIKI
    , TFY.KI_ZEKMSETG   AS TBFY222M_KI_ZEKMSETG
    , TFY.KI_ZEKMSETB   AS TBFY222M_KI_ZEKMSETB
    , TFY.DD_SAISINUP   AS TBFY222M_DD_SAISINUP

    -- ■ TBAZ000M（AZ0）全列
    , AZ0.CD_KAISYA     AS TBAZ000M_CD_KAISYA
    , AZ0.CD_OKYAKU     AS TBAZ000M_CD_OKYAKU
    , AZ0.CD_SETAI      AS TBAZ000M_CD_SETAI
    , AZ0.KN_ASYUKUME   AS TBAZ000M_KN_ASYUKUME
    , AZ0.NO_KEYTEL2    AS TBAZ000M_NO_KEYTEL2
    , AZ0.NO_KEYTEL1    AS TBAZ000M_NO_KEYTEL1
    , AZ0.KN_OKYAKUSE   AS TBAZ000M_KN_OKYAKUSE
    , AZ0.KN_OKYAKUME   AS TBAZ000M_KN_OKYAKUME
    , AZ0.KJ_OKYAKUM1   AS TBAZ000M_KJ_OKYAKUM1
    , AZ0.KJ_OKYAKUM2   AS TBAZ000M_KJ_OKYAKUM2
    , AZ0.MJ_TANSYUKU   AS TBAZ000M_MJ_TANSYUKU
    , AZ0.CD_JTODOFUK   AS TBAZ000M_CD_JTODOFUK
    , AZ0.CD_JSIKUGUN   AS TBAZ000M_CD_JSIKUGUN
    , AZ0.CD_JTYOUSNA   AS TBAZ000M_CD_JTYOUSNA
    , AZ0.CD_JKOAZA     AS TBAZ000M_CD_JKOAZA
    , AZ0.CD_JEDABAN    AS TBAZ000M_CD_JEDABAN
    , AZ0.NO_POST       AS TBAZ000M_NO_POST
    , AZ0.KJ_JUSYOKJ1   AS TBAZ000M_KJ_JUSYOKJ1
    , AZ0.KJ_JUSYOKJ2   AS TBAZ000M_KJ_JUSYOKJ2
    , AZ0.KJ_JUSYOKJ3   AS TBAZ000M_KJ_JUSYOKJ3
    , AZ0.NO_TEL        AS TBAZ000M_NO_TEL
    , AZ0.CD_NAYOSESA   AS TBAZ000M_CD_NAYOSESA
    , AZ0.DD_MASENCYO   AS TBAZ000M_DD_MASENCYO
    , AZ0.KB_KYAMASYO   AS TBAZ000M_KB_KYAMASYO
    , AZ0.KB_KYAMRIYU   AS TBAZ000M_KB_KYAMRIYU
    , AZ0.KB_KYASOBET   AS TBAZ000M_KB_KYASOBET
    , AZ0.MJ_KYAKMEMF   AS TBAZ000M_MJ_KYAKMEMF
    , AZ0.MJ_KYAKMEM2   AS TBAZ000M_MJ_KYAKMEM2
    , AZ0.KB_KYAMLIST   AS TBAZ000M_KB_KYAMLIST
    , AZ0.DT_JOHOSAKU   AS TBAZ000M_DT_JOHOSAKU
    , AZ0.CD_JOHOSAKU   AS TBAZ000M_CD_JOHOSAKU
    , AZ0.CD_KOSINKAI   AS TBAZ000M_CD_KOSINKAI
    , AZ0.CD_KOSINSYA   AS TBAZ000M_CD_KOSINSYA
    , AZ0.DT_KOSIN      AS TBAZ000M_DT_KOSIN

    -- ■ TBAZ001M（AZ1）全列
    , AZ1.CD_KAISYA     AS TBAZ001M_CD_KAISYA
    , AZ1.CD_OKYAKU     AS TBAZ001M_CD_OKYAKU
    , AZ1.KB_SEIBETU    AS TBAZ001M_KB_SEIBETU
    , AZ1.NO_HOYUDAIS   AS TBAZ001M_NO_HOYUDAIS
    , AZ1.CD_GYOUSYU    AS TBAZ001M_CD_GYOUSYU
    , AZ1.CD_OGUTIGRP   AS TBAZ001M_CD_OGUTIGRP
    , AZ1.CD_OGUTIKAI   AS TBAZ001M_CD_OGUTIKAI
    , AZ1.CD_OGUTITEN   AS TBAZ001M_CD_OGUTITEN
    , AZ1.NO_KEITAI     AS TBAZ001M_NO_KEITAI
    , AZ1.NO_FAX        AS TBAZ001M_NO_FAX
    , AZ1.MJ_EMAIL      AS TBAZ001M_MJ_EMAIL
    , AZ1.DD_SEINEN     AS TBAZ001M_DD_SEINEN
    , AZ1.DD_TANJYTUK   AS TBAZ001M_DD_TANJYTUK
    , AZ1.CD_SYOKUGYO   AS TBAZ001M_CD_SYOKUGYO
    , AZ1.KI_YOSINWAK   AS TBAZ001M_KI_YOSINWAK
    , AZ1.KB_KOTEIKYA   AS TBAZ001M_KB_KOTEIKYA
    , AZ1.DD_KYASAISI   AS TBAZ001M_DD_KYASAISI
    , AZ1.NO_TEL2       AS TBAZ001M_NO_TEL2
    , AZ1.DT_KOSIN      AS TBAZ001M_DT_KOSIN
    , AZ1.NO_GAZOO      AS TBAZ001M_NO_GAZOO
    , AZ1.CD_KYASAISI   AS TBAZ001M_CD_KYASAISI
    , AZ1.MJ_TAHEMAIL   AS TBAZ001M_MJ_TAHEMAIL
    , AZ1.KB_RKYAKU     AS TBAZ001M_KB_RKYAKU
    , AZ1.CD_RTEN       AS TBAZ001M_CD_RTEN
    , AZ1.CD_RTENKYAK   AS TBAZ001M_CD_RTENKYAK
    , AZ1.KB_KYJISHAN   AS TBAZ001M_KB_KYJISHAN

    -- ■ TBAZ015M（AZ15）全列
    , AZ15.CD_KAISYA    AS TBAZ015M_CD_KAISYA
    , AZ15.CD_OKYAKU    AS TBAZ015M_CD_OKYAKU
    , AZ15.CD_SIRIAIKY  AS TBAZ015M_CD_SIRIAIKY
    , AZ15.CD_KYAKANKE  AS TBAZ015M_CD_KYAKANKE
    , AZ15.CD_SIRIAISY  AS TBAZ015M_CD_SIRIAISY
    , AZ15.CD_SYAINKAN  AS TBAZ015M_CD_SYAINKAN
    , AZ15.MJ_KYAMEMO1  AS TBAZ015M_MJ_KYAMEMO1
    , AZ15.MJ_KYAMEMO2  AS TBAZ015M_MJ_KYAMEMO2
    , AZ15.CD_SYUMI1    AS TBAZ015M_CD_SYUMI1
    , AZ15.CD_SYUMI2    AS TBAZ015M_CD_SYUMI2
    , AZ15.KB_KYAYOBI1  AS TBAZ015M_KB_KYAYOBI1
    , AZ15.KB_KYAYOBI2  AS TBAZ015M_KB_KYAYOBI2
    , AZ15.KB_KYAYOBI3  AS TBAZ015M_KB_KYAYOBI3
    , AZ15.KB_KYAYOBI4  AS TBAZ015M_KB_KYAYOBI4
    , AZ15.KB_KYAYOBI5  AS TBAZ015M_KB_KYAYOBI5
    , AZ15.KB_KYAYOBI6  AS TBAZ015M_KB_KYAYOBI6
    , AZ15.KB_KYAYOBI7  AS TBAZ015M_KB_KYAYOBI7
    , AZ15.KB_KYAYOBI8  AS TBAZ015M_KB_KYAYOBI8
    , AZ15.KB_KYAYOBI9  AS TBAZ015M_KB_KYAYOBI9
    , AZ15.KB_KYAYOB10  AS TBAZ015M_KB_KYAYOB10
    , AZ15.DD_JAFMANRY  AS TBAZ015M_DD_JAFMANRY
    , AZ15.DD_MENKYOKO  AS TBAZ015M_DD_MENKYOKO
    , AZ15.DD_KEKKON    AS TBAZ015M_DD_KEKKON
    , AZ15.DD_KYAYOBI1  AS TBAZ015M_DD_KYAYOBI1
    , AZ15.DD_KYAYOBI2  AS TBAZ015M_DD_KYAYOBI2
    , AZ15.DD_KYAYOBI3  AS TBAZ015M_DD_KYAYOBI3
    , AZ15.DD_KYAYOBI4  AS TBAZ015M_DD_KYAYOBI4
    , AZ15.DD_KYAYOBI5  AS TBAZ015M_DD_KYAYOBI5
    , AZ15.KB_FREEST1   AS TBAZ015M_KB_FREEST1
    , AZ15.KB_FREEST2   AS TBAZ015M_KB_FREEST2
    , AZ15.KB_FREEST3   AS TBAZ015M_KB_FREEST3
    , AZ15.KB_FREEST4   AS TBAZ015M_KB_FREEST4
    , AZ15.KB_FREEST5   AS TBAZ015M_KB_FREEST5
    , AZ15.SU_SYKAISAK  AS TBAZ015M_SU_SYKAISAK
    , AZ15.DT_KOSIN     AS TBAZ015M_DT_KOSIN

    -- ■ TBAZ017M（AZ17）全列
    , AZ17.CD_KAISYA    AS TBAZ017M_CD_KAISYA
    , AZ17.CD_OKYAKU    AS TBAZ017M_CD_OKYAKU
    , AZ17.CD_NORIKUSI  AS TBAZ017M_CD_NORIKUSI
    , AZ17.KB_NOSYASYU  AS TBAZ017M_KB_NOSYASYU
    , AZ17.CD_NOGYOTAI  AS TBAZ017M_CD_NOGYOTAI
    , AZ17.NO_NOSEIRI   AS TBAZ017M_NO_NOSEIRI
    , AZ17.KB_KEI       AS TBAZ017M_KB_KEI
    , AZ17.KB_SYASYU    AS TBAZ017M_KB_SYASYU
    , AZ17.CD_MAKER     AS TBAZ017M_CD_MAKER
    , AZ17.MJ_HAIGASU   AS TBAZ017M_MJ_HAIGASU
    , AZ17.MJ_KATASIKI  AS TBAZ017M_MJ_KATASIKI
    , AZ17.MJ_DUOSEIKI  AS TBAZ017M_MJ_DUOSEIKI
    , AZ17.MJ_ENGINKAT  AS TBAZ017M_MJ_ENGINKAT
    , AZ17.NO_KATARUIB  AS TBAZ017M_NO_KATARUIB
    , AZ17.CD_21SYAMEI  AS TBAZ017M_CD_21SYAMEI
    , AZ17.MJ_SYAMEI    AS TBAZ017M_MJ_SYAMEI
    , AZ17.CD_COLOR     AS TBAZ017M_CD_COLOR
    , AZ17.CD_TRIM      AS TBAZ017M_CD_TRIM
    , AZ17.KB_SINCYU    AS TBAZ017M_KB_SINCYU
    , AZ17.KB_GYOCYOK   AS TBAZ017M_KB_GYOCYOK
    , AZ17.KB_JYOUTORA  AS TBAZ017M_KB_JYOUTORA
    , AZ17.KB_YOTO      AS TBAZ017M_KB_YOTO
    , AZ17.KB_OEM       AS TBAZ017M_KB_OEM
    , AZ17.KB_JURYO     AS TBAZ017M_KB_JURYO
    , AZ17.DD_SEISANTU  AS TBAZ017M_DD_SEISANTU
    , AZ17.DD_SYODOTOR  AS TBAZ017M_DD_SYODOTOR
    , AZ17.DD_SYKNMANR  AS TBAZ017M_DD_SYKNMANR
    , AZ17.DD_SYKNTUKI  AS TBAZ017M_DD_SYKNTUKI
    , AZ17.NO_SYKNKIKA  AS TBAZ017M_NO_SYKNKIKA
    , AZ17.MJ_FRAMEKAT  AS TBAZ017M_MJ_FRAMEKAT
    , AZ17.NO_FRAME     AS TBAZ017M_NO_FRAME
    , AZ17.NO_DUOSYADA  AS TBAZ017M_NO_DUOSYADA
    , AZ17.KB_TOKUSO    AS TBAZ017M_KB_TOKUSO
    , AZ17.KB_TEITEN    AS TBAZ017M_KB_TEITEN
    , AZ17.KB_NENRYO    AS TBAZ017M_KB_NENRYO
    , AZ17.KB_MISSION   AS TBAZ017M_KB_MISSION
    , AZ17.NO_SYAKEY    AS TBAZ017M_NO_SYAKEY
    , AZ17.KB_MNTKEIYA  AS TBAZ017M_KB_MNTKEIYA
    , AZ17.NO_EDABAN    AS TBAZ017M_NO_EDABAN
    , AZ17.NU_SOTEZERT  AS TBAZ017M_NU_SOTEZERT
    , AZ17.DD_MNTKIJUN  AS TBAZ017M_DD_MNTKIJUN
    , AZ17.KB_LEASEKT   AS TBAZ017M_KB_LEASEKT
    , AZ17.KB_MNTLSKEI  AS TBAZ017M_KB_MNTLSKEI
    , AZ17.KB_JISYASAK  AS TBAZ017M_KB_JISYASAK
    , AZ17.KB_JISYAMOT  AS TBAZ017M_KB_JISYAMOT
    , AZ17.NO_HOSYOKM   AS TBAZ017M_NO_HOSYOKM
    , AZ17.CD_KANRIKAI  AS TBAZ017M_CD_KANRIKAI
    , AZ17.DD_MASENCYO  AS TBAZ017M_DD_MASENCYO
    , AZ17.KB_SYAMASSY  AS TBAZ017M_KB_SYAMASSY
    , AZ17.KB_SYAMASYO  AS TBAZ017M_KB_SYAMASYO
    , AZ17.KB_SYAMLIST  AS TBAZ017M_KB_SYAMLIST
    , AZ17.CD_KYUOKYAK  AS TBAZ017M_CD_KYUOKYAK
    , AZ17.DT_JOHOSAKU  AS TBAZ017M_DT_JOHOSAKU
    , AZ17.CD_JOHOSAKU  AS TBAZ017M_CD_JOHOSAKU
    , AZ17.CD_KOSINSYA  AS TBAZ017M_CD_KOSINSYA
    , AZ17.DT_KOSIN     AS TBAZ017M_DT_KOSIN
    , AZ17.CD_SYASYU    AS TBAZ017M_CD_SYASYU
    , AZ17.CD_SIYO1     AS TBAZ017M_CD_SIYO1
    , AZ17.CD_SIYO2     AS TBAZ017M_CD_SIYO2
    , AZ17.CD_SIYO3     AS TBAZ017M_CD_SIYO3
    , AZ17.CD_SIYO4     AS TBAZ017M_CD_SIYO4
    , AZ17.CD_SIYO5     AS TBAZ017M_CD_SIYO5
    , AZ17.CD_SIYO6     AS TBAZ017M_CD_SIYO6
    , AZ17.CD_SIYO7     AS TBAZ017M_CD_SIYO7
    , AZ17.CD_SIYO8     AS TBAZ017M_CD_SIYO8
    , AZ17.CD_SIYO9     AS TBAZ017M_CD_SIYO9
    , AZ17.CD_SIYO10    AS TBAZ017M_CD_SIYO10
    , AZ17.NO_SYOSYKNK  AS TBAZ017M_NO_SYOSYKNK

    -- ■ TBAZ018M（AZ18）全列
    , AZ18.CD_KAISYA    AS TBAZ018M_CD_KAISYA
    , AZ18.CD_OKYAKU    AS TBAZ018M_CD_OKYAKU
    , AZ18.CD_NORIKUSI  AS TBAZ018M_CD_NORIKUSI
    , AZ18.KB_NOSYASYU  AS TBAZ018M_KB_NOSYASYU
    , AZ18.CD_NOGYOTAI  AS TBAZ018M_CD_NOGYOTAI
    , AZ18.NO_NOSEIRI   AS TBAZ018M_NO_NOSEIRI
    , AZ18.KJ_MEIGIME1  AS TBAZ018M_KJ_MEIGIME1
    , AZ18.KJ_MEIGIME2  AS TBAZ018M_KJ_MEIGIME2
    , AZ18.CD_MEIGIJU1  AS TBAZ018M_CD_MEIGIJU1
    , AZ18.CD_MEIGIJU2  AS TBAZ018M_CD_MEIGIJU2
    , AZ18.CD_MEIGIJU3  AS TBAZ018M_CD_MEIGIJU3
    , AZ18.CD_MEIGIJU4  AS TBAZ018M_CD_MEIGIJU4
    , AZ18.NO_MEIGIPOS  AS TBAZ018M_NO_MEIGIPOS
    , AZ18.KJ_MEIGIJU1  AS TBAZ018M_KJ_MEIGIJU1
    , AZ18.KJ_MEIGIJU2  AS TBAZ018M_KJ_MEIGIJU2
    , AZ18.KJ_MEIGIJU3  AS TBAZ018M_KJ_MEIGIJU3
    , AZ18.CD_SYOYUSYA  AS TBAZ018M_CD_SYOYUSYA
    , AZ18.CD_KAINUSI   AS TBAZ018M_CD_KAINUSI
    , AZ18.MJ_SIYOSYA   AS TBAZ018M_MJ_SIYOSYA
    , AZ18.NO_CYUMON    AS TBAZ018M_NO_CYUMON
    , AZ18.CD_HANKAISY  AS TBAZ018M_CD_HANKAISY
    , AZ18.CD_HANTENPO  AS TBAZ018M_CD_HANTENPO
    , AZ18.CD_HANSTAFF  AS TBAZ018M_CD_HANSTAFF
    , AZ18.KB_CYUHOSYO  AS TBAZ018M_KB_CYUHOSYO
    , AZ18.NO_CYUHOSYO  AS TBAZ018M_NO_CYUHOSYO
    , AZ18.DD_CYUHOSYO  AS TBAZ018M_DD_CYUHOSYO
    , AZ18.DD_CYUTOROK  AS TBAZ018M_DD_CYUTOROK
    , AZ18.KB_TATENIRA  AS TBAZ018M_KB_TATENIRA
    , AZ18.KB_SYADM     AS TBAZ018M_KB_SYADM
    , AZ18.KB_SYALIST   AS TBAZ018M_KB_SYALIST
    , AZ18.KB_SYATEL    AS TBAZ018M_KB_SYATEL
    , AZ18.KB_SYAEMAIL  AS TBAZ018M_KB_SYAEMAIL
    , AZ18.MJ_SYASRIYU  AS TBAZ018M_MJ_SYASRIYU
    , AZ18.KB_KAPKANSA  AS TBAZ018M_KB_KAPKANSA
    , AZ18.DD_KANSAIYO  AS TBAZ018M_DD_KANSAIYO
    , AZ18.KB_SJOKYO    AS TBAZ018M_KB_SJOKYO
    , AZ18.DD_KANSAI    AS TBAZ018M_DD_KANSAI
    , AZ18.DD_SYASAISI  AS TBAZ018M_DD_SYASAISI
    , AZ18.DT_KOSIN     AS TBAZ018M_DT_KOSIN
    , AZ18.KJ_KAINUSI   AS TBAZ018M_KJ_KAINUSI
    , AZ18.CD_MEIGIJU5  AS TBAZ018M_CD_MEIGIJU5
    , AZ18.DD_SAISINNK  AS TBAZ018M_DD_SAISINNK
    , AZ18.NU_SAISINKM  AS TBAZ018M_NU_SAISINKM
    , AZ18.CD_HOKGAISY  AS TBAZ018M_CD_HOKGAISY
    , AZ18.NO_SYOUKEN   AS TBAZ018M_NO_SYOUKEN
    , AZ18.NO_EDABAN    AS TBAZ018M_NO_EDABAN
    , AZ18.DD_HOKMANKI  AS TBAZ018M_DD_HOKMANKI
    , AZ18.KB_HUHO      AS TBAZ018M_KB_HUHO
    , AZ18.NO_CYUHONO   AS TBAZ018M_NO_CYUHONO
    , AZ18.DD_NOUSYA    AS TBAZ018M_DD_NOUSYA
    , AZ18.CD_SYASAISI  AS TBAZ018M_CD_SYASAISI
    , AZ18.KB_SYAKOTEI  AS TBAZ018M_KB_SYAKOTEI
    , AZ18.NU_TIREZMFL  AS TBAZ018M_NU_TIREZMFL
    , AZ18.NU_TIREZMFR  AS TBAZ018M_NU_TIREZMFR
    , AZ18.NU_TIREZMRL  AS TBAZ018M_NU_TIREZMRL
    , AZ18.NU_TIREZMRR  AS TBAZ018M_NU_TIREZMRR
    , AZ18.NU_TIREZMSP  AS TBAZ018M_NU_TIREZMSP
    , AZ18.NU_BRAKZAFL  AS TBAZ018M_NU_BRAKZAFL
    , AZ18.NU_BRAKZAFR  AS TBAZ018M_NU_BRAKZAFR
    , AZ18.NU_BRAKZARL  AS TBAZ018M_NU_BRAKZARL
    , AZ18.NU_BRAKZARR  AS TBAZ018M_NU_BRAKZARR
    , AZ18.CD_IKANMHAN  AS TBAZ018M_CD_IKANMHAN
    , AZ18.CD_IKANSHAN  AS TBAZ018M_CD_IKANSHAN
    , AZ18.CD_IKANSTEN  AS TBAZ018M_CD_IKANSTEN
    , AZ18.DD_IKAN      AS TBAZ018M_DD_IKAN
    , AZ18.CD_IKANSYRY  AS TBAZ018M_CD_IKANSYRY
    , AZ18.KB_IKANMUTE  AS TBAZ018M_KB_IKANMUTE
    , AZ18.KB_SYRYSKBT  AS TBAZ018M_KB_SYRYSKBT
    , AZ18.DD_TIRENYU   AS TBAZ018M_DD_TIRENYU
    , AZ18.NU_WINTIRFL  AS TBAZ018M_NU_WINTIRFL
    , AZ18.NU_WINTIRFR  AS TBAZ018M_NU_WINTIRFR
    , AZ18.NU_WINTIRRL  AS TBAZ018M_NU_WINTIRRL
    , AZ18.NU_WINTIRRR  AS TBAZ018M_NU_WINTIRRR
    , AZ18.DD_WINTIRNY  AS TBAZ018M_DD_WINTIRNY
    , AZ18.DD_BRAKZANY  AS TBAZ018M_DD_BRAKZANY
    , AZ18.KB_8NO       AS TBAZ018M_KB_8NO
    , AZ18.KB_TBFUTAUM  AS TBAZ018M_KB_TBFUTAUM
    , AZ18.DD_TVHVHOSY  AS TBAZ018M_DD_TVHVHOSY
    , AZ18.CD_UMISYRID  AS TBAZ018M_CD_UMISYRID
    , AZ18.CD_RTEN      AS TBAZ018M_CD_RTEN
    , AZ18.KB_RTENSYAR  AS TBAZ018M_KB_RTENSYAR
    , AZ18.CD_RSYRTOID  AS TBAZ018M_CD_RSYRTOID
    , AZ18.MJ_FMSEND    AS TBAZ018M_MJ_FMSEND
    , AZ18.CD_OLDFMS    AS TBAZ018M_CD_OLDFMS
    , AZ18.KB_SINITKYK  AS TBAZ018M_KB_SINITKYK
    , AZ18.KB_KINTO     AS TBAZ018M_KB_KINTO

    -- ■ TBAZ020M（AZ20）全列
    , AZ20.CD_KAISYA    AS TBAZ020M_CD_KAISYA
    , AZ20.CD_OKYAKU    AS TBAZ020M_CD_OKYAKU
    , AZ20.CD_NORIKUSI  AS TBAZ020M_CD_NORIKUSI
    , AZ20.KB_NOSYASYU  AS TBAZ020M_KB_NOSYASYU
    , AZ20.CD_NOGYOTAI  AS TBAZ020M_CD_NOGYOTAI
    , AZ20.NO_NOSEIRI   AS TBAZ020M_NO_NOSEIRI
    , AZ20.MJ_SYAMEMO1  AS TBAZ020M_MJ_SYAMEMO1
    , AZ20.MJ_SYAMEMO2  AS TBAZ020M_MJ_SYAMEMO2
    , AZ20.KB_SYAYOBI1  AS TBAZ020M_KB_SYAYOBI1
    , AZ20.KB_SYAYOBI2  AS TBAZ020M_KB_SYAYOBI2
    , AZ20.KB_SYAYOBI3  AS TBAZ020M_KB_SYAYOBI3
    , AZ20.KB_SYAYOBI4  AS TBAZ020M_KB_SYAYOBI4
    , AZ20.KB_SYAYOBI5  AS TBAZ020M_KB_SYAYOBI5
    , AZ20.KB_SYAYOBI6  AS TBAZ020M_KB_SYAYOBI6
    , AZ20.KB_SYAYOBI7  AS TBAZ020M_KB_SYAYOBI7
    , AZ20.KB_SYAYOBI8  AS TBAZ020M_KB_SYAYOBI8
    , AZ20.KB_SYAYOBI9  AS TBAZ020M_KB_SYAYOBI9
    , AZ20.KB_SYAYOB10  AS TBAZ020M_KB_SYAYOB10
    , AZ20.DT_KOSIN     AS TBAZ020M_DT_KOSIN
    , AZ20.KB_FREEST1   AS TBAZ020M_KB_FREEST1
    , AZ20.KB_FREEST2   AS TBAZ020M_KB_FREEST2
    , AZ20.KB_FREEST3   AS TBAZ020M_KB_FREEST3
    , AZ20.KB_FREEST4   AS TBAZ020M_KB_FREEST4
    , AZ20.KB_FREEST5   AS TBAZ020M_KB_FREEST5
    , AZ20.KB_FREEST6   AS TBAZ020M_KB_FREEST6
    , AZ20.KB_FREEST7   AS TBAZ020M_KB_FREEST7
    , AZ20.KB_FREEST8   AS TBAZ020M_KB_FREEST8
    , AZ20.KB_FREEST9   AS TBAZ020M_KB_FREEST9
    , AZ20.KB_FREEST10  AS TBAZ020M_KB_FREEST10

    -- ■ TBAZ082M（AZ82）全列
    , AZ82.CD_KAISYA    AS TBAZ082M_CD_KAISYA
    , AZ82.CD_OKYAKU    AS TBAZ082M_CD_OKYAKU
    , AZ82.CD_NORIKUSI  AS TBAZ082M_CD_NORIKUSI
    , AZ82.KB_NOSYASYU  AS TBAZ082M_KB_NOSYASYU
    , AZ82.CD_NOGYOTAI  AS TBAZ082M_CD_NOGYOTAI
    , AZ82.NO_NOSEIRI   AS TBAZ082M_NO_NOSEIRI
    , AZ82.MJ_SIYOSYA   AS TBAZ082M_MJ_SIYOSYA
    , AZ82.KN_SIYOSYA   AS TBAZ082M_KN_SIYOSYA
    , AZ82.KJ_SIYOSYJU  AS TBAZ082M_KJ_SIYOSYJU
    , AZ82.MJ_IRAISYA   AS TBAZ082M_MJ_IRAISYA
    , AZ82.KJ_IRAISYJU  AS TBAZ082M_KJ_IRAISYJU
    , AZ82.NO_SYADAIBA  AS TBAZ082M_NO_SYADAIBA
    , AZ82.KB_JIKAJIGY  AS TBAZ082M_KB_JIKAJIGY
    , AZ82.MJ_SYODOTOG  AS TBAZ082M_MJ_SYODOTOG
    , AZ82.SU_SYODOTOR  AS TBAZ082M_SU_SYODOTOR
    , AZ82.DD_TOUROKU   AS TBAZ082M_DD_TOUROKU
    , AZ82.KB_NITEIRUM  AS TBAZ082M_KB_NITEIRUM
    , AZ82.MJ_TENKNPAT  AS TBAZ082M_MJ_TENKNPAT
    , AZ82.DD_SYKNMANR  AS TBAZ082M_DD_SYKNMANR
    , AZ82.MJ_SYOYUSYA  AS TBAZ082M_MJ_SYOYUSYA
    , AZ82.KJ_SYOYUSJU  AS TBAZ082M_KJ_SYOYUSJU
    , AZ82.NO_SITERUIB  AS TBAZ082M_NO_SITERUIB
    , AZ82.MJ_KANKATA   AS TBAZ082M_MJ_KANKATA
    , AZ82.MJ_KIHONKAT  AS TBAZ082M_MJ_KIHONKAT
    , AZ82.NO_GENDKATA  AS TBAZ082M_NO_GENDKATA
    , AZ82.CD_SYAMEI    AS TBAZ082M_CD_SYAMEI
    , AZ82.KJ_SYAMEI    AS TBAZ082M_KJ_SYAMEI
    , AZ82.MJ_JIDOSYBT  AS TBAZ082M_MJ_JIDOSYBT
    , AZ82.KB_KANYOTO   AS TBAZ082M_KB_KANYOTO
    , AZ82.KJ_JIDOSYOT  AS TBAZ082M_KJ_JIDOSYOT
    , AZ82.MJ_SYNENRYO  AS TBAZ082M_MJ_SYNENRYO
    , AZ82.KJ_NENRYSYU  AS TBAZ082M_KJ_NENRYSYU
    , AZ82.MJ_SYAKEIJO  AS TBAZ082M_MJ_SYAKEIJO
    , AZ82.KJ_SYAKEIJY  AS TBAZ082M_KJ_SYAKEIJY
    , AZ82.NU_JOSYA1    AS TBAZ082M_NU_JOSYA1
    , AZ82.NU_JOSYA2    AS TBAZ082M_NU_JOSYA2
    , AZ82.NU_JOSYA3    AS TBAZ082M_NU_JOSYA3
    , AZ82.NU_JOSYA4    AS TBAZ082M_NU_JOSYA4
    , AZ82.SU_MAXSEK1   AS TBAZ082M_SU_MAXSEK1
    , AZ82.SU_MAXSEK2   AS TBAZ082M_SU_MAXSEK2
    , AZ82.SU_SYASJR1   AS TBAZ082M_SU_SYASJR1
    , AZ82.SU_SYASJR2   AS TBAZ082M_SU_SYASJR2
    , AZ82.SU_SYAJURYO  AS TBAZ082M_SU_SYAJURYO
    , AZ82.MJ_ZZJIKU    AS TBAZ082M_MJ_ZZJIKU
    , AZ82.MJ_ZGJIKU    AS TBAZ082M_MJ_ZGJIKU
    , AZ82.MJ_GZJIKU    AS TBAZ082M_MJ_GZJIKU
    , AZ82.MJ_GGJIKU    AS TBAZ082M_MJ_GGJIKU
    , AZ82.NU_ZENTYO    AS TBAZ082M_NU_ZENTYO
    , AZ82.NU_ZENHABA   AS TBAZ082M_NU_ZENHABA
    , AZ82.NU_ZENKO     AS TBAZ082M_NU_ZENKO
    , AZ82.MJ_SOHAIKI   AS TBAZ082M_MJ_SOHAIKI
    , AZ82.KB_HAIKITNI  AS TBAZ082M_KB_HAIKITNI
    , AZ82.KB_NOXPMKIS  AS TBAZ082M_KB_NOXPMKIS
    , AZ82.DD_NOXPMKIG  AS TBAZ082M_DD_NOXPMKIG
    , AZ82.MJ_KAIZOFLG  AS TBAZ082M_MJ_KAIZOFLG
    , AZ82.KB_OPASININ  AS TBAZ082M_KB_OPASININ
    , AZ82.DT_KOSIN     AS TBAZ082M_DT_KOSIN

    -- ■ TBTEC04G（TC04）全列
    , TC04.CD_KAISYA    AS TBTEC04G_CD_KAISYA
    , TC04.CD_OKYAKU    AS TBTEC04G_CD_OKYAKU
    , TC04.KB_JITASYA   AS TBTEC04G_KB_JITASYA
    , TC04.KN_ASYUKUME  AS TBTEC04G_KN_ASYUKUME
    , TC04.NO_KEYTEL2   AS TBTEC04G_NO_KEYTEL2
    , TC04.NO_KEYTEL1   AS TBTEC04G_NO_KEYTEL1
    , TC04.NO_KEYTEL4   AS TBTEC04G_NO_KEYTEL4
    , TC04.KN_OKYAKUSE  AS TBTEC04G_KN_OKYAKUSE
    , TC04.KN_OKYAKUME  AS TBTEC04G_KN_OKYAKUME
    , TC04.KJ_OKYAKUM1  AS TBTEC04G_KJ_OKYAKUM1
    , TC04.KJ_OKYAKUM2  AS TBTEC04G_KJ_OKYAKUM2
    , TC04.MJ_TANSYUKU  AS TBTEC04G_MJ_TANSYUKU
    , TC04.CD_JTODOFUK  AS TBTEC04G_CD_JTODOFUK
    , TC04.CD_JSIKUGUN  AS TBTEC04G_CD_JSIKUGUN
    , TC04.CD_JTYOUSNA  AS TBTEC04G_CD_JTYOUSNA
    , TC04.CD_JKOAZA    AS TBTEC04G_CD_JKOAZA
    , TC04.CD_JEDABAN   AS TBTEC04G_CD_JEDABAN
    , TC04.NO_POST      AS TBTEC04G_NO_POST
    , TC04.KJ_JUSYOKJ1  AS TBTEC04G_KJ_JUSYOKJ1
    , TC04.KJ_JUSYOKJ2  AS TBTEC04G_KJ_JUSYOKJ2
    , TC04.KJ_JUSYOKJ3  AS TBTEC04G_KJ_JUSYOKJ3
    , TC04.NO_TEL       AS TBTEC04G_NO_TEL
    , TC04.CD_NAYOSESA  AS TBTEC04G_CD_NAYOSESA
    , TC04.KB_KOTEIKYA  AS TBTEC04G_KB_KOTEIKYA
    , TC04.KB_KYASOBET  AS TBTEC04G_KB_KYASOBET
    , TC04.MJ_EMAIL1    AS TBTEC04G_MJ_EMAIL1
    , TC04.MJ_EMAIL2    AS TBTEC04G_MJ_EMAIL2
    , TC04.MJ_GAZOOML   AS TBTEC04G_MJ_GAZOOML
    , TC04.NO_GAZOO     AS TBTEC04G_NO_GAZOO
    , TC04.KB_KYAJYOSY  AS TBTEC04G_KB_KYAJYOSY
    , TC04.KB_KYAMASSY  AS TBTEC04G_KB_KYAMASSY
    , TC04.KB_KYAMASYO  AS TBTEC04G_KB_KYAMASYO
    , TC04.MJ_NAYOMASY  AS TBTEC04G_MJ_NAYOMASY
    , TC04.DT_SAKUSEI   AS TBTEC04G_DT_SAKUSEI
    , TC04.DT_KOSIN     AS TBTEC04G_DT_KOSIN
    , TC04.CD_SKSISYA   AS TBTEC04G_CD_SKSISYA
    , TC04.CD_KSNSYA    AS TBTEC04G_CD_KSNSYA
    , TC04.CD_SKSIAPP   AS TBTEC04G_CD_SKSIAPP
    , TC04.CD_KSNAPP    AS TBTEC04G_CD_KSNAPP

    -- ■ TBTEC08G（TC08）全列
    , TC08.CD_KAISYA    AS TBTEC08G_CD_KAISYA
    , TC08.CD_OKYAKU    AS TBTEC08G_CD_OKYAKU
    , TC08.KB_SEIBETU   AS TBTEC08G_KB_SEIBETU
    , TC08.CD_GYOUSYU   AS TBTEC08G_CD_GYOUSYU
    , TC08.CD_OGUTIGRP  AS TBTEC08G_CD_OGUTIGRP
    , TC08.CD_OGUTIKAI  AS TBTEC08G_CD_OGUTIKAI
    , TC08.CD_OGUTITEN  AS TBTEC08G_CD_OGUTITEN
    , TC08.NO_KEITAI    AS TBTEC08G_NO_KEITAI
    , TC08.NO_FAX       AS TBTEC08G_NO_FAX
    , TC08.DD_SEINEN    AS TBTEC08G_DD_SEINEN
    , TC08.DD_TANJYTUK  AS TBTEC08G_DD_TANJYTUK
    , TC08.CD_SYOKUGYO  AS TBTEC08G_CD_SYOKUGYO
    , TC08.NO_TEL2      AS TBTEC08G_NO_TEL2
    , TC08.CD_JTTENPO   AS TBTEC08G_CD_JTTENPO
    , TC08.CD_JTSTAFF   AS TBTEC08G_CD_JTSTAFF
    , TC08.KJ_KINMUMEI  AS TBTEC08G_KJ_KINMUMEI
    , TC08.CD_KINOKYAK  AS TBTEC08G_CD_KINOKYAK
    , TC08.NO_KINMUTEL  AS TBTEC08G_NO_KINMUTEL
    , TC08.KJ_KINJUSY1  AS TBTEC08G_KJ_KINJUSY1
    , TC08.KJ_KINJUSY2  AS TBTEC08G_KJ_KINJUSY2
    , TC08.KJ_KINJUSY3  AS TBTEC08G_KJ_KINJUSY3
    , TC08.KN_KINMUMEI  AS TBTEC08G_KN_KINMUMEI
    , TC08.NO_KINMUFAX  AS TBTEC08G_NO_KINMUFAX
    , TC08.CD_KINGYOSY  AS TBTEC08G_CD_KINGYOSY
    , TC08.CD_KINJUSY1  AS TBTEC08G_CD_KINJUSY1
    , TC08.CD_KINJUSY2  AS TBTEC08G_CD_KINJUSY2
    , TC08.CD_KINJUSY3  AS TBTEC08G_CD_KINJUSY3
    , TC08.CD_KINJUSY4  AS TBTEC08G_CD_KINJUSY4
    , TC08.CD_KINJUSY5  AS TBTEC08G_CD_KINJUSY5
    , TC08.NO_KINMUPOS  AS TBTEC08G_NO_KINMUPOS
    , TC08.CD_KINTERIT  AS TBTEC08G_CD_KINTERIT
    , TC08.CD_KYUOKYAK  AS TBTEC08G_CD_KYUOKYAK
    , TC08.MJ_NAYOMASY  AS TBTEC08G_MJ_NAYOMASY
    , TC08.KB_KYAHASEI  AS TBTEC08G_KB_KYAHASEI
    , TC08.DT_SAKUSEI   AS TBTEC08G_DT_SAKUSEI
    , TC08.DT_KOSIN     AS TBTEC08G_DT_KOSIN
    , TC08.CD_SKSISYA   AS TBTEC08G_CD_SKSISYA
    , TC08.CD_KSNSYA    AS TBTEC08G_CD_KSNSYA
    , TC08.CD_SKSIAPP   AS TBTEC08G_CD_SKSIAPP
    , TC08.CD_KSNAPP    AS TBTEC08G_CD_KSNAPP

    -- ■ TBTEC13G（TC13）全列
    , TC13.CD_KAISYA    AS TBTEC13G_CD_KAISYA
    , TC13.CD_OKYAKU    AS TBTEC13G_CD_OKYAKU
    , TC13.CD_SIRIAIKY  AS TBTEC13G_CD_SIRIAIKY
    , TC13.CD_KYAKANKE  AS TBTEC13G_CD_KYAKANKE
    , TC13.CD_SIRIAISY  AS TBTEC13G_CD_SIRIAISY
    , TC13.CD_SYAINKAN  AS TBTEC13G_CD_SYAINKAN
    , TC13.MJ_KYAMEMO1  AS TBTEC13G_MJ_KYAMEMO1
    , TC13.MJ_KYAMEMO2  AS TBTEC13G_MJ_KYAMEMO2
    , TC13.CD_SYUMI1    AS TBTEC13G_CD_SYUMI1
    , TC13.CD_SYUMI2    AS TBTEC13G_CD_SYUMI2
    , TC13.KB_KYAYOBI1  AS TBTEC13G_KB_KYAYOBI1
    , TC13.KB_KYAYOBI2  AS TBTEC13G_KB_KYAYOBI2
    , TC13.KB_KYAYOBI3  AS TBTEC13G_KB_KYAYOBI3
    , TC13.KB_KYAYOBI4  AS TBTEC13G_KB_KYAYOBI4
    , TC13.KB_KYAYOBI5  AS TBTEC13G_KB_KYAYOBI5
    , TC13.KB_KYAYOBI6  AS TBTEC13G_KB_KYAYOBI6
    , TC13.KB_KYAYOBI7  AS TBTEC13G_KB_KYAYOBI7
    , TC13.KB_KYAYOBI8  AS TBTEC13G_KB_KYAYOBI8
    , TC13.KB_KYAYOBI9  AS TBTEC13G_KB_KYAYOBI9
    , TC13.KB_KYAYOB10  AS TBTEC13G_KB_KYAYOB10
    , TC13.DD_JAFMANRY  AS TBTEC13G_DD_JAFMANRY
    , TC13.DD_MENKYOKO  AS TBTEC13G_DD_MENKYOKO
    , TC13.DD_KEKKON    AS TBTEC13G_DD_KEKKON
    , TC13.DD_KYAYOBI1  AS TBTEC13G_DD_KYAYOBI1
    , TC13.DD_KYAYOBI2  AS TBTEC13G_DD_KYAYOBI2
    , TC13.DD_KYAYOBI3  AS TBTEC13G_DD_KYAYOBI3
    , TC13.DD_KYAYOBI4  AS TBTEC13G_DD_KYAYOBI4
    , TC13.DD_KYAYOBI5  AS TBTEC13G_DD_KYAYOBI5
    , TC13.KB_KFREEST1  AS TBTEC13G_KB_KFREEST1
    , TC13.KB_KFREEST2  AS TBTEC13G_KB_KFREEST2
    , TC13.KB_KFREEST3  AS TBTEC13G_KB_KFREEST3
    , TC13.KB_KFREEST4  AS TBTEC13G_KB_KFREEST4
    , TC13.KB_KFREEST5  AS TBTEC13G_KB_KFREEST5
    , TC13.SU_SYKAISAK  AS TBTEC13G_SU_SYKAISAK
    , TC13.MJ_KYAKMEMF  AS TBTEC13G_MJ_KYAKMEMF
    , TC13.MJ_KYAKMEM2  AS TBTEC13G_MJ_KYAKMEM2
    , TC13.KB_TOKKI     AS TBTEC13G_KB_TOKKI
    , TC13.CD_TOKKIRIY  AS TBTEC13G_CD_TOKKIRIY
    , TC13.CD_KYUOKYAK  AS TBTEC13G_CD_KYUOKYAK
    , TC13.MJ_NAYOMASY  AS TBTEC13G_MJ_NAYOMASY
    , TC13.DT_SAKUSEI   AS TBTEC13G_DT_SAKUSEI
    , TC13.DT_KOSIN     AS TBTEC13G_DT_KOSIN
    , TC13.CD_SKSISYA   AS TBTEC13G_CD_SKSISYA
    , TC13.CD_KSNSYA    AS TBTEC13G_CD_KSNSYA
    , TC13.CD_SKSIAPP   AS TBTEC13G_CD_SKSIAPP
    , TC13.CD_KSNAPP    AS TBTEC13G_CD_KSNAPP

    -- ■ TBTEC05G（TC05）全列
    , TC05.CD_KAISYA    AS TBTEC05G_CD_KAISYA
    , TC05.CD_OKYAKU    AS TBTEC05G_CD_OKYAKU
    , TC05.CD_NORIKUSI  AS TBTEC05G_CD_NORIKUSI
    , TC05.KB_NOSYASYU  AS TBTEC05G_KB_NOSYASYU
    , TC05.CD_NOGYOTAI  AS TBTEC05G_CD_NOGYOTAI
    , TC05.NO_NOSEIRI   AS TBTEC05G_NO_NOSEIRI
    , TC05.KB_JITASYA   AS TBTEC05G_KB_JITASYA
    , TC05.MJ_KATASIKI  AS TBTEC05G_MJ_KATASIKI
    , TC05.MJ_ENGINKAT  AS TBTEC05G_MJ_ENGINKAT
    , TC05.NO_SYADAI    AS TBTEC05G_NO_SYADAI
    , TC05.MJ_FRAMEKAT  AS TBTEC05G_MJ_FRAMEKAT
    , TC05.NO_FRAME     AS TBTEC05G_NO_FRAME
    , TC05.MJ_DUOSEIKI  AS TBTEC05G_MJ_DUOSEIKI
    , TC05.NO_DUOSYADA  AS TBTEC05G_NO_DUOSYADA
    , TC05.DD_SEISANTU  AS TBTEC05G_DD_SEISANTU
    , TC05.CD_COLOR     AS TBTEC05G_CD_COLOR
    , TC05.CD_TRIM      AS TBTEC05G_CD_TRIM
    , TC05.KB_MISSION   AS TBTEC05G_KB_MISSION
    , TC05.KB_OEM       AS TBTEC05G_KB_OEM
    , TC05.KB_KYAJYOSY  AS TBTEC05G_KB_KYAJYOSY
    , TC05.CD_KYUOKYAK  AS TBTEC05G_CD_KYUOKYAK
    , TC05.KB_SINCYU    AS TBTEC05G_KB_SINCYU
    , TC05.CD_MAKER     AS TBTEC05G_CD_MAKER
    , TC05.CD_21SYAMEI  AS TBTEC05G_CD_21SYAMEI
    , TC05.MJ_SYAMEI    AS TBTEC05G_MJ_SYAMEI
    , TC05.KB_GYOCYOK   AS TBTEC05G_KB_GYOCYOK
    , TC05.DD_SYOTORO   AS TBTEC05G_DD_SYOTORO
    , TC05.DD_SYAKENMN  AS TBTEC05G_DD_SYAKENMN
    , TC05.DD_CHUKOTRK  AS TBTEC05G_DD_CHUKOTRK
    , TC05.NU_CHUKOKM   AS TBTEC05G_NU_CHUKOKM
    , TC05.DD_SAISINNK  AS TBTEC05G_DD_SAISINNK
    , TC05.NU_SINYKOKM  AS TBTEC05G_NU_SINYKOKM
    , TC05.KB_SAISINNK  AS TBTEC05G_KB_SAISINNK
    , TC05.CD_SAISINNT  AS TBTEC05G_CD_SAISINNT
    , TC05.CD_HOKGAISY  AS TBTEC05G_CD_HOKGAISY
    , TC05.NO_SYOUKEN   AS TBTEC05G_NO_SYOUKEN
    , TC05.NO_EDABAN    AS TBTEC05G_NO_EDABAN
    , TC05.DD_HOKMANKI  AS TBTEC05G_DD_HOKMANKI
    , TC05.KB_SYAKOTEI  AS TBTEC05G_KB_SYAKOTEI
    , TC05.KB_SYASOBET  AS TBTEC05G_KB_SYASOBET
    , TC05.KB_CARDHAKO  AS TBTEC05G_KB_CARDHAKO
    , TC05.KB_SYAMASSY  AS TBTEC05G_KB_SYAMASSY
    , TC05.KB_SYAMASYO  AS TBTEC05G_KB_SYAMASYO
    , TC05.MJ_NAYOMASY  AS TBTEC05G_MJ_NAYOMASY
    , TC05.KB_NYUKOKAT  AS TBTEC05G_KB_NYUKOKAT
    , TC05.CD_KONYKTAI  AS TBTEC05G_CD_KONYKTAI
    , TC05.CD_SIYOBASH  AS TBTEC05G_CD_SIYOBASH
    , TC05.CD_CALLFUKA  AS TBTEC05G_CD_CALLFUKA
    , TC05.DD_CALLFUKT  AS TBTEC05G_DD_CALLFUKT
    , TC05.DD_SYAZYOSK  AS TBTEC05G_DD_SYAZYOSK
    , TC05.DT_SAKUSEI   AS TBTEC05G_DT_SAKUSEI
    , TC05.DT_KOSIN     AS TBTEC05G_DT_KOSIN
    , TC05.CD_SKSISYA   AS TBTEC05G_CD_SKSISYA
    , TC05.CD_KSNSYA    AS TBTEC05G_CD_KSNSYA
    , TC05.CD_SKSIAPP   AS TBTEC05G_CD_SKSIAPP
    , TC05.CD_KSNAPP    AS TBTEC05G_CD_KSNAPP

    -- ■ TBTEC12G（TC12）全列
    , TC12.CD_KAISYA    AS TBTEC12G_CD_KAISYA
    , TC12.CD_OKYAKU    AS TBTEC12G_CD_OKYAKU
    , TC12.CD_NORIKUSI  AS TBTEC12G_CD_NORIKUSI
    , TC12.KB_NOSYASYU  AS TBTEC12G_KB_NOSYASYU
    , TC12.CD_NOGYOTAI  AS TBTEC12G_CD_NOGYOTAI
    , TC12.NO_NOSEIRI   AS TBTEC12G_NO_NOSEIRI
    , TC12.MJ_SYAMEMO1  AS TBTEC12G_MJ_SYAMEMO1
    , TC12.MJ_SYAMEMO2  AS TBTEC12G_MJ_SYAMEMO2
    , TC12.KB_SYAYOBI1  AS TBTEC12G_KB_SYAYOBI1
    , TC12.KB_SYAYOBI2  AS TBTEC12G_KB_SYAYOBI2
    , TC12.KB_SYAYOBI3  AS TBTEC12G_KB_SYAYOBI3
    , TC12.KB_SYAYOBI4  AS TBTEC12G_KB_SYAYOBI4
    , TC12.KB_SYAYOBI5  AS TBTEC12G_KB_SYAYOBI5
    , TC12.KB_SYAYOBI6  AS TBTEC12G_KB_SYAYOBI6
    , TC12.KB_SYAYOBI7  AS TBTEC12G_KB_SYAYOBI7
    , TC12.KB_SYAYOBI8  AS TBTEC12G_KB_SYAYOBI8
    , TC12.KB_SYAYOBI9  AS TBTEC12G_KB_SYAYOBI9
    , TC12.KB_SYAYOB10  AS TBTEC12G_KB_SYAYOB10
    , TC12.KB_SFREEST1  AS TBTEC12G_KB_SFREEST1
    , TC12.KB_SFREEST2  AS TBTEC12G_KB_SFREEST2
    , TC12.KB_SFREEST3  AS TBTEC12G_KB_SFREEST3
    , TC12.KB_SFREEST4  AS TBTEC12G_KB_SFREEST4
    , TC12.KB_SFREEST5  AS TBTEC12G_KB_SFREEST5
    , TC12.KB_SFREEST6  AS TBTEC12G_KB_SFREEST6
    , TC12.KB_SFREEST7  AS TBTEC12G_KB_SFREEST7
    , TC12.KB_SFREEST8  AS TBTEC12G_KB_SFREEST8
    , TC12.KB_SFREEST9  AS TBTEC12G_KB_SFREEST9
    , TC12.KB_SFREES10  AS TBTEC12G_KB_SFREES10
    , TC12.CD_KYUOKYAK  AS TBTEC12G_CD_KYUOKYAK
    , TC12.MJ_NAYOMASY  AS TBTEC12G_MJ_NAYOMASY
    , TC12.DT_SAKUSEI   AS TBTEC12G_DT_SAKUSEI
    , TC12.DT_KOSIN     AS TBTEC12G_DT_KOSIN
    , TC12.CD_SKSISYA   AS TBTEC12G_CD_SKSISYA
    , TC12.CD_KSNSYA    AS TBTEC12G_CD_KSNSYA
    , TC12.CD_SKSIAPP   AS TBTEC12G_CD_SKSIAPP
    , TC12.CD_KSNAPP    AS TBTEC12G_CD_KSNAPP

    -- ■ TBFJ001G（AZ17経由）全列
    , FJ1_AZ.CD_KAISYA    AS FJ1_AZ_CD_KAISYA
    , FJ1_AZ.NO_SEIRI     AS FJ1_AZ_NO_SEIRI
    , FJ1_AZ.MJ_FRAMEKAT  AS FJ1_AZ_MJ_FRAMEKAT
    , FJ1_AZ.NO_FRAME     AS FJ1_AZ_NO_FRAME
    , FJ1_AZ.NO_KANRI     AS FJ1_AZ_NO_KANRI
    , FJ1_AZ.CD_FLWTENP   AS FJ1_AZ_CD_FLWTENP
    , FJ1_AZ.CD_EIGYUSTA  AS FJ1_AZ_CD_EIGYUSTA
    , FJ1_AZ.CD_VICSEIST  AS FJ1_AZ_CD_VICSEIST
    , FJ1_AZ.KB_HOJYOUMU  AS FJ1_AZ_KB_HOJYOUMU
    , FJ1_AZ.DD_TOURSINS  AS FJ1_AZ_DD_TOURSINS
    , FJ1_AZ.KB_SINCYU    AS FJ1_AZ_KB_SINCYU
    , FJ1_AZ.CD_YOUTO     AS FJ1_AZ_CD_YOUTO
    , FJ1_AZ.KJ_ATUHANME  AS FJ1_AZ_KJ_ATUHANME
    , FJ1_AZ.KB_KOSIN     AS FJ1_AZ_KB_KOSIN
    , FJ1_AZ.KB_MASSYO    AS FJ1_AZ_KB_MASSYO
    , FJ1_AZ.KB_JISSI     AS FJ1_AZ_KB_JISSI
    , FJ1_AZ.CD_JISIHANT  AS FJ1_AZ_CD_JISIHANT
    , FJ1_AZ.CD_JISITENP  AS FJ1_AZ_CD_JISITENP
    , FJ1_AZ.DD_JISIDATE  AS FJ1_AZ_DD_JISIDATE
    , FJ1_AZ.NO_RENRAKU   AS FJ1_AZ_NO_RENRAKU
    , FJ1_AZ.MJ_JISIHANT  AS FJ1_AZ_MJ_JISIHANT
    , FJ1_AZ.KB_DMHENKYA  AS FJ1_AZ_KB_DMHENKYA
    , FJ1_AZ.CD_SVTENPO   AS FJ1_AZ_CD_SVTENPO
    , FJ1_AZ.CD_STAFFTEN  AS FJ1_AZ_CD_STAFFTEN
    , FJ1_AZ.CD_VICSSARV  AS FJ1_AZ_CD_VICSSARV
    , FJ1_AZ.CD_VICSSTAF  AS FJ1_AZ_CD_VICSSTAF
    , FJ1_AZ.MJ_FUKENKET  AS FJ1_AZ_MJ_FUKENKET
    , FJ1_AZ.MJ_SIKUGKET  AS FJ1_AZ_MJ_SIKUGKET
    , FJ1_AZ.MJ_TYUSONKT  AS FJ1_AZ_MJ_TYUSONKT
    , FJ1_AZ.MJ_TYUSAZKT  AS FJ1_AZ_MJ_TYUSAZKT
    , FJ1_AZ.MJ_KOAZAKET  AS FJ1_AZ_MJ_KOAZAKET
    , FJ1_AZ.MJ_TEIMBNKT  AS FJ1_AZ_MJ_TEIMBNKT
    , FJ1_AZ.NO_VICSJYU   AS FJ1_AZ_NO_VICSJYU
    , FJ1_AZ.NO_VICSTOU   AS FJ1_AZ_NO_VICSTOU
    , FJ1_AZ.CD_VICSJYU   AS FJ1_AZ_CD_VICSJYU
    , FJ1_AZ.KJ_VICSNA1   AS FJ1_AZ_KJ_VICSNA1
    , FJ1_AZ.KJ_VICSNA2   AS FJ1_AZ_KJ_VICSNA2
    , FJ1_AZ.KJ_VICSJYU1  AS FJ1_AZ_KJ_VICSJYU1
    , FJ1_AZ.KJ_VICSJYU2  AS FJ1_AZ_KJ_VICSJYU2
    , FJ1_AZ.CD_SYADBJYS  AS FJ1_AZ_CD_SYADBJYS
    , FJ1_AZ.NO_SYADBPST  AS FJ1_AZ_NO_SYADBPST
    , FJ1_AZ.NO_SYADBTEL  AS FJ1_AZ_NO_SYADBTEL
    , FJ1_AZ.KJ_SYADBJY1  AS FJ1_AZ_KJ_SYADBJY1
    , FJ1_AZ.KJ_SYADBJY2  AS FJ1_AZ_KJ_SYADBJY2
    , FJ1_AZ.KJ_SYADBJY3  AS FJ1_AZ_KJ_SYADBJY3
    , FJ1_AZ.KJ_SYADBOK1  AS FJ1_AZ_KJ_SYADBOK1
    , FJ1_AZ.KJ_SYADBOK2  AS FJ1_AZ_KJ_SYADBOK2
    , FJ1_AZ.DD_SYAKOSIN  AS FJ1_AZ_DD_SYAKOSIN
    , FJ1_AZ.KB_HONKJYOT  AS FJ1_AZ_KB_HONKJYOT
    , FJ1_AZ.CD_SIHONJYU  AS FJ1_AZ_CD_SIHONJYU
    , FJ1_AZ.NO_SIHONPST  AS FJ1_AZ_NO_SIHONPST
    , FJ1_AZ.NU_SIHONHUK  AS FJ1_AZ_NU_SIHONHUK
    , FJ1_AZ.NU_SIHONSKG  AS FJ1_AZ_NU_SIHONSKG
    , FJ1_AZ.NU_SIHONTYS  AS FJ1_AZ_NU_SIHONTYS
    , FJ1_AZ.NU_SIHONAZA  AS FJ1_AZ_NU_SIHONAZA
    , FJ1_AZ.NU_SIHONKOA  AS FJ1_AZ_NU_SIHONKOA
    , FJ1_AZ.NU_SIHONTYM  AS FJ1_AZ_NU_SIHONTYM
    , FJ1_AZ.KJ_SIHONJY1  AS FJ1_AZ_KJ_SIHONJY1
    , FJ1_AZ.KJ_SIHONJY2  AS FJ1_AZ_KJ_SIHONJY2
    , FJ1_AZ.KJ_TANSTAFF  AS FJ1_AZ_KJ_TANSTAFF
    , FJ1_AZ.KB_SAISIN    AS FJ1_AZ_KB_SAISIN
    , FJ1_AZ.MJ_TORONOHF  AS FJ1_AZ_MJ_TORONOHF
    , FJ1_AZ.MJ_MASSYKBF  AS FJ1_AZ_MJ_MASSYKBF
    , FJ1_AZ.MJ_SYADBJYF  AS FJ1_AZ_MJ_SYADBJYF
    , FJ1_AZ.MJ_SYADBOKF  AS FJ1_AZ_MJ_SYADBOKF
    , FJ1_AZ.MJ_SYADBTEF  AS FJ1_AZ_MJ_SYADBTEF
    , FJ1_AZ.MJ_RISMJSYF  AS FJ1_AZ_MJ_RISMJSYF
    , FJ1_AZ.MJ_RISMSIMF  AS FJ1_AZ_MJ_RISMSIMF
    , FJ1_AZ.MJ_HONKJYF   AS FJ1_AZ_MJ_HONKJYF
    , FJ1_AZ.MJ_OKAYKOFL  AS FJ1_AZ_MJ_OKAYKOFL
    , FJ1_AZ.MJ_TTPJIPRF  AS FJ1_AZ_MJ_TTPJIPRF
    , FJ1_AZ.KB_DMPRINT   AS FJ1_AZ_KB_DMPRINT
    , FJ1_AZ.KB_DMSOUFU   AS FJ1_AZ_KB_DMSOUFU
    , FJ1_AZ.CD_DMSOUTEN  AS FJ1_AZ_CD_DMSOUTEN
    , FJ1_AZ.KB_LPRYOUHI  AS FJ1_AZ_KB_LPRYOUHI
    , FJ1_AZ.SU_TOTALANK  AS FJ1_AZ_SU_TOTALANK
    , FJ1_AZ.NO_SSEIRI1   AS FJ1_AZ_NO_SSEIRI1
    , FJ1_AZ.KB_SJISSI1   AS FJ1_AZ_KB_SJISSI1
    , FJ1_AZ.NO_SSEIRI2   AS FJ1_AZ_NO_SSEIRI2
    , FJ1_AZ.KB_SJISSI2   AS FJ1_AZ_KB_SJISSI2
    , FJ1_AZ.NO_SSEIRI3   AS FJ1_AZ_NO_SSEIRI3
    , FJ1_AZ.KB_SJISSI3   AS FJ1_AZ_KB_SJISSI3
    , FJ1_AZ.NO_SSEIRI4   AS FJ1_AZ_NO_SSEIRI4
    , FJ1_AZ.KB_SJISSI4   AS FJ1_AZ_KB_SJISSI4
    , FJ1_AZ.NO_SSEIRI5   AS FJ1_AZ_NO_SSEIRI5
    , FJ1_AZ.KB_SJISSI5   AS FJ1_AZ_KB_SJISSI5
    , FJ1_AZ.NO_SSEIRI6   AS FJ1_AZ_NO_SSEIRI6
    , FJ1_AZ.KB_SJISSI6   AS FJ1_AZ_KB_SJISSI6
    , FJ1_AZ.NO_SSEIRI7   AS FJ1_AZ_NO_SSEIRI7
    , FJ1_AZ.KB_SJISSI7   AS FJ1_AZ_KB_SJISSI7
    , FJ1_AZ.NO_SSEIRI8   AS FJ1_AZ_NO_SSEIRI8
    , FJ1_AZ.KB_SJISSI8   AS FJ1_AZ_KB_SJISSI8
    , FJ1_AZ.NO_SSEIRI9   AS FJ1_AZ_NO_SSEIRI9
    , FJ1_AZ.KB_SJISSI9   AS FJ1_AZ_KB_SJISSI9
    , FJ1_AZ.NO_SSEIRI10  AS FJ1_AZ_NO_SSEIRI10
    , FJ1_AZ.KB_SJISSI10  AS FJ1_AZ_KB_SJISSI10
    , FJ1_AZ.DD_SYSKOSIN  AS FJ1_AZ_DD_SYSKOSIN

    -- ■ TBFJ002G（AZ17経由）全列
    , FJ2_AZ.CD_KAISYA    AS FJ2_AZ_CD_KAISYA
    , FJ2_AZ.NO_SEIRI     AS FJ2_AZ_NO_SEIRI
    , FJ2_AZ.NO_TOGOSEI   AS FJ2_AZ_NO_TOGOSEI
    , FJ2_AZ.KJ_RECALLME  AS FJ2_AZ_KJ_RECALLME
    , FJ2_AZ.DD_RECALLST  AS FJ2_AZ_DD_RECALLST
    , FJ2_AZ.KB_SASIDASI  AS FJ2_AZ_KB_SASIDASI
    , FJ2_AZ.KB_FLWTENP   AS FJ2_AZ_KB_FLWTENP
    , FJ2_AZ.NO_HONBUPST  AS FJ2_AZ_NO_HONBUPST
    , FJ2_AZ.KJ_HONBUJYU  AS FJ2_AZ_KJ_HONBUJYU
    , FJ2_AZ.KJ_KAISYA    AS FJ2_AZ_KJ_KAISYA
    , FJ2_AZ.NO_HONBUTEL  AS FJ2_AZ_NO_HONBUTEL
    , FJ2_AZ.NO_KARISEI   AS FJ2_AZ_NO_KARISEI
    , FJ2_AZ.DD_RECALLDT  AS FJ2_AZ_DD_RECALLDT
    , FJ2_AZ.KB_SISAUMU   AS FJ2_AZ_KB_SISAUMU
    , FJ2_AZ.MJ_YUSENJYU  AS FJ2_AZ_MJ_YUSENJYU
    , FJ2_AZ.KB_KOUKAI    AS FJ2_AZ_KB_KOUKAI
    , FJ2_AZ.KB_MSGSYUTU  AS FJ2_AZ_KB_MSGSYUTU
    , FJ2_AZ.KB_LISTOUT   AS FJ2_AZ_KB_LISTOUT
    , FJ2_AZ.KB_REKUSASU  AS FJ2_AZ_KB_REKUSASU
    , FJ2_AZ.DD_WARNINGS  AS FJ2_AZ_DD_WARNINGS
    , FJ2_AZ.DD_MLSOYUKO  AS FJ2_AZ_DD_MLSOYUKO
    , FJ2_AZ.DD_SYSKOSIN  AS FJ2_AZ_DD_SYSKOSIN

    -- ■ TBFJ001G（TC05経由）全列
    , FJ1_TC.CD_KAISYA    AS FJ1_TC_CD_KAISYA
    , FJ1_TC.NO_SEIRI     AS FJ1_TC_NO_SEIRI
    , FJ1_TC.MJ_FRAMEKAT  AS FJ1_TC_MJ_FRAMEKAT
    , FJ1_TC.NO_FRAME     AS FJ1_TC_NO_FRAME
    , FJ1_TC.NO_KANRI     AS FJ1_TC_NO_KANRI
    , FJ1_TC.CD_FLWTENP   AS FJ1_TC_CD_FLWTENP
    , FJ1_TC.CD_EIGYUSTA  AS FJ1_TC_CD_EIGYUSTA
    , FJ1_TC.CD_VICSEIST  AS FJ1_TC_CD_VICSEIST
    , FJ1_TC.KB_HOJYOUMU  AS FJ1_TC_KB_HOJYOUMU
    , FJ1_TC.DD_TOURSINS  AS FJ1_TC_DD_TOURSINS
    , FJ1_TC.KB_SINCYU    AS FJ1_TC_KB_SINCYU
    , FJ1_TC.CD_YOUTO     AS FJ1_TC_CD_YOUTO
    , FJ1_TC.KJ_ATUHANME  AS FJ1_TC_KJ_ATUHANME
    , FJ1_TC.KB_KOSIN     AS FJ1_TC_KB_KOSIN
    , FJ1_TC.KB_MASSYO    AS FJ1_TC_KB_MASSYO
    , FJ1_TC.KB_JISSI     AS FJ1_TC_KB_JISSI
    , FJ1_TC.CD_JISIHANT  AS FJ1_TC_CD_JISIHANT
    , FJ1_TC.CD_JISITENP  AS FJ1_TC_CD_JISITENP
    , FJ1_TC.DD_JISIDATE  AS FJ1_TC_DD_JISIDATE
    , FJ1_TC.NO_RENRAKU   AS FJ1_TC_NO_RENRAKU
    , FJ1_TC.MJ_JISIHANT  AS FJ1_TC_MJ_JISIHANT
    , FJ1_TC.KB_DMHENKYA  AS FJ1_TC_KB_DMHENKYA
    , FJ1_TC.CD_SVTENPO   AS FJ1_TC_CD_SVTENPO
    , FJ1_TC.CD_STAFFTEN  AS FJ1_TC_CD_STAFFTEN
    , FJ1_TC.CD_VICSSARV  AS FJ1_TC_CD_VICSSARV
    , FJ1_TC.CD_VICSSTAF  AS FJ1_TC_CD_VICSSTAF
    , FJ1_TC.MJ_FUKENKET  AS FJ1_TC_MJ_FUKENKET
    , FJ1_TC.MJ_SIKUGKET  AS FJ1_TC_MJ_SIKUGKET
    , FJ1_TC.MJ_TYUSONKT  AS FJ1_TC_MJ_TYUSONKT
    , FJ1_TC.MJ_TYUSAZKT  AS FJ1_TC_MJ_TYUSAZKT
    , FJ1_TC.MJ_KOAZAKET  AS FJ1_TC_MJ_KOAZAKET
    , FJ1_TC.MJ_TEIMBNKT  AS FJ1_TC_MJ_TEIMBNKT
    , FJ1_TC.NO_VICSJYU   AS FJ1_TC_NO_VICSJYU
    , FJ1_TC.NO_VICSTOU   AS FJ1_TC_NO_VICSTOU
    , FJ1_TC.CD_VICSJYU   AS FJ1_TC_CD_VICSJYU
    , FJ1_TC.KJ_VICSNA1   AS FJ1_TC_KJ_VICSNA1
    , FJ1_TC.KJ_VICSNA2   AS FJ1_TC_KJ_VICSNA2
    , FJ1_TC.KJ_VICSJYU1  AS FJ1_TC_KJ_VICSJYU1
    , FJ1_TC.KJ_VICSJYU2  AS FJ1_TC_KJ_VICSJYU2
    , FJ1_TC.CD_SYADBJYS  AS FJ1_TC_CD_SYADBJYS
    , FJ1_TC.NO_SYADBPST  AS FJ1_TC_NO_SYADBPST
    , FJ1_TC.NO_SYADBTEL  AS FJ1_TC_NO_SYADBTEL
    , FJ1_TC.KJ_SYADBJY1  AS FJ1_TC_KJ_SYADBJY1
    , FJ1_TC.KJ_SYADBJY2  AS FJ1_TC_KJ_SYADBJY2
    , FJ1_TC.KJ_SYADBJY3  AS FJ1_TC_KJ_SYADBJY3
    , FJ1_TC.KJ_SYADBOK1  AS FJ1_TC_KJ_SYADBOK1
    , FJ1_TC.KJ_SYADBOK2  AS FJ1_TC_KJ_SYADBOK2
    , FJ1_TC.DD_SYAKOSIN  AS FJ1_TC_DD_SYAKOSIN
    , FJ1_TC.KB_HONKJYOT  AS FJ1_TC_KB_HONKJYOT
    , FJ1_TC.CD_SIHONJYU  AS FJ1_TC_CD_SIHONJYU
    , FJ1_TC.NO_SIHONPST  AS FJ1_TC_NO_SIHONPST
    , FJ1_TC.NU_SIHONHUK  AS FJ1_TC_NU_SIHONHUK
    , FJ1_TC.NU_SIHONSKG  AS FJ1_TC_NU_SIHONSKG
    , FJ1_TC.NU_SIHONTYS  AS FJ1_TC_NU_SIHONTYS
    , FJ1_TC.NU_SIHONAZA  AS FJ1_TC_NU_SIHONAZA
    , FJ1_TC.NU_SIHONKOA  AS FJ1_TC_NU_SIHONKOA
    , FJ1_TC.NU_SIHONTYM  AS FJ1_TC_NU_SIHONTYM
    , FJ1_TC.KJ_SIHONJY1  AS FJ1_TC_KJ_SIHONJY1
    , FJ1_TC.KJ_SIHONJY2  AS FJ1_TC_KJ_SIHONJY2
    , FJ1_TC.KJ_TANSTAFF  AS FJ1_TC_KJ_TANSTAFF
    , FJ1_TC.KB_SAISIN    AS FJ1_TC_KB_SAISIN
    , FJ1_TC.MJ_TORONOHF  AS FJ1_TC_MJ_TORONOHF
    , FJ1_TC.MJ_MASSYKBF  AS FJ1_TC_MJ_MASSYKBF
    , FJ1_TC.MJ_SYADBJYF  AS FJ1_TC_MJ_SYADBJYF
    , FJ1_TC.MJ_SYADBOKF  AS FJ1_TC_MJ_SYADBOKF
    , FJ1_TC.MJ_SYADBTEF  AS FJ1_TC_MJ_SYADBTEF
    , FJ1_TC.MJ_RISMJSYF  AS FJ1_TC_MJ_RISMJSYF
    , FJ1_TC.MJ_RISMSIMF  AS FJ1_TC_MJ_RISMSIMF
    , FJ1_TC.MJ_HONKJYF   AS FJ1_TC_MJ_HONKJYF
    , FJ1_TC.MJ_OKAYKOFL  AS FJ1_TC_MJ_OKAYKOFL
    , FJ1_TC.MJ_TTPJIPRF  AS FJ1_TC_MJ_TTPJIPRF
    , FJ1_TC.KB_DMPRINT   AS FJ1_TC_KB_DMPRINT
    , FJ1_TC.KB_DMSOUFU   AS FJ1_TC_KB_DMSOUFU
    , FJ1_TC.CD_DMSOUTEN  AS FJ1_TC_CD_DMSOUTEN
    , FJ1_TC.KB_LPRYOUHI  AS FJ1_TC_KB_LPRYOUHI
    , FJ1_TC.SU_TOTALANK  AS FJ1_TC_SU_TOTALANK
    , FJ1_TC.NO_SSEIRI1   AS FJ1_TC_NO_SSEIRI1
    , FJ1_TC.KB_SJISSI1   AS FJ1_TC_KB_SJISSI1
    , FJ1_TC.NO_SSEIRI2   AS FJ1_TC_NO_SSEIRI2
    , FJ1_TC.KB_SJISSI2   AS FJ1_TC_KB_SJISSI2
    , FJ1_TC.NO_SSEIRI3   AS FJ1_TC_NO_SSEIRI3
    , FJ1_TC.KB_SJISSI3   AS FJ1_TC_KB_SJISSI3
    , FJ1_TC.NO_SSEIRI4   AS FJ1_TC_NO_SSEIRI4
    , FJ1_TC.KB_SJISSI4   AS FJ1_TC_KB_SJISSI4
    , FJ1_TC.NO_SSEIRI5   AS FJ1_TC_NO_SSEIRI5
    , FJ1_TC.KB_SJISSI5   AS FJ1_TC_KB_SJISSI5
    , FJ1_TC.NO_SSEIRI6   AS FJ1_TC_NO_SSEIRI6
    , FJ1_TC.KB_SJISSI6   AS FJ1_TC_KB_SJISSI6
    , FJ1_TC.NO_SSEIRI7   AS FJ1_TC_NO_SSEIRI7
    , FJ1_TC.KB_SJISSI7   AS FJ1_TC_KB_SJISSI7
    , FJ1_TC.NO_SSEIRI8   AS FJ1_TC_NO_SSEIRI8
    , FJ1_TC.KB_SJISSI8   AS FJ1_TC_KB_SJISSI8
    , FJ1_TC.NO_SSEIRI9   AS FJ1_TC_NO_SSEIRI9
    , FJ1_TC.KB_SJISSI9   AS FJ1_TC_KB_SJISSI9
    , FJ1_TC.NO_SSEIRI10  AS FJ1_TC_NO_SSEIRI10
    , FJ1_TC.KB_SJISSI10  AS FJ1_TC_KB_SJISSI10
    , FJ1_TC.DD_SYSKOSIN  AS FJ1_TC_DD_SYSKOSIN

    -- ■ TBFJ002G（TC05経由）全列
    , FJ2_TC.CD_KAISYA    AS FJ2_TC_CD_KAISYA
    , FJ2_TC.NO_SEIRI     AS FJ2_TC_NO_SEIRI
    , FJ2_TC.NO_TOGOSEI   AS FJ2_TC_NO_TOGOSEI
    , FJ2_TC.KJ_RECALLME  AS FJ2_TC_KJ_RECALLME
    , FJ2_TC.DD_RECALLST  AS FJ2_TC_DD_RECALLST
    , FJ2_TC.KB_SASIDASI  AS FJ2_TC_KB_SASIDASI
    , FJ2_TC.KB_FLWTENP   AS FJ2_TC_KB_FLWTENP
    , FJ2_TC.NO_HONBUPST  AS FJ2_TC_NO_HONBUPST
    , FJ2_TC.KJ_HONBUJYU  AS FJ2_TC_KJ_HONBUJYU
    , FJ2_TC.KJ_KAISYA    AS FJ2_TC_KJ_KAISYA
    , FJ2_TC.NO_HONBUTEL  AS FJ2_TC_NO_HONBUTEL
    , FJ2_TC.NO_KARISEI   AS FJ2_TC_NO_KARISEI
    , FJ2_TC.DD_RECALLDT  AS FJ2_TC_DD_RECALLDT
    , FJ2_TC.KB_SISAUMU   AS FJ2_TC_KB_SISAUMU
    , FJ2_TC.MJ_YUSENJYU  AS FJ2_TC_MJ_YUSENJYU
    , FJ2_TC.KB_KOUKAI    AS FJ2_TC_KB_KOUKAI
    , FJ2_TC.KB_MSGSYUTU  AS FJ2_TC_KB_MSGSYUTU
    , FJ2_TC.KB_LISTOUT   AS FJ2_TC_KB_LISTOUT
    , FJ2_TC.KB_REKUSASU  AS FJ2_TC_KB_REKUSASU
    , FJ2_TC.DD_WARNINGS  AS FJ2_TC_DD_WARNINGS
    , FJ2_TC.DD_MLSOYUKO  AS FJ2_TC_DD_MLSOYUKO
    , FJ2_TC.DD_SYSKOSIN  AS FJ2_TC_DD_SYSKOSIN


FROM TBSA001G S

    -- ━━ TBSA005G：KB_KOUTEI='2'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT
            CD_KAISYA
            , CD_TENPO
            , NO_YOYAKUID
            , DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '2'
        AND    MJ_SAKUJYO = '0'
    ) S2
        ON  S2.CD_KAISYA   = S.CD_KAISYA
        AND S2.CD_TENPO    = S.CD_TENPO
        AND S2.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：KB_KOUTEI='3'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT
            CD_KAISYA
            , CD_TENPO
            , NO_YOYAKUID
            , DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '3'
        AND    MJ_SAKUJYO = '0'
    ) S3
        ON  S3.CD_KAISYA   = S.CD_KAISYA
        AND S3.CD_TENPO    = S.CD_TENPO
        AND S3.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：KB_NOUSYA='0' 向け先頭作業順集約（S5）━━
    LEFT JOIN (
        SELECT
            G005.CD_KAISYA
            , G005.CD_TENPO
            , G005.NO_YOYAKUID
            , MIN(G005.NO_SAGYJUN) NO_SAGYJUN
            , MIN(G005.DT_SIYOST)  DT_SIYOST
            , MAX(G005.DT_SIYOED)  DT_SIYOED
        FROM   TBSA001G G001
        LEFT JOIN TBSA005G G005
            ON  G001.CD_KAISYA   = G005.CD_KAISYA
            AND G001.CD_TENPO    = G005.CD_TENPO
            AND G001.NO_YOYAKUID = G005.NO_YOYAKUID
        WHERE  G001.KB_NOUSYA  = '0'
        AND    G001.MJ_SAKUJYO = '0'
        AND    G005.MJ_SAKUJYO = '0'
        GROUP BY
            G005.CD_KAISYA
            , G005.CD_TENPO
            , G005.NO_YOYAKUID
            , TO_CHAR(G005.DT_SIYOST, 'YYYYMMDD')
    ) S5
        ON  S5.CD_KAISYA   = S.CD_KAISYA
        AND S5.CD_TENPO    = S.CD_TENPO
        AND S5.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：代表明細行（SR）━━
    LEFT JOIN TBSA005G SR
        ON  SR.CD_KAISYA   = S.CD_KAISYA
        AND SR.CD_TENPO    = S.CD_TENPO
        AND SR.NO_YOYAKUID = S.NO_YOYAKUID
        AND SR.MJ_SAKUJYO  = '0'
        AND SR.NO_SAGYJUN  = NVL(S5.NO_SAGYJUN, '1')

    -- ━━ TBSA015M：商品マスタ（SR経由）━━
    LEFT JOIN TBSA015M TSM
        ON  TSM.CD_KAISYA = SR.CD_KAISYA
        AND TSM.CD_TENPO  = SR.CD_TENPO
        AND TSM.NO_SYOHIN = SR.NO_SYOHIN

    -- ━━ TBSA006M TSA：サービスカテゴリ（TSM経由）━━
    LEFT JOIN TBSA006M TSA
        ON  TSA.CD_KAISYA   = TSM.CD_KAISYA
        AND TSA.CD_SVKATEGR = TSM.CD_SVKATEGR

    -- ━━ TBSA014M：定点整備マスタ（SR経由）━━
    LEFT JOIN TBSA014M TSA14
        ON  TSA14.CD_KAISYA   = SR.CD_KAISYA
        AND TSA14.CD_TEITENSB = SR.CD_TEITENSB
        AND TSA14.KB_DUO      = SR.KB_DUO
        AND TSA14.MJ_SAKUJYO  = '0'

    -- ━━ TBFY222M：定点整備名称（SR経由）━━
    LEFT JOIN TBFY222M TFY
        ON  TFY.CD_KAISYA   = SR.CD_KAISYA
        AND TFY.CD_TEITENSB = SR.CD_TEITENSB
        AND TFY.KB_DUO      = SR.KB_DUO

    -- ━━ TBAZ000M：顧客基本 ━━
    LEFT JOIN TBAZ000M AZ0
        ON  AZ0.CD_KAISYA = S.CD_KAISYA
        AND AZ0.CD_OKYAKU = S.CD_OKYAKU

    -- ━━ TBAZ001M：顧客属性 ━━
    LEFT JOIN TBAZ001M AZ1
        ON  AZ1.CD_KAISYA = S.CD_KAISYA
        AND AZ1.CD_OKYAKU = S.CD_OKYAKU

    -- ━━ TBAZ015M：顧客補足 ━━
    LEFT JOIN TBAZ015M AZ15
        ON  AZ15.CD_KAISYA = S.CD_KAISYA
        AND AZ15.CD_OKYAKU = S.CD_OKYAKU

    -- ━━ TBAZ017M：車両基本 ━━
    LEFT JOIN TBAZ017M AZ17
        ON  AZ17.CD_KAISYA   = S.CD_KAISYA
        AND AZ17.CD_OKYAKU   = S.CD_OKYAKU
        AND AZ17.CD_NORIKUSI = S.CD_NORIKUSI
        AND AZ17.KB_NOSYASYU = S.KB_NOSYASYU
        AND AZ17.CD_NOGYOTAI = S.CD_NOGYOTAI
        AND AZ17.NO_NOSEIRI  = S.NO_NOSEIRI

    -- ━━ TBAZ018M：車両名義 ━━
    LEFT JOIN TBAZ018M AZ18
        ON  AZ18.CD_KAISYA   = S.CD_KAISYA
        AND AZ18.CD_OKYAKU   = S.CD_OKYAKU
        AND AZ18.CD_NORIKUSI = S.CD_NORIKUSI
        AND AZ18.KB_NOSYASYU = S.KB_NOSYASYU
        AND AZ18.CD_NOGYOTAI = S.CD_NOGYOTAI
        AND AZ18.NO_NOSEIRI  = S.NO_NOSEIRI

    -- ━━ TBAZ020M：車両メモ ━━
    LEFT JOIN TBAZ020M AZ20
        ON  AZ20.CD_KAISYA   = S.CD_KAISYA
        AND AZ20.CD_OKYAKU   = S.CD_OKYAKU
        AND AZ20.CD_NORIKUSI = S.CD_NORIKUSI
        AND AZ20.KB_NOSYASYU = S.KB_NOSYASYU
        AND AZ20.CD_NOGYOTAI = S.CD_NOGYOTAI
        AND AZ20.NO_NOSEIRI  = S.NO_NOSEIRI

    -- ━━ TBAZ082M：車両詳細 ━━
    LEFT JOIN TBAZ082M AZ82
        ON  AZ82.CD_KAISYA   = S.CD_KAISYA
        AND AZ82.CD_OKYAKU   = S.CD_OKYAKU
        AND AZ82.CD_NORIKUSI = S.CD_NORIKUSI
        AND AZ82.KB_NOSYASYU = S.KB_NOSYASYU
        AND AZ82.CD_NOGYOTAI = S.CD_NOGYOTAI
        AND AZ82.NO_NOSEIRI  = S.NO_NOSEIRI

    -- ━━ TBTEC04G：TECシステム顧客基本 ━━
    LEFT JOIN TBTEC04G TC04
        ON  TC04.CD_KAISYA = S.CD_KAISYA
        AND TC04.CD_OKYAKU = S.CD_OKYAKU

    -- ━━ TBTEC08G：TECシステム顧客属性 ━━
    LEFT JOIN TBTEC08G TC08
        ON  TC08.CD_KAISYA = S.CD_KAISYA
        AND TC08.CD_OKYAKU = S.CD_OKYAKU

    -- ━━ TBTEC13G：TECシステム顧客補足 ━━
    LEFT JOIN TBTEC13G TC13
        ON  TC13.CD_KAISYA = S.CD_KAISYA
        AND TC13.CD_OKYAKU = S.CD_OKYAKU

    -- ━━ TBTEC05G：TECシステム車両基本 ━━
    LEFT JOIN TBTEC05G TC05
        ON  TC05.CD_KAISYA   = S.CD_KAISYA
        AND TC05.CD_OKYAKU   = S.CD_OKYAKU
        AND TC05.CD_NORIKUSI = S.CD_NORIKUSI
        AND TC05.KB_NOSYASYU = S.KB_NOSYASYU
        AND TC05.CD_NOGYOTAI = S.CD_NOGYOTAI
        AND TC05.NO_NOSEIRI  = S.NO_NOSEIRI

    -- ━━ TBTEC12G：TECシステム車両メモ ━━
    LEFT JOIN TBTEC12G TC12
        ON  TC12.CD_KAISYA   = S.CD_KAISYA
        AND TC12.CD_OKYAKU   = S.CD_OKYAKU
        AND TC12.CD_NORIKUSI = S.CD_NORIKUSI
        AND TC12.KB_NOSYASYU = S.KB_NOSYASYU
        AND TC12.CD_NOGYOTAI = S.CD_NOGYOTAI
        AND TC12.NO_NOSEIRI  = S.NO_NOSEIRI

    -- ━━ TBFJ001G：リコール案件（AZ17経由）━━
    LEFT JOIN TBFJ001G FJ1_AZ
        ON  FJ1_AZ.CD_KAISYA   = AZ17.CD_KAISYA
        AND FJ1_AZ.MJ_FRAMEKAT = SUBSTR(AZ17.MJ_FRAMEKAT,1,6)
        AND FJ1_AZ.NO_FRAME    = SUBSTR(AZ17.NO_FRAME,3)

    -- ━━ TBFJ002G：リコール詳細（AZ17経由）━━
    LEFT JOIN TBFJ002G FJ2_AZ
        ON  FJ2_AZ.CD_KAISYA = FJ1_AZ.CD_KAISYA
        AND FJ2_AZ.NO_SEIRI  = FJ1_AZ.NO_SEIRI


    -- ━━ TBFJ001G：リコール案件（TC05経由）━━
    LEFT JOIN TBFJ001G FJ1_TC
        ON  FJ1_TC.CD_KAISYA   = TC05.CD_KAISYA
        AND FJ1_TC.MJ_FRAMEKAT = SUBSTR(TC05.MJ_FRAMEKAT,1,6)
        AND FJ1_TC.NO_FRAME    = SUBSTR(TC05.NO_FRAME,3)

    -- ━━ TBFJ002G：リコール詳細（TC05経由）━━
    LEFT JOIN TBFJ002G FJ2_TC
        ON  FJ2_TC.CD_KAISYA = FJ1_TC.CD_KAISYA
        AND FJ2_TC.NO_SEIRI  = FJ1_TC.NO_SEIRI


WHERE
    (S.CD_KAISYA, S.CD_TENPO) IN (<searchCondition>)
    AND GREATEST(
        NVL(S.DT_KOSIN,  TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(SR.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S2.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S3.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
    ) BETWEEN TO_DATE(:DD_LastupdateFrom, 'YYYY/MM/DD HH24:MI:SS')
          AND TO_DATE(:DD_LastupdateTo,   'YYYY/MM/DD HH24:MI:SS')
    AND (
        S.DT_NYUUKOYT >= TO_DATE(:DD_CurrentDate || '00:00:00', 'YYYY/MM/DD HH24:MI:SS')
        OR
        S.DT_SYUKOYT  >= TO_DATE(:DD_CurrentDate || '00:00:00', 'YYYY/MM/DD HH24:MI:SS')
    )
    AND S.MJ_SAKUJYO = '0'
    AND S.KB_NOUSYA  <> '9'
    AND S.KB_CANCEL  = '0'
    AND SR.CD_YOYKMSAI IS NOT NULL
ORDER BY
    S.DT_KOSIN";

            return template
                .Replace("<searchCondition>", string.Join(", ", searchConditions))
                .Replace(":DD_LastupdateFrom", "'" + ddLastupdateFrom + "'")
                .Replace(":DD_LastupdateTo", "'" + ddLastupdateTo + "'")
                .Replace(":DD_CurrentDate", "'" + ddCurrentDate + "'");
        }

        /// <summary>
        /// 指定テーブルのプレフィックスで列を抽出し、CD_HANBAITEN を付加してMERGEする。
        /// （テーブル名＝プレフィックス名 の標準テーブル向けヘルパー）
        /// </summary>
        private void MergeWithHanbaitenCd(
            string tableName,
            Dictionary<string, string> row,
            string hanbaitenCd)
        {
            var cols = ExtractColumnsForPrefix(row, tableName);
            if (cols.Count > 0)
            {
                cols["CD_HANBAITEN"] = hanbaitenCd;
                if (TableDateCols.ContainsKey(tableName))
                {
                    cols["TM_JIKKOU"] = null;
                    cols["TM_TORIKOMI"] = null;
                }
                MergeHaramochiTable(tableName, cols);
            }
        }

        /// <summary>
        /// 行データから指定キーの値を安全に取得する（存在しない場合は null）。
        /// </summary>
        private static string GetVal(Dictionary<string, string> row, string key)
        {
            string val;
            row.TryGetValue(key, out val);
            return val;
        }

        // =====================================================================
        //  SQL②の実装（TBAZ006M：顧客担当者）
        // =====================================================================

        /// <summary>
        /// SQL②：顧客担当者テーブル（TBAZ006M）を腹持ちDBへMERGEする。
        /// TBAZ006M は INNER JOIN なので全行に有効な PK 値が存在する。
        /// </summary>
        private void ExecuteSql2(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string sql = BuildSql2(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);
            string json = GetFuriwakeData(sql);
            var rows = ParseFuriwakeResult(json);

            string hanbaitenCd = this.DbContext.HanbaitenCd;

            foreach (var row in rows)
            {
                MergeWithHanbaitenCd("TBAZ006M", row, hanbaitenCd);
            }
        }

        /// <summary>
        /// SQL②クエリを構築する。
        /// TBAZ006M を INNER JOIN し、7列を取得する。
        /// WHERE 条件は SQL① と同一。
        /// </summary>
        private string BuildSql2(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string template = @"SELECT
    -- ■ TBAZ006M（AZ6）全列
    AZ6.CD_KAISYA   AS TBAZ006M_CD_KAISYA
    , AZ6.CD_OKYAKU   AS TBAZ006M_CD_OKYAKU
    , AZ6.KB_TANTOBUN AS TBAZ006M_KB_TANTOBUN
    , AZ6.CD_STAFFTEN AS TBAZ006M_CD_STAFFTEN
    , AZ6.CD_STAFF    AS TBAZ006M_CD_STAFF
    , AZ6.CD_SVTENPO  AS TBAZ006M_CD_SVTENPO
    , AZ6.DT_KOSIN    AS TBAZ006M_DT_KOSIN

FROM TBSA001G S

    -- ━━ TBSA005G：KB_KOUTEI='2'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT
            CD_KAISYA
            , CD_TENPO
            , NO_YOYAKUID
            , DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '2'
        AND    MJ_SAKUJYO = '0'
    ) S2
        ON  S2.CD_KAISYA   = S.CD_KAISYA
        AND S2.CD_TENPO    = S.CD_TENPO
        AND S2.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：KB_KOUTEI='3'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT
            CD_KAISYA
            , CD_TENPO
            , NO_YOYAKUID
            , DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '3'
        AND    MJ_SAKUJYO = '0'
    ) S3
        ON  S3.CD_KAISYA   = S.CD_KAISYA
        AND S3.CD_TENPO    = S.CD_TENPO
        AND S3.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：KB_NOUSYA='0' 向け先頭作業順集約（S5）━━
    LEFT JOIN (
        SELECT
            G005.CD_KAISYA
            , G005.CD_TENPO
            , G005.NO_YOYAKUID
            , MIN(G005.NO_SAGYJUN) NO_SAGYJUN
            , MIN(G005.DT_SIYOST)  DT_SIYOST
            , MAX(G005.DT_SIYOED)  DT_SIYOED
        FROM   TBSA001G G001
        LEFT JOIN TBSA005G G005
            ON  G001.CD_KAISYA   = G005.CD_KAISYA
            AND G001.CD_TENPO    = G005.CD_TENPO
            AND G001.NO_YOYAKUID = G005.NO_YOYAKUID
        WHERE  G001.KB_NOUSYA  = '0'
        AND    G001.MJ_SAKUJYO = '0'
        AND    G005.MJ_SAKUJYO = '0'
        GROUP BY
            G005.CD_KAISYA
            , G005.CD_TENPO
            , G005.NO_YOYAKUID
            , TO_CHAR(G005.DT_SIYOST, 'YYYYMMDD')
    ) S5
        ON  S5.CD_KAISYA   = S.CD_KAISYA
        AND S5.CD_TENPO    = S.CD_TENPO
        AND S5.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：代表明細行（SR）━━
    LEFT JOIN TBSA005G SR
        ON  SR.CD_KAISYA   = S.CD_KAISYA
        AND SR.CD_TENPO    = S.CD_TENPO
        AND SR.NO_YOYAKUID = S.NO_YOYAKUID
        AND SR.MJ_SAKUJYO  = '0'
        AND SR.NO_SAGYJUN  = NVL(S5.NO_SAGYJUN, '1')

    -- ━━ TBAZ006M：顧客担当者 ━━
    JOIN TBAZ006M AZ6
        ON  AZ6.CD_KAISYA = S.CD_KAISYA
        AND AZ6.CD_OKYAKU = S.CD_OKYAKU

WHERE
    (S.CD_KAISYA, S.CD_TENPO) IN (<searchCondition>)
    AND GREATEST(
        NVL(S.DT_KOSIN,  TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(SR.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S2.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S3.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
    ) BETWEEN TO_DATE(:DD_LastupdateFrom, 'YYYY/MM/DD HH24:MI:SS')
          AND TO_DATE(:DD_LastupdateTo,   'YYYY/MM/DD HH24:MI:SS')
    AND (
        S.DT_NYUUKOYT >= TO_DATE(:DD_CurrentDate || '00:00:00', 'YYYY/MM/DD HH24:MI:SS')
        OR
        S.DT_SYUKOYT  >= TO_DATE(:DD_CurrentDate || '00:00:00', 'YYYY/MM/DD HH24:MI:SS')
    )
    AND S.MJ_SAKUJYO = '0'
    AND S.KB_NOUSYA  <> '9'
    AND S.KB_CANCEL  = '0'
    AND SR.CD_YOYKMSAI IS NOT NULL
ORDER BY
    S.DT_KOSIN";

            return template
                .Replace("<searchCondition>", string.Join(", ", searchConditions))
                .Replace(":DD_LastupdateFrom", "'" + ddLastupdateFrom + "'")
                .Replace(":DD_LastupdateTo", "'" + ddLastupdateTo + "'")
                .Replace(":DD_CurrentDate", "'" + ddCurrentDate + "'");
        }

        // =====================================================================
        //  SQL③の実装（TBAZ016M：家族情報）
        // =====================================================================

        /// <summary>
        /// SQL③：家族情報テーブル（TBAZ016M）を腹持ちDBへMERGEする。
        /// TBAZ016M は INNER JOIN なので全行に有効な PK 値が存在する。
        /// </summary>
        private void ExecuteSql3(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string sql = BuildSql3(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);
            string json = GetFuriwakeData(sql);
            var rows = ParseFuriwakeResult(json);

            string hanbaitenCd = this.DbContext.HanbaitenCd;

            foreach (var row in rows)
            {
                MergeWithHanbaitenCd("TBAZ016M", row, hanbaitenCd);
            }
        }

        /// <summary>
        /// SQL③クエリを構築する。
        /// TBAZ016M を INNER JOIN し、9列を取得する。
        /// WHERE 条件は SQL① と同一。
        /// </summary>
        private string BuildSql3(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string template = @"SELECT
    -- ■ TBAZ016M（AZ16）全列
    AZ16.CD_KAISYA      AS TBAZ016M_CD_KAISYA
    , AZ16.CD_OKYAKU    AS TBAZ016M_CD_OKYAKU
    , AZ16.NO_TABLE     AS TBAZ016M_NO_TABLE
    , AZ16.KJ_SEIMEI    AS TBAZ016M_KJ_SEIMEI
    , AZ16.DD_SEINEN    AS TBAZ016M_DD_SEINEN
    , AZ16.CD_ZOKUGARA  AS TBAZ016M_CD_ZOKUGARA
    , AZ16.KB_MENKYOUM  AS TBAZ016M_KB_MENKYOUM
    , AZ16.KB_SYOKUUMU  AS TBAZ016M_KB_SYOKUUMU
    , AZ16.DT_KOSIN     AS TBAZ016M_DT_KOSIN

FROM TBSA001G S

    -- ━━ TBSA005G：KB_KOUTEI='2'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT
            CD_KAISYA
            , CD_TENPO
            , NO_YOYAKUID
            , DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '2'
        AND    MJ_SAKUJYO = '0'
    ) S2
        ON  S2.CD_KAISYA   = S.CD_KAISYA
        AND S2.CD_TENPO    = S.CD_TENPO
        AND S2.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：KB_KOUTEI='3'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT
            CD_KAISYA
            , CD_TENPO
            , NO_YOYAKUID
            , DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '3'
        AND    MJ_SAKUJYO = '0'
    ) S3
        ON  S3.CD_KAISYA   = S.CD_KAISYA
        AND S3.CD_TENPO    = S.CD_TENPO
        AND S3.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：KB_NOUSYA='0' 向け先頭作業順集約（S5）━━
    LEFT JOIN (
        SELECT
            G005.CD_KAISYA
            , G005.CD_TENPO
            , G005.NO_YOYAKUID
            , MIN(G005.NO_SAGYJUN) NO_SAGYJUN
            , MIN(G005.DT_SIYOST)  DT_SIYOST
            , MAX(G005.DT_SIYOED)  DT_SIYOED
        FROM   TBSA001G G001
        LEFT JOIN TBSA005G G005
            ON  G001.CD_KAISYA   = G005.CD_KAISYA
            AND G001.CD_TENPO    = G005.CD_TENPO
            AND G001.NO_YOYAKUID = G005.NO_YOYAKUID
        WHERE  G001.KB_NOUSYA  = '0'
        AND    G001.MJ_SAKUJYO = '0'
        AND    G005.MJ_SAKUJYO = '0'
        GROUP BY
            G005.CD_KAISYA
            , G005.CD_TENPO
            , G005.NO_YOYAKUID
            , TO_CHAR(G005.DT_SIYOST, 'YYYYMMDD')
    ) S5
        ON  S5.CD_KAISYA   = S.CD_KAISYA
        AND S5.CD_TENPO    = S.CD_TENPO
        AND S5.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：代表明細行（SR）━━
    LEFT JOIN TBSA005G SR
        ON  SR.CD_KAISYA   = S.CD_KAISYA
        AND SR.CD_TENPO    = S.CD_TENPO
        AND SR.NO_YOYAKUID = S.NO_YOYAKUID
        AND SR.MJ_SAKUJYO  = '0'
        AND SR.NO_SAGYJUN  = NVL(S5.NO_SAGYJUN, '1')

    -- ━━ TBAZ016M：家族情報 ━━
    JOIN TBAZ016M AZ16
        ON  AZ16.CD_KAISYA = S.CD_KAISYA
        AND AZ16.CD_OKYAKU = S.CD_OKYAKU

WHERE
    (S.CD_KAISYA, S.CD_TENPO) IN (<searchCondition>)
    AND GREATEST(
        NVL(S.DT_KOSIN,  TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(SR.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S2.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S3.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
    ) BETWEEN TO_DATE(:DD_LastupdateFrom, 'YYYY/MM/DD HH24:MI:SS')
          AND TO_DATE(:DD_LastupdateTo,   'YYYY/MM/DD HH24:MI:SS')
    AND (
        S.DT_NYUUKOYT >= TO_DATE(:DD_CurrentDate || '00:00:00', 'YYYY/MM/DD HH24:MI:SS')
        OR
        S.DT_SYUKOYT  >= TO_DATE(:DD_CurrentDate || '00:00:00', 'YYYY/MM/DD HH24:MI:SS')
    )
    AND S.MJ_SAKUJYO = '0'
    AND S.KB_NOUSYA  <> '9'
    AND S.KB_CANCEL  = '0'
    AND SR.CD_YOYKMSAI IS NOT NULL
ORDER BY
    S.DT_KOSIN";

            return template
                .Replace("<searchCondition>", string.Join(", ", searchConditions))
                .Replace(":DD_LastupdateFrom", "'" + ddLastupdateFrom + "'")
                .Replace(":DD_LastupdateTo", "'" + ddLastupdateTo + "'")
                .Replace(":DD_CurrentDate", "'" + ddCurrentDate + "'");
        }

        // =====================================================================
        //  SQL④の実装（TBTEC10G：TEC家族情報）
        // =====================================================================

        /// <summary>
        /// SQL④：TEC家族情報テーブル（TBTEC10G）を腹持ちDBへMERGEする。
        /// TBTEC10G は INNER JOIN なので全行に有効な PK 値が存在する。
        /// </summary>
        private void ExecuteSql4(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string sql = BuildSql4(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);
            string json = GetFuriwakeData(sql);
            var rows = ParseFuriwakeResult(json);

            string hanbaitenCd = this.DbContext.HanbaitenCd;

            foreach (var row in rows)
            {
                MergeWithHanbaitenCd("TBTEC10G", row, hanbaitenCd);
            }
        }

        /// <summary>
        /// SQL④クエリを構築する。
        /// TBTEC10G を INNER JOIN し、16列を取得する。
        /// WHERE 条件は SQL① と同一。
        /// </summary>
        private string BuildSql4(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string template = @"SELECT
    -- ■ TBTEC10G（TC10）全列
    TC10.CD_KAISYA      AS TBTEC10G_CD_KAISYA
    , TC10.CD_OKYAKU    AS TBTEC10G_CD_OKYAKU
    , TC10.NO_TABLE     AS TBTEC10G_NO_TABLE
    , TC10.KJ_SEIMEI    AS TBTEC10G_KJ_SEIMEI
    , TC10.DD_SEINEN    AS TBTEC10G_DD_SEINEN
    , TC10.CD_ZOKUGARA  AS TBTEC10G_CD_ZOKUGARA
    , TC10.KB_MENKYOUM  AS TBTEC10G_KB_MENKYOUM
    , TC10.KB_SYOKUUMU  AS TBTEC10G_KB_SYOKUUMU
    , TC10.CD_KYUOKYAK  AS TBTEC10G_CD_KYUOKYAK
    , TC10.MJ_NAYOMASY  AS TBTEC10G_MJ_NAYOMASY
    , TC10.DT_SAKUSEI   AS TBTEC10G_DT_SAKUSEI
    , TC10.DT_KOSIN     AS TBTEC10G_DT_KOSIN
    , TC10.CD_SKSISYA   AS TBTEC10G_CD_SKSISYA
    , TC10.CD_KSNSYA    AS TBTEC10G_CD_KSNSYA
    , TC10.CD_SKSIAPP   AS TBTEC10G_CD_SKSIAPP
    , TC10.CD_KSNAPP    AS TBTEC10G_CD_KSNAPP

FROM TBSA001G S

    -- ━━ TBSA005G：KB_KOUTEI='2'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT
            CD_KAISYA
            , CD_TENPO
            , NO_YOYAKUID
            , DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '2'
        AND    MJ_SAKUJYO = '0'
    ) S2
        ON  S2.CD_KAISYA   = S.CD_KAISYA
        AND S2.CD_TENPO    = S.CD_TENPO
        AND S2.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：KB_KOUTEI='3'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT
            CD_KAISYA
            , CD_TENPO
            , NO_YOYAKUID
            , DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '3'
        AND    MJ_SAKUJYO = '0'
    ) S3
        ON  S3.CD_KAISYA   = S.CD_KAISYA
        AND S3.CD_TENPO    = S.CD_TENPO
        AND S3.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：KB_NOUSYA='0' 向け先頭作業順集約（S5）━━
    LEFT JOIN (
        SELECT
            G005.CD_KAISYA
            , G005.CD_TENPO
            , G005.NO_YOYAKUID
            , MIN(G005.NO_SAGYJUN) NO_SAGYJUN
            , MIN(G005.DT_SIYOST)  DT_SIYOST
            , MAX(G005.DT_SIYOED)  DT_SIYOED
        FROM   TBSA001G G001
        LEFT JOIN TBSA005G G005
            ON  G001.CD_KAISYA   = G005.CD_KAISYA
            AND G001.CD_TENPO    = G005.CD_TENPO
            AND G001.NO_YOYAKUID = G005.NO_YOYAKUID
        WHERE  G001.KB_NOUSYA  = '0'
        AND    G001.MJ_SAKUJYO = '0'
        AND    G005.MJ_SAKUJYO = '0'
        GROUP BY
            G005.CD_KAISYA
            , G005.CD_TENPO
            , G005.NO_YOYAKUID
            , TO_CHAR(G005.DT_SIYOST, 'YYYYMMDD')
    ) S5
        ON  S5.CD_KAISYA   = S.CD_KAISYA
        AND S5.CD_TENPO    = S.CD_TENPO
        AND S5.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：代表明細行（SR）━━
    LEFT JOIN TBSA005G SR
        ON  SR.CD_KAISYA   = S.CD_KAISYA
        AND SR.CD_TENPO    = S.CD_TENPO
        AND SR.NO_YOYAKUID = S.NO_YOYAKUID
        AND SR.MJ_SAKUJYO  = '0'
        AND SR.NO_SAGYJUN  = NVL(S5.NO_SAGYJUN, '1')

    -- ━━ TBTEC10G：家族情報（TECシステム）━━
    JOIN TBTEC10G TC10
        ON  TC10.CD_KAISYA = S.CD_KAISYA
        AND TC10.CD_OKYAKU = S.CD_OKYAKU

WHERE
    (S.CD_KAISYA, S.CD_TENPO) IN (<searchCondition>)
    AND GREATEST(
        NVL(S.DT_KOSIN,  TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(SR.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S2.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S3.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
    ) BETWEEN TO_DATE(:DD_LastupdateFrom, 'YYYY/MM/DD HH24:MI:SS')
          AND TO_DATE(:DD_LastupdateTo,   'YYYY/MM/DD HH24:MI:SS')
    AND (
        S.DT_NYUUKOYT >= TO_DATE(:DD_CurrentDate || '00:00:00', 'YYYY/MM/DD HH24:MI:SS')
        OR
        S.DT_SYUKOYT  >= TO_DATE(:DD_CurrentDate || '00:00:00', 'YYYY/MM/DD HH24:MI:SS')
    )
    AND S.MJ_SAKUJYO = '0'
    AND S.KB_NOUSYA  <> '9'
    AND S.KB_CANCEL  = '0'
    AND SR.CD_YOYKMSAI IS NOT NULL
ORDER BY
    S.DT_KOSIN";

            return template
                .Replace("<searchCondition>", string.Join(", ", searchConditions))
                .Replace(":DD_LastupdateFrom", "'" + ddLastupdateFrom + "'")
                .Replace(":DD_LastupdateTo", "'" + ddLastupdateTo + "'")
                .Replace(":DD_CurrentDate", "'" + ddCurrentDate + "'");
        }

        // =====================================================================
        //  SQL⑤の実装（TBTEC00G：TEC重要メモ）
        // =====================================================================

        /// <summary>
        /// SQL⑤：TEC重要メモテーブル（TBTEC00G）を腹持ちDBへMERGEする。
        /// TBTEC00G は INNER JOIN なので全行に有効な PK 値が存在する。
        /// </summary>
        private void ExecuteSql5(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string sql = BuildSql5(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);
            string json = GetFuriwakeData(sql);
            var rows = ParseFuriwakeResult(json);

            string hanbaitenCd = this.DbContext.HanbaitenCd;

            foreach (var row in rows)
            {
                MergeWithHanbaitenCd("TBTEC00G", row, hanbaitenCd);
            }
        }

        /// <summary>
        /// SQL⑤クエリを構築する。
        /// TBTEC00G を INNER JOIN し、15列を取得する。
        /// WHERE 条件は SQL① と同一。
        /// </summary>
        private string BuildSql5(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string template = @"SELECT
    -- ■ TBTEC00G（TC00）全列
    TC00.CD_KAISYA      AS TBTEC00G_CD_KAISYA
    , TC00.CD_OKYAKU    AS TBTEC00G_CD_OKYAKU
    , TC00.CD_ZYUYOMEM  AS TBTEC00G_CD_ZYUYOMEM
    , TC00.MJ_ZYUYOMEM  AS TBTEC00G_MJ_ZYUYOMEM
    , TC00.DD_JYMTKYMD  AS TBTEC00G_DD_JYMTKYMD
    , TC00.TM_SAKUSEI   AS TBTEC00G_TM_SAKUSEI
    , TC00.CD_WRITESTF  AS TBTEC00G_CD_WRITESTF
    , TC00.CD_KYUOKYAK  AS TBTEC00G_CD_KYUOKYAK
    , TC00.MJ_NAYOMASY  AS TBTEC00G_MJ_NAYOMASY
    , TC00.DT_SAKUSEI   AS TBTEC00G_DT_SAKUSEI
    , TC00.DT_KOSIN     AS TBTEC00G_DT_KOSIN
    , TC00.CD_SKSISYA   AS TBTEC00G_CD_SKSISYA
    , TC00.CD_KSNSYA    AS TBTEC00G_CD_KSNSYA
    , TC00.CD_SKSIAPP   AS TBTEC00G_CD_SKSIAPP
    , TC00.CD_KSNAPP    AS TBTEC00G_CD_KSNAPP

FROM TBSA001G S

    -- ━━ TBSA005G：KB_KOUTEI='2'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT
            CD_KAISYA
            , CD_TENPO
            , NO_YOYAKUID
            , DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '2'
        AND    MJ_SAKUJYO = '0'
    ) S2
        ON  S2.CD_KAISYA   = S.CD_KAISYA
        AND S2.CD_TENPO    = S.CD_TENPO
        AND S2.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：KB_KOUTEI='3'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT
            CD_KAISYA
            , CD_TENPO
            , NO_YOYAKUID
            , DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '3'
        AND    MJ_SAKUJYO = '0'
    ) S3
        ON  S3.CD_KAISYA   = S.CD_KAISYA
        AND S3.CD_TENPO    = S.CD_TENPO
        AND S3.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：KB_NOUSYA='0' 向け先頭作業順集約（S5）━━
    LEFT JOIN (
        SELECT
            G005.CD_KAISYA
            , G005.CD_TENPO
            , G005.NO_YOYAKUID
            , MIN(G005.NO_SAGYJUN) NO_SAGYJUN
            , MIN(G005.DT_SIYOST)  DT_SIYOST
            , MAX(G005.DT_SIYOED)  DT_SIYOED
        FROM   TBSA001G G001
        LEFT JOIN TBSA005G G005
            ON  G001.CD_KAISYA   = G005.CD_KAISYA
            AND G001.CD_TENPO    = G005.CD_TENPO
            AND G001.NO_YOYAKUID = G005.NO_YOYAKUID
        WHERE  G001.KB_NOUSYA  = '0'
        AND    G001.MJ_SAKUJYO = '0'
        AND    G005.MJ_SAKUJYO = '0'
        GROUP BY
            G005.CD_KAISYA
            , G005.CD_TENPO
            , G005.NO_YOYAKUID
            , TO_CHAR(G005.DT_SIYOST, 'YYYYMMDD')
    ) S5
        ON  S5.CD_KAISYA   = S.CD_KAISYA
        AND S5.CD_TENPO    = S.CD_TENPO
        AND S5.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：代表明細行（SR）━━
    LEFT JOIN TBSA005G SR
        ON  SR.CD_KAISYA   = S.CD_KAISYA
        AND SR.CD_TENPO    = S.CD_TENPO
        AND SR.NO_YOYAKUID = S.NO_YOYAKUID
        AND SR.MJ_SAKUJYO  = '0'
        AND SR.NO_SAGYJUN  = NVL(S5.NO_SAGYJUN, '1')

    -- ━━ TBTEC00G：TECシステム重要メモ ━━
    JOIN TBTEC00G TC00
        ON  TC00.CD_KAISYA = S.CD_KAISYA
        AND TC00.CD_OKYAKU = S.CD_OKYAKU

WHERE
    (S.CD_KAISYA, S.CD_TENPO) IN (<searchCondition>)
    AND GREATEST(
        NVL(S.DT_KOSIN,  TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(SR.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S2.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S3.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
    ) BETWEEN TO_DATE(:DD_LastupdateFrom, 'YYYY/MM/DD HH24:MI:SS')
          AND TO_DATE(:DD_LastupdateTo,   'YYYY/MM/DD HH24:MI:SS')
    AND (
        S.DT_NYUUKOYT >= TO_DATE(:DD_CurrentDate || '00:00:00', 'YYYY/MM/DD HH24:MI:SS')
        OR
        S.DT_SYUKOYT  >= TO_DATE(:DD_CurrentDate || '00:00:00', 'YYYY/MM/DD HH24:MI:SS')
    )
    AND S.MJ_SAKUJYO = '0'
    AND S.KB_NOUSYA  <> '9'
    AND S.KB_CANCEL  = '0'
    AND SR.CD_YOYKMSAI IS NOT NULL
ORDER BY
    S.DT_KOSIN";

            return template
                .Replace("<searchCondition>", string.Join(", ", searchConditions))
                .Replace(":DD_LastupdateFrom", "'" + ddLastupdateFrom + "'")
                .Replace(":DD_LastupdateTo", "'" + ddLastupdateTo + "'")
                .Replace(":DD_CurrentDate", "'" + ddCurrentDate + "'");
        }

        // =====================================================================
        //  SQL⑥の実装（TBTLC41G：ai21@登録ＮＯのみ客重要メモＤＢ）
        // =====================================================================

        /// <summary>
        /// SQL⑥：ai21@登録ＮＯのみ客重要メモＤＢ（TBTLC41G）を腹持ちDBへMERGEする。
        /// TBTLC41G は INNER JOIN なので全行に有効な PK 値が存在する。
        /// </summary>
        private void ExecuteSql6(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string sql = BuildSql6(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);
            string json = GetFuriwakeData(sql);
            var rows = ParseFuriwakeResult(json);

            string hanbaitenCd = this.DbContext.HanbaitenCd;

            foreach (var row in rows)
            {
                MergeWithHanbaitenCd("TBTLC41G", row, hanbaitenCd);
            }
        }

        /// <summary>
        /// SQL⑥クエリを構築する。
        /// TBTLC41G を INNER JOIN し、16列を取得する。
        /// WHERE 条件は SQL① と同一。
        /// </summary>
        private string BuildSql6(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string template = @"SELECT
    -- ■ TBTLC41G（TLC）全列
    TLC.CD_KAISYA       AS TBTLC41G_CD_KAISYA
    , TLC.CD_NORIKUSI   AS TBTLC41G_CD_NORIKUSI
    , TLC.KB_NOSYASYU   AS TBTLC41G_KB_NOSYASYU
    , TLC.CD_NOGYOTAI   AS TBTLC41G_CD_NOGYOTAI
    , TLC.NO_NOSEIRI    AS TBTLC41G_NO_NOSEIRI
    , TLC.CD_ZYUYOMEM   AS TBTLC41G_CD_ZYUYOMEM
    , TLC.MJ_ZYUYOMEM   AS TBTLC41G_MJ_ZYUYOMEM
    , TLC.DD_JYMTKYMD   AS TBTLC41G_DD_JYMTKYMD
    , TLC.TM_SAKUSEI    AS TBTLC41G_TM_SAKUSEI
    , TLC.CD_WRITESTF   AS TBTLC41G_CD_WRITESTF
    , TLC.DT_SAKUSEI    AS TBTLC41G_DT_SAKUSEI
    , TLC.DT_KOSIN      AS TBTLC41G_DT_KOSIN
    , TLC.CD_SKSISYA    AS TBTLC41G_CD_SKSISYA
    , TLC.CD_KSNSYA     AS TBTLC41G_CD_KSNSYA
    , TLC.CD_SKSIAPP    AS TBTLC41G_CD_SKSIAPP
    , TLC.CD_KSNAPP     AS TBTLC41G_CD_KSNAPP

FROM TBSA001G S

    -- ━━ TBSA005G：KB_KOUTEI='2'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT
            CD_KAISYA
            , CD_TENPO
            , NO_YOYAKUID
            , DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '2'
        AND    MJ_SAKUJYO = '0'
    ) S2
        ON  S2.CD_KAISYA   = S.CD_KAISYA
        AND S2.CD_TENPO    = S.CD_TENPO
        AND S2.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：KB_KOUTEI='3'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT
            CD_KAISYA
            , CD_TENPO
            , NO_YOYAKUID
            , DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '3'
        AND    MJ_SAKUJYO = '0'
    ) S3
        ON  S3.CD_KAISYA   = S.CD_KAISYA
        AND S3.CD_TENPO    = S.CD_TENPO
        AND S3.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：KB_NOUSYA='0' 向け先頭作業順集約（S5）━━
    LEFT JOIN (
        SELECT
            G005.CD_KAISYA
            , G005.CD_TENPO
            , G005.NO_YOYAKUID
            , MIN(G005.NO_SAGYJUN) NO_SAGYJUN
            , MIN(G005.DT_SIYOST)  DT_SIYOST
            , MAX(G005.DT_SIYOED)  DT_SIYOED
        FROM   TBSA001G G001
        LEFT JOIN TBSA005G G005
            ON  G001.CD_KAISYA   = G005.CD_KAISYA
            AND G001.CD_TENPO    = G005.CD_TENPO
            AND G001.NO_YOYAKUID = G005.NO_YOYAKUID
        WHERE  G001.KB_NOUSYA  = '0'
        AND    G001.MJ_SAKUJYO = '0'
        AND    G005.MJ_SAKUJYO = '0'
        GROUP BY
            G005.CD_KAISYA
            , G005.CD_TENPO
            , G005.NO_YOYAKUID
            , TO_CHAR(G005.DT_SIYOST, 'YYYYMMDD')
    ) S5
        ON  S5.CD_KAISYA   = S.CD_KAISYA
        AND S5.CD_TENPO    = S.CD_TENPO
        AND S5.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：代表明細行（SR）━━
    LEFT JOIN TBSA005G SR
        ON  SR.CD_KAISYA   = S.CD_KAISYA
        AND SR.CD_TENPO    = S.CD_TENPO
        AND SR.NO_YOYAKUID = S.NO_YOYAKUID
        AND SR.MJ_SAKUJYO  = '0'
        AND SR.NO_SAGYJUN  = NVL(S5.NO_SAGYJUN, '1')

    -- ━━ TBTLC41G：ai21@登録ＮＯのみ客重要メモＤＢ ━━
    JOIN TBTLC41G TLC
        ON  TLC.CD_KAISYA   = S.CD_KAISYA
        AND TLC.CD_NORIKUSI = S.CD_NORIKUSI
        AND TLC.KB_NOSYASYU = S.KB_NOSYASYU
        AND TLC.CD_NOGYOTAI = S.CD_NOGYOTAI
        AND TLC.NO_NOSEIRI  = S.NO_NOSEIRI

WHERE
    (S.CD_KAISYA, S.CD_TENPO) IN (<searchCondition>)
    AND GREATEST(
        NVL(S.DT_KOSIN,  TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(SR.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S2.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S3.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
    ) BETWEEN TO_DATE(:DD_LastupdateFrom, 'YYYY/MM/DD HH24:MI:SS')
          AND TO_DATE(:DD_LastupdateTo,   'YYYY/MM/DD HH24:MI:SS')
    AND (
        S.DT_NYUUKOYT >= TO_DATE(:DD_CurrentDate || '00:00:00', 'YYYY/MM/DD HH24:MI:SS')
        OR
        S.DT_SYUKOYT  >= TO_DATE(:DD_CurrentDate || '00:00:00', 'YYYY/MM/DD HH24:MI:SS')
    )
    AND S.MJ_SAKUJYO = '0'
    AND S.KB_NOUSYA  <> '9'
    AND S.KB_CANCEL  = '0'
    AND SR.CD_YOYKMSAI IS NOT NULL
ORDER BY
    S.DT_KOSIN";

            return template
                .Replace("<searchCondition>", string.Join(", ", searchConditions))
                .Replace(":DD_LastupdateFrom", "'" + ddLastupdateFrom + "'")
                .Replace(":DD_LastupdateTo", "'" + ddLastupdateTo + "'")
                .Replace(":DD_CurrentDate", "'" + ddCurrentDate + "'");
        }

        // =====================================================================
        //  SQL⑦の実装（TBAZ086M：ＣＰＯ情報ＤＢ）
        // =====================================================================

        /// <summary>
        /// SQL⑦：ＣＰＯ情報ＤＢ（TBAZ086M）を腹持ちDBへMERGEする。
        /// SQL①では TBAZ086M を LEFT JOIN していたが、本SQLでは INNER JOIN に変更し
        /// TBAZ086M が存在する行のみ取得する。
        /// PK に NO_CYUMON が含まれるため、1予約につき複数行返る場合がある。
        /// </summary>
        private void ExecuteSql7(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string sql = BuildSql7(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);
            string json = GetFuriwakeData(sql);
            var rows = ParseFuriwakeResult(json);

            string hanbaitenCd = this.DbContext.HanbaitenCd;

            foreach (var row in rows)
            {
                MergeWithHanbaitenCd("TBAZ086M", row, hanbaitenCd);
            }
        }

        /// <summary>
        /// SQL⑦クエリを構築する。
        /// TBAZ086M を INNER JOIN し、14列を取得する。
        /// SQL①.sql の TBAZ086M SELECT列・JOIN条件をそのまま流用。
        /// WHERE 条件は SQL① と同一。
        /// </summary>
        private string BuildSql7(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string template = @"SELECT
    -- ■ TBAZ086M（AZ86）全列
    AZ86.CD_KAISYA    AS TBAZ086M_CD_KAISYA
    , AZ86.CD_OKYAKU  AS TBAZ086M_CD_OKYAKU
    , AZ86.CD_NORIKUSI AS TBAZ086M_CD_NORIKUSI
    , AZ86.KB_NOSYASYU AS TBAZ086M_KB_NOSYASYU
    , AZ86.CD_NOGYOTAI AS TBAZ086M_CD_NOGYOTAI
    , AZ86.NO_NOSEIRI  AS TBAZ086M_NO_NOSEIRI
    , AZ86.NO_CYUMON   AS TBAZ086M_NO_CYUMON
    , AZ86.DD_CPOKISAN AS TBAZ086M_DD_CPOKISAN
    , AZ86.CD_URITENPO AS TBAZ086M_CD_URITENPO
    , AZ86.CD_21SYAMEI AS TBAZ086M_CD_21SYAMEI
    , AZ86.MJ_FRAMEKAT AS TBAZ086M_MJ_FRAMEKAT
    , AZ86.NO_FRAME    AS TBAZ086M_NO_FRAME
    , AZ86.DT_KOSIN    AS TBAZ086M_DT_KOSIN
    , AZ86.DD_CPOMPCYU AS TBAZ086M_DD_CPOMPCYU

FROM TBSA001G S

    -- ━━ TBSA005G：KB_KOUTEI='2'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT
            CD_KAISYA
            , CD_TENPO
            , NO_YOYAKUID
            , DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '2'
        AND    MJ_SAKUJYO = '0'
    ) S2
        ON  S2.CD_KAISYA   = S.CD_KAISYA
        AND S2.CD_TENPO    = S.CD_TENPO
        AND S2.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：KB_KOUTEI='3'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT
            CD_KAISYA
            , CD_TENPO
            , NO_YOYAKUID
            , DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '3'
        AND    MJ_SAKUJYO = '0'
    ) S3
        ON  S3.CD_KAISYA   = S.CD_KAISYA
        AND S3.CD_TENPO    = S.CD_TENPO
        AND S3.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：KB_NOUSYA='0' 向け先頭作業順集約（S5）━━
    LEFT JOIN (
        SELECT
            G005.CD_KAISYA
            , G005.CD_TENPO
            , G005.NO_YOYAKUID
            , MIN(G005.NO_SAGYJUN) NO_SAGYJUN
            , MIN(G005.DT_SIYOST)  DT_SIYOST
            , MAX(G005.DT_SIYOED)  DT_SIYOED
        FROM   TBSA001G G001
        LEFT JOIN TBSA005G G005
            ON  G001.CD_KAISYA   = G005.CD_KAISYA
            AND G001.CD_TENPO    = G005.CD_TENPO
            AND G001.NO_YOYAKUID = G005.NO_YOYAKUID
        WHERE  G001.KB_NOUSYA  = '0'
        AND    G001.MJ_SAKUJYO = '0'
        AND    G005.MJ_SAKUJYO = '0'
        GROUP BY
            G005.CD_KAISYA
            , G005.CD_TENPO
            , G005.NO_YOYAKUID
            , TO_CHAR(G005.DT_SIYOST, 'YYYYMMDD')
    ) S5
        ON  S5.CD_KAISYA   = S.CD_KAISYA
        AND S5.CD_TENPO    = S.CD_TENPO
        AND S5.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：代表明細行（SR）━━
    LEFT JOIN TBSA005G SR
        ON  SR.CD_KAISYA   = S.CD_KAISYA
        AND SR.CD_TENPO    = S.CD_TENPO
        AND SR.NO_YOYAKUID = S.NO_YOYAKUID
        AND SR.MJ_SAKUJYO  = '0'
        AND SR.NO_SAGYJUN  = NVL(S5.NO_SAGYJUN, '1')

    -- ━━ TBAZ086M：ＣＰＯ情報ＤＢ ━━
    JOIN TBAZ086M AZ86
        ON  AZ86.CD_KAISYA   = S.CD_KAISYA
        AND AZ86.CD_OKYAKU   = S.CD_OKYAKU
        AND AZ86.CD_NORIKUSI = S.CD_NORIKUSI
        AND AZ86.KB_NOSYASYU = S.KB_NOSYASYU
        AND AZ86.CD_NOGYOTAI = S.CD_NOGYOTAI
        AND AZ86.NO_NOSEIRI  = S.NO_NOSEIRI

WHERE
    (S.CD_KAISYA, S.CD_TENPO) IN (<searchCondition>)
    AND GREATEST(
        NVL(S.DT_KOSIN,  TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(SR.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S2.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S3.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
    ) BETWEEN TO_DATE(:DD_LastupdateFrom, 'YYYY/MM/DD HH24:MI:SS')
          AND TO_DATE(:DD_LastupdateTo,   'YYYY/MM/DD HH24:MI:SS')
    AND (
        S.DT_NYUUKOYT >= TO_DATE(:DD_CurrentDate || '00:00:00', 'YYYY/MM/DD HH24:MI:SS')
        OR
        S.DT_SYUKOYT  >= TO_DATE(:DD_CurrentDate || '00:00:00', 'YYYY/MM/DD HH24:MI:SS')
    )
    AND S.MJ_SAKUJYO = '0'
    AND S.KB_NOUSYA  <> '9'
    AND S.KB_CANCEL  = '0'
    AND SR.CD_YOYKMSAI IS NOT NULL
ORDER BY
    S.DT_KOSIN";

            return template
                .Replace("<searchCondition>", string.Join(", ", searchConditions))
                .Replace(":DD_LastupdateFrom", "'" + ddLastupdateFrom + "'")
                .Replace(":DD_LastupdateTo", "'" + ddLastupdateTo + "'")
                .Replace(":DD_CurrentDate", "'" + ddCurrentDate + "'");
        }

        // =====================================================================
        //  SQL⑧の実装（TBFY205M：リコール展開名称ＤＢ）
        // =====================================================================

        /// <summary>
        /// SQL⑧：リコール展開名称ＤＢル（TBFY205M）を腹持ちDBへMERGEする。
        /// SQL①では TBFY205M を（CD_KAISYA, MJ_FRAMEKAT）のみでJOINしていたため
        /// 1:多 JOIN による行数爆発が発生していた。本SQLでは TBFJ001G 経由で
        /// NO_SEIRI を特定してからJOINすることで行数爆発を解消する。
        /// 接続パス:
        ///   AZ17経由: TBSA001G → TBAZ017M → TBFJ001G → TBFY205M
        ///   TC05経由: TBSA001G → TBTEC05G → TBFJ001G → TBFY205M
        /// UNION で両ルートをまとめ DISTINCT で重複排除する。
        /// </summary>
        private void ExecuteSql8(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string sql = BuildSql8(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);
            string json = GetFuriwakeData(sql);
            var rows = ParseFuriwakeResult(json);

            string hanbaitenCd = this.DbContext.HanbaitenCd;

            foreach (var row in rows)
            {
                MergeWithHanbaitenCd("TBFY205M", row, hanbaitenCd);
            }
        }

        /// <summary>
        /// SQL⑧クエリを構築する。
        /// TBFY205M を TBFJ001G 経由（AZ17 および TC05）で取得し DISTINCT で重複排除。
        /// WHERE 条件は SQL① と同一。
        /// MJ_FRAMEKAT: TBAZ017M/TBTEC05G は CHAR(11)、TBFJ001G は CHAR(6) のため SUBSTR(x, 1, 6)
        /// NO_FRAME   : TBAZ017M/TBTEC05G は CHAR(9)、TBFJ001G は CHAR(7) のため SUBSTR(x, 3)
        /// </summary>
        private string BuildSql8(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            string searchCondition = string.Join(", ", searchConditions);
            return $@"SELECT DISTINCT
    FY2.CD_KAISYA     AS TBFY205M_CD_KAISYA
    , FY2.NO_SEIRI    AS TBFY205M_NO_SEIRI
    , FY2.KB_SIHARAI  AS TBFY205M_KB_SIHARAI
    , FY2.MJ_FRAMEKAT AS TBFY205M_MJ_FRAMEKAT
    , FY2.DD_TEKKIKST AS TBFY205M_DD_TEKKIKST
    , FY2.DD_TEKKIKED AS TBFY205M_DD_TEKKIKED
    , FY2.DD_WARNINGS AS TBFY205M_DD_WARNINGS
    , FY2.DD_SAISINUP AS TBFY205M_DD_SAISINUP

FROM TBSA001G S

    -- ━━ TBSA005G：KB_KOUTEI='2'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT CD_KAISYA, CD_TENPO, NO_YOYAKUID, DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '2'
        AND    MJ_SAKUJYO = '0'
    ) S2
        ON  S2.CD_KAISYA   = S.CD_KAISYA
        AND S2.CD_TENPO    = S.CD_TENPO
        AND S2.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：KB_KOUTEI='3'（DT_KOSIN計算用）━━
    LEFT JOIN (
        SELECT CD_KAISYA, CD_TENPO, NO_YOYAKUID, DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '3'
        AND    MJ_SAKUJYO = '0'
    ) S3
        ON  S3.CD_KAISYA   = S.CD_KAISYA
        AND S3.CD_TENPO    = S.CD_TENPO
        AND S3.NO_YOYAKUID = S.NO_YOYAKUID

    -- ━━ TBSA005G：代表明細行（SR）━━
    LEFT JOIN (
        SELECT
            G005.CD_KAISYA, G005.CD_TENPO, G005.NO_YOYAKUID
            , MIN(G005.NO_SAGYJUN) NO_SAGYJUN
        FROM   TBSA001G G001
        LEFT JOIN TBSA005G G005
            ON  G001.CD_KAISYA   = G005.CD_KAISYA
            AND G001.CD_TENPO    = G005.CD_TENPO
            AND G001.NO_YOYAKUID = G005.NO_YOYAKUID
        WHERE  G001.KB_NOUSYA  = '0'
        AND    G001.MJ_SAKUJYO = '0'
        AND    G005.MJ_SAKUJYO = '0'
        GROUP BY G005.CD_KAISYA, G005.CD_TENPO, G005.NO_YOYAKUID
            , TO_CHAR(G005.DT_SIYOST, 'YYYYMMDD')
    ) S5
        ON  S5.CD_KAISYA   = S.CD_KAISYA
        AND S5.CD_TENPO    = S.CD_TENPO
        AND S5.NO_YOYAKUID = S.NO_YOYAKUID

    LEFT JOIN TBSA005G SR
        ON  SR.CD_KAISYA   = S.CD_KAISYA
        AND SR.CD_TENPO    = S.CD_TENPO
        AND SR.NO_YOYAKUID = S.NO_YOYAKUID
        AND SR.MJ_SAKUJYO  = '0'
        AND SR.NO_SAGYJUN  = NVL(S5.NO_SAGYJUN, '1')

    -- ━━ AZ17経由: TBAZ017M → TBFJ001G → TBFY205M ━━
    JOIN TBAZ017M AZ17
        ON  AZ17.CD_KAISYA   = S.CD_KAISYA
        AND AZ17.CD_OKYAKU   = S.CD_OKYAKU
        AND AZ17.CD_NORIKUSI = S.CD_NORIKUSI
        AND AZ17.KB_NOSYASYU = S.KB_NOSYASYU
        AND AZ17.CD_NOGYOTAI = S.CD_NOGYOTAI
        AND AZ17.NO_NOSEIRI  = S.NO_NOSEIRI
    JOIN TBFJ001G FJ1
        ON  FJ1.CD_KAISYA   = AZ17.CD_KAISYA
        AND FJ1.MJ_FRAMEKAT = SUBSTR(AZ17.MJ_FRAMEKAT, 1, 6)
        AND FJ1.NO_FRAME    = SUBSTR(AZ17.NO_FRAME, 3)
    JOIN TBFY205M FY2
        ON  FY2.CD_KAISYA   = FJ1.CD_KAISYA
        AND FY2.NO_SEIRI    = FJ1.NO_SEIRI
        AND FY2.MJ_FRAMEKAT = FJ1.MJ_FRAMEKAT

WHERE
    (S.CD_KAISYA, S.CD_TENPO) IN ({searchCondition})
    AND GREATEST(
        NVL(S.DT_KOSIN,  TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(SR.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S2.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S3.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
    ) BETWEEN TO_DATE('{ddLastupdateFrom}', 'YYYY/MM/DD HH24:MI:SS')
          AND TO_DATE('{ddLastupdateTo}',   'YYYY/MM/DD HH24:MI:SS')
    AND (
        S.DT_NYUUKOYT >= TO_DATE('{ddCurrentDate}00:00:00', 'YYYY/MM/DD HH24:MI:SS')
        OR
        S.DT_SYUKOYT  >= TO_DATE('{ddCurrentDate}00:00:00', 'YYYY/MM/DD HH24:MI:SS')
    )
    AND S.MJ_SAKUJYO = '0'
    AND S.KB_NOUSYA  <> '9'
    AND S.KB_CANCEL  = '0'
    AND SR.CD_YOYKMSAI IS NOT NULL

UNION

SELECT DISTINCT
    FY2.CD_KAISYA     AS TBFY205M_CD_KAISYA
    , FY2.NO_SEIRI    AS TBFY205M_NO_SEIRI
    , FY2.KB_SIHARAI  AS TBFY205M_KB_SIHARAI
    , FY2.MJ_FRAMEKAT AS TBFY205M_MJ_FRAMEKAT
    , FY2.DD_TEKKIKST AS TBFY205M_DD_TEKKIKST
    , FY2.DD_TEKKIKED AS TBFY205M_DD_TEKKIKED
    , FY2.DD_WARNINGS AS TBFY205M_DD_WARNINGS
    , FY2.DD_SAISINUP AS TBFY205M_DD_SAISINUP

FROM TBSA001G S

    LEFT JOIN (
        SELECT CD_KAISYA, CD_TENPO, NO_YOYAKUID, DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '2'
        AND    MJ_SAKUJYO = '0'
    ) S2
        ON  S2.CD_KAISYA   = S.CD_KAISYA
        AND S2.CD_TENPO    = S.CD_TENPO
        AND S2.NO_YOYAKUID = S.NO_YOYAKUID

    LEFT JOIN (
        SELECT CD_KAISYA, CD_TENPO, NO_YOYAKUID, DT_KOSIN
        FROM   TBSA005G
        WHERE  KB_KOUTEI  = '3'
        AND    MJ_SAKUJYO = '0'
    ) S3
        ON  S3.CD_KAISYA   = S.CD_KAISYA
        AND S3.CD_TENPO    = S.CD_TENPO
        AND S3.NO_YOYAKUID = S.NO_YOYAKUID

    LEFT JOIN (
        SELECT
            G005.CD_KAISYA, G005.CD_TENPO, G005.NO_YOYAKUID
            , MIN(G005.NO_SAGYJUN) NO_SAGYJUN
        FROM   TBSA001G G001
        LEFT JOIN TBSA005G G005
            ON  G001.CD_KAISYA   = G005.CD_KAISYA
            AND G001.CD_TENPO    = G005.CD_TENPO
            AND G001.NO_YOYAKUID = G005.NO_YOYAKUID
        WHERE  G001.KB_NOUSYA  = '0'
        AND    G001.MJ_SAKUJYO = '0'
        AND    G005.MJ_SAKUJYO = '0'
        GROUP BY G005.CD_KAISYA, G005.CD_TENPO, G005.NO_YOYAKUID
            , TO_CHAR(G005.DT_SIYOST, 'YYYYMMDD')
    ) S5
        ON  S5.CD_KAISYA   = S.CD_KAISYA
        AND S5.CD_TENPO    = S.CD_TENPO
        AND S5.NO_YOYAKUID = S.NO_YOYAKUID

    LEFT JOIN TBSA005G SR
        ON  SR.CD_KAISYA   = S.CD_KAISYA
        AND SR.CD_TENPO    = S.CD_TENPO
        AND SR.NO_YOYAKUID = S.NO_YOYAKUID
        AND SR.MJ_SAKUJYO  = '0'
        AND SR.NO_SAGYJUN  = NVL(S5.NO_SAGYJUN, '1')

    -- ━━ TC05経由: TBTEC05G → TBFJ001G → TBFY205M ━━
    JOIN TBTEC05G TC05
        ON  TC05.CD_KAISYA   = S.CD_KAISYA
        AND TC05.CD_OKYAKU   = S.CD_OKYAKU
        AND TC05.CD_NORIKUSI = S.CD_NORIKUSI
        AND TC05.KB_NOSYASYU = S.KB_NOSYASYU
        AND TC05.CD_NOGYOTAI = S.CD_NOGYOTAI
        AND TC05.NO_NOSEIRI  = S.NO_NOSEIRI
    JOIN TBFJ001G FJ1
        ON  FJ1.CD_KAISYA   = TC05.CD_KAISYA
        AND FJ1.MJ_FRAMEKAT = SUBSTR(TC05.MJ_FRAMEKAT, 1, 6)
        AND FJ1.NO_FRAME    = SUBSTR(TC05.NO_FRAME, 3)
    JOIN TBFY205M FY2
        ON  FY2.CD_KAISYA   = FJ1.CD_KAISYA
        AND FY2.NO_SEIRI    = FJ1.NO_SEIRI
        AND FY2.MJ_FRAMEKAT = FJ1.MJ_FRAMEKAT

WHERE
    (S.CD_KAISYA, S.CD_TENPO) IN ({searchCondition})
    AND GREATEST(
        NVL(S.DT_KOSIN,  TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(SR.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S2.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
        , NVL(S3.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))
    ) BETWEEN TO_DATE('{ddLastupdateFrom}', 'YYYY/MM/DD HH24:MI:SS')
          AND TO_DATE('{ddLastupdateTo}',   'YYYY/MM/DD HH24:MI:SS')
    AND (
        S.DT_NYUUKOYT >= TO_DATE('{ddCurrentDate}00:00:00', 'YYYY/MM/DD HH24:MI:SS')
        OR
        S.DT_SYUKOYT  >= TO_DATE('{ddCurrentDate}00:00:00', 'YYYY/MM/DD HH24:MI:SS')
    )
    AND S.MJ_SAKUJYO = '0'
    AND S.KB_NOUSYA  <> '9'
    AND S.KB_CANCEL  = '0'
    AND SR.CD_YOYKMSAI IS NOT NULL
ORDER BY
    S.DT_KOSIN";
        }

        // =====================================================================
        //  ISmbReservationImportService 実装
        // =====================================================================

        /// <summary>
        /// ふりわけくんAPI経由でai21レプリカDBの最終更新日時を取得する。
        /// </summary>
        /// <returns>レプリカDB最終更新日時</returns>
        /// <exception cref="Exception">SQL未定義またはAPI呼び出し失敗時</exception>
        public DateTime GetReplicaDbUpdateDate()
        {
            string sql = ConfigurationManager.AppSettings["MJ_DTTARGET.SQL"];
            if (string.IsNullOrWhiteSpace(sql))
            {
                throw new Exception("ai21レプリカDB更新日時抽出SQL未定義 (MJ_DTTARGET.SQL)");
            }
            string json = GetFuriwakeData(sql);
            var arr = JArray.Parse(json);
            string dtStr = arr[0]["mj_dttarget"].ToString();
            return DateTime.Parse(dtStr.Trim());
        }

        /// <summary>
        /// SMB予約に紐づく顧客情報の腹持ちDB更新（メインエントリポイント）。
        /// SQL①〜⑧を順次実行し、対象データをおもてなし腹持ちテーブルへMERGEする。
        /// </summary>
        /// <param name="searchConditions">検索条件リスト（各要素: "('会社コード','店舗コード')" 形式）</param>
        /// <param name="ddLastupdateFrom">更新日時（From）: 'YYYY/MM/DD HH24:MI:SS' 形式</param>
        /// <param name="ddLastupdateTo">更新日時（To）: 'YYYY/MM/DD HH24:MI:SS' 形式</param>
        /// <param name="ddCurrentDate">処理基準日: 'YYYY/MM/DD ' 形式（末尾スペース含む）</param>
        public void ImportBySmbReservation(
            List<string> searchConditions,
            string ddLastupdateFrom,
            string ddLastupdateTo,
            string ddCurrentDate)
        {
            Log.Info(string.Format(
                "SmbReservationImport 開始 From:{0} To:{1} CurrentDate:{2}",
                ddLastupdateFrom, ddLastupdateTo, ddCurrentDate));

            // SQL①: 予約・顧客・車両の主要テーブル群
            ExecuteSql1(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);

            // SQL②: 顧客担当者（TBAZ006M）
            ExecuteSql2(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);

            // SQL③: 家族情報（TBAZ016M）
            ExecuteSql3(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);

            // SQL④: TEC家族情報（TBTEC10G）
            ExecuteSql4(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);

            // SQL⑤: TEC重要メモ（TBTEC00G）
            ExecuteSql5(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);

            // SQL⑥: ai21@登録ＮＯのみ客重要メモＤＢ（TBTLC41G）
            ExecuteSql6(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);

            // SQL⑦: ＣＰＯ情報ＤＢ（TBAZ086M）
            ExecuteSql7(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);

            // SQL⑧: 定期点検（TBFY205M）
            ExecuteSql8(searchConditions, ddLastupdateFrom, ddLastupdateTo, ddCurrentDate);

            Log.Info("SmbReservationImport 完了");
        }
    }
}
