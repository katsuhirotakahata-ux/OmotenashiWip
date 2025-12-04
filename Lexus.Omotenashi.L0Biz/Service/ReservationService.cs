using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class ReservationService : BaseService<L0ServiceContext, L0DbAccessContext>, IReservationService
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public ReservationService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        
        #region 定数
        /// <summary>
        /// LTCフラグ(ON)
        /// </summary>
        private const string LTCFLG = "1";
        #endregion

        /// <summary>
        /// 予約を元に来店通知を作成します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        public void CreateNotifyVisit(decimal yoyakuCd)
        {
            var reservation = DbContext.ReservationRepository.GetReservationInfo(yoyakuCd);
            if (!string.IsNullOrEmpty(reservation.CdNogyotai))
            {
                reservation.CdNogyotai = reservation.CdNogyotai.Trim();
            }
            if (!string.IsNullOrEmpty(reservation.CdNogyotaid))
            {
                reservation.CdNogyotaid = reservation.CdNogyotaid.Trim();
            }
            UpdateLtcFlg(reservation);
            var reservationEntityList = new List<TVWL101TDTO>();
            reservationEntityList.Add(reservation);

            var carEntity = DbContext.ReservationRepository.GetVehicleInfo(reservation.CdVcl, reservation.CdCstmr);
            var customerEntity = DbContext.ReservationRepository.GetCustomerInfo(reservation.CdCstmr);

            decimal? noWash = null;

            //予約情報にSMB予約IDがある かつ 洗車区分が「洗車あり」または「エンジニア洗車」 かつ 登録元区分が「SMB」の場合
            if (!string.IsNullOrEmpty(reservation.CdSmbyoyaku) &&
                (reservation.KbSensha == Common.Constant.L1Constant.TVWL101TConst.KB_SENSHA.SenshaAri || reservation.KbSensha == Common.Constant.L1Constant.TVWL101TConst.KB_SENSHA.EnjiniaSensha) &&
                reservation.KbTorokumot == Common.Constant.L1Constant.TVWL101TConst.KB_TOROKMOT.SMB)
            {
                //洗車Noの取得
                //noWash = DbContext.ReservationRepository.GetNoWash(yoyakuCd,reservation.CdKaisya,reservation.CdTenpo);
                //残課題対応_21PRJ00165　配信後の不具合対応のため追加
                noWash = null;
            }

            TVWL225TDTO notifyEntity = new TVWL225TDTO()
            {
                CdKaisya = reservation.CdKaisya,
                CdTenpo = reservation.CdTenpo,
                DtKenti = DateTime.Now,
                KjRikusim = reservation.KjRikusim,
                KbNosyasyu = reservation.KbNosyasyu,
                CdNogyotai = reservation.CdNogyotaid,
                NoNoseiri = reservation.NoNoseiri,
                CdGcamera = null,
                KbSyasyu = null,
                MjVclpicnm = null,
                KbInout = null,
                KbRtt = "0",
                NoWash = noWash
            };

            NotifyVisitInfo info = new NotifyVisitInfo()
            {
                Notification = notifyEntity,
                VehicleInfo = carEntity,
                CustomerInfo = customerEntity,
                PlanInfoList = reservationEntityList,
                FgToho = (reservation.CdVcl != 0) ? "0" : "1",
                FgSraiten = "0",
                DtZraiten = null,
                TutiIds = new string[] { "2110", "4200" }
            };

            var resultCd = ServiceContext.NotifyVisitService.Notify(info);
            if (resultCd != "0")
            {
                throw new InvalidOperationException("Notify result = " + resultCd);
            }
        }

        /// <summary>
        /// 予約情報を元に既に来店済みか判断
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="checkType">判断タイプ(1:来店 2:削除)</param>
        public bool IsVisit(decimal yoyakuCd, string checkType)
        {
            DataTable dt = DbContext.ReservationRepository.GetRaitenTuti(yoyakuCd);
            if (checkType == "1")
            {
                dt = DbContext.ReservationRepository.GetRaitenTuti(yoyakuCd);
            }
            else
            {
                dt = DbContext.ReservationRepository.GetRaitenTutiToReserv(yoyakuCd);
            }

            if (dt == null || dt.Rows.Count == 0)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 予約時顧客情報を取得する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>来店予定情報</returns>
        public ReservationCustomerDTO GetReservationCustomerInfo(decimal yoyakuCd)
        {
            //予約情報を取得
            TVWL101TDTO dto = DbContext.ReservationRepository.GetReservationInfo(yoyakuCd);

            //予約時顧客情報を作成
            ReservationCustomerDTO reservationCustomerInfo = new ReservationCustomerDTO();
            reservationCustomerInfo.CdKaisya = dto.CdKaisya;
            reservationCustomerInfo.CdTenpo = dto.CdTenpo;
            reservationCustomerInfo.CdCstmr = dto.CdCstmr;
            reservationCustomerInfo.CdVcl = dto.CdVcl;
            reservationCustomerInfo.DtYoyaku = dto.DtYoyaku;
            reservationCustomerInfo.TmYotei = dto.TmYotei;

            return reservationCustomerInfo;
        }

        /// <summary>
        /// 代表予約IDを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="tmYotei">予約時間</param>
        /// <returns>代表予約ID</returns>
        public decimal GetRepresentYoyakuId(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtYoyaku, string tmYotei)
        {
            decimal representYoyakuId = 0;

            if (string.IsNullOrEmpty(dtYoyaku) || string.IsNullOrEmpty(tmYotei))
            {
                return representYoyakuId;
            }

            var dt = DbContext.ReservationRepository.GetRepresentYoyakuId(cdKaisya, cdTenpo, cdVcl, cdCstmr, dtYoyaku, tmYotei);

            if (dt == null || dt.Rows.Count == 0)
            {
                // 代表予約IDが取得できなかった場合は処理を終了する
                return representYoyakuId;
            }

            representYoyakuId = dt.Rows[0].Field<decimal?>("CD_YOYAKU") ?? 0;

            return representYoyakuId;
        }

        /// <summary>
        /// 予約IDから代表予約IDを取得する
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>代表予約ID</returns>
        public decimal GetRepresentYoyakuIdFromCdYoyaku(decimal cdYoyaku)
        {
            decimal representYoyakuId = 0;

            var dt = DbContext.ReservationRepository.GetRepresentYoyakuIdFromCdYoyaku(cdYoyaku);

            if (dt == null || dt.Rows.Count == 0)
            {
                // 代表予約IDが取得できなかった場合は処理を終了する
                return representYoyakuId;
            }

            representYoyakuId = dt.Rows[0].Field<decimal?>("CD_YOYAKU") ?? 0;

            return representYoyakuId;
        }

        /// <summary>
        /// 予約候補リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public List<OptionReservationDTO> GetOptionReservationList(string kaisyaCode, string tenpoCode, string noSeiriNo)
        {
            var dtoList = DbContext.ReservationRepository.GetOptionReservationList(kaisyaCode, tenpoCode, DateTime.Now.ToString("yyyyMMdd"), noSeiriNo);
            return dtoList;
        }

        /// <summary>
        /// 選択した予約候補が別の来店通知と紐づいていないか判定　
        /// </summary>
        /// <param name="yoyakuCd">予約コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public bool ConnctedCheck(decimal yoyakuCd, decimal rttCd)
        {
            DataTable dtraiten;
            dtraiten = DbContext.ReservationRepository.CheckRaiten(yoyakuCd);

            if (dtraiten == null || dtraiten.Rows.Count == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }


        ///<summary>
        /// 選択した予約候補と来店情報を紐づける
        /// </summary>
        /// <param name="CdYoyaku">予約ID</param>
        /// <param name="MjRtmokuteki">来店通知来店目的名称</param>
        /// <param name="CdTodoid">ToDoリストID</param>
        /// <param name="CdUmokuteki">受付時来店目的コード</param>
        /// <param name="MjUmokuteki">受付時来店目的名称</param>
        /// <param name="DdUmodori">受付時戻り予定日</param>
        /// <param name="TmUmodori">受付時戻り予定時間</param>
        /// <param name="MjMem">メモ</param>
        /// <param name="DdSgyoed">作業終了年月日</param>
        /// <param name="TmSgyoed">作業終了時刻</param>
        /// <returns></returns>
        public string UpdateOptionReservation(TVWL225TDTO updatelist)
        {
            try
            {
                // テーブル更新
                int cnt = this.DbContext.ReservationRepository.UpdateOptionReservationInfo(updatelist);
                return "0";
            }
            catch
            {
                return "9999";
            }
        }
        /// <summary>
        /// LtcフラグををON
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">顧客</param>
        private int UpdateLtcFlg(TVWL101TDTO dto)
        {
            int ret = 0;
            L0ServiceContext l0ServiceContext = new L0ServiceContext(this.ServiceContext.ProgramId, this.ServiceContext.HanbaitenCd);
            var data = l0ServiceContext.GetRiyouHanbaitenMasterService.GetConfigValue("CD_LTCFLG");
            string ltcValue = (LTCFLG).Equals(data["CD_LTCFLG"].ToString()) ? "LTC" : null;
            if (!String.IsNullOrEmpty(ltcValue))
            {
                string[] ltcValues = ltcValue.Split(',');
                int i = 0;
                if (!string.IsNullOrEmpty(dto.CdOkyaku))
                {
                    i = ServiceContext.ZyuyoMemoService.CheckLTCById(dto.CdKaisya, dto.CdOkyaku, ltcValues);
                }
                else
                {
                    if (dto.CdNorikusi != null && dto.CdNogyotai != null && dto.KbNosyasyu!= null && dto.NoNoseiri!= null)
                    {
                        i = ServiceContext.ZyuyoMemoService.CheckLTCByNo(dto.CdKaisya, dto.CdNorikusi, dto.CdNogyotai.Trim(), dto.KbNosyasyu, dto.NoNoseiri, ltcValues);
                    }
                }

                if (i > 0)
                {
                    ret = this.DbContext.CustomerDetails.UpdateLtcFlag(dto.CdCstmr, "1");
                }
            }
            return ret;
        }

        /// <summary>
        /// おもてなし_車両情報に車両情報を追加
        /// </summary>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        /// <param name="cdNorikusi"></param>
        /// <param name="kbNosyasyu"></param>
        /// <param name="cdNogyotai"></param>
        /// <param name="cdNogyotaiId"></param>
        public void UpdateVehicleInfo(decimal cdVcl, decimal cdCstmr, string cdNorikusi, string kbNosyasyu, string cdNogyotai, string cdNogyotaiId)
        {
            try
            {
                L0DbAccessContext l0DbAccessContext = new L0DbAccessContext(this.ProgramId);
                l0DbAccessContext.SetCdHanbaitenFunc(() => this.ServiceContext.HanbaitenCd);
                l0DbAccessContext.ReservationRepository.UpdateVehicleInfo(cdVcl, cdCstmr, cdNorikusi, kbNosyasyu, cdNogyotai, cdNogyotaiId);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// 来店予定リストDBから仮コードを0に変更
        /// </summary>
        /// <param name="cdYoyaku"></param>
        public void UpdateReservationKbTemp(decimal cdYoyaku)
        {
            try
            {
                L0DbAccessContext l0DbAccessContext = new L0DbAccessContext(this.ProgramId);
                l0DbAccessContext.SetCdHanbaitenFunc(() => this.ServiceContext.HanbaitenCd);
                l0DbAccessContext.ReservationRepository.UpdateReservationKbTemp(cdYoyaku);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// おもてなし_車両情報と顧客情報仮コードを0に変更
        /// </summary>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        public void UpdateUserInfo(decimal cdVcl, decimal cdCstmr)
        {
            try
            {
                L0DbAccessContext l0DbAccessContext = new L0DbAccessContext(this.ProgramId);
                l0DbAccessContext.SetCdHanbaitenFunc(() => this.ServiceContext.HanbaitenCd);
                l0DbAccessContext.ReservationRepository.UpdateVehicleInfoRegist(cdVcl, cdCstmr);
                l0DbAccessContext.ReservationRepository.UpdateCustomerInfo(cdCstmr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
