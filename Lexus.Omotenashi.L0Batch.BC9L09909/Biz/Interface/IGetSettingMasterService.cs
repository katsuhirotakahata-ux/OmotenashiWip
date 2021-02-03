using System.Collections.Generic;
using Lexus.Omotenashi.BC9L09909Biz.Models;

namespace Lexus.Omotenashi.BC9L09909Biz.Interface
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
