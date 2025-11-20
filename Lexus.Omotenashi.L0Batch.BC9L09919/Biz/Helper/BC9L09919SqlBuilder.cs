using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Globalization;
using System.Configuration;

namespace Lexus.Omotenashi.L0Batch.BC9L09919.Biz.Helper
{
	public class BC9L09919SqlBuilder
	{
		/// <summary>
		/// メタデータ情報
		/// </summary>
		private static readonly HashSet<string> MetaKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"optype","objectname","timestamp","currenttimestamp","position"
		};

		/// <summary>
		/// JSONから変換したSQL、Timestamp管理用クラス
		/// </summary>
		public sealed class SqlBuildResult
		{
			public string Sql { get; set; }
			public DateTime? Timestamp { get; set; }

			public SqlBuildResult(string sql, DateTime? timestamp = null)
			{
				Sql = sql;
				Timestamp = timestamp;
			}
		}

		/// <summary>
		/// SQL生成
		/// </summary>
		public static List<SqlBuildResult> BuildAll(
			List<JsonElement> deltaData,
			string tableId,
			DateTime tmJikko,
			DateTime tmTorikomi,
			string cdHanbaiten)
		{
			var list = new List<SqlBuildResult>();
			var primaryKeys = GetPrimaryKeysFromConfig(tableId);

			foreach (var row in deltaData)
			{
				var (operationType, timestamp, columns) = ParseJsonRow(row, tableId);
				var sql = GenerateSql(operationType, tableId, columns, row, primaryKeys, tmJikko, tmTorikomi, cdHanbaiten);
				list.Add(new SqlBuildResult(sql, timestamp));
			}

			return list;
		}

		/// <summary>
		/// JSONの行データをパースして操作タイプ、タイムスタンプ、カラムデータを抽出
		/// </summary>
		private static (string operationType, DateTime? timestamp, Dictionary<string, JsonElement> columns) ParseJsonRow(JsonElement row, string tableId)
		{
			string operationType = row.GetProperty("optype").GetString().Trim().ToUpperInvariant();

			DateTime? timestamp = null;
			if (row.TryGetProperty("currenttimestamp", out var timestampElement) && DateTime.TryParse(timestampElement.GetString(), out var parsedTimestamp))
				timestamp = parsedTimestamp;

			var importColumns = GetImportColumnsFromConfig(tableId);
			var columns = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
			foreach (var property in row.EnumerateObject())
			{
				if (MetaKeys.Contains(property.Name)) continue;
				if (importColumns.Count > 0 && !importColumns.Contains(property.Name.ToUpperInvariant())) continue;
				columns[property.Name] = property.Value;
			}

			return (operationType, timestamp, columns);
		}

		/// <summary>
		/// 操作タイプに応じてSQL文を生成
		/// </summary>
		private static string GenerateSql(string operationType, string tableId, Dictionary<string, JsonElement> columns,
			JsonElement row, IReadOnlyList<string> primaryKeys, DateTime tmJikko, DateTime tmTorikomi, string cdHanbaiten)
		{
			switch (operationType)
			{
				case "I":
					return BuildInsertLiteral(tableId, columns, tmJikko, tmTorikomi, cdHanbaiten);
				case "U":
					return BuildUpdateLiteral(tableId, columns, primaryKeys, tmJikko, tmTorikomi, cdHanbaiten);
				case "D":
					return BuildDeleteLiteral(tableId, row, primaryKeys, cdHanbaiten);
				default:
					return null;
			}
		}

		/// <summary>
		/// INSERT SQL生成
		/// </summary>
		private static string BuildInsertLiteral(
			string ownerTable,
			Dictionary<string, JsonElement> columns,
			DateTime tmJikko,
			DateTime tmTorikomi,
			string cdHanbaiten)
		{
			var insertColumns = new List<string>(columns.Keys);
			if (!insertColumns.Contains("TM_JIKKOU", StringComparer.OrdinalIgnoreCase)) insertColumns.Add("TM_JIKKOU");
			if (!insertColumns.Contains("TM_TORIKOMI", StringComparer.OrdinalIgnoreCase)) insertColumns.Add("TM_TORIKOMI");
			if (!insertColumns.Contains("CD_HANBAITEN", StringComparer.OrdinalIgnoreCase)) insertColumns.Add("CD_HANBAITEN");

			var values = insertColumns.Select(columnName => GetColumnValue(columnName, columns, tmJikko, tmTorikomi, cdHanbaiten));

			return $"INSERT INTO {ownerTable} ({string.Join(",", insertColumns)}) VALUES ({string.Join(",", values)})";
		}

		/// <summary>
		/// UPDATE SQL生成
		/// </summary>
		private static string BuildUpdateLiteral(
			string ownerTable,
			Dictionary<string, JsonElement> columns,
			IReadOnlyList<string> primaryKeysWithShop,
			DateTime tmJikko,
			DateTime tmTorikomi,
			string cdHanbaiten)
		{
			if (primaryKeysWithShop == null || primaryKeysWithShop.Count == 0)
				throw new InvalidOperationException("UPDATE には主キーが必要です。");

			var whereClause = BuildWhereClause(primaryKeysWithShop, columns, null, cdHanbaiten);

			var setColumns = columns.Keys.Where(columnName => !primaryKeysWithShop.Contains(columnName)).ToList();
			if (!setColumns.Contains("TM_JIKKOU", StringComparer.OrdinalIgnoreCase)) setColumns.Add("TM_JIKKOU");
			if (!setColumns.Contains("TM_TORIKOMI", StringComparer.OrdinalIgnoreCase)) setColumns.Add("TM_TORIKOMI");

			var setParts = setColumns.Where(columnName => columnName != "CD_HANBAITEN")
								  .Select(columnName => $"{columnName} = {GetColumnValue(columnName, columns, tmJikko, tmTorikomi, cdHanbaiten)}");

			return $"UPDATE {ownerTable} SET {string.Join(", ", setParts)} WHERE {whereClause}";
		}

