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
        List<MC9L30901DTO> SelectRemoveReserv(string kaisyaCd, string tenpoCd);

        void DeleteRemoveReserv(string kaisyaCd, string tenpoCd);

        List<MC9L30901DTO> SelectCarWashResev(string kaisyaCd, string tenpoCd);
    }
}
