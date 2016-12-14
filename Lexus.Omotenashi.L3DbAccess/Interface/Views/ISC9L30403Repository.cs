using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    public interface ISC9L30403Repository
    {
        /// <summary>
        /// 駐車不可台数情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>取得リスト</returns>
        List<SC9L30403_DTO> GetNuDisableInfo(string kaisyaCd, string tenpoCd);
    }
}
