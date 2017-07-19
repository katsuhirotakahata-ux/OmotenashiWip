using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ICreateReservationRepository
    {
        int CreateReservation(string kaisyaCd, string tenpoCd, string yoyakuDt, string yoteiTm, string mokutekiCd, string nyusyukkoCd, decimal vclCd, decimal cstmrCd, string extecareKb);
        int CheckReservation(string kaisyaCd, string tenpoCd, string yoyakuDt, string yoteiTm, string mokutekiCd, string nyusyukkoCd, decimal vclCd, decimal cstmrCd);
        int CheckClient(decimal cstmrCd);
    }
}