using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Data;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// SC9L09802_表示時間設定データアクセスのインターフェース
    /// </summary>
    public interface ISC9L09802Repository
    {
        /// <summary>
        /// 設定値一覧情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>設定値一覧</returns>
        DataTable GetSettingListInfo(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 設定値マスタを更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGmblock">業務ブロックコード</param>
        /// <param name="cdSetting">設定値コード</param>
        /// <param name="mjSetvalue">設定値名称</param>
        /// <returns>処理結果件数</returns>
        int UpdateSettingMaster(string cdKaisya, string cdTenpo, string cdGmblock, string cdSetting, string mjSetvalue);
    }
}
