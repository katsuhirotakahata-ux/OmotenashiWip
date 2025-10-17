using System.Collections.Generic;
using System;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.BC9L09918Common.Constant;
using Lexus.Omotenashi.BC9L09918Common.DbUtil;
using Lexus.Omotenashi.BC9L09918DBAccess.Interface;
using Lexus.Omotenashi.BC9L09918DBAccess.Repository;

namespace Lexus.Omotenashi.BC9L09918DBAccess
{
	public partial class BC9L09918DbAccessContext : BaseDbAccessContext
	{
		private IBC9L09918Repository _BC9L09918Repository = null;
		public IBC9L09918Repository BC9L09918Repository
		{
			get { return _BC9L09918Repository ?? (_BC9L09918Repository = new BC9L09918Repository(this)); }
		}
	}
}

namespace Lexus.Omotenashi.BC9L09918DBAccess.Repository
{
	public class BC9L09918Repository : BaseRepository, IBC9L09918Repository
	{
		/// <summary>
		/// コンストラクタ
		/// </summary>
		/// <param name="con"></param>
		public BC9L09918Repository(BaseDbAccessContext context)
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
		/// TRUNCATE対象テーブルのデータ削除
		/// </summary>
		public void TruncateTable(string targetTbl)
		{
			using (DbCommand command = this.Connection.CreateCommand())
			{
				// SQL構築
				StringBuilder sql = new StringBuilder();
				sql.AppendLine("TRUNCATE TABLE ");
				sql.AppendLine(targetTbl);
				command.CommandText = sql.ToString();
				// 実行
				this.ExecuteNonQuery(command);
			}
		}

		/// <summary>
		/// 削除対象テーブル
		/// </summary>
		public void DeleteTable(string deleteSql,string dealerCode,DateTime nowJst)
		{
			try
			{
				using (DbCommand command = this.Connection.CreateCommand())
				{
					command.CommandText = deleteSql;
					command.Add(":CD_HANBAITEN", dealerCode);
					command.Add(":NOW_TIME", nowJst);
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
