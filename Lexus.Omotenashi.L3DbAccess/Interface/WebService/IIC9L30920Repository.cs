using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.WebService;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    public interface IIC9L30920Repository
    {
        /// <summary>
        /// SMB予約IDに紐づくおもてなしの予約IDを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSmbYoyaku">SMB予約ID</param>
        /// <returns>予約ID</returns>
        decimal? GetYoyakuIdBySmbYoyakuId(string cdKaisya, string cdTenpo, string cdSmbYoyaku);
    }
}
