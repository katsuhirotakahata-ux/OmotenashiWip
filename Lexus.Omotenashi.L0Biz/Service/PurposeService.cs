using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
        /// 洗車紐付失敗エラーコード
        /// </summary>
        public const string ERR_CD_FAILED_WASH_PLAN_LINK = "1000";

        /// <summary>
        /// サービスの来店目的コード
        /// </summary>
        private const string MOKUTEKI_CD_SERVICE = "10";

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
        /// 指定された来店目的コードの来店目的情報を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMokuteki">来店目的コード</param>
        /// <returns>来店目的コードが一致する来店目的情報</returns>
        public MokutekiMasterModel GetMokutekiMaster(string cdKaisya, string cdTenpo, string cdMokuteki)
        {
            var dto = DbContext.PurposeRepository.GetMokutekiMaster(cdKaisya, cdTenpo, cdMokuteki);
            return new MokutekiMasterModel(dto);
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
            // 洗車来店、目的未設定の場合、待ち外出区分をnullにする
            if (!(L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashVisit.Equals(dto.CdUmokuteki)
                || L2Constant.TVWL221MConst.CD_MOKUTEKI.VisitPurposeNotSet.Equals(dto.CdUmokuteki)))
            {
                purpose.KbMatigaisyutu = dto.KbUmatigaisyutu;
            }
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
            DbContext.PurposeRepository.UpdateRaitenPurpose(dto);

            // 来店目的情報取得
            var notifyVisitModel = GetRaitenTuti(purpose.CdRtt);

            // 洗車が伴わない目的に変更された場合
            if (IsCarWashReservation(purpose.CdMokutekiOld) && !IsCarWashReservation(purpose.CdMokuteki))
            {
                // 洗車予約のキャンセル
                ServiceContext.ReceptionService.CarWashReservationCancel(
                    purpose.CdKaisya, purpose.CdTenpo, purpose.CdRtt,
                    L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard, true);

                if (L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(notifyVisitModel.CdUkest))
                {
                    // 受付完了以降、洗車のキャンセル
                    Log.Trace(string.Format("SetVehicleWashPlanLink Start. CdKaisya:{0} CdTenpo:{1} CdRtt:{2} CdVcl:{3} link:{4}", purpose.CdKaisya, purpose.CdTenpo, purpose.CdRtt, purpose.CdVcl, false));
                    var ret = this.ServiceContext.VehicleWash.SetVehicleWashPlanLink(purpose.CdKaisya, purpose.CdTenpo, purpose.CdRtt, purpose.CdVcl, false);
                    Log.Trace(string.Format("SetVehicleWashPlanLink End. ret:{0}", ret));

                    if (ret == -1)
                    {
                        // キャンセル失敗
                        throw new ApplicationException(ERR_CD_FAILED_WASH_PLAN_LINK);
                    }
                    else
                    {
                        // 対象の来店通知テーブルの洗車予約情報をクリアする
                        ret = this.DbContext.ReceptionRepository.UpdateCarWashReservInfo(purpose.CdRtt, 0, 0, string.Empty, string.Empty, string.Empty, string.Empty);
                    }
                }
            }

            // 洗車が伴う目的に変更された場合
            if (!IsCarWashReservation(purpose.CdMokutekiOld) && IsCarWashReservation(purpose.CdMokuteki))
            {
                if (L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(notifyVisitModel.CdUkest))
                {
                    // 受付完了以降、洗車実施
                    var ret = this.ServiceContext.VehicleWash.SetVehicleWashPlanLink(purpose.CdKaisya, purpose.CdTenpo, purpose.CdRtt, purpose.CdVcl, true);

                    if (ret == -1)
                    {
                        // 洗車実施失敗
                        throw new ApplicationException(ERR_CD_FAILED_WASH_PLAN_LINK);
                    }
                }
            }

            if (purpose.CdMokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.UseParking)
            {
                UpdateRaitenPuse(purpose);
            }

            // 待ち外出処理（商談、試乗、L利用以外）
            if (!(L2Constant.TVWL221MConst.CD_MOKUTEKI.Opportunity.Equals(purpose.CdMokuteki) ||
                L2Constant.TVWL221MConst.CD_MOKUTEKI.TestDrive.Equals(purpose.CdMokuteki) ||
                L2Constant.TVWL221MConst.CD_MOKUTEKI.UseLounge.Equals(purpose.CdMokuteki)))
            {
                // 受付完了時のみ、外出エリア移動API呼び出し
                if (L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(notifyVisitModel.CdUkest))
                {
                    if (L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut.Equals(purpose.KbMatigaisyutu))
                    {
                        // 外出エリア移動API呼び出し
                        CommonParameter cp = new CommonParameter("SC9L00228")
                        {
                            cdKaisya = purpose.CdKaisya,
                            cdTenpo = purpose.CdTenpo
                        };

                        var ret = this.ServiceContext.VisitorService.SetOutArea(cp, purpose.CdRtt, purpose.ChipNo);

                        // APIの実行結果が0:成功の場合
                        if (ret.Result == 0)
                        {
                            Dictionary<string, string> param = new Dictionary<string, string>();
                            param["kaisyaCd"] = purpose.CdKaisya;
                            param["tenpoCd"] = purpose.CdTenpo;
                            param["rttCd"] = ret.RttCd.ToString();
                            param["ChipNo"] = ret.ChipNo.ToString();
                            param["movePrevTenpoFloor"] = ret.prevTFloorCd;
                            param["moveNextTenpoFloor"] = ret.nextTFloorCd;
                            param["movePrevTenpoArea"] = ret.prevTAreaCd;
                            param["moveNextTenpoArea"] = ret.nextTAreaCd;
                            param["tableNo"] = null;

                            // 顧客情報更新通知
                            this.ServiceContext.GeneralPurposeNotification.Notify(purpose.CdKaisya, purpose.CdTenpo, "4030", param);
                        }
                    }

                }
            }

            if (purpose.CdMokuteki != purpose.CdMokutekiOld)
            {

                if (L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(notifyVisitModel.CdUkest))
                {
                    // 店内管理更新
                    Dictionary<string, string> pushParams = new Dictionary<string, string>();
                    pushParams.Add("kaisyaCd", purpose.CdKaisya);
                    pushParams.Add("tenpoCd", purpose.CdTenpo);
                    pushParams.Add("rttCd", purpose.CdRtt.ToString());
                    pushParams.Add("vclId", purpose.CdVcl.ToString());

                    ServiceContext.GeneralPurposeNotification.Notify(purpose.CdKaisya, purpose.CdTenpo, "2040", pushParams);

                    //AC9L30331_顧客情報更新通知：SendNotifyUpdateCustomerInfoメソッドを実施する 4260
                    ServiceContext.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(purpose.CdKaisya, purpose.CdTenpo, purpose.CdRtt, false);

                    // 洗車ボード：3300
                    // パラメータ作成
                    Dictionary<string, string> param = new Dictionary<string, string>();
                    param.Add("TUTI", purpose.CdRtt.ToString());
                    ServiceContext.GeneralPurposeNotification.Notify(purpose.CdKaisya, purpose.CdTenpo, "3300", param);
                }
                else
                {
                    // 管理モニター更新
                    ServiceContext.GeneralPurposeNotification.Notify(purpose.CdKaisya, purpose.CdTenpo, "2210");
                }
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

        /// <summary>
        /// 洗車予約情報更新処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="KbWashMoto">洗車予約取得元区分</param>
        public void UpdateCarWashInfo(string cdKaisya, string cdTenpo, decimal cdRtt)
        {

            var watch = Stopwatch.StartNew();

            // 来店通知テーブルを取得
            NotifyVisitModel raitenTutiDto = this.GetRaitenTuti(cdRtt);

            if (L2Constant.TVWL225TConst.CD_UKEST.Untreated.Equals(raitenTutiDto.CdUkest)
                || L2Constant.TVWL225TConst.CD_UKEST.Welcome.Equals(raitenTutiDto.CdUkest)
                || L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete.Equals(raitenTutiDto.CdUkest))
            {
                // 受付完了前は、受付共通処理を呼び出す
                this.ServiceContext.ReceptionService.GetCarWashReservation(cdKaisya, cdTenpo, cdRtt, L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard);
            }
            else if (L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(raitenTutiDto.CdUkest))
            {
                // 受付完了後処理
                this.UpdateCarWashInfoAfterReceptionComplete(cdKaisya, cdTenpo, raitenTutiDto);
            }
            else
            {
                // 受付ステータス対象範囲外
                return;
            }
        }

        /// <summary>
        /// 洗車予約情報更新処理（受付完了後）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="model">来店通知情報</param>
        private void UpdateCarWashInfoAfterReceptionComplete(string cdKaisya, string cdTenpo, NotifyVisitModel model)
        {

            // 洗車予約が取得済みであれば処理を抜ける
            if (model.NoWash != null && model.NoWash != 0)
            {
                return;
            }

            // 洗車予約が未取得の場合洗車予約を作成する
            WashWaitInfo washWaitInfo = this.ServiceContext.VehicleWash.SetFreeReservWash(cdKaisya, cdTenpo, model.CdRtt, model.CdVcl);

            // 取得した値で来店通知テーブルの洗車予約情報を更新
            this.DbContext.ReceptionRepository.UpdateCarWashReservInfo(model.CdRtt, 0, 0, washWaitInfo.WashNo.ToString(),
                washWaitInfo.WashEndTime.ToString("yyyyMMdd"), washWaitInfo.WashEndTime.ToString("HHmm"), L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard);
        }

        /// <summary>
        /// 洗車予約情報キャンセル処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        public void CancelCarWashInfo(string cdKaisya, string cdTenpo, decimal cdRtt)
        {
            // 来店通知テーブルを取得
            NotifyVisitModel notifyVisitModel = this.GetRaitenTuti(cdRtt);

            if (IsCarWashReservation(notifyVisitModel.CdUmokuteki))
            {
                // 変更前の目的が洗車を含む場合、処理終了
                return;
            }

            // 洗車予約のキャンセル
            ServiceContext.ReceptionService.CarWashReservationCancel(
                notifyVisitModel.CdKaisya, notifyVisitModel.CdTenpo, notifyVisitModel.CdRtt,
                L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard, true);

            if (L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(notifyVisitModel.CdUkest))
            {
                // 受付完了以降、洗車のキャンセル
                Log.Trace(string.Format("SetVehicleWashPlanLink Start. CdKaisya:{0} CdTenpo:{1} CdRtt:{2} CdVcl:{3} link:{4}", notifyVisitModel.CdKaisya, notifyVisitModel.CdTenpo, notifyVisitModel.CdRtt, notifyVisitModel.CdVcl, false));
                var ret = this.ServiceContext.VehicleWash.SetVehicleWashPlanLink(notifyVisitModel.CdKaisya, notifyVisitModel.CdTenpo, notifyVisitModel.CdRtt, notifyVisitModel.CdVcl, false);
                Log.Trace(string.Format("SetVehicleWashPlanLink End. ret:{0}", ret));

                if (ret == -1)
                {
                    // キャンセル失敗
                    throw new ApplicationException(ERR_CD_FAILED_WASH_PLAN_LINK);
                }
                else
                {
                    // 対象の来店通知テーブルの洗車予約情報をクリアする
                    ret = this.DbContext.ReceptionRepository.UpdateCarWashReservInfo(notifyVisitModel.CdRtt, 0, 0, string.Empty, string.Empty, string.Empty, string.Empty);
                }
            }
       }

        /// <summary>
        /// 来店通知情報を取得する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        private NotifyVisitModel GetRaitenTuti(decimal cdRtt)
        {
            var raitenData = new NotifyVisitModel();
            var dtRaitenTuti = this.DbContext.ReceptionRepository.GetRaitenTutiData(cdRtt);
            if (dtRaitenTuti.Rows.Count == 0)
            {
                return raitenData;
            }

            CommonUtil.SetDTOValueFromDataTable(raitenData, dtRaitenTuti);
            return raitenData;
        }
    }
}
