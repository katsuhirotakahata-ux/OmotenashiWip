using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// IC9L20153_その他ご用命情報取得IFのデータアクセスInterface
    /// </summary>
    public interface IIC9L20153Repository
    {
        /// <summary>
        /// その他ご用命情報取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>来店目的情報</returns>
        DataTable GetGoyomeiMasterInfo(string kaisyaCd, string tenpoCd);

    }
}
