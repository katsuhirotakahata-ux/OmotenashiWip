using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface.WebService
{
    /// <summary>
    /// IC9L30330 近辺エリア顧客情報一覧取得
    /// </summary>
    public interface IIC9L30330Repository
    {
        /// <summary>
        /// AppleWatch向け店内顧客情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>IC9L30330_近辺エリア顧客情報一覧取得DTOリスト</returns>
        List<IC9L30330_DTO> GetCustomerInfo(string kaisyaCd, string tenpoCd, string tAreaCd);
    }
}
