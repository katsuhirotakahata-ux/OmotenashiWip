using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVehicleConditionRepository
    {
        /// <summary>
        /// 作業進捗予実の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="mokutekiCd"></param>
        /// <returns></returns>
        WorkSequence_DTO GetWorkSequence(string kaisyaCd, string tenpoCd, decimal rttCd, string mokutekiCd);

    }
}
