using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// 顧客基本操作APIインターフェース
    /// </summary>
    public interface IOmotenashiKokyakuRepository
    {
        /// <summary>
        /// 顧客IDを新規で採番
        /// </summary>
        /// <returns>顧客ID</returns>
        decimal GetCdCstmr();

        /// <summary>
        /// おもてなし_顧客基本の作成処理
        /// </summary>
        /// <param name="dto">おもてなし_顧客基本DTO</param>
        /// <returns>処理結果</returns>
        int InsertTVWL010T(TVWL010TDTO dto);

        /// <summary>
        /// おもてなし_顧客基本の更新処理
        /// </summary>
        /// <param name="dto">おもてなし_顧客基本DTO</param>
        /// <returns>処理結果</returns>
        int UpdateTVWL010T(TVWL010TDTO dto);

        /// <summary>
        /// 名義人の顔情報をクリアします。
        /// </summary>
        /// <param name="dto">おもてなし_顧客基本DTO</param>
        /// <returns>処理結果</returns>
        int ClearFaceInfoOfNominee(TVWL010TDTO dto);

        /// <summary>
        /// 顧客関連性の作成処理
        /// </summary>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        /// <param name="cdKanrenCstmr"></param>
        /// <returns></returns>
        int InsertTVWL013T(decimal cdVcl, decimal cdCstmr, decimal cdKanrenCstmr);

        /// <summary>
        /// 顧客関連性の削除処理
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns></returns>
        int DeleteTVWL013T(decimal cdVcl, decimal cdCstmr);

        /// <summary>
        /// 顧客ID
        /// </summary>
        /// <param name="cdCstmr">基幹顧客ID</param>
        /// <returns>顧客ID</returns>
        decimal GetCdCstmr(string cdDCstmr);
    }
}
