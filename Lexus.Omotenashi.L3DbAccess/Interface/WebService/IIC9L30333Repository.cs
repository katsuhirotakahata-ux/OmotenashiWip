using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30333;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// IC9L30333_エリア情報一覧取得IFのデータアクセスInterface
    /// </summary>
    public interface IIC9L30333Repository
    {
        /// <summary>
        /// エリア情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>エリア情報</returns>
        List<IC9L30333AreaInfoDataDTO> GetTAreaInfo(string kaisyaCd, string tenpoCd, string shainCd);
    }
}
