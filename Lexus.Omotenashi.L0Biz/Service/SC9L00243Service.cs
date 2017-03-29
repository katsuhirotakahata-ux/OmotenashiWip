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
    /// SC9L00243_来店詳細画面サービス
    /// </summary>
    public class SC9L00243Service : BaseService<L0ServiceContext, L0DbAccessContext>, Lexus.Omotenashi.L0Biz.Service.ISC9L00243Service
    {

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L00243Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        /// <summary>
        /// 予約情報を取得する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>予約情報モデル</returns>
        public SC9L00243Reservation GetReservationInfo(decimal rttCd)
        {

            var dt = this.DbContext.SC9L00243Repository.GetReservation(rttCd);

            SC9L00243Reservation reservation = new SC9L00243Reservation();
            if (dt.Rows.Count > 0)
            {
                reservation.TantoTs = dt.Rows[0]["KJ_MEKA"].ToString();
                string time = dt.Rows[0]["TM_YOTEI"].ToString();
                if (!string.IsNullOrWhiteSpace(time))
                {
                    reservation.DtYoyaku = time.Substring(0, 2) + ":" + time.Substring(2, 2);
                }
                var detailList = new List<SC9L00243ReservationDetail>();

                foreach (DataRow row in dt.Rows)
                {
                    var detail = new SC9L00243ReservationDetail();
                    detail.CdUmokuteki = row["CD_UMOKUTEKI"].ToString();
                    detail.MjUmokuteki = row["MJ_UMOKUTEKI"].ToString();
                    detail.Content = row["MJ_MEM"].ToString();

                    detailList.Add(detail);
                }

                reservation.Detail = detailList;
            }

            return reservation;
        }

        /// <summary>
        /// お好み情報（来店者メモ）を取得する
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>お好み情報（来店者メモ）</returns>
        public string GetOkonomiJoho(decimal cstmrCd)
        {
            return this.DbContext.SC9L00243Repository.GetMjRtMemo(cstmrCd);
        }

        /// <summary>
        /// お好み情報（来店者メモ）を更新する
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="mjRtmemo">来店者メモ</param>
        public void UpdateOkonomiJoho(decimal cstmrCd, string mjRtmemo)
        {
            this.DbContext.SC9L00243Repository.UpdateMjRtMemo(cstmrCd, mjRtmemo);
        }
    }
}