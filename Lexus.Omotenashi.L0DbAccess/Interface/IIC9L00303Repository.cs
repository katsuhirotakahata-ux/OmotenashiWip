using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IIC9L00303Repository
    {
        List<IC9L00303DTO> GetBeaconSettingList(string kaisyaCd, string tenpoCd);
        int GetBeaconNumber(string kaisyaCd, string tenpoCd);
    }
}
