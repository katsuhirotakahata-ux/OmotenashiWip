using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ITenpoFloorRepository
    {
        /// <summary>
        /// 受付画面で利用する行先エリア情報を取得して返却する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>取得情報</returns>
        List<TenpoFloorDTO> GetTFloorInfo(string kaisyaCd, string tenpoCd);
    }
}
