using System.Collections.Generic;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// SC9L00254_座席使用リストデータアクセスのインターフェース
    /// </summary>
    public interface ISC9L00254Repository
    {
        #region 取得

        /// <summary>
        /// 人単位の座席履歴リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// /// <param name="dtMove">移動時間</param>
        /// <returns>人単位の座席使用リスト</returns>
        List<SC9L00254DTO> GetSearchClosedCustomerSeatList(string cdKaisya, string cdTenpo, decimal cdRtt, string dtMove);

        #endregion
    }
}
