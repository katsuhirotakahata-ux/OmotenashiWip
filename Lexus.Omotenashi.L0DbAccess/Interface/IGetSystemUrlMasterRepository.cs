using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// システムURLマスタ取得インターフェイス　List
    /// </summary>
    public interface IGetSystemUrlMasterRepository
    {
        List<SystemUrlMasterDTO> GetSystemUrlMaster(string kaisyaCd, string tenpoCd, string kbUrl);
    }
}
