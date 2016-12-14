using System.Collections.Generic;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Interface.Views
{
    public interface ISC9L30403Service
    {
        /// <summary>
        /// 描画情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>駐車不可台数設定モデルリスト</returns>
        SC9L30403Model GetPareaInfo(string kaisyaCd, string tenpoCd);
    }
}
