using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// LTCフラグ更新サービスインターフェース
    /// </summary>
    public interface IBC9L09913Service 
    {
        /// <summary>
        /// LTCフラグ更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        void UpdateLtc();

        /// <summary>
        /// LTCフラグを取得
        /// </summary>
        string GetLtcFlg();
    }
}
