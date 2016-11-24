using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class ReservationsCustomerService : BaseService<L0ServiceContext, L0DbAccessContext>, IReservationsCustomerService
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public ReservationsCustomerService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 来店完了時に実行する
        /// </summary>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public void Visit(string vclCd, string cstmrCd, string rttCd)
        {
            // nullチェック
            if (string.IsNullOrEmpty(vclCd) || string.IsNullOrEmpty(cstmrCd) || string.IsNullOrEmpty(rttCd))
            {
                return;
            }

            // 現在の日付を取得
            string yoyakuDt = DateTime.Now.ToString("yyyyMMdd");

            // ステータスを更新
            this.DbContext.ReservationsCustomer.UpdateVisit(yoyakuDt, vclCd, cstmrCd, rttCd);

        }

        /// <summary>
        /// 来店完了時に実行する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public void Visit(string yoyakuCd, string rttCd)
        {
            // nullチェック
            if (string.IsNullOrEmpty(yoyakuCd) || string.IsNullOrEmpty(rttCd))
            {
                return;
            }

            // ステータスを更新
            this.DbContext.ReservationsCustomer.UpdateVisit(yoyakuCd, rttCd);
        }

        /// <summary>
        /// 退店時に実行する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public void Leave(string rttCd)
        {
            // nullチェック
            if (string.IsNullOrEmpty(rttCd))
            {
                return;
            }

            // ステータスを更新
            this.DbContext.ReservationsCustomer.UpdateLeave(rttCd);
        }

        /// <summary>
        /// 退店キャンセル時に実行する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public void LeaveCancel(string rttCd)
        {
            // nullチェック
            if (string.IsNullOrEmpty(rttCd))
            {
                return;
            }

            // ステータスを更新
            this.DbContext.ReservationsCustomer.UpdateLeaveCancel(rttCd);
        }
    }
}
