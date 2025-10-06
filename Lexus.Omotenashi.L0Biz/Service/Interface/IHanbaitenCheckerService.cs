using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IHanbaitenCheckerService
    {

        /// <summary>
        /// 販売店コードの存在チェック
        /// </summary>
        /// <param name="dirHanbaitenCd">販売店コード</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        string CheckHanbaitenCode(string[] args);
    }
}
