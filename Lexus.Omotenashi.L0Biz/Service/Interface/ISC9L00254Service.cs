using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// SC9L00254_座席使用リスト画面サービス
    /// </summary>
    public interface ISC9L00254Service
    {
        /// <summary>
        /// 人単位の座席またはエリア使用情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="dtMove">移動時間</param>
        /// <returns>人単位の座席またはエリア使用情報</returns>
        List<SC9L00254Model> GetSearchClosedCustomerSeatList(string cdKaisya, string cdTenpo, decimal cdRtt, string dtMove);
    }
}
