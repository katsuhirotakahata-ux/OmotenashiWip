using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09914DBAccess.DTO;

namespace Lexus.Omotenashi.BC9L09914DBAccess.Interface
{
    public interface IBC9L09914Repository
    {
        /// <summary>
        /// 予約・来店データを取得する
        /// </summary>
        /// <returns>連携データ</returns>
        List<BC9L09914_DTO> SelectTVWL101T225T();


    }
}
