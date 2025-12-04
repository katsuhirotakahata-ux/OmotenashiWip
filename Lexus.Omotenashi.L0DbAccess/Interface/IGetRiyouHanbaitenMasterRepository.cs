using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Collections.Generic;
using System.Data;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IGetRiyouHanbaitenMasterRepository
    {

        /// <summary>
        /// 利用販売店マスタを取得
        /// </summary>
        /// <param name="key"></param>
        /// <returns>取得対象カラム、設定値</returns>
        DataTable Get_TVWL049M_key(string key);

        /// <summary>
        /// 利用店舗マスタから店舗コードを取得
        /// </summary>
        /// <returns>店舗コード</returns>
        DataTable Get_TVWL050M_Tenpo();
    }
}
