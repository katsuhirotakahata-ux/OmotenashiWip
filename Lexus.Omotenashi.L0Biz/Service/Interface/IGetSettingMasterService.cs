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
    public interface IGetSettingMasterService
    {
        List<SettingMasterModel> GetSettingMaster(string kaisyaCd, string tenpoCd, string gmblockCd);

        SettingMasterModel GetSettingMaster(string kaisyaCd, string tenpoCd, string gmblockCd, string settingCd);

        /// <summary>
        /// 設定値を更新する
        /// </summary>
        int SetSettingMaster(string kaisyaCd, string tenpoCd, string gmblockCd, string settingCd, string settingValue);
    }
}
