using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    public interface ISC9L30402Repository
    {
        IEnumerable<SC9L30402_DTO.AreaInfo> GetAreaInfo(string kaisyaCd, string tenpoCd);

        IEnumerable<SC9L30402_DTO.VehicleData> GetAreaData(string kaisyaCd, IEnumerable<string> pareas);

        IEnumerable<SC9L30402_DTO.VehicleData> GetDeliveredData(string kaisyaCd);
        
        IEnumerable<SC9L30402_DTO.KaisoData> GetKaisoList(string kaisyaCd);

        decimal GetCustomerId(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo);

        int GetVisitorPosition(string kaisyaCd, string tenpoCd, decimal rttId);

        string GetOutsideAreaCode(string kaisyaCd, string tenpoCd);
    }
}
