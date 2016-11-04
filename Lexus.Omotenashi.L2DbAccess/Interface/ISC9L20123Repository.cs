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
    /// SC9L20123_顧客車両情報検索のデータアクセスInterface
    /// </summary>
    public interface ISC9L20123Repository
    {
        /// <summary>
        /// 顧客車両情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tuutiDt">通知日</param>
        /// <returns>来店通知情報</returns>
        DataTable GetCarAndCostomerInfoList(string kaisyaCd, string tenpoCd, string tuutiDt);
    }
}
