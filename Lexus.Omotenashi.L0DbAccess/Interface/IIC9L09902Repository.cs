using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// IC9L09902_eケアウォーニング通知データアクセスのインターフェースクラス
    /// </summary>
    public interface IIC9L09902Repository
    {
        /// <summary>
        /// 会社コードDBを検索します
        /// </summary>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <returns>会社コードDB</returns>
        DataTable GetKaisyaCodeDb(string cdHanbaiten);

        /// <summary>
        /// eケアウォーニング通知履歴を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdYoukyu">要求No</param>
        /// <param name="dtTuti">前回通知日時</param>
        /// <returns>eケアウォーニング通知履歴</returns>
        DataTable GetECareWarningRireki(string cdKaisya, string cdTenpo, string cdYoukyu, string dtTuti);

        /// <summary>
        /// 担当営業取得を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdNoRikusi">登録No陸支コード</param>
        /// <param name="cdNoSyasyu">登録No車種区分</param>
        /// <param name="cdNoGyotai">登録No業態コード</param>
        /// <param name="cdNoSeiri">登録No整理番号</param>
        /// <returns>担当営業情報</returns>
        DataTable GetTantoEigyo(string cdKaisya, string cdNoRikusi, string cdNoSyasyu, string cdNoGyotai, string cdNoSeiri);

        /// <summary>
        /// eケアウォーニング通知履歴を作成/更新します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdYoukyu">要求No</param>
        /// <returns>処理件数</returns>
        int CreateOrUpdateECareWarningRireki(string cdKaisya, string cdTenpo, string cdYoukyu);
    }
}
