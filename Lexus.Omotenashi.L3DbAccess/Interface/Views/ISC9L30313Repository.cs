using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    /// <summary>
    /// 呈茶マスタ設定リポジトリ
    /// </summary>
    public interface ISC9L30313Repository : IL3BaseRepository
    {

        /// <summary>
        /// 呈茶マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="scopeAll">取得範囲</param>
        DataTable GetTeicyaMaster(string cdKaisya, string cdTenpo, bool scopeAll, DbTransaction txn = null);

        /// <summary>
        /// 呈茶マスタのドリンクIDの最大値を取得
        /// </summary>
        DataTable GetMaxTeicyaMasterSeqNo(string funcId, string kaisyaCd, string tenpoCd, DbTransaction txn);
    }
}
