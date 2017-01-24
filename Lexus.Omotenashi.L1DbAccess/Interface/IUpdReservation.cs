using Lexus.Omotenashi.L1DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.Interface
{
    public interface IUpdReservationRepository
    {
        void UpdReservation(ReservationDTO dto);
        void UpdateReservationFlags(ReservationDTO dto);
        void UpdateReservationTanto(GetReservationBatchDTO dto);
        void UpdateReservationMeka(GetReservationBatchDTO dto);
        void DeleteReservation(GetReservationBatchDTO dto);
    }
}
