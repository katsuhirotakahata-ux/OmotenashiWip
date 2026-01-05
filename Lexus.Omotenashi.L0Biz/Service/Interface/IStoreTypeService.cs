using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 店舗種類サービスのインターフェイス
    /// </summary>
    public interface IStoreTypeService
    {
        /// <summary>
        /// レクサス店か判定する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>True:レクサス店 False:レクサス店以外</returns>
        bool IsLexus(string cdKaisya, string cdTenpo, string cdHanbaiten);
    }
}
