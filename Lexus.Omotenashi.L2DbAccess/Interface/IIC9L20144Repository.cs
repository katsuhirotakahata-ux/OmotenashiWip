using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// IC9L20144_来店目的取得IFのデータアクセスInterface
    /// </summary>
    public interface IIC9L20144Repository
    {
        /// <summary>
        /// 来店目的取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>来店目的情報</returns>
        DataTable GetMokutekiMasterInfo(string kaisyaCd, string tenpoCd);

    }
}
