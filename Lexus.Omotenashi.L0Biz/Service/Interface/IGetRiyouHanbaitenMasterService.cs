using Lexus.Omotenashi.L0Biz.Models;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IGetRiyouHanbaitenMasterService
    {

        /// <summary>
        /// 利用販売店テーブルから設定値を取得する。
        /// </summary>
        /// <param name="key">取得対象カラム</param>
        /// <returns>設定値</returns>
        Dictionary<string, object> GetConfigValue(string key);


        /// <summary>
        /// 利用店舗マスタから店舗コードを取得
        /// </summary>
        /// <returns>店舗コード</returns>
        string[] GetConfigTenpoValue();
    }
}
