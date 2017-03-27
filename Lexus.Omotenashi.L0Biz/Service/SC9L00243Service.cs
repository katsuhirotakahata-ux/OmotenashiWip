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
            reservation.TantoTs = dt.Rows[0]["KJ_MEKA"].ToString();
            string time = dt.Rows[0]["TM_YOTEI"].ToString();
            reservation.DtYoyaku = time.Substring(0, 2) + ":" + time.Substring(2, 2);
            var detailList = new List<SC9L00243ReservationDetail>();

            foreach (DataRow row in dt.Rows)
            {
                var detail = new SC9L00243ReservationDetail();
                detail.CdUmokuteki = row["CD_UMOKUTEKI"].ToString();
                detail.MjUmokuteki = row["MJ_UMOKUTEKI"].ToString();
                detail.Content = row["MJ_MEM"].ToString();

                if (detail.CdUmokuteki.Equals("10"))
                {
                    // L6ケア
                    detail.ColumnName = "";
                }
                else if (detail.CdUmokuteki.Equals("30"))
                {
                    // 商談
                    detail.ColumnName = "検討車両";
                }
                else if (detail.CdUmokuteki.Equals("31"))
                {
                    // 試乗
                    detail.ColumnName = "試乗車両";
                }
                else if (detail.CdUmokuteki.Equals("43"))
                {
                    // L利用
                    detail.ColumnName = "ラウンジ";
                }
                else if (detail.CdUmokuteki.Equals("42"))
                {
                    // P利用
                    detail.ColumnName = "P利用";
                }
                else if (detail.CdUmokuteki.Equals("41"))
                {
                    // 納車
                    detail.ColumnName = "納車";
                }
                else if (detail.CdUmokuteki.Equals("40"))
                {
                    // サービス飛込み
                    detail.ColumnName = "試乗車両";
                }
                else if (detail.CdUmokuteki.Equals("99"))
                {
                    // その他
                    detail.ColumnName = "その他";
                }

                detailList.Add(detail);
            }

            reservation.Detail = detailList;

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

    }
}
