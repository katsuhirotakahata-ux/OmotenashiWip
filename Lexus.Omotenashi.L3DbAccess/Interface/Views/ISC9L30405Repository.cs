using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    public interface ISC9L30405Repository
    {
        /// <summary>
        /// 駐車不可台数情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="NoNoseiri">登録NO整理番号</param>
        /// <returns>取得リスト</returns>
        List<SC9L30405_DTO> GetViechleInfo(string kaisyaCd, string tenpoCd, string NoNoseiri);
    }
}
