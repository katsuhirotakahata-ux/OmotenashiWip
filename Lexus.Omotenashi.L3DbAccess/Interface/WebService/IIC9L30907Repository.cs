using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30907;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// IC9L30907_エリア情報一覧取得IFのデータアクセスInterface
    /// </summary>
    public interface IIC9L30907Repository
    {
        /// <summary>
        /// 洗車情報一覧を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>洗車情報</returns>
        List<IC9L30907CarWashInfoDataDTO> GetCarWashInfo(string kaisyaCd, string tenpoCd);

            /// <summary>
        /// 拭上情報一覧を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>拭上情報</returns>
        List<IC9L30907WipeUpInfoDataDTO> GetWipeUpInfo(string kaisyaCd, string tenpoCd);
    }
}
