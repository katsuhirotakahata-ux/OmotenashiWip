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

        /// <summary>
        /// 外出エリア情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        SC9L30341_TENPO_OUT_DTO GetOutTenpo(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 戻り先エリア情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        SC9L30341_TENPO_OUT_DTO GetReturnTAreaCd(string kaisyaCd, string tenpoCd, string returnTAreaCd);

    }
}
