using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 来店目的確認・登録サービス
    /// </summary>
    public class PurposeService : BaseService<L0ServiceContext, L0DbAccessContext>, IPurposeService
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public PurposeService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// サービスの来店目的コード
        /// </summary>
        private const string MOKUTEKI_CD_SERVICE = "10";

        /// <summary>
        /// 削除フラグ:削除
        /// </summary>
        private const string KB_DELETE_DEL = "1";

        /// <summary>
        /// 来店目的マスタリストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public List<MokutekiMasterModel> GetMokutekiMasterList(string cdKaisya, string cdTenpo)
        {
            var dtoList = DbContext.PurposeRepository.GetMokutekiMasterList(cdKaisya, cdTenpo);
            return dtoList.Select(dto => new MokutekiMasterModel(dto)).ToList();
        }

        /// <summary>
        /// その他目的入力補助マスタを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public List<OtherMokutekiMasterModel> GetOtherMokutekiMasterList(string cdKaisya, string cdTenpo)
        {
            var dtoList = DbContext.PurposeRepository.GetOtherMokutekiMasterList(cdKaisya, cdTenpo);
            return dtoList.Select(dto => new OtherMokutekiMasterModel(dto)).ToList();
        }

        /// <summary>
        /// 時間表示間隔を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public int GetTimeInterval(string cdKaisya, string cdTenpo)
        {
            int result = 15;
            var sm = ServiceContext.SettingMaster.GetSettingMaster(cdKaisya, cdTenpo, "L01", "0002");
            if (sm != null)
            {
                int interval;
                if (int.TryParse(sm.SettingValue, out interval))
                {
                    result = interval;
                }
            }
            return result;
        }

        /// <summary>
        /// 来店目的情報リストを取得します。
        /// </summary>
        /// <remarks>
        /// 複数来店目的対応を考慮して List を戻しているが、
        /// 現在は必ず 1 件のデータになっている。
        /// </remarks>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        public List<PurposeModel> GetPurposeList(decimal? cdYoyaku, decimal? cdRtt)
        {
            var list = new List<PurposeModel>();

            if (cdRtt.HasValue && cdRtt.Value != 0)
            {
                // 来店通知からデータ取得
                list.Add(CreatePurposeFromRaiten(cdRtt.Value));
            }
            else if (cdYoyaku.HasValue && cdYoyaku.Value != 0)
            {
                // 来店予定からデータ取得
                list.Add(CreatePurposeFromReservation(cdYoyaku.Value));
            }
            else
            {
                // 新規予定作成
                list.Add(CreateNewPurpose());
            }

            return list;
        }

        /// <summary>
        /// 来店目的情報リストを取得します。
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="DtYoyaku">来店予定年月日</param>
        /// <param name="TmYotei">来店予定時間</param>
        /// <returns></returns>
        public List<PurposeModel> GetPurposeList(string CdKaisya, string CdTenpo, decimal CdCstmr, decimal CdVcl, string DtYoyaku, string TmYotei)
        {
            var list = CreatePurposeFromReservation(CdKaisya, CdTenpo, CdCstmr, CdVcl, DtYoyaku, TmYotei);

            if (!list.Any())
            {
                // 新規予定作成
                list.Add(CreateNewPurpose());
            }

            return list;
        }

        /// <summary>
        /// 来店予定から来店目的情報を生成します。
        /// </summary>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        private PurposeModel CreatePurposeFromReservation(decimal cdYoyaku)
        {
            var dto = DbContext.PurposeRepository.GetPurposeFromReservation(cdYoyaku);
            if (dto == null)
            {
                throw new ArgumentException("cdYoyaku");
            }

            PurposeModel purpose = new PurposeModel();
            purpose.CdYoyaku = decimal.Parse(dto.CdYoyaku);
            purpose.CdKaisya = dto.CdKaisya;
            purpose.CdTenpo = dto.CdTenpo;
            if (!string.IsNullOrEmpty(dto.CdCstmr))
            {
                purpose.CdCstmr = decimal.Parse(dto.CdCstmr);
            }
            if (!string.IsNullOrEmpty(dto.CdVcl))
            {
                purpose.CdVcl = decimal.Parse(dto.CdVcl);
            }
            purpose.DdRaiten = dto.DtYoyaku;
            purpose.TmRaiten = dto.TmYotei;
            purpose.CdMokuteki = dto.CdMokuteki;
            purpose.CdMokutekiOld = dto.CdMokuteki;
            purpose.MjMokua = dto.MjMokua;
            purpose.MjMokup = dto.MjMokup;
            purpose.DdPModori = dto.DdHkyotei;
            purpose.TmPModori = dto.TmHkyotei;
            purpose.MjMem = dto.MjMem;

            if (purpose.CdMokuteki == MOKUTEKI_CD_SERVICE)
            {
                // サービスの情報を取得
                purpose.Service = CreateService(purpose.CdYoyaku);
            }

            return purpose;
        }

        /// <summary>
        /// 来店予定から来店目的情報を生成します。(数件目的の場合)
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="DtYoyaku">来店予定年月日</param>
        /// <param name="TmYotei">来店予定時間</param>
        /// <returns></returns>
        private List<PurposeModel> CreatePurposeFromReservation(string CdKaisya, string CdTenpo, decimal CdCstmr, decimal CdVcl, string DtYoyaku, string TmYotei)
        {
            var list = DbContext.PurposeRepository.GetPurposeFromReservation(CdKaisya, CdTenpo, CdCstmr, CdVcl, DtYoyaku, TmYotei);
            if (list == null)
            {
                throw new ArgumentException("cdYoyaku");
            }
            List<PurposeModel> purposeList = new List<PurposeModel>();
            foreach (var dto in list)
            {

                PurposeModel purpose = new PurposeModel();
                purpose.CdYoyaku = decimal.Parse(dto.CdYoyaku);
                purpose.CdKaisya = dto.CdKaisya;
                purpose.CdTenpo = dto.CdTenpo;
                if (!string.IsNullOrEmpty(dto.CdCstmr))
                {
                    purpose.CdCstmr = decimal.Parse(dto.CdCstmr);
                }
                if (!string.IsNullOrEmpty(dto.CdVcl))
                {
                    purpose.CdVcl = decimal.Parse(dto.CdVcl);
                }
                purpose.DdRaiten = dto.DtYoyaku;
                purpose.TmRaiten = dto.TmYotei;
                purpose.CdMokuteki = dto.CdMokuteki;
                purpose.CdMokutekiOld = dto.CdMokuteki;
                purpose.MjMokua = dto.MjMokua;
                purpose.MjMokup = dto.MjMokup;
                purpose.DdPModori = dto.DdHkyotei;
                purpose.TmPModori = dto.TmHkyotei;
                purpose.MjMem = dto.MjMem;

                if (purpose.CdMokuteki == MOKUTEKI_CD_SERVICE)
                {
                    // サービスの情報を取得
                    purpose.Service = CreateService(purpose.CdYoyaku);
                }
                purposeList.Add(purpose);
            }

            return purposeList;
        }

        /// <summary>
        /// 来店通知から来店目的情報を生成します。
        /// </summary>
        /// <param name="cdRtt"></param>
        /// <returns></returns>
        private PurposeModel CreatePurposeFromRaiten(decimal cdRtt)
        {
            var dto = DbContext.PurposeRepository.GetPurposeFromRaiten(cdRtt);
            if (dto == null)
            {
                throw new ArgumentException("cdRtt");
            }

            PurposeModel purpose = new PurposeModel();
            purpose.CdRtt = dto.CdRtt;
            purpose.CdYoyaku = dto.CdYoyaku;
            purpose.CdKaisya = dto.CdKaisya;
            purpose.CdTenpo = dto.CdTenpo;
            purpose.CdCstmr = dto.CdCstmr;
            purpose.CdVcl = dto.CdVcl;
            purpose.DdRaiten = dto.DtKenti.ToString("yyyyMMdd");
            purpose.TmRaiten = dto.DtKenti.ToString("HHmm");
            purpose.CdMokuteki = dto.CdUmokuteki;
            purpose.CdMokutekiOld = dto.CdUmokuteki;
            purpose.MjMokua = dto.MjUmokuteki;
            purpose.MjMokup = dto.MjUmokuteki;
            purpose.KbMatigaisyutu = dto.KbUmatigaisyutu;
            purpose.DdModori = dto.DdUmodori;
            purpose.TmModori = dto.TmUmodori;
            purpose.DdPModori = dto.DdSgyoed;
            purpose.TmPModori = dto.TmSgyoed;
            purpose.MjMem = dto.MjMem;

            if (purpose.CdMokuteki == MOKUTEKI_CD_SERVICE && purpose.CdYoyaku != 0)
            {
                // サービスの情報を取得
                purpose.Service = CreateService(purpose.CdYoyaku);
            }

            return purpose;
        }

        /// <summary>
        /// 新規予定作成の来店目的情報を生成します。
        /// </summary>
        /// <returns></returns>
        private PurposeModel CreateNewPurpose()
        {
            PurposeModel purpose = new PurposeModel();
            return purpose;
        }

        /// <summary>
        /// サービスを生成します。
        /// </summary>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        private PurposeServiceModel CreateService(decimal cdYoyaku)
        {
            var dto = DbContext.PurposeRepository.GetService(cdYoyaku);
            if (dto == null)
            {
                throw new ArgumentException("cdYoyaku");
            }

            PurposeServiceModel service = new PurposeServiceModel();
            service.KjMeka = dto.KjMeka;
            service.DdHkyotei = dto.DdHkyotei;
            service.TmHkyotei = dto.TmHkyotei;
            service.MjDaisyame = dto.MjDaisyame;
            return service;
        }

        /// <summary>
        /// 来店目的情報を更新します。
        /// </summary>
        /// <param name="purposeList"></param>
        /// <returns>新規予約を作成した場合は予約ID。それ以外の場合は 0</returns>
        public decimal UpdatePurposeList(List<PurposeModel> purposeList)
        {
            decimal re = 0;
            foreach (var purpose in purposeList)
            {
                if (purpose.CdMokuteki == MOKUTEKI_CD_SERVICE)
                {
                    if (purpose.CdRtt != 0)
                    {
                        // 待ち・外出・戻り日時のみ更新
                        UpdateRaitenSmb(purpose);
                    }
                    continue;
                }

                if (purpose.CdRtt != 0)
                {
                    // 来店通知を更新
                    UpdateRaiten(purpose);
                }
                else if (purpose.CdYoyaku != 0)
                {
                    // 来店予定を更新
                    UpdateReservation(purpose);
                }
                else
                {
                    // 来店予定を新規作成
                    re = InsertReservation(purpose);
                }
            }
            return re;
        }

        /// <summary>
        /// 来店予定を新規作成します。
        /// </summary>
        /// <param name="purpose"></param>
        /// <returns>予約ID</returns>
        private decimal InsertReservation(PurposeModel purpose)
        {
            decimal cdYoyaku = DbContext.CustomerDetails.GetYoyakuId();
            ReservationDTO dto = new ReservationDTO();
            dto.CdYoyaku = cdYoyaku.ToString();
            dto.CdKaisya = purpose.CdKaisya;
            dto.CdTenpo = purpose.CdTenpo;
            dto.DtYoyaku = purpose.DdRaiten;
            dto.TmYotei = purpose.TmRaiten;
            dto.CdMokuteki = purpose.CdMokuteki;
            dto.MjMokua = purpose.MjMokua;
            dto.MjMokup = purpose.MjMokup;
            dto.DdHkyotei = purpose.DdPModori;
            dto.TmHkyotei = purpose.TmPModori;
            dto.MjMem = purpose.MjMem;
            dto.CdVcl = purpose.CdVcl.ToString();
            dto.CdCstmr = purpose.CdCstmr.ToString();

            var eCareList = ServiceContext.ECareService.GetECareList(purpose.CdKaisya, purpose.CdTenpo, purpose.CdVcl, purpose.CdCstmr);
            dto.KbExtecare = (eCareList.Count == 0) ? "0" : "1";

            dto.KbExtbirth = "0";
            var yoyakuDate = DateTime.Parse(string.Format("{0}/{1}/{2}",
                dto.DtYoyaku.Substring(0, 4), dto.DtYoyaku.Substring(4, 2), dto.DtYoyaku.Substring(6, 2)));
            var cstmr = this.DbContext.CustomerDetails.GetCustomer(purpose.CdCstmr);
            if (cstmr != null && !string.IsNullOrWhiteSpace(cstmr.CdDcstmr))
            {
                var birth = this.DbContext.CustomerDetails.GetCustomerBirthday(cstmr.CdKaisya, cstmr.CdDcstmr);
                if (birth != null && IsBirthdayWithinOneWeek(birth, yoyakuDate))
                {
                    dto.KbExtbirth = "1";
                }
                else
                {
                    var list = this.DbContext.CustomerDetails.GetCustomerFamilyBirthday(cstmr.CdKaisya, cstmr.CdDcstmr, true);
                    foreach (var fbirth in list)
                    {
                        if (IsBirthdayWithinOneWeek(fbirth, yoyakuDate))
                        {
                            dto.KbExtbirth = "1";
                            break;
                        }
                    }
                }
            }
            
            DbContext.PurposeRepository.InsertReservation(dto);
            return cdYoyaku;
        }

        /// <summary>
        /// 来店目的ワークを更新します。
        /// </summary>
        /// <param name="purpose">来店目的モデル</param>
        /// <param name="rttCd">来店通知ID</param>
        private void UpdateVisitPurposeWork(PurposeModel purpose, decimal rttCd)
        {
            TVWL106TDTO dto = new TVWL106TDTO();
            dto.DtYoyaku = purpose.DdRaiten;
            dto.TmYotei = purpose.TmRaiten;
            dto.CdMokuteki = purpose.CdMokuteki;
            dto.DdHkyotei = purpose.DdPModori;
            dto.TmHkyotei = purpose.TmPModori;
            dto.MjMem = purpose.MjMem;
            dto.KbDelete = purpose.KbDelete;
            dto.CdRtt = rttCd;

            if (purpose.CdYoyaku == 0)
            {
                // 予約ID採番
                dto.CdYoyaku = DbContext.CustomerDetails.GetYoyakuId();
                // 新規作成
                DbContext.VisitPurposeInfo.InsertVisitPurposeForEdit(dto);
            }
            else
            {
                dto.CdYoyaku = purpose.CdYoyaku;
                if (KB_DELETE_DEL.Equals(dto.KbDelete))
                {
                    // 削除
                    DbContext.VisitPurposeInfo.DeleteVisitPurpose(dto.CdYoyaku);
                }
                else
                {
                    // 更新
                    DbContext.VisitPurposeInfo.UpdatetVisitPurposeForEdit(dto);
                }
            }
        }

        /// <summary>
        /// 来店予定を更新します。
        /// </summary>
        /// <param name="purpose"></param>
        private void UpdateReservation(PurposeModel purpose)
        {
            ReservationDTO dto = new ReservationDTO();
            dto.CdYoyaku = purpose.CdYoyaku.ToString();
            dto.DtYoyaku = purpose.DdRaiten;
            dto.TmYotei = purpose.TmRaiten;
            dto.CdMokuteki = purpose.CdMokuteki;
            dto.MjMokua = purpose.MjMokua;
            dto.MjMokup = purpose.MjMokup;
            dto.DdHkyotei = purpose.DdPModori;
            dto.TmHkyotei = purpose.TmPModori;
            dto.MjMem = purpose.MjMem;

            dto.KbExtbirth = "0";
            var yoyakuDate = DateTime.Parse(string.Format("{0}/{1}/{2}",
                dto.DtYoyaku.Substring(0, 4), dto.DtYoyaku.Substring(4, 2), dto.DtYoyaku.Substring(6, 2)));
            var cstmr = this.DbContext.CustomerDetails.GetCustomer(purpose.CdCstmr);
            if (cstmr != null && !string.IsNullOrWhiteSpace(cstmr.CdDcstmr))
            {
                var birth = this.DbContext.CustomerDetails.GetCustomerBirthday(cstmr.CdKaisya, cstmr.CdDcstmr);
                if (birth != null && IsBirthdayWithinOneWeek(birth, yoyakuDate))
                {
                    dto.KbExtbirth = "1";
                }
                else
                {
                    var list = this.DbContext.CustomerDetails.GetCustomerFamilyBirthday(cstmr.CdKaisya, cstmr.CdDcstmr, true);
                    foreach (var fbirth in list)
                    {
                        if (IsBirthdayWithinOneWeek(fbirth, yoyakuDate))
                        {
                            dto.KbExtbirth = "1";
                            break;
                        }
                    }
                }
            }

            DbContext.PurposeRepository.UpdateReservationPurpose(dto);
        }

        /// <summary>
        /// 来店通知を更新します。
        /// </summary>
        /// <param name="purpose"></param>
        private void UpdateRaiten(PurposeModel purpose)
        {
            TVWL225TDTO dto = new TVWL225TDTO();
            dto.CdRtt = purpose.CdRtt;
            dto.CdUmokuteki = purpose.CdMokuteki;
            dto.MjUmokuteki = purpose.MjMokup;
            dto.KbUmatigaisyutu = purpose.KbMatigaisyutu;
            dto.DdUmodori = purpose.DdModori;
            dto.TmUmodori = purpose.TmModori;
            dto.MjMem = purpose.MjMem;

            // 来店通知の更新は行わない
            DbContext.PurposeRepository.UpdateRaitenPurpose(dto);

            // 洗車・サービス飛込み
            // TODO:洗車・サービス飛込みが全体で1件もなかったらに、更新条件を変更
            if (IsCarWashReservation(purpose.CdMokutekiOld) &&
                !IsCarWashReservation(purpose.CdMokuteki))
            {
                // 洗車予約のキャンセル
                ServiceContext.ReceptionService.CarWashReservationCancel(
                    purpose.CdKaisya, purpose.CdTenpo, purpose.CdRtt,
                    L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard, true);
            }

            if (purpose.CdMokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.UseParking)
            {
                UpdateRaitenPuse(purpose);
            }

            // TODO:全体で来店目的に変更があったらに、PUSH条件を変更
            if (purpose.CdMokuteki != purpose.CdMokutekiOld)
            {
                ServiceContext.GeneralPurposeNotification.Notify(purpose.CdKaisya, purpose.CdTenpo, "2210");
            }
        }

        /// <summary>
        /// 洗車予約を行う来店目的コードか判定します。
        /// </summary>
        /// <param name="mokutekiCd"></param>
        /// <returns>洗車予約を行う来店目的コードの場合は true。</returns>
        private bool IsCarWashReservation(string mokutekiCd)
        {
            if (mokutekiCd == L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash ||
                mokutekiCd == L2Constant.TVWL221MConst.CD_MOKUTEKI.WalkInService)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// SMB予約の来店通知を更新します。
        /// </summary>
        /// <param name="purpose"></param>
        private void UpdateRaitenSmb(PurposeModel purpose)
        {
            TVWL225TDTO dto = new TVWL225TDTO();
            dto.CdRtt = purpose.CdRtt;
            dto.KbUmatigaisyutu = purpose.KbMatigaisyutu;
            dto.DdUmodori = purpose.DdModori;
            dto.TmUmodori = purpose.TmModori;
            DbContext.PurposeRepository.UpdateRaitenSmb(dto);
        }

        /// <summary>
        /// P利用の来店通知を更新します。
        /// </summary>
        /// <param name="purpose"></param>
        private void UpdateRaitenPuse(PurposeModel purpose)
        {
            TVWL225TDTO dto = new TVWL225TDTO();
            dto.CdRtt = purpose.CdRtt;
            dto.DdSgyoed = purpose.DdPModori;
            dto.TmSgyoed = purpose.TmPModori;
            DbContext.PurposeRepository.UpdateRaitenPuse(dto);
        }

        /// <summary>
        /// 誕生日が予約日から一週間以内か判定します。
        /// </summary>
        /// <param name="birthday"></param>
        /// <param name="yoyaku"></param>
        /// <returns></returns>
        private bool IsBirthdayWithinOneWeek(FamilyBirthdayDTO birthday, DateTime yoyaku)
        {
            DateTime date;
            if (DateTime.TryParse(FormatBirthday(birthday), out date))
            {
                DateTime check = new DateTime(yoyaku.Year, date.Month, date.Day);
                if (yoyaku.Month == 1 && check.Month == 12)
                {
                    check = check.AddYears(-1);
                }
                else if (yoyaku.Month == 12 && check.Month == 1)
                {
                    check = check.AddYears(1);
                }
                DateTime begin = yoyaku.AddDays(-7);
                DateTime end = yoyaku.AddDays(7);
                if (begin <= check && check <= end)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 誕生日を yyyy/MM/dd 形式に整形します。
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private string FormatBirthday(FamilyBirthdayDTO dto)
        {
            if (dto != null && dto.DdSeinen != null)
            {
                var ymd = dto.DdSeinen.Trim();
                if (ymd.Length == 8 && ymd != "00000000")
                {
                    if (ymd.Substring(0, 4) == "0000")
                    {
                        return string.Format("2000/{0}/{1}",
                            ymd.Substring(4, 2), ymd.Substring(6, 2));
                    }
                    else
                    {
                        return string.Format("{0}/{1}/{2}",
                            ymd.Substring(0, 4), ymd.Substring(4, 2), ymd.Substring(6, 2));
                    }
                }
            }
            return null;
        }
    }
}
