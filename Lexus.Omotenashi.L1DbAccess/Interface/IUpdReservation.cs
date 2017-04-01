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
        void UpdateReservationTBAZ006M(ReservationCheckTantoDTO dto);
        void UpdateReservationMeka(ReservationCheckMekaDTO dto);
        void DeleteReservation(string kaisya, string tenpo, string smbyoyaku);
        void SetWalkInService(ReservationDTO dto);
        void UpdateReservationStatus(ReservationDTO dto);
    }
}
