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
        /// 来店完了時にステータスを来店中に更新する
        /// </summary>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        int UpdateVisit(string yoyakuDt, string vclCd, string cstmrCd, string rttCd);

        /// <summary>
        /// 来店完了時にステータスを来店中に更新する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        int UpdateVisit(string yoyakuCd, string rttCd);

        /// <summary>
        /// 退店時にステータスを退店済に更新する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        int UpdateLeave(string rttCd);

        /// <summary>
        /// 退店キャンセル時にステータスを来店中に更新する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        int UpdateLeaveCancel(string rttCd);
    }
}
