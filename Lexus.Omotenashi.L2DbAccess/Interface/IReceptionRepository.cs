using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// 受付共通処理データアクセスのインターフェース
    /// </summary>
    public interface IReceptionRepository
    {
        /// <summary>
        /// 受付完了処理
        /// </summary>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        int ReceptionCompletion(ReceptionCompletionDTO dto);
    }
}
