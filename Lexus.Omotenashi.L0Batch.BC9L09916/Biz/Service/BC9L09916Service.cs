using System;
using System.Text;
using System.Configuration;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09916Common.MVCUtil;
using Lexus.Omotenashi.BC9L09916Common.Constant;
using Lexus.Omotenashi.BC9L09916Biz.Models;
using Lexus.Omotenashi.BC9L09916Biz.Interface;
using Lexus.Omotenashi.BC9L09916Biz.Service;
using Lexus.Omotenashi.BC9L09916DBAccess;
using Lexus.Omotenashi.BC9L09916Common.BatchException;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using Newtonsoft.Json.Linq;
using Lexus.Omotenashi.L0Biz.Util.Interface;
using System.Net.Http;
using Lexus.Omotenashi.BC9L09916Common.Util;

namespace Lexus.Omotenashi.BC9L09916Biz
{
	#region サービスコンテキスト
	public partial class BC9L09916ServiceContext : BaseServiceContext
	{
		private IBC9L09916Service _BC9L09916Service = null;
		public IBC9L09916Service BC9L09916Service
		{
			get { return _BC9L09916Service ?? (_BC9L09916Service = new BC9L09916Service(this)); }
		}
	}
	#endregion
}

namespace Lexus.Omotenashi.BC9L09916Biz.Service
{
	public class BC9L09916Service : BaseService<BC9L09916ServiceContext, BC9L09916DbAccessContext>, IBC9L09916Service
	{
		#region コンストラクタ
		/// <summary>
		/// コンストラクタ
		/// </summary>
		/// <param name="context"></param>
		public BC9L09916Service(BC9L09916ServiceContext context)
			: base(context)
		{
		}
		#endregion

		// 取込機能ID(ふりわけくん：2)
		const string IMPORT_FUNC_ID = "2";
		const int FURIWAKE_RESPONSE_SUCCESS = 200;
        const int FURIWAKE_RESPONSE_TRUNCATE_RECORD = 299;
		const int RURIWAKE_MAX_RESPONSE = 0;

        /// <summary>
        /// オプションの重複エラーチェック
        /// </summary>
        public void ValidateExeOptions(BC9L09916ImportOptions options)
		{
			if (options == null) throw new ArgumentNullException("options");

			// 販売店コードと販売店グループ
			if (options.Dlr != null && options.Dlr.Length > 0 &&
				options.Dlrg != null && options.Dlrg.Length > 0)
			{
				throw new BC9L09916Exception(Constant.EXIT_CODE.DUP_DLR_ERR, "販売店パラメータ重複エラー");
			}

			// テーブルとテーブルグループ
			if (options.Tbl != null && options.Tbl.Length > 0 &&
				options.Tblg != null && options.Tblg.Length > 0)
			{
				throw new BC9L09916Exception(Constant.EXIT_CODE.DUP_TBL_ERR, "テーブルパラメータ重複エラー");
			}

			// 絶対時間と相対時間
			if (options.Abs.HasValue && options.Rel != null)
			{
				throw new BC9L09916Exception(Constant.EXIT_CODE.DUP_TIME_ERR, "時間パラメータ重複エラー");
			}
		}

		/// <summary>
		/// 取得対象販売店情報の取得
		/// </summary>
		public List<string> getTargetCdHanbaiten(BC9L09916ImportOptions options)
		{
			List<string> targetCdHanbaiten;

			if (options.Dlr != null && options.Dlr.Length > 0)
			{
				targetCdHanbaiten = options.Dlr.ToList();
			}
			else if (options.Dlrg != null && options.Dlrg.Length > 0)
			{
				string[] dlrGroupCode = options.Dlrg;
				targetCdHanbaiten = getDlrGroupFromConfig(dlrGroupCode);
			}
			else
			{
				targetCdHanbaiten = this.DbContext.BC9L09916Repository.SelectTargetDlrFromTVWL049M();
			}


			if (targetCdHanbaiten == null || targetCdHanbaiten.Count == 0)
			{
				throw new BC9L09916Exception(Constant.EXIT_CODE.NO_CONFIG_DIR_ERR, "定期取込対象販売店登録なし");
			}

			return targetCdHanbaiten;
		}

