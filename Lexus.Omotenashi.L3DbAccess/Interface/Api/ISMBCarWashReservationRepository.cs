using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Api
{
    public interface ISMBCarWashReservationRepository
    {
        List<MC9L30901SampleDTO> Func(string kaisyaCd, string tenpoCd);

#if false
        int CancelCarWashReservation(string kaisyaCd, string tenpoCd, string washPlanDd, string washNo);
        int CancelCarWashReservationByYoyaku(string kaisyaCd, string tenpoCd, string yoyakuCd);
        int CancelCarWashReservationByRaiten(string kaisyaCd, string tenpoCd, string rttCd);
#endif
    }
}
