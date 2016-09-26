using Lexus.Omotenashi.L2DbAccess.DTO;
using System;
using System.Data;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// IC9L20101_ナンバー通知APIデータアクセスクラスのインターフェイス
    /// </summary>
    public interface IIC9L20101Repository
    {
        /// <summary>
        /// 受信ナンバーを来店通知_非通知車両と照合する
        /// </summary>
        /// <param name="dto">受信ナンバー</param>
        /// <returns>来店通知_非通知車両情報の数</returns>
        int GetNonNotificationVehicle(TVWL208TDTO dto);

        /// <summary>
        /// 受信ナンバーからai21の車両情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種番号</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        DataTable GetNotificationCarInfo(string cdKaisya, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo);
        
        /// <summary>
        /// 受信ナンバーから未登録車両テーブルの車両情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        DataTable GetUnRegisteredCarInfo(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo);

        /// <summary>
        /// 車両情報からai21の顧客情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="costumerID">顧客ID</param>
        /// <returns>顧客情報</returns>
        DataTable GetCostomerInfo(string kaisyaCd, string customerID);

        /// <summary>
        /// 車両情報から未登録顧客テーブルの顧客情報を取得する
        /// </summary>
        /// <param name="costomerID">顧客ID</param>
        /// <returns>顧客情報</returns>
        DataTable GetUnRegisteredCostomerInfo(string costomerID);

        /// <summary>
        /// 来店通知情報の登録
        /// </summary>
        /// <param name="dto">登録内容</param>
        /// <returns>処理結果</returns>
        int SetNonNotificationVehicle(TVWL201TDTO dto);

        /// <summary>
        /// 来店通知IDを取得
        /// </summary>
        /// <returns>来店通知ID</returns>
        decimal GetRttCd();
    }
}
