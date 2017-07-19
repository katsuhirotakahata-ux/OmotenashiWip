using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ICreateReservationService
    {
        int CreateReservation(string kaisyaCd, string tenpoCd, string yoyakuDt, string yoteiTm, string mokutekiCd, string nyusyukkoCd, decimal vclCd, decimal cstmrCd);
    }
}