		/// <summary>
		/// DELETE SQL生成
		/// </summary>
		private static string BuildDeleteLiteral(
			string ownerTable,
			JsonElement row,
			IReadOnlyList<string> primaryKeysWithShop,
			string cdHanbaiten)
		{
			if (primaryKeysWithShop == null || primaryKeysWithShop.Count == 0)
				throw new InvalidOperationException("DELETE には主キーが必要です。");

			var whereClause = BuildWhereClause(primaryKeysWithShop, null, row, cdHanbaiten);
			return $"DELETE FROM {ownerTable} WHERE {whereClause}";
		}

		/// <summary>
		/// 設定ファイルから主キー情報を取得
		/// </summary>
		private static IReadOnlyList<string> GetPrimaryKeysFromConfig(string tableIdUpper)
		{
			var configKey = tableIdUpper + ".PK";
			var csvValue = ConfigurationManager.AppSettings[configKey];
			if (string.IsNullOrWhiteSpace(csvValue))
				throw new InvalidOperationException("AppSettings に主キー設定がありません: " + configKey);

			var primaryKeyColumns = csvValue.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
										   .Select(columnName => columnName.Trim())
										   .Where(columnName => columnName.Length > 0)
										   .Select(columnName => columnName.ToUpperInvariant())
										   .ToArray();
			return primaryKeyColumns;
		}

		/// <summary>
		/// 設定ファイルから取込カラム情報を取得
		/// </summary>
		private static HashSet<string> GetImportColumnsFromConfig(string tableId)
		{
			var configKey = tableId + ".COLUMN";
			var csvValue = ConfigurationManager.AppSettings[configKey];
			if (string.IsNullOrWhiteSpace(csvValue))
				return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			return new HashSet<string>(
				csvValue.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
					   .Select(columnName => columnName.Trim().ToUpperInvariant())
					   .Where(columnName => columnName.Length > 0),
				StringComparer.OrdinalIgnoreCase);
		}

		/// <summary>
		/// WHERE句を構築
		/// </summary>
		private static string BuildWhereClause(IReadOnlyList<string> primaryKeysWithShop, Dictionary<string, JsonElement> columns, JsonElement? row, string cdHanbaiten)
		{
			var whereParts = new List<string>(primaryKeysWithShop.Count);
			foreach (var keyName in primaryKeysWithShop)
			{
				if (keyName == "CD_HANBAITEN")
				{
					whereParts.Add($"{keyName} = {ToLiteral(cdHanbaiten)}");
				}
				else if (columns != null && columns.TryGetValue(keyName, out var columnValue))
				{
					whereParts.Add($"{keyName} = {ToLiteral(columnValue)}");
				}
				else if (row.HasValue)
				{
					var rowValue = row.Value.GetProperty(keyName);
					whereParts.Add($"{keyName} = {ToLiteral(rowValue)}");
				}
				else
				{
					throw new InvalidOperationException($"主キー {keyName} が JSON に存在しません。");
				}
			}
			return string.Join(" AND ", whereParts);
		}

		/// <summary>
		/// カラムの値を取得
		/// </summary>
		private static string GetColumnValue(string columnName, Dictionary<string, JsonElement> columns, DateTime tmJikko, DateTime tmTorikomi, string cdHanbaiten)
		{
			switch (columnName)
			{
				case "TM_JIKKOU": return ToLiteral(tmJikko);
				case "TM_TORIKOMI": return ToLiteral(tmTorikomi);
				case "CD_HANBAITEN": return ToLiteral(cdHanbaiten);
				default: return ToLiteral(columns[columnName]);
			}
		}

		/// <summary>
		/// JsonElementをSQLリテラル文字列に変換
		/// </summary>
		private static string ToLiteral(JsonElement jsonElement)
		{
			switch (jsonElement.ValueKind)
			{
				case JsonValueKind.Null:
				case JsonValueKind.Undefined:
					return "NULL";

				case JsonValueKind.String:
					var stringValue = jsonElement.GetString();
					// 日付形式の場合のみ、ナノ秒部分を削除して日付変換
					if (IsDateTimeFormat(stringValue) && DateTime.TryParse(stringValue, out var dateTime))
					{
						return ToLiteral(dateTime);
					}
					return "'" + stringValue.Replace("'", "''") + "'";

				default:
					return jsonElement.GetRawText();
			}
		}

		/// <summary>
		/// DateTimeをSQLリテラル文字列に変換
		/// </summary>
		private static string ToLiteral(DateTime dateTime)
		{
			return "TO_DATE('" + dateTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + "', 'YYYY-MM-DD HH24:MI:SS')";
		}

		/// <summary>
		/// 文字列をSQLリテラル文字列に変換
		/// </summary>
		private static string ToLiteral(string stringValue)
		{
			return "'" + stringValue.Replace("'", "''") + "'";
		}

		/// <summary>
		/// 文字列が日付形式かどうかを判定
		/// </summary>
		private static bool IsDateTimeFormat(string value)
		{
			return value.Contains("-") && (value.Contains(":") || value.Length >= 10);
		}


	}
}