		/// <summary>
		/// 販売店グループ定義の取得
		/// </summary>
		private static List<string> getDlrGroupFromConfig(string[] dlrGroupCode)
		{
			const string KeyPrefix = "HANBAITEN_GROUP_";
			List<string> result = new List<string>();
			HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			for (int i = 0; i < dlrGroupCode.Length; i++)
			{
				string code = dlrGroupCode[i];
				string trimmed = code == null ? string.Empty : code.Trim();
				if (trimmed.Length == 0) continue;

				string key = KeyPrefix + trimmed;
				string raw = ConfigurationManager.AppSettings[key];

				if (string.IsNullOrWhiteSpace(raw))
				{
					throw new BC9L09916Exception(Constant.EXIT_CODE.NO_CONFIG_DIRG_ERR, "販売店グループConfig定義なし");
				}


				string[] tokens = raw.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
				int before = result.Count;

				for (int j = 0; j < tokens.Length; j++)
				{
					string t = tokens[j].Trim();
					if (t.Length == 0) continue;
					if (seen.Add(t)) result.Add(t);
				}
			}

			if (result.Count == 0)
			{
				throw new BC9L09916Exception(Constant.EXIT_CODE.NO_CONFIG_DIRG_ERR, "販売店グループConfig定義なし");
			}

			return result;
		}

		/// <summary>
		/// 多重度の取得
		/// </summary>
		public int getMaxTask()
		{
			string configMaxTask = ConfigurationManager.AppSettings["MaxTask"];

			if (string.IsNullOrWhiteSpace(configMaxTask))
			{
				throw new BC9L09916Exception(Constant.EXIT_CODE.NO_CONFIG_MAX_TASK_ERR, "多重度未定義");
			}

			int maxTask;
			int.TryParse(configMaxTask, out maxTask);
			return maxTask;
		}

		/// <summary>
		/// 取得対象テーブル情報の取得
		/// </summary>
		public List<string> getTargetTbl(BC9L09916ImportOptions options)
		{
			List<string> targetTbl;

			if (options.Tbl != null && options.Tbl.Length > 0)
			{
				targetTbl = options.Tbl.ToList();
			}
			else if (options.Tblg != null && options.Tblg.Length > 0)
			{
				string[] tblGroupCode = options.Tblg;
				targetTbl = getTblGroupFromConfig(tblGroupCode);
			}
			else
			{
				string[] tblGroupCode = { "ALL" };
				targetTbl = getTblGroupFromConfig(tblGroupCode);
			}

			if (targetTbl == null || targetTbl.Count == 0)
			{
				throw new BC9L09916Exception(Constant.EXIT_CODE.NO_CONFIG_TBL_ERR, "取込対象テーブル定義なし");
			}

			return targetTbl;
		}

		/// <summary>
		/// テーブルグループ定義の取得
		/// </summary>
		private static List<string> getTblGroupFromConfig(string[] tblGroupCode)
		{
			const string KeyPrefix = "TBL_GROUP_";
			List<string> result = new List<string>();
			HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			for (int i = 0; i < tblGroupCode.Length; i++)
			{
				string code = tblGroupCode[i];
				string trimmed = code == null ? string.Empty : code.Trim();
				if (trimmed.Length == 0) continue;

				string key = KeyPrefix + trimmed;
				string raw = ConfigurationManager.AppSettings[key];

				if (string.IsNullOrWhiteSpace(raw))
				{
					if (key == "TBL_GROUP_ALL")
					{
						throw new BC9L09916Exception(Constant.EXIT_CODE.NO_CONFIG_TBL_ERR, "定期取込対象テーブル登録なし");
					}
					throw new BC9L09916Exception(Constant.EXIT_CODE.NO_CONFIG_TBLG_ERR, "テーブルグループConfig定義なし");
				}

				string[] tokens = raw.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
				int before = result.Count;

				for (int j = 0; j < tokens.Length; j++)
				{
					string t = tokens[j] == null ? string.Empty : tokens[j].Trim();
					if (t.Length == 0) continue;
					if (seen.Add(t)) result.Add(t);
				}
			}

			if (result.Count == 0)
			{
				throw new BC9L09916Exception(Constant.EXIT_CODE.NO_CONFIG_TBLG_ERR, "テーブルグループConfig定義なし");
			}

			return result;
		}

