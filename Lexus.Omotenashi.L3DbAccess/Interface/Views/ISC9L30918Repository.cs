using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    public interface ISC9L30918Repository
    {
        /// <summary>
        /// 未使用RFIDタグリストを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        List<SC9L30918_DTO> GetRFIDList(string cdKaisya, string cdTenpo);
    }
}
