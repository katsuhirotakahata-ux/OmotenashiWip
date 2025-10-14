using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.Common.Constant;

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
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public void Visit(decimal vclCd, decimal cstmrCd, decimal rttCd, string kaisyaCd, string tenpoCd)
        {
            // 現在の日付を取得
            string yoyakuDt = DateTime.Now.ToString("yyyyMMdd");

            // 来店通知と関連付く予約件数を取得
            var cnt = DbContext.ReservationsCustomer.GetConnectedCount(yoyakuDt, vclCd, cstmrCd, rttCd);
            if (cnt == 0)
            {
                // ステータスを更新
                this.DbContext.ReservationsCustomer.UpdateVisit(yoyakuDt, vclCd, cstmrCd, rttCd, kaisyaCd, tenpoCd);
            }
        }

        /// <summary>
        /// 来店完了時に実行する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public void Visit(decimal yoyakuCd, decimal rttCd)
        {
            // ステータスを更新
            this.DbContext.ReservationsCustomer.UpdateVisit(yoyakuCd, rttCd);
        }

        /// <summary>
        /// 来店キャンセル時に実行する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns></returns>
        public void VisitCancel(decimal yoyakuCd)
        {
            // ステータスを更新
            this.DbContext.ReservationsCustomer.UpdateVisitCancel(yoyakuCd);
        }

        /// <summary>
        /// 退店時に実行する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public void Leave(decimal rttCd)
        {
            // 来店通知情報の取得
            var raitenTuti = ServiceContext.ReceptionService.GetRaitenTuti(rttCd);
            
            foreach(string cdUkest in L2Constant.TVWL225TConst.CD_UKEST.BeforeCompReceptionRange )
            {
                // 来店通知が受付完了前であれば、来店目的の確定処理を行う
                if (raitenTuti.CdUkest == cdUkest)
                {
                    // 来店目的の確定処理
                    ServiceContext.VisitPurposeInfo.ReflectVistPurposeInReservation(raitenTuti.CdKaisya, raitenTuti.CdTenpo, raitenTuti.CdVcl, raitenTuti.CdCstmr, raitenTuti.DtKenti.ToString("yyyyMMdd"), rttCd, raitenTuti.CdYoyaku);
                    break;
                }
            }

            // ステータスを更新
            this.DbContext.ReservationsCustomer.UpdateLeave(rttCd);
        }

        /// <summary>
        /// 退店キャンセル時に実行する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public void LeaveCancel(decimal rttCd)
        {
            // ステータスを更新
            this.DbContext.ReservationsCustomer.UpdateLeaveCancel(rttCd);
        }
    }
}
