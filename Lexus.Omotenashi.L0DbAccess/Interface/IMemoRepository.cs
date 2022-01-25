using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// メモ情報API データアクセスのインターフェース
    /// </summary>
    public interface IMemoRepository
    {

        /// <summary>
        /// 申し送りリスト情報を更新
        /// </summary>
        /// <param name="rttId">来店通知ID</param>
        /// <returns>処理結果</returns>
        int Remove(decimal rttId);
    }
}
