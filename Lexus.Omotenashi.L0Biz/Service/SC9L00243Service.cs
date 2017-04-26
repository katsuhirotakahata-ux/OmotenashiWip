using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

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
                reservation.CdYoyaku = decimal.Parse(dt.Rows[0]["CD_YOYAKU"].ToString());
                reservation.TantoTs = dt.Rows[0]["KJ_MEKA"].ToString();
                reservation.TmComstore = dt.Rows[0]["DT_KENTI"].ToString();
                string time = dt.Rows[0]["TM_YOTEI"].ToString();
                if (!string.IsNullOrWhiteSpace(time))
                {
                    reservation.TmYoyaku = time.Substring(0, 2) + ":" + time.Substring(2, 2);
                }
                var detailList = new List<SC9L00243ReservationDetail>();

                foreach (DataRow row in dt.Rows)
                {
                    var detail = new SC9L00243ReservationDetail();
                    detail.CdUmokuteki = row["CD_UMOKUTEKI"].ToString();
                    detail.MjUmokuteki = row["MJ_UMOKUTEKI"].ToString();
                    detail.Content = row["MJ_MEM"].ToString();
                    detail.MjDaisyame = row["MJ_DAISYAME"].ToString();
                    detail.KbUmatigaisyutu = row["KB_UMATIGAISYUTU"].ToString();

                    // 待ち外出処理（商談、試乗、L利用以外実施）
                    if (!(detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.Opportunity ||
                        detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.TestDrive ||
                        detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.UseLounge))
                    {
                        if (detail.KbUmatigaisyutu == L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut)
                        {
                            // 外出の場合、戻り時間取得
                            string ddUmodori = row["DD_UMODORI"].ToString();
                            string tmUmodori = row["TM_UMODORI"].ToString();
                            if (!string.IsNullOrWhiteSpace(ddUmodori) && !string.IsNullOrWhiteSpace(tmUmodori))
                            {
                                string dtYoyaku = row["DT_YOYAKU"].ToString();
                                if (dtYoyaku == ddUmodori)
                                {
                                    // 予約日（現在日）と引き取り予定日が同じ場合、時刻のみ表示
                                    detail.DtUmodori = tmUmodori.Substring(0, 2) + ":" + tmUmodori.Substring(2, 2);
                                }
                                else
                                {
                                    // 予約日（現在日）と引き取り予定日が異なる場合、日付と時刻を表示
                                    var dtUmodori = DateTime.ParseExact(ddUmodori + tmUmodori, "yyyyMMddHHmm", null);
                                    detail.DtUmodori = dtUmodori.ToString("MM/dd HH:mm");
                                }
                            }
                        }
                    }

                    if (detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.UseParking)
                    {
                        // P利用
                        string ddSgyoed = row["DD_SGYOED"].ToString();
                        string tmSgyoed = row["TM_SGYOED"].ToString();

                        if (!string.IsNullOrWhiteSpace(ddSgyoed) && !string.IsNullOrWhiteSpace(tmSgyoed))
                        {
                            string dtYoyaku = row["DT_YOYAKU"].ToString();
                            if (dtYoyaku == ddSgyoed)
                            {
                                // 予約日（現在日）と作業終了年月日が同じ場合、時刻のみ表示
                                detail.DtSgyoed = tmSgyoed.Substring(0, 2) + ":" + tmSgyoed.Substring(2, 2);
                            }
                            else
                            {
                                // 予約日（現在日）と作業終了年月日が異なる場合、日付と時刻を表示
                                var dtSgyoed = DateTime.ParseExact(ddSgyoed + tmSgyoed, "yyyyMMddHHmm", null);
                                detail.DtSgyoed = dtSgyoed.ToString("MM/dd HH:mm");
                            }
                        }
                    }
                    else if (detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.Service)
                    {
                        // サービス
                        string ddHkyotei = row["DD_HKYOTEI"].ToString();
                        string tmHkyotei = row["TM_HKYOTEI"].ToString();

                        if (!string.IsNullOrWhiteSpace(ddHkyotei) && !string.IsNullOrWhiteSpace(tmHkyotei))
                        {
                            string dtYoyaku = row["DT_YOYAKU"].ToString();
                            if (dtYoyaku == ddHkyotei)
                            {
                                // 予約日（現在日）と引渡予定年月日が同じ場合、時刻のみ表示
                                detail.DtHkyotei = tmHkyotei.Substring(0, 2) + ":" + tmHkyotei.Substring(2, 2);
                            }
                            else
                            {
                                // 予約日（現在日）と引渡予定年月日が異なる場合、日付と時刻を表示
                                var dtSgyoed = DateTime.ParseExact(ddHkyotei + tmHkyotei, "yyyyMMddHHmm", null);
                                detail.DtHkyotei = dtSgyoed.ToString("MM/dd HH:mm");
                            }
                        }
                    }
                    else if (detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash)
                    {

                        // 洗車
                        // 引渡予定時間取得
                        string ddSgyoed = row["DD_SGYOED"].ToString();
                        string tmSgyoed = row["TM_SGYOED"].ToString();

                        if (!string.IsNullOrWhiteSpace(ddSgyoed) && !string.IsNullOrWhiteSpace(tmSgyoed))
                        {
                            string dtYoyaku = row["DT_YOYAKU"].ToString();
                            if (dtYoyaku == ddSgyoed)
                            {
                                // 予約日（現在日）と作業終了年月日が同じ場合、時刻のみ表示
                                detail.DtHkyotei = tmSgyoed.Substring(0, 2) + ":" + tmSgyoed.Substring(2, 2);
                            }
                            else
                            {
                                // 予約日（現在日）と作業終了年月日が異なる場合、日付と時刻を表示
                                var dtSgyoed = DateTime.ParseExact(ddSgyoed + tmSgyoed, "yyyyMMddHHmm", null);
                                detail.DtHkyotei = dtSgyoed.ToString("MM/dd HH:mm");
                            }
                        }
                    }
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

        /// <summary>
        /// 顧客IDを取得する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kaotutiCd">顔通知ID</param>
        /// <returns>顧客ID</returns>
        public decimal GetCstmrCd(decimal rttCd, decimal kaotutiCd)
        {
            return this.DbContext.SC9L00243Repository.GetCstmrCd(rttCd, kaotutiCd);
        }
    }
}