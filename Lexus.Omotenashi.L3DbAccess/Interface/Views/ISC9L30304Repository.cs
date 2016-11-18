using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30304;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    public interface ISC9L30304Repository
    {
        /// <summary>
        /// 呈茶マスタ取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>選択可能な飲物リスト</returns>
        List<SC9L30304_Drink_DTO> GetTeicyaMaster(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// お客様情報の取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>お顧客情報DTO</returns>
        List<SC9L30304_Visitor_DTO> GetCustomerData(string kaisyaCd, string tenpoCd, int rttCd);

        /// <summary>
        /// 店内エリア内のテーブルNoの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>テーブルNo</returns>
        List<SC9L30304_TableNo_DTO> GetTableNo(string kaisyaCd, string tenpoCd, int rttCd);
    }
}
