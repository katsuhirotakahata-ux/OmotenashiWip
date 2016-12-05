using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 顧客基本操作APIインターフェース
    /// </summary>
    public interface IOmotenashiKokyakuService
    {
        /// <summary>
        /// 顧客関連性の作成及び更新
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdSiyosha">使用者顧客ID</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string CreateUpdateRelation(decimal CdVcl, decimal CdCstmr, decimal? CdSiyosha);

        /// <summary>
        /// おもてなし_顧客基本の作成及び更新.
        /// </summary>
        /// <param name="Kokyaku">おもてなし_顧客基本Model(名義人用)</param>
        /// <param name="Siyosha">おもてなし_顧客基本Model(使用者用)</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string CreateUpdate(OmotenashiKokyakuModel Kokyaku, OmotenashiKokyakuModel Siyosha);
    }
}
