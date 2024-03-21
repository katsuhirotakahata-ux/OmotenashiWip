using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 重要メモ操作サービスのインターフェース
    /// </summary>
   public interface IZyuyoMemoService
    {

        /// <summary>
        /// 重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>顧客車両情報</returns>
        List<ZyuyoMemoModel> GetZyuyoMemoList(string cdKaisya, decimal cdCstmr);
        /// <summary>

        /// <summary>
        /// 重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        List<ZyuyoMemoModel> GetZyuyoMemoListById(string cdKaisya, string cdDcstmr);

        /// <summary>
        /// 重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdNorikusi">登録ＮＯ陸支コード</param>
        /// <param name="cdNogyotai">登録ＮＯ業態コード</param>
        /// <param name="kbNosyasyu">登録ＮＯ車種区分</param>
        /// <param name="noNoseiri">登録ＮＯ整理番号</param>
        /// <returns>重要メモ情報</returns>
        List<ZyuyoMemoModel> GetZyuyoMemoListByNo(string cdKaisya, string cdNorikusi,string cdNogyotai,string kbNosyasyu,string noNoseiri);
    }
}
