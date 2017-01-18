using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    public interface IL3VehicleRepository
    {
        IEnumerable<SC9L30402_DTO.VehicleData> SearchVehicle(string kaisyaCd, string tenpoCd, string noSeiri);
    }
}
