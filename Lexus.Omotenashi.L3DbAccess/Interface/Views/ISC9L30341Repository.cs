using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30341;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    /// <summary>
    /// お客様行先管理画面(外出客リストタブ)
    /// </summary>
    public interface ISC9L30341Repository
    {
        /// <summary>
        /// 外出客リストの取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<SC9L30341_Visitor_DTO> GetAllTenpoOutCustomer(string kaisyaCd, string tenpoCd);
    }
}
