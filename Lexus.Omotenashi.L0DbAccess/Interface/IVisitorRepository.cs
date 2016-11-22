using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVisitorRepository
    {
        /// <summary>
        /// 来店者削除
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        int UpdateVisitorDel(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd);

        /// <summary>
        /// 顧客情報取得
        /// </summary>
        /// <param name="rttCd"></param>
        /// <returns></returns>
       // List<OC9L00216DTO.OC9L00216_Visitor_DTO> GetCstmrDate(int rttCd);
    }
}
