using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30313;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// 呈茶マスタ設定リポジトリ
    /// </summary>
    public interface ISC9L30313Repository
    {

        /// <summary>
        /// 呈茶マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="scopeAll">取得範囲</param>
        List<SC9L30313_DTO> GetTeicyaMaster(string cdKaisya, string cdTenpo, bool scopeAll);

        /// <summary>
        /// 呈茶マスタ削除
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        int DeleteTeicyaMaster(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 呈茶マスタのドリンクIDの最大値を取得
        /// </summary>
        int GetMaxTeicyaMasterSeqNo(string funcId, string kaisyaCd, string tenpoCd);
    }
}
