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

        /// <summary>
        /// 駐車不可台数の更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="pareaCd">駐車エリアコード</param>
        /// <param name="disableNumber">駐車不可台数</param>
        void UpdatePAreaM(string kaisyaCd, string tenpoCd, string pareaCd, int disableNumber);
    }
}
