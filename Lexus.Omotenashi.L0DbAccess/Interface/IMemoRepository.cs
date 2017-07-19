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
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>処理結果</returns>
        int Remove(string kaisyaCd, string tenpoCd, decimal vclCd, decimal cstmrCd);
    }
}
