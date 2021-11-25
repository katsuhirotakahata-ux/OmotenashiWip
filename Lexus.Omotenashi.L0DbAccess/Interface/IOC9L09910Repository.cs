using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// ai21時間外判定共通-データアクセスインタフェース
    /// </summary>
    public interface IOC9L09910Repository
    {
        #region 取得

        /// <summary>
        /// ai21運用情報を取得
        /// </summary>
        /// <returns>ai21運用情報</returns>
        Ai21OperationInfoDto GetAi21OperationInfo();

        #endregion
    }
}