		/// <summary>
		/// 取得対象時間の取得
		/// </summary>
		public string getTargetTime(string dealerCode, string tableId, BC9L09916ImportOptions options, DateTime nowJst)
		{
			if (options.Abs.HasValue)
			{
				return options.Abs.ToString();
			}
			else if (!string.IsNullOrWhiteSpace(options.Rel))
			{
				int days;
				int.TryParse(options.Rel.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out days);
				DateTime dateTime = nowJst.AddDays(-days);
				return dateTime.ToString();
			}
			string lastImport = DbContext.BC9L09916Repository.SelectTargetTimeFromTVWL048M(dealerCode, IMPORT_FUNC_ID, tableId);

			return lastImport;
		}

		/// <summary>
		/// 会社コードの取得
		/// </summary>
		public string getCdKaisya(string dealerCode)
		{
			string kaisyaCode = DbContext.BC9L09916Repository.SelectCdKaisyaFromTVWL049M(dealerCode);

			if (string.IsNullOrWhiteSpace(kaisyaCode))
			{
				throw new BC9L09916Exception(Constant.EXIT_CODE.NO_CONFIG_CD_KAISYA, dealerCode + ": 会社コード登録なし");
			}

			return kaisyaCode;
		}

		/// <summary>
		/// ワークテーブルの削除
		/// </summary>
		public void deleteWkTable(string wkTable, string dealerCode)
		{
			DbContext.BC9L09916Repository.deleteWorkTable(dealerCode, wkTable);
		}

        /// <summary>
        /// 抽出SQLの取得
        /// </summary>
        public StringBuilder getSelectSQL(string tableId, string targetTime, string kaisyaCd, int loopFlg, string mjDtTarget)
        {
			string sqlConfig = tableId + ".SQL";
			StringBuilder requestSql = new StringBuilder();

			string configSql = ConfigurationManager.AppSettings[sqlConfig];
			if (string.IsNullOrWhiteSpace(configSql))
			{
				throw new BC9L09916Exception(Constant.EXIT_CODE.NO_CONFIG_SQL_ERR, tableId + ": 抽出SQL未定義");
			}

			requestSql.Append(configSql);

			requestSql.Append(" WHERE ");
			requestSql.Append(" CD_KAISYA ");
			requestSql.Append(" = ");
			requestSql.Append(kaisyaCd);

			string updateDateColumn = getupdateDateColumn(tableId);

            if (string.IsNullOrWhiteSpace(targetTime))
			{
                // ふりわけくん1万件対応
                if (loopFlg != RURIWAKE_MAX_RESPONSE)
                {
                    requestSql.Append(addConditions(mjDtTarget, updateDateColumn));
                }
                return requestSql;
			}

			requestSql.Append(" AND ");
			requestSql.Append(updateDateColumn);
			requestSql.Append(" > ");
			requestSql.Append(" TO_TIMESTAMP( '");
			requestSql.Append(targetTime);
			requestSql.Append("' , ");
			requestSql.Append(" 'YYYY/MM/DD HH24:MI:SS' )");

			// ふりわけくん1万件対応
			if (loopFlg != RURIWAKE_MAX_RESPONSE)
			{
                requestSql.Append(addConditions(mjDtTarget, updateDateColumn));
			}

            return requestSql;
		}

