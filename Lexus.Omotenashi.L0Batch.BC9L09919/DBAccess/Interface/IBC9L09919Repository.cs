using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.BC9L09919DBAccess.Interface
{
	public interface IBC9L09919Repository
	{
		/// <summary>
		/// 取得対象の販売店コードを取得
		/// </summary>
		List<string> SelectTargetDlrFromTVWL049M();

		/// <summary>
		/// 取得対象時間を取得
		/// </summary>
		string SelectTargetTimeFromTVWL048M(string dealerCode, string kbImport, string tableId);

		/// <summary>
		/// 取込SQL実行
		/// </summary>
		void executeImportSql(string sql,DateTime timestamp, DateTime startTime, DateTime endTime);

		/// <summary>
		/// ai21定期取込管理マスタの更新、新規追加
		/// </summary>
		void updateTVWL048M(string dealerCode, string tableId, string IMPORT_FUNC_ID, DateTime nowJst);
	}
}
