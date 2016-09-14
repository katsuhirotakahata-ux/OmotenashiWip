using Lexus.Omotenashi.L2DbAccess.Entity;
using System;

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
        /// <param name="entity">受信ナンバー</param>
        /// <returns>来店通知_非通知車両情報の数</returns>
        int GetNonNotificationVehicle(TVWL208TEntity entity);

        /// <summary>
        /// 来店通知情報の登録
        /// </summary>
        /// <param name="entity">登録内容</param>
        /// <returns>処理結果</returns>
        int GetNonNotificationVehicle(TVWL201TEntity entity);

        /// <summary>
        /// 来店通知IDを取得
        /// </summary>
        /// <returns>来店通知ID</returns>
        decimal GetRttCd();
    }
}
