using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// 来店通知情報操作APIインターフェース
    /// </summary>
    public interface INotifyVisitInfomationRepository
    {
        /// <summary>
        /// 来店通知テーブルを取得
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        DataTable GetNotifyVisitInfo(decimal NotifyVisitID);

        /// <summary>
        /// 来店通知テーブルの応対SC社員コードを更新
        /// </summary>
        /// <param name="dto">来店通知DTO</param>
        /// <returns>処理結果</returns>
        int UpdateOutaiSC(TVWL225TDTO dto);

        /// <summary>
        /// 来店通知テーブルの顧客情報に関連する部分を更新
        /// </summary>
        /// <param name="dto">来店通知DTO</param>
        /// <param name="fgSiyosya">使用者情報有無</param>
        /// <returns>処理結果</returns>
        int UpdateCustomerInfo(TVWL225TDTO dto, bool fgSiyosya);

        /// <summary>
        /// 来店通知テーブルの車両情報に関連する部分
        /// </summary>
        /// <param name="dto">来店通知DTO</param>
        /// <returns>処理結果</returns>
        int UpdateVclInfo(TVWL225TDTO dto);

        /// <summary>
        /// スタッフマスタView取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="CdStuff">スタッフコード</param>
        /// <returns>来店通知情報</returns>
        DataTable GetStaffMaster(string CdKaisya, string CdTenpo, string CdStuff);

        /// <summary>
        /// 共通店舗DB取得
        /// </summary>
        /// <param name="CdKaisya">販売会社コード</param>
        /// <param name="CdTenpo">販売店舗コード</param>
        /// <returns>来店通知情報</returns>
        DataTable GetTenpoInfo(string CdKaisya, string CdTenpo);
    }
}
