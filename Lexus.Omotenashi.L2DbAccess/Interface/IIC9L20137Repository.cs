using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// IC9L20137_顔認証登録結果受信IFのデータアクセスクラス
    /// </summary>
    public interface IIC9L20137Repository
    {
        /// <summary>
        /// 顔認証登録結果の登録
        /// </summary>
        /// <param name="IdKaoTuuti">顔通知ID</param>
        /// <returns></returns>
        int UpdateFaceNotificationHisInfo(string IdKaoTuuti);

        /// <summary>
        /// 顔認証登録結果の登録
        /// </summary>
        /// <param name="IdKaoTouroku">顔登録ID</param>
        /// <param name="IdCustomer">顧客ID</param>
        /// <param name="IdKaoTuuti">顔通知ID</param>
        /// <param name="ret">終了コード</param>
        /// <returns></returns>
        void UpdateFaceNotificationHisInfo(string IdKaoTouroku, string IdCustomer, string IdKaoTuuti,ref int ret);

        /// <summary>
        /// 顔認証登録結果の登録
        /// </summary>
        /// <param name="IdKaoTuuti">顔通知ID</param>
        /// <param name="IdKaoTouroku">顔登録ID</param>
        /// <returns></returns>
        int UpdateKaotorokuCodeForIdKaoTuuti(string IdKaoTuuti, string IdKaoTouroku);

        /// <summary>
        /// 顔認証登録結果の登録
        /// </summary>
        /// <param name="IdNonNotification">顔認証非通知ID</param>
        /// <param name="IdKaoTouroku">顔登録ID</param>
        /// <returns></returns>
        int UpdateKaotorokuCodeForIdNonNotification(string IdNonNotification, string IdKaoTouroku);
    }
}
