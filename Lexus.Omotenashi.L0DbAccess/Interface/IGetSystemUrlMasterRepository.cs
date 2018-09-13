using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IGetSystemUrlMasterRepository
    {
        List<SystemUrlMasterDTO> GetSystemUrlMaster(string kaisyaCd, string tenpoCd, string kbUrl);

        SystemUrlMasterDTO GetSystemUrlMaster(string kaisyaCd, string kbUrl);

        /// <summary>
        /// 設定値を更新する
        /// </summary>
        int SetSystemUrlMaster(string KbUrl, string MjUrl);
    }
}
