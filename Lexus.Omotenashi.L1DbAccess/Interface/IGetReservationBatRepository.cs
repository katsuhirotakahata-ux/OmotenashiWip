using Lexus.Omotenashi.L1DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.Interface
{
    public interface IGetReservationBatRepository
    {
        List<GetReservationBatDTO> GetReservationBat(string CD_Kaisya, string CD_Tenpo, string strBland, string DD_SearchSt, string DD_SearchEd);
    }
}
