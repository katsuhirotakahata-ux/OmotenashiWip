using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// SC9L09802_表示時間設定画面サービス
    /// </summary>
    public interface ISC9L09802Service
    {
        /// <summary>
        /// 設定値一覧情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>設定値一覧</returns>
        List<SC9L09802SettingListInfo> GetSettingListInfo(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 設定値マスタを更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="targetList">更新対象のリスト</param>
        void UpdateSettingMaster(string cdKaisya, string cdTenpo, List<SC9L09802SettingMaster> targetList);
    }
}
