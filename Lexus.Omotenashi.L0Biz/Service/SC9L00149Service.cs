using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Configuration;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// SC9L00149_来店詳細画面サービス
    /// </summary>
    public class SC9L00149Service : BaseService<L0ServiceContext, L0DbAccessContext>, Lexus.Omotenashi.L0Biz.Service.ISC9L00149Service
    {

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L00149Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        /// <summary>
        /// 予約情報を取得する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>予約情報モデル</returns>
        public SC9L00149Reservation GetReservationInfo(decimal rttCd)
        {

            var dt = this.DbContext.SC9L00149Repository.GetReservation(rttCd);

            SC9L00149Reservation reservation = new SC9L00149Reservation();
            reservation.TantoTs = dt.Rows[0]["KJ_MEKA"].ToString();
            string time = dt.Rows[0]["TM_YOTEI"].ToString();
            reservation.DtYoyaku = time.Substring(0, 2) + ":" + time.Substring(2, 2);
            var detailList = new List<SC9L00149ReservationDetail>();

            var detail1 = new SC9L00149ReservationDetail();
            detail1.CdUmokuteki = dt.Rows[0]["TM_YOTEI"].ToString();
            detail1.MjUmokuteki = dt.Rows[0]["TM_YOTEI"].ToString();
            detail1.ColumnName = dt.Rows[0]["TM_YOTEI"].ToString();
            detail1.Content = dt.Rows[0]["TM_YOTEI"].ToString();

            return reservation;
        }
    }
}
