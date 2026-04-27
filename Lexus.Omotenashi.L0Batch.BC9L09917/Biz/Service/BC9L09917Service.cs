using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.BC9L09917Common.MVCUtil;
using Lexus.Omotenashi.BC9L09917Common.Constant;
using Lexus.Omotenashi.BC9L09917Common.Util;
using Lexus.Omotenashi.BC9L09917Biz.Models;
using Lexus.Omotenashi.BC9L09917Biz.Interface;
using Lexus.Omotenashi.BC9L09917Biz.Service;
using Lexus.Omotenashi.BC9L09917DBAccess;
using Lexus.Omotenashi.BC9L09917Common.BatchException;
using System.Diagnostics;

namespace Lexus.Omotenashi.BC9L09917Biz
{
	#region サービスコンテキスト
	public partial class BC9L09917ServiceContext : BaseServiceContext
	{
		private IBC9L09917Service _BC9L09917Service = null;
		public IBC9L09917Service BC9L09917Service
		{
			get { return _BC9L09917Service ?? (_BC9L09917Service = new BC9L09917Service(this)); }
		}
	}
	#endregion
}

namespace Lexus.Omotenashi.BC9L09917Biz.Service
{
	public class BC9L09917Service : BaseService<BC9L09917ServiceContext, BC9L09917DbAccessContext>, IBC9L09917Service
	{
		#region コンストラクタ
		/// <summary>
		/// コンストラクタ
		/// </summary>
		/// <param name="context"></param>
		public BC9L09917Service(BC9L09917ServiceContext context)
			: base(context)
		{
		}
		#endregion
		/// <summary>
		/// オプションの重複エラーチェック
		/// </summary>
		public void ValidateExeOptions(BC9L09917ImportOptions options)
		{
			if (options == null) throw new ArgumentNullException("options");

			// 販売店コードと販売店グループ重複チェック
			if (options.Dlr != null && options.Dlr.Length > 0 &&
				options.Dlrg != null && options.Dlrg.Length > 0)
			{
				throw new BC9L09917Exception(Constant.EXIT_CODE.DUP_DLR_ERR, "販売店パラメータ重複エラー");
			}

			// 機能IDと機能IDグループ重複チェック
			if (options.FuncId != null && options.FuncId.Length > 0 &&
				options.FuncIdg != null && options.FuncIdg.Length > 0)
			{
				throw new BC9L09917Exception(Constant.EXIT_CODE.DUP_FUNCID_ERR, "機能IDパラメータ重複エラー");
			}

			// 機能IDパラメータ必須チェック
			if ((options.FuncId == null || options.FuncId.Length <= 0) &&
				(options.FuncIdg == null || options.FuncIdg.Length <= 0))
			{
				throw new BC9L09917Exception(Constant.EXIT_CODE.REQ_FUNCID_ERR, "機能IDパラメータ必須エラー");
			}
		}

		/// <summary>
		/// 実行対象販売店情報の取得
		/// </summary>
		public List<string> getTargetCdHanbaiten(BC9L09917ImportOptions options)
		{
			List<string> targetCdHanbaiten;

			if (options.Dlr.Length > 0)
			{
				targetCdHanbaiten = options.Dlr.ToList();
			}
			else if (options.Dlrg.Length > 0)
			{
				string[] dlrGroupCode = options.Dlrg;
				targetCdHanbaiten = getDlrGroupFromConfig(dlrGroupCode);
			}
			else
			{
				targetCdHanbaiten = this.DbContext.BC9L09917Repository.SelectTargetDlrFromTVWL049M();
			}


			if (targetCdHanbaiten == null || targetCdHanbaiten.Count == 0)
			{
				throw new BC9L09917Exception(Constant.EXIT_CODE.NO_CONFIG_DIR_ERR, "実行対象販売店登録なし");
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
					throw new BC9L09917Exception(Constant.EXIT_CODE.NO_CONFIG_DIRG_ERR, "販売店グループConfig定義なし");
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
				throw new BC9L09917Exception(Constant.EXIT_CODE.NO_CONFIG_DIRG_ERR, "販売店グループConfig定義なし");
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
				throw new BC9L09917Exception(Constant.EXIT_CODE.NO_CONFIG_MAX_TASK_ERR, "多重度未定義");
			}

			int maxTask;
			int.TryParse(configMaxTask, out maxTask);
			return maxTask;
		}

