using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// SC9L20117_のデータアクセスクラス
    /// </summary>
    public interface ISC9L20117Repository
    {
        /// <summary>
        /// 洗車情報を取得
        /// </summary>
        /// <returns>洗車情報</returns>
        DataTable GetWashCarInfo();
    }
}