		/// <summary>
		/// ふりわけくんAPI呼び出し
		/// </summary>
		public async Task<IC9L09914ResponseModel> furiwakeApi(string selectSql, string dealerCode, HttpClient httpClient, IAppSettingsProvider settings)
		{
			IC9L09914Service furiwakeService = new IC9L09914Service(settings, httpClient);
			IC9L09914RequestModel furiwakeRequest = new IC9L09914RequestModel
			{
				Sql = selectSql,
				CdHanbaiten = dealerCode
			};

			IC9L09914ResponseModel furiwakeResponse = await furiwakeService.ExecuteAsync(furiwakeRequest);

			if (furiwakeResponse.StatusCode == FURIWAKE_RESPONSE_TRUNCATE_RECORD)
			{
				return furiwakeResponse;
			}

			if (!(furiwakeResponse.StatusCode == FURIWAKE_RESPONSE_SUCCESS))
			{
				throw new BC9L09916Exception(Constant.EXIT_CODE.FURIWAKE_API_ERR, furiwakeResponse.StatusCode + ":ふりわけくんデータ取得API失敗" + furiwakeResponse.Data);
			}
			return furiwakeResponse;
		}

		/// <summary>
		/// ふりわけくんレスポンスデータ存在確認
		/// </summary>
		public bool isNoData(string furiwakeResData)
		{
			if (string.IsNullOrWhiteSpace(furiwakeResData)) return true;

			try
			{
				var token = JToken.Parse(furiwakeResData);
				JArray arr = token as JArray;
                if (arr == null) return true;
                Log.Info("ふりわけくんレスポンスデータ存在確認件数：" + arr.Count);
                return arr.Count == 0;
			}
			catch
			{

				return true;
			}
		}

		/// <summary>
		/// APIレスポンスからColumn名を抽出
		/// </summary>
		private List<string> getColumnNames(string furiwakeResData)
		{
			JArray rows = JArray.Parse(furiwakeResData);
			JObject first = rows[0] as JObject;

			List<string> columnNames = new List<string>();
			HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			foreach (JProperty p in first.Properties())
			{
				string name = p.Name == null ? string.Empty : p.Name.Trim();
				if (name.Length == 0) continue;
				if (seen.Add(name)) columnNames.Add(name);
			}

			return columnNames;
		}

