using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    public interface ISC9L30402Repository
    {
        IEnumerable<SC9L30402Repository.AreaInfo_DTO> GetAreaInfo(string kaisyaCd, string tenpoCd);

        IEnumerable<SC9L30402Repository.VehicleData_DTO> GetAreaData(string kaisyaCd, IEnumerable<string> pareas);
        
        IEnumerable<SC9L30402Repository.KaisoData_DTO> GetKaisoList(string kaisyaCd);
    }
}
