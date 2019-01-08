using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IGeneralNotificationService
    {      
        int Notify(string kaisyaCd, string tenpoCd, string tutiCd, Dictionary<string, string> parameters = null);
    }
}