		public List<string> createMergeSqlList(string wkTable, string furiwakeResData, string dealerCode, DateTime nowJst ,string mjDtTarget, string tablePk)
		{
            List<string> columnNames = getColumnNames(furiwakeResData);

            var dateCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var csv = ConfigurationManager.AppSettings["DATE_COLUMN"] ?? "";
            foreach (var s in csv.Split(new[] { ',', '、' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var name = s.Trim();
                if (name.Length > 0) dateCols.Add(name);
            }

            columnNames.Add("CD_HANBAITEN");
            columnNames.Add("TM_JIKKOU");
            columnNames.Add("TM_TORIKOMI");

            JArray rows = JArray.Parse(furiwakeResData);

			var pkColumns = tablePk
				.Split(',')
				.Select(x => x.Trim())
				.ToList();

            var mergeList = new List<string>(rows.Count);

            // --- SELECT句 ---
            for (int r = 0; r < rows.Count; r++)
            {
                JObject row = (JObject)rows[r];

                var sb = new StringBuilder();
                sb.Append($"MERGE INTO {wkTable} main ");
                sb.Append("USING (SELECT");

                for (int i = 0; i < columnNames.Count; i++)
                {
                    if (i > 0) sb.Append(", ");
                    string col = columnNames[i];

                    if (col.Equals("CD_HANBAITEN", StringComparison.OrdinalIgnoreCase))
                    {
                        sb.Append("'").Append(EscapeSqlLiteral(dealerCode)).Append("' AS CD_HANBAITEN");
                        continue;
                    }
                    
					if (col.Equals("TM_JIKKOU", StringComparison.OrdinalIgnoreCase))
                    {
                        string ts = nowJst.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                        sb.Append("TO_DATE('").Append(EscapeSqlLiteral(ts)).Append("','YYYY-MM-DD HH24:MI:SS') AS TM_JIKKOU");
                        continue;
                    }

                    if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                    {
                        sb.Append("TO_DATE('").Append(EscapeSqlLiteral(mjDtTarget)).Append("','YYYY-MM-DD HH24:MI:SS') AS TM_TORIKOMI");
                        continue;
                    }

                    if (row.TryGetValue(col, StringComparison.OrdinalIgnoreCase, out JToken token)
                        && token != null && token.Type != JTokenType.Null)
                    {
                        if (dateCols.Contains(col))
                        {
                            string raw = (token.Type == JTokenType.Date)
                                ? ((DateTime)token).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                                : token.ToString();

                            if (string.IsNullOrWhiteSpace(raw))
                            {
                                string escaped = EscapeSqlLiteral(raw);
                                sb.Append("'").Append(escaped).Append("' ").Append("AS " + col);
                            }
                            else if (System.Text.RegularExpressions.Regex.IsMatch(raw, @"^\d{8}$"))
                            {
                                sb.Append("'").Append(EscapeSqlLiteral(raw)).Append("' ").Append("AS " + col);
                            }
                            else
                            {
								sb.Append("TO_DATE('")
							  .Append(raw.Replace("'", "''"))
							  .Append("','YYYY-MM-DD HH24:MI:SS') AS " + col);
                            }
                        }
                        else if (token.Type == JTokenType.Integer || token.Type == JTokenType.Float)
                        {
                            sb.Append(token.ToString()).Append("AS " + col);
                        }
                        else
                        {
                            string raw = token.ToString();
                            string escaped = EscapeSqlLiteral(raw);
                            sb.Append("'").Append(escaped).Append("' ").Append("AS " + col);
                        }
                    }
                    else
                    {
                        sb.Append("NULL AS " + col);
                    }
                }

                sb.Append(" FROM dual) wk ");

                // --- ON句 ---
                var onConditions = pkColumns
                    .Select(pk => $"main.{pk} = wk.{pk}");

                sb.Append("ON (" + string.Join(" AND ", onConditions) + ") ");

                // --- UPDATE ---
                var pkSet = new HashSet<string>(pkColumns, StringComparer.OrdinalIgnoreCase);

                var updateCols = columnNames
                    .Where(c => !pkSet.Contains(c))
                    .Select(c => $"main.{c} = wk.{c} ");

                sb.Append("WHEN MATCHED THEN UPDATE SET ");
                sb.Append(string.Join(",\n", updateCols));

                // --- INSERT ---
                sb.Append("WHEN NOT MATCHED THEN INSERT ( ");
                sb.Append(string.Join(", ", columnNames));
                sb.Append(") ");
                sb.Append("VALUES ( ");
                sb.Append(string.Join(", ", columnNames.Select(c => $"wk.{c}")));
                sb.Append(") ");

                mergeList.Add(sb.ToString());
            }

            return mergeList;
        }

		private static string EscapeSqlLiteral(string value)
		{
			return value == null ? null : value.Replace("'", "''");
		}

		/// <summary>
		/// ワークテーブルデータ登録
		/// </summary>
		public void MergeWkTable(string insertListql)
		{
			try
			{
				DbContext.BC9L09916Repository.MergeWorkTable(insertListql);
			}
			catch (Exception e)
			{
				Log.Error("ワークテーブル登録でエラー");
				Log.Error(e);
                Log.Error(e.Message);
                throw new BC9L09916Exception(Constant.EXIT_CODE.WORK_TBL_INSERT_ERR, "ワークテーブルINSERTエラー");
			}
		}

		/// <summary>
		/// 主キー情報の取得
		/// </summary>
		public string getTablePk(string tableId)
		{
			string pkConfig = tableId + ".PK";
			string pk = ConfigurationManager.AppSettings[pkConfig];
			if (string.IsNullOrWhiteSpace(pk))
			{
				throw new BC9L09916Exception(Constant.EXIT_CODE.NO_CONFIG_PK_ERR, tableId + ": 主キー情報未定義");
			}
			return pk;
		}

		/// <summary>
		/// SQL(MERGE)文動的生成
		/// </summary>
		public string createMergeSql(string tableId, string wkTable, string furiwakeResData, string tablePk)
		{
			List<string> columnNames = getColumnNames(furiwakeResData);

			if (!columnNames.Contains("CD_HANBAITEN", StringComparer.OrdinalIgnoreCase))
			{
				columnNames.Insert(0, "CD_HANBAITEN");
			}

			if (!columnNames.Contains("TM_JIKKOU", StringComparer.OrdinalIgnoreCase))
			{
				columnNames.Add("TM_JIKKOU");
			}
			if (!columnNames.Contains("TM_TORIKOMI", StringComparer.OrdinalIgnoreCase))
			{
				columnNames.Add("TM_TORIKOMI");
			}

			List<string> pkList = new List<string>();
			HashSet<string> pkSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			string[] tokens = tablePk.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < tokens.Length; i++)
			{
				string t = tokens[i] == null ? string.Empty : tokens[i].Trim();
				if (t.Length == 0) continue;
				if (pkSeen.Add(t)) pkList.Add(t);
			}

			// ON 句
			StringBuilder on = new StringBuilder();
			for (int i = 0; i < pkList.Count; i++)
			{
				if (i > 0) on.Append(" AND ");
				on.Append("main.").Append(pkList[i]).Append(" = wk.").Append(pkList[i]);
			}

			// SET句
			StringBuilder set = new StringBuilder();
			bool firstSet = true;
			for (int i = 0; i < columnNames.Count; i++)
			{
				string col = columnNames[i];
				if (IsPrimaryKey(pkList, col)) continue;
				if (!firstSet) set.Append(", ");
				set.Append("main.").Append(col).Append(" = wk.").Append(col);
				firstSet = false;
			}

			// INSERT / VALUES 句
			StringBuilder insertCols = new StringBuilder();
			StringBuilder insertVals = new StringBuilder();
			for (int i = 0; i < columnNames.Count; i++)
			{
				if (i > 0) { insertCols.Append(", "); insertVals.Append(", "); }
				insertCols.Append(columnNames[i]);
				insertVals.Append("wk.").Append(columnNames[i]);
			}

			StringBuilder sql = new StringBuilder();
			sql.Append("MERGE INTO ").Append(tableId).AppendLine(" main");
			sql.Append(" USING ").Append(wkTable).AppendLine(" wk");
			sql.Append(" ON (").Append(on.ToString()).AppendLine(")");
			sql.AppendLine(" WHEN MATCHED THEN");
			sql.Append(" UPDATE SET").AppendLine();
			sql.Append("  ").AppendLine(set.ToString());
			sql.AppendLine(" WHEN NOT MATCHED THEN");
			sql.Append(" INSERT (").Append(insertCols.ToString()).AppendLine(")");
			sql.Append(" VALUES (").Append(insertVals.ToString()).AppendLine(")");

			return sql.ToString();
		}

		private bool IsPrimaryKey(IList<string> pkList, string columnName)
		{
			for (int i = 0; i < pkList.Count; i++)
			{
				if (string.Equals(pkList[i], columnName, StringComparison.OrdinalIgnoreCase))
					return true;
			}
			return false;
		}

		/// <summary>
		/// 腹持ちテーブル更新
		/// </summary>
		public void mergeWkTable(string mergeSql)
		{
			try
			{
				DbContext.BC9L09916Repository.mergeWorkTable(mergeSql);
			}
			catch (Exception)
			{
				throw new BC9L09916Exception(Constant.EXIT_CODE.HARAMOTI_TBL_INSERT_ERR, "腹持ちテーブル取込エラー");
			}
		}

		/// <summary>
		/// ai21定期取込管理マスタの更新、新規追加
		/// </summary>
		public void updateLastImport(string dealerCode, string tableId, DateTime nowJst)
		{
			DbContext.BC9L09916Repository.updateTVWL048M(dealerCode, tableId, IMPORT_FUNC_ID, nowJst);
		}

		/// <summary>
		/// ai21レプリカDB更新日時取得
		/// </summary>
		public async Task<string> getMjDtTarget(string dealerCode, HttpClient httpClient, IAppSettingsProvider settings)
		{
			try
			{
				// ai21レプリカDB更新日時抽出SQL取得
				string selectMjDtTargetSql = ConfigurationManager.AppSettings["MJ_DTTARGET.SQL"];

				if (string.IsNullOrWhiteSpace(selectMjDtTargetSql))
				{
					throw new BC9L09916Exception(Constant.EXIT_CODE.NO_CONFIG_SQL_ERR, "ai21レプリカDB更新日時抽出SQL未定義");
				}

                // ふりわけAPI実行
                IC9L09914ResponseModel furiwakeResData = await this.furiwakeApi(selectMjDtTargetSql, dealerCode, httpClient, settings);

				// JSON形式から抽出
				var arr = JArray.Parse(furiwakeResData.Data);
				return arr[0]["mj_dttarget"].ToString();
			}
			catch(BC9L09916Exception ex) {
				throw ex;
			}
			catch
			{
				throw new BC9L09916Exception(Constant.EXIT_CODE.FURIWAKE_API_ERR, "ai21レプリカDB更新日時取得失敗");
			}
		}

        private string addConditions(string mjTdTarget, string updateDateColumn)
        {
            StringBuilder requestSql = new StringBuilder();

            requestSql.Append(" AND ");
            requestSql.Append(updateDateColumn);
            requestSql.Append(" <= TO_DATE('");
            requestSql.Append(mjTdTarget);
            requestSql.Append("', 'YYYY-MM-DD HH24:MI:SS')");
            return requestSql.ToString();
        }

        public string addOrderbyAndOffset(string tablePk, int offset, int pageSize, string tableId)
        {
            StringBuilder requestSql = new StringBuilder();

            string[] tokens = tablePk.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

            // CD_HANBAITENを除外
            var orderColumns = tokens.Where(x => !x.Equals("CD_HANBAITEN", StringComparison.OrdinalIgnoreCase));

			// 更新カラム取得
			string updateDateColumn = getupdateDateColumn(tableId);

            requestSql.Append(" ORDER BY ");
            requestSql.Append(updateDateColumn);
            requestSql.Append(", ");
            requestSql.Append(string.Join(",", orderColumns));
            requestSql.Append(" OFFSET ");
            requestSql.Append(offset);
            requestSql.Append(" ROWS FETCH NEXT ");
            requestSql.Append(pageSize);
            requestSql.Append(" ROWS ONLY");
            return requestSql.ToString();
        }

		public string getFuriwakeKunMaxValue()
		{
            string furiwakeKunMaxValue = ConfigurationManager.AppSettings["FURIWAKEKUN_MAX_VALUE"];

            if (string.IsNullOrWhiteSpace(furiwakeKunMaxValue))
            {
                throw new BC9L09916Exception(Constant.EXIT_CODE.NO_CONFIG_FURIWAKEKUN_MAX_VALUE, "ふりわけくん最大取得件数情報未定義");
            }

			return furiwakeKunMaxValue;
        }

		private string getupdateDateColumn(string tableId)
		{
            string updateDateConfig = tableId + ".KOSIN";
            string updateDateColumn = ConfigurationManager.AppSettings[updateDateConfig];
            if (string.IsNullOrWhiteSpace(updateDateColumn))
            {
                throw new BC9L09916Exception(Constant.EXIT_CODE.NO_CONFIG_KOSIN, tableId + ": 更新日カラム未定義");
            }

			return updateDateColumn;
        }
    }
}
