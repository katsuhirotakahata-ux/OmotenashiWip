using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IGetReservationListRepository
    {
        List<ReservationDTO> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo);
        List<ReservationDTO> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo, decimal mode);
        List<ReservationDTO> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd);
        List<ReservationDTO> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd, decimal mode);
    }
}
