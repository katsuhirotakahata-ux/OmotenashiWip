using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.BC9L09918DBAccess.Interface
{
	public interface IBC9L09918Repository
	{
		/// <summary>
		/// 取得対象の販売店コードを取得
		/// </summary>
		List<string> SelectTargetDlrFromTVWL049M();

		/// <summary>
		/// TRUNCATE対象テーブルのデータ削除
		/// </summary>
		void TruncateTable(string targetTbl);

		/// <summary>
		/// 特定条件削除テーブルの削除
		/// </summary>
		void DeleteTable(string targetTbl, string dealerCode,DateTime nowJst);
	}
}
