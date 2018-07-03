using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 顧客車両取込インターフェース
    /// </summary>
    public interface IBC9L09904Service
    {
        /// <summary>
        /// 取込処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="procCnt">取込件数</param>
        /// <param name="url">来店通知IFURL</param>
        void ProcImport(string cdKaisya, string cdTenpo, string cdHanbaiten, string importCnt, string url);
    }
}
