using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IReservationsCustomerService
    {
        /// <summary>
        /// 来店完了時に実行する
        /// </summary>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        void Visit(decimal vclCd, decimal cstmrCd, decimal rttCd);
        
        /// <summary>
        /// 来店完了時に実行する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        void Visit(decimal yoyakuCd, decimal rttCd);

        /// <summary>
        /// 来店キャンセル時に実行する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns></returns>
        void VisitCancel(decimal yoyakuCd);

        /// <summary>
        /// 退店時に実行する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        void Leave(decimal rttCd);

        /// <summary>
        /// 退店キャンセル時に実行する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        void LeaveCancel(decimal rttCd);
    }
}
