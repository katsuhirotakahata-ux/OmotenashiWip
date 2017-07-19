using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IECareService
    {
        /// <summary>
        /// eケア情報リストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>eケア情報リスト</returns>
        List<CustomerDetailsECareModel> GetECareList(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr);
    }
}