		/// <summary>
		/// 実行対象機能IDの取得
		/// </summary>
		public List<string> getTargetFuncId(BC9L09917ImportOptions options)
		{
			List<string> targetFuncId;

			if (options.FuncId.Length > 0)
			{
				targetFuncId = options.FuncId.ToList();
			}
			else if (options.FuncIdg.Length > 0)
			{
				string[] funcIdGroupCode = options.FuncIdg;
				targetFuncId = getFuncIdGroupFromConfig(funcIdGroupCode);
			}
			else
			{
				throw new BC9L09917Exception(Constant.EXIT_CODE.REQ_FUNCID_ERR, "機能IDパラメータ必須エラー");
			}

			return targetFuncId;
		}

		/// <summary>
		/// 機能IDグループ定義の取得
		/// </summary>
		private static List<string> getFuncIdGroupFromConfig(string[] funcIdGroupCode)
		{
			const string KeyPrefix = "FUNC_GROUP_";
			List<string> result = new List<string>();
			HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			for (int i = 0; i < funcIdGroupCode.Length; i++)
			{
				string code = funcIdGroupCode[i];
				string trimmed = code == null ? string.Empty : code.Trim();
				if (trimmed.Length == 0) continue;

				string key = KeyPrefix + trimmed;
				string raw = ConfigurationManager.AppSettings[key];

				if (string.IsNullOrWhiteSpace(raw))
				{
					throw new BC9L09917Exception(Constant.EXIT_CODE.NO_CONFIG_FUNCIDG_ERR, "機能IDグループConfig定義なし");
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
				throw new BC9L09917Exception(Constant.EXIT_CODE.NO_CONFIG_FUNCIDG_ERR, "機能IDグループConfig定義なし");
			}

			return result;
		}
		public string getFuncPath(string exeFuncId)
		{
			string key = exeFuncId + ".PATH";
			string raw = ConfigurationManager.AppSettings[key];

			string exeFuncPath = ConfigurationManager.AppSettings[key];

			if (string.IsNullOrWhiteSpace(exeFuncPath))
			{
				throw new BC9L09917Exception(Constant.EXIT_CODE.NO_CONFIG_FUNC_PATH_ERR, exeFuncId + ".PATH未定義");
			}

			return exeFuncPath;
		}

		public void exeFunc(string exeFuncId, string funcPath, string dealerCode)
		{
			try
			{
				using (Process proc = new Process())
				{
					proc.StartInfo.FileName = funcPath;
					proc.StartInfo.Arguments = " " + "--dlr=" + dealerCode;
					proc.StartInfo.CreateNoWindow = true;
					proc.StartInfo.UseShellExecute = false;
					Log.Info("実行コマンド：" + proc.StartInfo.FileName + proc.StartInfo.Arguments);
					proc.Start();
					string timeoutStr = ConfigurationManager.AppSettings["WaitForExitTimeout"];
					int timeout;
					if (!string.IsNullOrWhiteSpace(timeoutStr) && int.TryParse(timeoutStr, out timeout) && timeout > 0)
					{
						bool exited = proc.WaitForExit(timeout);
						if (exited)
							Log.Info(string.Format("販売店コード：{0} 機能ID：{1} 終了コード：{2}", dealerCode, exeFuncId, proc.ExitCode));
						else
							Log.Warn(string.Format("販売店コード：{0} 機能ID：{1} タイムアウト：{2}ms 経過", dealerCode, exeFuncId, timeout));
					}
					else
					{
						proc.WaitForExit();
						Log.Info(string.Format("販売店コード：{0} 機能ID：{1} 終了コード：{2}", dealerCode, exeFuncId, proc.ExitCode));
					}
				}
			}
			catch (Exception)
			{
				throw new BC9L09917Exception(Constant.EXIT_CODE.FUNC_ACCESS_ERR, exeFuncId + ":実行ファイルアクセスエラー");
			}
		}
	}


}
