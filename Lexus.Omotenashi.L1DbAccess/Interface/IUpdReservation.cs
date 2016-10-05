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
        int UpdReservation(string CD_kaisya, string CD_Tenpo, string CD_Okyaku, string CD_RaitenId, string DT_Yoyaku, string TM_Yotei, 
            string KN_Okyakuse, string KN_Okyakume, string KJ_Okyakuse, string KJ_Okyakume, string CD_Norikusi,
            string KJ_Norikusime, string KB_Nosyasyu, string CD_Nogyotai, string NO_Noseiri, string MJ_Syamei,
            string KJ_Color, string CD_Color,string KJ_Mokuteki,string CD_Mokuteki);
    }
}
