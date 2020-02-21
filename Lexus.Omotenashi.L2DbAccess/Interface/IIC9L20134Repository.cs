using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// IC9L20134_お出迎え回答受信IFのデータアクセスInterface
    /// </summary>
    public interface IIC9L20134Repository
    {
        /// <summary>
        /// お出迎え担当スタッフ情報を更新
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <param name="welcomeDate">お出迎え応答日時</param>
        /// <param name="welcomeStaffCode">お出迎えスタッフコード</param>
        /// <param name="welcomeStaffName">お出迎えスタッフ名</param>
        /// <param name="uketukeStatus">受付ｽﾃｰﾀｽ</param>
        /// <returns></returns>
        int UpdateWelcomeStaffInfo(string notifyVisitId, string welcomeDate, string welcomeStaffCode, string welcomeStaffName, string uketukeStatus);
       
        /// <summary>
        /// 来店通知情報を取得する
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <param name="haitaFlg">排他フラグ</param>
        /// <returns>来店通知情報</returns>
        DataTable GetNotifyVisitInfo(string notifyVisitId, ref bool haitaFlg);
        
        /// <summary>
        /// 応対中の来店通知情報を取得する
        /// </summary>
        /// <param name="welcomeStaffCode">お出迎えスタッフコード</param>
        /// <returns>来店通知情報</returns>
        DataTable GetOutaichuRaitenTutiData(string welcomeStaffCode);

        /// <summary>
        /// 来店通知テーブルの無料洗車予約情報を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="DdSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="TmSgyoed">作業終了時間(HHMM形式)</param>
        /// <returns>処理結果コード</returns>
        int UpdateCarWashInfo(decimal NotifyVisitID, decimal cdCstmr, decimal cdVcl, string KbMatiGaisyutu, string DdSgyoed, string TmSgyoed);
    }
}
