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
    }
}
