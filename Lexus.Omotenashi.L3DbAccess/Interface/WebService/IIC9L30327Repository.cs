using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// IC9L30327_指定エリア内顧客情報一覧取得IFのデータアクセスInterface
    /// </summary>
    public interface IIC9L30327Repository
    {
        /// <summary>
        /// エリア情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="startindex">リスト取得開始位置</param>
        /// <param name="getcount">リスト要求数</param>
        /// <returns>エリア情報</returns>
        List<IC9L30327_DTO> GetCustomerInfo(string kaisyaCd, string tenpoCd, string areaCd, string startindex, string getcount);
    }
}
