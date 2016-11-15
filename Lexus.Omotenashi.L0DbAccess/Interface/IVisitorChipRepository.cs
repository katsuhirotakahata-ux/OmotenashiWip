using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVisitorChipRepository
    {
        /// <summary>
        /// 来店者毎のチップNoの最大値を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        DataTable GetVisitorMaxChipNo(string kaisyaCd, string tenpoCd, int rttCd);

        /// <summary>
        /// コピーチップを作成する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="orgChipNo"></param>
        /// <param name="destChipNo"></param>
        /// <returns></returns>
        int SetChipDataCopy(string kaisyaCd, string tenpoCd, int cstmrCd, int rttCd, int orgChipNo, int destChipNo);

        /// <summary>
        /// コピーチップを統合する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        int SetChipDataMarge(string kaisyaCd, string tenpoCd, int rttCd, int chipNo);
    }
}
