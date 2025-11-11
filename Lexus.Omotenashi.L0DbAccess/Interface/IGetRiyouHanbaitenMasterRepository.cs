using System.Data;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IGetRiyouHanbaitenMasterRepository
    {

        /// <summary>
        /// 利用販売店マスタを取得
        /// </summary>
        /// <param name="hanbaitenCd"></param>
        /// <param name="key"></param>
        /// <returns>取得対象カラム、設定値</returns>
        DataTable Get_TVWL049M_key(string hanbaitenCd,string key);
    }
}
