using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30303;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    public interface ISC9L30303Repository
    {
        /// <summary>
        /// 各エリアで必須項目を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttID"></param>
        /// <returns></returns>
        SC9L30303_DTO GetParameter(string kaisyaCd, string tenpoCd, decimal rttID, decimal noChip);
    }
}
