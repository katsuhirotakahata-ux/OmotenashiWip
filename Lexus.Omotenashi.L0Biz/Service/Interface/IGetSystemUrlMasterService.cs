using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// システムURLマスタ取得インターフェイス
    /// </summary>
    public interface IGetSystemUrlMasterService
    {
        SystemUrlMasterModel GetSystemUrlMaster(string kaisyaCd, string tenpoCd, string kbUrl);
    }
}
