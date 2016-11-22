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
        int UpdateVisitorDel(string kaisyaCd, string tenpoCd, int rttCd, int cstmrCd);

        /// <summary>
        /// 顧客情報取得
        /// </summary>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        List<VisitorCustomerInfoDTO> GetCstmrDate(int rttCd);

        /// <summary>
        /// 最少顧客ID取得
        /// </summary>
        /// <param name="zokugaraKb"></param>
        /// <param name="sakuseiDt"></param>
        /// <returns></returns>
        List<VisitorCustomerInfoDTO> GetMinCstmr(string zokugaraKb, DateTime sakuseiDt);
    }
}
