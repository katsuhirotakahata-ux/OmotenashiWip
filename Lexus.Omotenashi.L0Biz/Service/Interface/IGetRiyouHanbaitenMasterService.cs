using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IGetRiyouHanbaitenMasterService
    {

        /// <summary>
        /// 利用販売店テーブルから設定値を取得する。
        /// </summary>
        /// <param name="hanbaitenCd">販売店コード</param>
        /// <param name="key">取得対象カラム</param>
        /// <returns>設定値</returns>
        Dictionary<string, object> GetConfigValue(string hanbaitenCd, string key);
    }
}
