using Lexus.Omotenashi.L2DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// 来店通知APIデータアクセスクラスのInterface
    /// </summary>
    public interface INotifyVisitRepository
    {
        /// <summary>
        /// 来店通知テーブル作成処理
        /// </summary>
        /// <param name="dto">来店通知テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        int InsertTVWL201T(TVWL201TDTO dto, DbTransaction tx);

        /// <summary>
        /// 来店通知_車両テーブル作成処理
        /// </summary>
        /// <param name="dto">来店通知_車両テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        int InsertTVWL202T(TVWL202TDTO dto, DbTransaction tx);

        /// <summary>
        /// 来店通知_顧客テーブル作成処理
        /// </summary>
        /// <param name="dto">来店通知_顧客テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        int InsertTVWL203T(TVWL203TDTO dto, DbTransaction tx);

        /// <summary>
        /// 来店通知_予定テーブル作成処理
        /// </summary>
        /// <param name="dto">来店通知_顧客テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        int InsertTVWL204T(TVWL204TDTO dto, DbTransaction tx);

        /// <summary>
        /// 来店通知_eケアテーブル作成処理
        /// </summary>
        /// <param name="dto">来店通知_顧客テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        int InsertTVWL205T(TVWL205TDTO dto, DbTransaction tx);

        /// <summary>
        /// 該当店舗の端末設定情報を取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <returns>端末設定情報</returns>
        DataTable GetAllDeviceInfos(string CdKaisya, string CdTenpo);
    }
}
