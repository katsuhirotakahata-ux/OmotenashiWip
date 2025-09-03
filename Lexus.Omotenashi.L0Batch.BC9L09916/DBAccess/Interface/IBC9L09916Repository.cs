using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.BC9L09916DBAccess.Interface
{
	public interface IBC9L09916Repository
	{
		/// <summary>
		/// 取得対象の販売店コードを取得
		/// </summary>
		List<string> SelectTargetDlrFromTVWL049M();

		/// <summary>
		/// 販売店に紐づく会社コードを取得
		/// </summary>
		string SelectCdKaisyaFromTVWL049M(string dealerCode);

		/// <summary>
		/// 取得対象のテーブルIDを取得
		/// </summary>
		List<string> SelectTargetTblFromTVWL048M(string dealerCode, string kbImport);

		/// <summary>
		/// 取得対象時間を取得
		/// </summary>
		string SelectTargetTimeFromTVWL048M(string dealerCode, string kbImport, string tableId);

		/// <summary>
		/// ワークテーブルの削除
		/// </summary>
		void deleteWorkTable(string dealerCode, string wkTable);

		/// <summary>
		/// ワークテーブルへの登録
		/// </summary>
		void insertWorkTable(string insertSql);

		/// <summary>
		/// 腹持ちテーブルの更新
		/// </summary>
		void mergeWorkTable(string mergeSql);

		/// <summary>
		/// ai21定期取込管理マスタの更新、新規追加
		/// </summary>
		void updateTVWL048M(string dealerCode, string tableId, string IMPORT_FUNC_ID, DateTime nowJst);
	}
}
