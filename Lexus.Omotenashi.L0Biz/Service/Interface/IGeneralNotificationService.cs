using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IGeneralNotificationService
    {
        //おもてなし-979 p.sandymyat 2019/01/07 add start
        int Notify(string kaisyaCd, string tenpoCd, string tutiCd, string subKbn, Dictionary<string, string> parameters = null);
        //おもてなし-979 p.sandymyat 2019/01/07 add end
        
        int Notify(string kaisyaCd, string tenpoCd, string tutiCd, Dictionary<string, string> parameters = null);
    }
}
