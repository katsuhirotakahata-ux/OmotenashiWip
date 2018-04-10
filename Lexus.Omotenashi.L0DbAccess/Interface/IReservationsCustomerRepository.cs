using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IReservationsCustomerRepository
    {
        /// <summary>
        /// 来店通知と関連付けられている予約件数を取得する
        /// </summary>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>関連付けられている予約件数</returns>
        decimal GetConnectedCount(string yoyakuDt, decimal vclCd, decimal cstmrCd, decimal rttCd);

        /// <summary>
        /// 来店完了時にステータスを来店中に更新する
        /// </summary>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        void UpdateVisit(string yoyakuDt, decimal vclCd, decimal cstmrCd, decimal rttCd, string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 来店完了時にステータスを来店中に更新する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        void UpdateVisit(decimal yoyakuCd, decimal rttCd);

        /// <summary>
        /// 来店キャンセル時にステータスを来店予定にし
        /// 来店通知IDをnullに更新する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns></returns>
        void UpdateVisitCancel(decimal yoyakuCd);

        /// <summary>
        /// 退店時にステータスを退店済に更新する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        void UpdateLeave(decimal rttCd);

        /// <summary>
        /// 退店キャンセル時にステータスを来店中に更新する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        void UpdateLeaveCancel(decimal rttCd);
    }
}
