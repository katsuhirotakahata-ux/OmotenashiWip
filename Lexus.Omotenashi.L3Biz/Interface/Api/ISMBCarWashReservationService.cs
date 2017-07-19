using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Interface.Api
{
    public interface ISMBCarWashReservationService
    {
        void SMBCarWashReserv(string kaisyaCd, string tenpoCd);

        List<string> GetUpdateCdRttList();
#if false
        int CancelCarWashReservation(string kaisyaCd, string tenpoCd, string washPlanDd, string washNo);
        int CancelCarWashReservationByYoyaku(string kaisyaCd, string tenpoCd, string yoyakuCd);
        int CancelCarWashReservationByRaiten(string kaisyaCd, string tenpoCd, string rttCd);
#endif
    }
}
