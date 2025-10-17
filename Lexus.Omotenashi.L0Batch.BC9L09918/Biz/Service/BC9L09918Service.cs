using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.BC9L09918Common.MVCUtil;
using Lexus.Omotenashi.BC9L09918Common.Constant;
using Lexus.Omotenashi.BC9L09918Common.Util;
using Lexus.Omotenashi.BC9L09918Biz.Models;
using Lexus.Omotenashi.BC9L09918Biz.Interface;
using Lexus.Omotenashi.BC9L09918Biz.Service;
using Lexus.Omotenashi.BC9L09918DBAccess;
using Lexus.Omotenashi.BC9L09918Common.BatchException;
using System.Diagnostics;

namespace Lexus.Omotenashi.BC9L09918Biz
{
	#region サービスコンテキスト
	public partial class BC9L09918ServiceContext : BaseServiceContext
	{
		private IBC9L09918Service _BC9L09918Service = null;
		public IBC9L09918Service BC9L09918Service
		{
			get { return _BC9L09918Service ?? (_BC9L09918Service = new BC9L09918Service(this)); }
		}
	}
	#endregion
}

namespace Lexus.Omotenashi.BC9L09918Biz.Service
{
	public class BC9L09918Service : BaseService<BC9L09918ServiceContext, BC9L09918DbAccessContext>, IBC9L09918Service
	{
		#region コンストラクタ
		/// <summary>
		/// コンストラクタ
		/// </summary>
		/// <param name="context"></param>
		public BC9L09918Service(BC9L09918ServiceContext context)
			: base(context)
		{
		}
		#endregion
		/// <summary>
		/// オプションの重複エラーチェック
		/// </summary>
		public void ValidateExeOptions(BC9L09918ImportOptions options)
		{
			if (options == null) throw new ArgumentNullException("options");

			// 販売店コードと販売店グループ重複チェック
			if (options.Dlr != null && options.Dlr.Length > 0 &&
				options.Dlrg != null && options.Dlrg.Length > 0)
			{
				throw new BC9L09918Exception(Constant.EXIT_CODE.DUP_DLR_ERR, "販売店パラメータ重複エラー");
			}

			// テーブルIDとテーブルIDグループ重複チェック
			if (options.Tbl != null && options.Tbl.Length > 0 &&
				options.Tblg != null && options.Tblg.Length > 0)
			{
				throw new BC9L09918Exception(Constant.EXIT_CODE.DUP_TBL_ERR, "テーブルIDパラメータ重複エラー");
			}
		}

		/// <summary>
		/// 取得対象販売店情報の取得
		/// </summary>
		public List<string> getTargetCdHanbaiten(BC9L09918ImportOptions options)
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
				targetCdHanbaiten = this.DbContext.BC9L09918Repository.SelectTargetDlrFromTVWL049M();
			}


			if (targetCdHanbaiten == null || targetCdHanbaiten.Count == 0)
			{
				throw new BC9L09918Exception(Constant.EXIT_CODE.NO_CONFIG_DIR_ERR, "定期取込対象販売店登録なし");
			}

			return targetCdHanbaiten;
		}

		/// <summary>
		/// 販売店グループ定義の取得
		/// </summary>
		private static List<string> getDlrGroupFromConfig(string[] dlrGroupCode)
		{
			const string KeyPrefix = "DLR_GROUP_";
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
					throw new BC9L09918Exception(Constant.EXIT_CODE.NO_CONFIG_DIRG_ERR, "販売店グループConfig定義なし");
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
				throw new BC9L09918Exception(Constant.EXIT_CODE.NO_CONFIG_DIRG_ERR, "販売店グループConfig定義なし");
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
				throw new BC9L09918Exception(Constant.EXIT_CODE.NO_CONFIG_MAX_TASK_ERR, "多重度未定義");
			}

			int maxTask;
			int.TryParse(configMaxTask, out maxTask);
			return maxTask;
		}

		/// <summary>
		/// 取得対象テーブル情報の取得
		/// </summary>
		public List<string> getTargetTbl(BC9L09918ImportOptions options)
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
				throw new BC9L09918Exception(Constant.EXIT_CODE.NO_CONFIG_TBL_ERR, "削除対象テーブル定義なし");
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
					throw new BC9L09918Exception(Constant.EXIT_CODE.NO_CONFIG_TBLG_ERR, "テーブルグループConfig定義なし");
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
				throw new BC9L09918Exception(Constant.EXIT_CODE.NO_CONFIG_TBLG_ERR, "テーブルグループConfig定義なし");
			}
			return result;
		}

		/// <summary>
		/// 全件削除対象テーブル削除
		/// </summary>
		public void trancateTable()
		{
			string configValue = ConfigurationManager.AppSettings["TRUNCATE_TBL_LIST"];

			if (!string.IsNullOrWhiteSpace(configValue))
			{
				string[] trunTbls = configValue.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

				foreach (string targetTbl in trunTbls)
				{
					this.DbContext.BC9L09918Repository.TruncateTable(targetTbl);
				}
			}
		}

		public void deleteTable(string dealerCode, string targetTable,DateTime nowJst)
		{
			string configKey = targetTable + ".DEL_SQL";
			string deleteSql = ConfigurationManager.AppSettings[configKey];
			if (string.IsNullOrWhiteSpace(deleteSql))
			{
				Log.Warn($"{dealerCode}.{targetTable}:削除処理未定義");
				return;
			}
			try
			{
				this.DbContext.BC9L09918Repository.DeleteTable(deleteSql,dealerCode, nowJst);
			}
			catch
			{
				Log.Error($"{dealerCode}.{targetTable}:削除エラー");
				throw;
			}


		}
	}
}
