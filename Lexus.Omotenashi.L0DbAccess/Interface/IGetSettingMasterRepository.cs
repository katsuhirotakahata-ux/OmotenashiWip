using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IGetSettingMasterRepository
    {
        List<SettingMasterDTO> GetSettingMaster(string kaisyaCd, string tenpoCd, string gmblockCd);

        SettingMasterDTO GetSettingMaster(string kaisyaCd, string tenpoCd, string gmblockCd, string settingCd);

        /// <summary>
        /// 設定値を更新する
        /// </summary>
        int SetSettingMaster(string kaisyaCd, string tenpoCd, string gmblockCd, string settingCd, string settingValue);
    }
}
