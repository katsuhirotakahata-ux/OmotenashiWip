using Lexus.Omotenashi.L1DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.Interface
{
    public interface IGetLastestUpdateRepository
    {
        List<LastestUpdateDTO> GetLastestUpdate(string CD_Kaisya, string CD_Tenpo);
        List<LastestUpdateDTO> GetLastestUpdate(List<string> searchCondition);
    }
}