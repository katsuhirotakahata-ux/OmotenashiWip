using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09909DBAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.BC9L09909DBAccess.Interface
{
    public interface IBC9L09909Repository
    {
        /// <summary>
        /// TVWL041Tを取得する
        /// </summary>
        /// <returns></returns>
        BC9L09909TVWL041TDTO SelectTVWL041T();

        /// <summary>
        /// 設定値を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="gmblockCd"></param>
        /// <param name="settingCd"></param>
        /// <returns></returns>
        SettingMasterDTO GetSettingMaster(string kaisyaCd, string tenpoCd, string gmblockCd, string settingCd);
    }
}
