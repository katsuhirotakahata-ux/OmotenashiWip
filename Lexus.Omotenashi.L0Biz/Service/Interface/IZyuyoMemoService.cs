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



    }
}
