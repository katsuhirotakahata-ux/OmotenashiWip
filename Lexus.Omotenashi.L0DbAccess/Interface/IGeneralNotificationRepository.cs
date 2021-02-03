using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IGeneralNotificationRepository
    {
        //おもてなし-979 p.sandymyat 2019/01/07 upd start
        List<NotificationDestinationDTO> GetNotificationDestination(string kaisyaCd, string tenpoCd, string tutiCd, string subKbn);
        //おもてなし-979 p.sandymyat 2019/01/07 upd end
    }
}
