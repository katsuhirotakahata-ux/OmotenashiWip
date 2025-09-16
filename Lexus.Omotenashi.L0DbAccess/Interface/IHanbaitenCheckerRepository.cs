using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IHanbaitenCheckerRepository
    {

        /// <summary>
        /// 販売店コードを取得
        /// </summary>
        /// <param name="hanbaitenCd"></param>
        /// <returns>販売店コード</returns>
        string GetHanbaitenCd(string hanbaitenCd);
    }
}
