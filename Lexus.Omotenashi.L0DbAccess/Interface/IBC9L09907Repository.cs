using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// トランザクションデータ削除データアクセスインタフェース
    /// </summary>
    public interface IBC9L09907Repository
    {

        /// <summary>
        /// SQLを実施
        /// </summary>
        /// <param name="sqlStr">SQL文</param>
        /// <returns>更新件数</returns>
        int SQLImplement(string sqlStr);

    }
}
