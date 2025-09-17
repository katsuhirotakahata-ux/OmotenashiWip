using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// トランザクションデータ削除インターフェース
    /// </summary>
    public interface IBC9L09907Service
    {
        /// <summary>
        /// SQL文実行処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="sqlStr">SQL文</param>
        void SQLImplement(string cdHanbaiten, string cdKaisya, string cdTenpo, string sqlStr);
    }
}
