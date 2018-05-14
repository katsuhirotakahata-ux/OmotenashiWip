using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Data;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// 車両基本操作APIインターフェース
    /// </summary>
    public interface IOmotenashiSyaryoRepository
    {
        /// <summary>
        /// 車両IDを新規で採番
        /// </summary>
        /// <returns>車両ID</returns>
        decimal GetCdVcl();

        /// <summary>
        /// おもてなし_車両基本の作成処理
        /// </summary>
        /// <param name="dto">おもてなし_車両基本DTO</param>
        /// <returns>処理結果</returns>
        int InsertTVWL011T(TVWL011TDTO dto);

        /// <summary>
        /// おもてなし_車両基本の更新処理
        /// </summary>
        /// <param name="dto">おもてなし_車両基本DTO</param>
        /// <returns>処理結果</returns>
        int UpdateTVWL011T(TVWL011TDTO dto);

        /// <summary>
        /// 車両ID
        /// </summary>
        /// <returns>車両ID</returns>
        decimal GetCdVcl(TVWL011TDTO dto);

        /// <summary>
        /// リコール・キャンペーン有無を取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns></returns>
        bool GetRecallSC(decimal CdVcl, decimal CdCstmr);

        /// <summary>
        /// リコールを取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns></returns>
        bool GetRecall(decimal CdVcl, decimal CdCstmr);
    }
}
