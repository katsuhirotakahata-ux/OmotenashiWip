using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30326;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// IC9L30326_エリア情報一覧取得IFのデータアクセスInterface
    /// </summary>
    public interface IIC9L30326Repository
    {
        /// <summary>
        /// エリア情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>エリア情報</returns>
        List<IC9L30326AreaInfoDataDTO> GetTAreaInfo(string kaisyaCd, string tenpoCd);
    }
}
