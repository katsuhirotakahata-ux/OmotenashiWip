using System.Collections.Generic;
using System;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.BC9L09919Common.Constant;
using Lexus.Omotenashi.BC9L09919Common.DbUtil;
using Lexus.Omotenashi.L0Batch.BC9L09919.Biz.Helper;
using Lexus.Omotenashi.BC9L09919DBAccess.Interface;
using Lexus.Omotenashi.BC9L09919DBAccess.Repository;
using Oracle.ManagedDataAccess.Client;

namespace Lexus.Omotenashi.BC9L09919DBAccess
{
	public partial class BC9L09919DbAccessContext : BaseDbAccessContext
	{
		private IBC9L09919Repository _BC9L09919Repository = null;
		public IBC9L09919Repository BC9L09919Repository
		{
			get { return _BC9L09919Repository ?? (_BC9L09919Repository = new BC9L09919Repository(this)); }
		}
	}
}

namespace Lexus.Omotenashi.BC9L09919DBAccess.Repository
{
	public class BC9L09919Repository : BaseRepository, IBC9L09919Repository
	{
		/// <summary>
		/// コンストラクタ
		/// </summary>
		/// <param name="con"></param>
		public BC9L09919Repository(BaseDbAccessContext context)
			: base(context)
		{
		}

		/// <summary>
		/// 取得対象の販売店コードを取得
		/// </summary>
		/// <returns>連携データ</returns>
		public List<string> SelectTargetDlrFromTVWL049M()
		{
			DataTable dt = new DataTable();
			using (DbCommand command = this.Connection.CreateCommand())
			{
				// SQL構築
				StringBuilder sql = new StringBuilder();
				sql.AppendLine("SELECT");
				sql.AppendLine(" T049.CD_HANBAITEN");
				sql.AppendLine(" FROM TVWL049M T049");
				command.CommandText = sql.ToString();
				// 実行
				this.Fill(dt, command);
			}

			List<string> targetHanbaiten = ToStringList(dt, "CD_HANBAITEN");

			return targetHanbaiten;
		}

		/// <summary>
		/// ai21定期取込管理マスタの更新、新規追加
		/// </summary>
		public void updateTVWL048M(string dealerCode, string tableId, string IMPORT_FUNC_ID, DateTime nowJst)
		{
			using (DbCommand command = this.Connection.CreateCommand())
			{
				StringBuilder sql = new StringBuilder();
				sql.AppendLine("MERGE INTO TVWL048M main");
				sql.AppendLine(" USING (");
				sql.AppendLine("  SELECT");
				sql.AppendLine("    :dealerCode  AS CD_HANBAITEN,");
				sql.AppendLine("    :tableId  AS CD_TABLE,");
				sql.AppendLine("    :IMPORT_FUNC_ID AS KB_IMPORT,");
				sql.AppendLine("    :nowJst AS DT_LASTIMPORT");
				sql.AppendLine("  FROM dual");
				sql.AppendLine(") src");
				sql.AppendLine(" ON (");
				sql.AppendLine("     main.CD_HANBAITEN = CAST(:dealerCode AS CHAR(5))");
				sql.AppendLine(" AND main.CD_TABLE    = CAST(:tableId    AS CHAR(8))");
				sql.AppendLine(")");
				sql.AppendLine(" WHEN MATCHED THEN");
				sql.AppendLine("  UPDATE SET");
				sql.AppendLine("    main.DT_LASTIMPORT  = src.DT_LASTIMPORT,");
				sql.AppendLine("    main.DT_KOSIN = SYSTIMESTAMP");
				sql.AppendLine(" WHEN NOT MATCHED THEN");
				sql.AppendLine("  INSERT (CD_HANBAITEN, CD_TABLE, KB_IMPORT, DT_LASTIMPORT, DT_SAKUSEI, DT_KOSIN)");
				sql.AppendLine("  VALUES (src.CD_HANBAITEN, src.CD_TABLE, src.KB_IMPORT, src.DT_LASTIMPORT, SYSTIMESTAMP, SYSTIMESTAMP)");
				command.CommandText = sql.ToString();
				command.Add(":dealerCode", dealerCode);
				command.Add(":tableId", tableId);
				command.Add(":IMPORT_FUNC_ID", IMPORT_FUNC_ID);
				command.Add(":nowJst", nowJst);

				// 実行
				this.ExecuteNonQuery(command);
			}
		}

		/// <summary>
		/// 取得対象時間を取得
		/// </summary>
		public string SelectTargetTimeFromTVWL048M(string dealerCode, string kbImport, string tableId)
		{
			DataTable dt = new DataTable();
			using (DbCommand command = this.Connection.CreateCommand())
			{
				// SQL構築
				StringBuilder sql = new StringBuilder();
				sql.AppendLine("SELECT");
				sql.AppendLine(" T048.DT_LASTIMPORT ");
				sql.AppendLine(" FROM TVWL048M T048");
				sql.AppendLine(" WHERE T048.KB_IMPORT = CAST(:KB_IMPORT AS CHAR(2))");
				sql.AppendLine("  AND T048.CD_HANBAITEN = CAST(:CD_HANBAITEN AS CHAR(5))");
				sql.AppendLine("  AND T048.CD_TABLE = CAST(:CD_TABLE AS CHAR(8))");
				command.CommandText = sql.ToString();
				command.Add(":KB_IMPORT", kbImport);
				command.Add(":CD_HANBAITEN", dealerCode);
				command.Add(":CD_TABLE", tableId);
				// 実行
				this.Fill(dt, command);
			}

			if (dt == null || dt.Rows.Count == 0)
			{
				return null;
			}

			return ToStringList(dt, "DT_LASTIMPORT")[0];
		}

		/// <summary>
		/// 取込SQL実行
		/// </summary>
		public void executeImportSql(string sql,DateTime timestamp,DateTime startTime,DateTime endTime)
		{
			try
			{

				using (DbCommand command = this.Connection.CreateCommand())
				{
					command.CommandText = sql;
					// 実行
					this.ExecuteNonQuery(command);
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		/// <summary>
		/// DataTableをStringのListに変換
		/// </summary>
		/// <returns>連携データ</returns>
		private static List<string> ToStringList(DataTable dt, string columnName)
		{
			List<string> list = new List<string>();
			if (dt == null || !dt.Columns.Contains(columnName)) return list;

			HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			for (int i = 0; i < dt.Rows.Count; i++)
			{
				object obj = dt.Rows[i][columnName];
				string s = (obj == null || obj == DBNull.Value) ? string.Empty : obj.ToString().Trim();
				if (s.Length == 0) continue;

				list.Add(s);
			}
			return list;
		}
	}
}
