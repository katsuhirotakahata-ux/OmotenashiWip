using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Linq;
using Lexus.Omotenashi.L0Biz.Models.VehicleCondition;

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

        #region 定数
        /// <summary>
        /// 指定時間なし表記
        /// </summary>
        private static readonly string NO_TIME = "--:--";
        #endregion

        /// <summary>
        /// 予約情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社ID</param>
        /// <param name="tenpoCd">店舗ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>予約情報モデル</returns>
        public SC9L00243Reservation GetReservationInfo(string kaisyaCd, string tenpoCd, decimal rttCd)
        {

            SC9L00243Reservation reservation = new SC9L00243Reservation();
            List<SC9L00243ReservationDetail> detailList = new List<SC9L00243ReservationDetail>();

            // 来店通知情報取得
            DataTable notifyVisitData = this.DbContext.SC9L00243Repository.GetNotifyVisit(rttCd);

            if (notifyVisitData.Rows.Count == 0)
            {
                reservation.Detail = detailList;
                return reservation;
            }

            // 予約ID設定
            reservation.CdYoyaku = decimal.Parse(GetTableData(notifyVisitData, "CD_YOYAKU"));

            // 来店日時設定
            reservation.TmComstore = GetTableData(notifyVisitData, "DT_KENTI");

            // 待ち外出区分
            reservation.KbUmatigaisyutu = GetTableData(notifyVisitData, "KB_UMATIGAISYUTU");

            // 休憩外出フラグ
            reservation.FgKyukeigaisyutu = GetTableData(notifyVisitData, "FG_KYUKEIGAISYUTU");

            // 来店目的名称
            reservation.MjUmokuteki = GetTableData(notifyVisitData, "MJ_UMOKUTEKI");

            // 待ち外出処理("外出"または"休憩外出"の場合)
            if (L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut.Equals(reservation.KbUmatigaisyutu) || L2Constant.TVWL225TConst.FG_KYUKEIGAISYUTU.RestGoOut.Equals(reservation.FgKyukeigaisyutu))
            {
                // 外出の場合、戻り時間取得
                string ddUmodori = GetTableData(notifyVisitData, "DD_UMODORI");
                string tmUmodori = GetTableData(notifyVisitData, "TM_UMODORI");
                if (!string.IsNullOrWhiteSpace(ddUmodori))
                {
                    string dtYoyaku = GetTableData(notifyVisitData, "DT_YOYAKU");
                    if (dtYoyaku == ddUmodori)
                    {
                        if (!string.IsNullOrWhiteSpace(tmUmodori))
                        {
                            // 予約日（現在日）と引き取り予定日が同じ場合、時刻のみ表示
                            reservation.DtUmodori = tmUmodori.Substring(0, 2) + ":" + tmUmodori.Substring(2, 2);
                        }
                        else
                        {
                            reservation.DtUmodori = NO_TIME;
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(tmUmodori))
                        {
                            // 予約日（現在日）と引き取り予定日が異なる場合、日付と時刻を表示
                            var dtUmodori = DateTime.ParseExact(ddUmodori + tmUmodori, "yyyyMMddHHmm", null);
                            reservation.DtUmodori = dtUmodori.ToString("MM/dd HH:mm");
                        }
                        else
                        {
                            reservation.DtUmodori = ddUmodori.Substring(4, 2) + "/" + ddUmodori.Substring(6, 2) + " " + NO_TIME;
                        }
                    }
                }
            }

            DataTable reservationData = null;

            // 受付ステータス判定
            string ukest = GetTableData(notifyVisitData, "CD_UKEST");
            if (L2Constant.TVWL225TConst.CD_UKEST.Untreated.Equals(ukest)
                || L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete.Equals(ukest)
                || L2Constant.TVWL225TConst.CD_UKEST.Welcome.Equals(ukest))
            {
                // 未処理・お出迎え中（受付完了前）
                reservationData = this.DbContext.SC9L00243Repository.GetReservation(
                    kaisyaCd, tenpoCd,
                    GetTableData(notifyVisitData, "CD_VCL"),
                    GetTableData(notifyVisitData, "CD_CSTMR"),
                    DateTime.Now.ToString("yyyyMMdd"), reservation.TmComstore.Replace(":", ""));
            }
            else
            {
                // 受付完了後
                reservationData = this.DbContext.SC9L00243Repository.GetReservation(rttCd);
            }

            if (reservationData.Rows.Count > 0)
            {
                // 洗車来店が存在する ( = 洗車枠がとられていない = 待ち・外出未選択) の場合
                // ※予約時は「洗車来店」、来店後の目的編集は「来店」となるため
                //   「洗車来店」が存在するのは予約データのみ。
                //   そのため、来店通知の目的コードは確認しない。
                if (reservationData.Rows
                    .Cast<DataRow>()
                    .Select(row => GetTableRowData(row, "CD_UMOKUTEKI"))
                    .Any(mokuteki => mokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashVisit))
                {
                    // 待ち外出区分を空にする
                    reservation.KbUmatigaisyutu = string.Empty;
                }

                bool waitOutViewFlg = true;
                foreach (DataRow row in reservationData.Rows)
                {
                    var detail = new SC9L00243ReservationDetail();
                    detail.CdUmokuteki = GetTableRowData(row, "CD_UMOKUTEKI");
                    detail.MjUmokuteki = GetTableRowData(row, "MJ_UMOKUTEKI");
                    detail.Content = GetTableRowData(row, "MJ_MEM");
                    detail.MjDaisyame = GetTableRowData(row, "MJ_DAISYAME");

                    // 待ち外出処理（商談、試乗、L利用以外実施）
                    //if (waitOutViewFlg == false &&
                    //    (!(detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.Opportunity ||
                    //    detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.TestDrive ||
                    //    detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.UseLounge))
                    //{
                    //    waitOutViewFlg = true;
                    //}

                    if (detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.UseParking)
                    {
                        // P利用
                        string time = GetTableRowData(row, "TM_YOTEI");
                        if (!string.IsNullOrWhiteSpace(time))
                        {
                            detail.TmYoyaku = time.Substring(0, 2) + ":" + time.Substring(2, 2);
                        }

                        string ddHkyotei = GetTableRowData(row, "DD_HKYOTEI");
                        string tmHkyotei = GetTableRowData(row, "TM_HKYOTEI");

                        if (!string.IsNullOrWhiteSpace(ddHkyotei) && !string.IsNullOrWhiteSpace(tmHkyotei))
                        {
                            string dtYoyaku = row["DT_YOYAKU"].ToString();
                            if (dtYoyaku == ddHkyotei)
                            {
                                // 予約日（現在日）と作業終了年月日が同じ場合、時刻のみ表示
                                detail.DtHkyotei = tmHkyotei.Substring(0, 2) + ":" + tmHkyotei.Substring(2, 2);
                            }
                            else
                            {
                                // 予約日（現在日）と作業終了年月日が異なる場合、日付と時刻を表示
                                var dtHkyotei = DateTime.ParseExact(ddHkyotei + tmHkyotei, "yyyyMMddHHmm", null);
                                detail.DtHkyotei = dtHkyotei.ToString("MM/dd HH:mm");
                            }
                        }
                    }
                    else if (detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.Service)
                    {
                        // サービス

                        // 担当TS設定
                        reservation.TantoTs = GetTableRowData(row, "KJ_MEKA");

                        DateTime? dtSyukoyt = GetTableRowDataDate(row, "DT_SYUKOYT");

                        if (dtSyukoyt != null)
                        {
                            string dtYoyaku = row["DT_YOYAKU"].ToString();
                            if (dtYoyaku == dtSyukoyt.Value.ToString("yyyyMMdd"))
                            {
                                // 予約日（現在日）と引渡予定年月日が同じ場合、時刻のみ表示
                                detail.DtHkyotei = dtSyukoyt.Value.ToString("HH:mm");
                            }
                            else
                            {
                                // 予約日（現在日）と引渡予定年月日が異なる場合、日付と時刻を表示
                                detail.DtHkyotei = dtSyukoyt.Value.ToString("MM/dd HH:mm");
                            }
                        }

                        reservation.WorkSequence = this.ServiceContext.VehicleConditionService.GetWorkSequence(kaisyaCd, tenpoCd, rttCd, detail.CdUmokuteki);
                    }
                    else if (detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash)
                    {
                        // 洗車
                        // 引渡予定時間取得（来店通知から取得する）
                        string ddSgyoed = GetTableData(notifyVisitData, "DD_SGYOED");
                        string tmSgyoed = GetTableData(notifyVisitData, "TM_SGYOED");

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

                        reservation.WorkSequence = this.ServiceContext.VehicleConditionService.GetWorkSequence(kaisyaCd, tenpoCd, rttCd, detail.CdUmokuteki);
                    }
                    else if (detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.Opportunity)
                    {
                        // 商談
                        
                        // 車名リストの取得
                        decimal cdYoyaku = Decimal.Parse(GetTableRowData(row, "CD_YOYAKU"));
                        List<SyameiModel> syameiList = new List<SyameiModel>();
                        List<TVWL108TDTO> dto = DbContext.PurposeRepository.GetSyoudanNaiyou(cdYoyaku);
                        foreach (var naiyou in dto)
                        {
                            SyameiModel syamei = new SyameiModel();
                            syamei.seqNo = naiyou.NoSeq;
                            syamei.carName = naiyou.MjSyamei;
                            syamei.carGrade = naiyou.KnMeisyou;
                            syamei.carColor = naiyou.KnHinmei;
                            syameiList.Add(syamei);
                        }
                        detail.SyameiList = syameiList;
                    }
                    
                    // 施設予約情報を取得
                    if (detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.TestDrive ||
                        detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.Delivery ||
                        detail.CdUmokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.UseLounge)
                    {
                        detail.FacilityReservationList = this.ServiceContext.FacilityReservationService
                            .GetFacilityReservationList(detail.CdUmokuteki, GetTableRowDataDecimal(row, "CD_YOYAKU"), kaisyaCd, tenpoCd, rttCd);

                    }
                    detailList.Add(detail);
                }
                reservation.IsWaitOutView = waitOutViewFlg;
            }
            reservation.Detail = detailList;

            

            return reservation;
        }

        /// <summary>
        /// 0行目のテーブルデータを取得する
        /// </summary>
        /// <param name="dt">データテーブル</param>
        /// <param name="column">項目名</param>
        /// <returns>値（nullの場合はEmpty）</returns>
        private string GetTableData(DataTable dt, string column)
        {
            return GetTableRowData(dt.Rows[0], column);
        }

        /// <summary>
        /// データを取得する
        /// </summary>
        /// <param name="row">DataRow</param>
        /// <param name="column">項目名</param>
        /// <returns>値（nullの場合はEmpty）</returns>
        private string GetTableRowData(DataRow row, string column)
        {
            string result = string.Empty;

            if (row[column] != null)
            {
                result = row[column].ToString();
            }

            return result;
        }

        /// <summary>
        /// データを取得する
        /// </summary>
        /// <param name="row">DataRow</param>
        /// <param name="column">項目名</param>
        /// <returns>値（nullの場合は0）</returns>
        private decimal GetTableRowDataDecimal(DataRow row, string column)
        {
            decimal result = 0;

            if (row[column] != null)
            {
                Decimal.TryParse(row[column].ToString(), out result);
            }

            return result;
        }

        /// <summary>
        /// データを取得する
        /// </summary>
        /// <param name="row">DataRow</param>
        /// <param name="column">項目名</param>
        /// <returns>値（nullの場合はnull）</returns>
        private DateTime? GetTableRowDataDate(DataRow row, string column)
        {
            DateTime? result = null;

            if (row[column] != null)
            {
                DateTime outDateTime;
                var ok = DateTime.TryParse(row[column].ToString(), out outDateTime);
                if (ok)
                {
                    result = outDateTime;
                }
            }

            return result;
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

        /// <summary>
        /// 来店者情報を取得する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kaotutiCd">顔通知ID</param>
        /// <param name="tenpoCd">店舗ID</param>
        /// <returns>来店者情報</returns>
        public DataTable GetVisitorInformation(decimal rttCd, string kaisyaCd, string tenpoCd)
        {
            return this.DbContext.SC9L00243Repository.GetVisitorInformation(rttCd, kaisyaCd, tenpoCd);
        }

    }
}