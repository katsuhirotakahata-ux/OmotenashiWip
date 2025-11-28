using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 来店目的確認・登録サービス
    /// </summary>
    public class PurposeService : BaseService<L0ServiceContext, L0DbAccessContext>, IPurposeService
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public PurposeService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 削除フラグ:削除
        /// </summary>
        private const string KB_DELETE_DEL = "1";

        /// <summary>
        /// 予約
        /// </summary>
        private const string TYPE_RESERVATION = "0";

        /// <summary>
        /// 来店後
        /// </summary>
        private const string TYPE_COMSTORE = "1";

        /// <summary>
        /// 洗車紐付失敗メッセージID
        /// </summary>
        public const string MSG_ID_FAILED_WASH_PLAN_LINK = "MSG00228001";

        /// <summary>
        /// 外出時時間指定なし
        /// </summary>
        public const string OUT_NO_TIME = "----";

        #endregion

        #region 列挙体
        private enum RetDataTypes
        {
            String,
            DataTable
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 予約IDを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="tmYotei">予約時刻</param>
        /// <returns>予約IDリスト</returns>
        public List<decimal> GetYoyakuId(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string dtYoyaku, string tmYotei)
        {
            return DbContext.PurposeRepository.GetYoyakuId(cdKaisya, cdTenpo, cdCstmr, cdVcl, dtYoyaku, tmYotei);
        }

        /// <summary>
        /// 予約IDから来店通知IDを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>来店通知ID</returns>
        public decimal? GetRaitenTutiIdByYoyakuId(string cdKaisya, string cdTenpo, decimal cdYoyaku)
        {
            return DbContext.PurposeRepository.GetRaitenTutiIdByYoyakuId(cdKaisya, cdTenpo, cdYoyaku);
        }

        /// <summary>
        /// 顧客IDから最新の来店通知IDを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>来店通知ID</returns>
        public decimal? GetRaitenTutiIdByCdCstmr(string cdKaisya, string cdTenpo, decimal cdCstmr)
        {
            return DbContext.PurposeRepository.GetRaitenTutiIdByCdCstmr(cdKaisya, cdTenpo, cdCstmr);
        }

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
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店目的リスト</returns>
        public List<PurposeModel> GetPurposeList(decimal cdYoyaku, decimal cdRtt)
        {
            var list = new List<PurposeModel>();

            if (cdYoyaku == 0 && cdRtt == 0)
            {
                // 新規予定作成
                list.Add(CreateNewPurpose());
            }
            else if (cdYoyaku != 0 && cdRtt == 0)
            {
                // 予約登録
                TVWL101TDTO dto = DbContext.ReservationRepository.GetReservationInfo(cdYoyaku);
                list = CreatePurposeFromReservationView(dto.CdKaisya, dto.CdTenpo, dto.CdCstmr, dto.CdVcl, dto.DtYoyaku, dto.TmYotei);
            }
            else
            {
                // 目的編集

                // 来店情報
                TVWL225TDTO notifyVisitDto = DbContext.PurposeRepository.GetPurposeFromRaiten(cdRtt);

                if (notifyVisitDto == null)
                {
                    throw new ArgumentException("Invalid value of argument [cdRtt]");
                }

                if (!L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(notifyVisitDto.CdUkest))
                {
                    // 目的編集（受付完了以前）
                    List<ReservationDTO> reservationList
                        = DbContext.PurposeRepository.GetVisitPurposeData(notifyVisitDto.CdKaisya, notifyVisitDto.CdTenpo,
                        notifyVisitDto.CdVcl, notifyVisitDto.CdCstmr, notifyVisitDto.DtKenti.ToString("yyyyMMdd"));

                    // 予約情報を目的情報に変換
                    list = ConvertReservationListToPurposeList(reservationList, notifyVisitDto);
                }
                else
                {
                    // 目的編集（受付完了後）
                    List<ReservationDTO> reservationList
                        = DbContext.PurposeRepository.GetPurposeFromReservationWhereCdRtt(cdRtt);

                    // 予約情報を目的情報に変換
                    list = ConvertReservationListToPurposeList(reservationList, notifyVisitDto);
                }
            }

            foreach (var item in list)
            {
                // 商談内容を取得
                if (L2Constant.TVWL221MConst.CD_MOKUTEKI.Opportunity.Equals(item.CdMokuteki))
                {
                    List<SyameiModel> syameiList = new List<SyameiModel>();
                    List<TVWL108TDTO> dto = DbContext.PurposeRepository.GetSyoudanNaiyou(item.CdYoyaku);
                    foreach (var naiyou in dto)
                    {
                        SyameiModel syamei = new SyameiModel();
                        syamei.seqNo = naiyou.NoSeq;
                        syamei.carName = naiyou.MjSyamei;
                        syamei.carGrade = naiyou.KnMeisyou;
                        syamei.carColor = naiyou.KnHinmei;
                        syameiList.Add(syamei);
                    }
                    item.SyoudanList = syameiList;
                    continue;
                }
                // 施設予約情報を取得
                if (L2Constant.TVWL221MConst.CD_MOKUTEKI.TestDrive.Equals(item.CdMokuteki) ||
                    L2Constant.TVWL221MConst.CD_MOKUTEKI.Delivery.Equals(item.CdMokuteki) ||
                    L2Constant.TVWL221MConst.CD_MOKUTEKI.UseLounge.Equals(item.CdMokuteki))
                {
                    item.FacilityReservationList = this.ServiceContext.FacilityReservationService.GetFacilityReservationList(item.CdMokuteki, item.CdYoyaku, item.CdKaisya, item.CdTenpo, item.CdRtt);
                }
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
        /// <returns>来店目的リスト</returns>
        public List<PurposeModel> GetPurposeList(string CdKaisya, string CdTenpo, decimal CdCstmr, decimal CdVcl, string DtYoyaku, string TmYotei)
        {
            var list = CreatePurposeFromReservation(CdKaisya, CdTenpo, CdCstmr, CdVcl, DtYoyaku, TmYotei);

            if (!list.Any())
            {
                // 新規予定作成
                list.Add(CreateNewPurpose());
            }
            else
            {
                foreach (var item in list)
                {
                    // 商談内容を取得
                    if (item.CdMokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.Opportunity)
                    {
                        List<SyameiModel> syameiList = new List<SyameiModel>();
                        List<TVWL108TDTO> dto = DbContext.PurposeRepository.GetSyoudanNaiyou(item.CdYoyaku);
                        foreach (var naiyou in dto)
                        {
                            SyameiModel syamei = new SyameiModel();
                            syamei.seqNo = naiyou.NoSeq;
                            syamei.carName = naiyou.MjSyamei;
                            syamei.carGrade = naiyou.KnMeisyou;
                            syamei.carColor = naiyou.KnHinmei;
                            syameiList.Add(syamei);
                        }
                        item.SyoudanList = syameiList;
                        continue;
                    }
                    // 施設予約情報を取得
                    if (item.CdMokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.TestDrive ||
                        item.CdMokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.Delivery ||
                        item.CdMokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.UseLounge)
                    {
                        item.FacilityReservationList = this.ServiceContext.FacilityReservationService.GetFacilityReservationList(item.CdMokuteki, item.CdYoyaku, item.CdKaisya, item.CdTenpo, item.CdRtt);
                    }
                }
            }

            return list;
        }

        /// <summary>
        /// 予約年月日を取得します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>予約年月日</returns>
        public string GetDtYoyaku(decimal yoyakuCd)
        {
            string result = string.Empty;

            var dto = DbContext.ReservationRepository.GetReservationInfo(yoyakuCd);

            if (dto != null)
            {
                result = dto.DtYoyaku;
            }

            return result;
        }

        /// <summary>
        /// 予約時刻を取得します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>予約時刻</returns>
        public string GetTmYotei(decimal yoyakuCd)
        {
            string result = string.Empty;

            var dto = DbContext.ReservationRepository.GetReservationInfo(yoyakuCd);

            if (dto != null)
            {
                result = dto.TmYotei;
            }

            return result;
        }

        /// <summary>
        /// 来店目的情報を更新します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="purposeList">来店目的リスト</param>
        /// <returns>新規予約を作成した場合は予約ID。それ以外の場合は 0</returns>
        public SC9L00228ReturnModel UpdatePurposeList(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, decimal cdRtt, decimal cdYoyaku, List<PurposeModel> purposeList)
        {
            SC9L00228ReturnModel dto = new SC9L00228ReturnModel();

            // 外出待ち区分変数
            string kbMatigaisyutu = L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.Wait; // 待ち
            string fgKyukeigaisyutu = L2Constant.TVWL225TConst.FG_KYUKEIGAISYUTU.Rest; // 休憩外出でない
            string ddModori = string.Empty;
            string tmModori = string.Empty;
            string oldDtYoyaku = string.Empty;
            string oldTmYotei = string.Empty;
            decimal oldRepYoyakuIdOldTime = 0;
            decimal oldRepYoyakuIdNewTime = 0;
            List<decimal> oldRepYoyakuIds = new List<decimal>();
            decimal newRepYoyakuId = 0;

            if (purposeList.Count > 0)
            {
                // 旧来店日(更新前来店日)の取得
                oldDtYoyaku = GetDtYoyaku(purposeList[0].CdYoyaku);
                // 旧来店時間(更新前来店時間)の取得
                oldTmYotei = GetTmYotei(purposeList[0].CdYoyaku);
                if (cdRtt == 0)
                {
                    // 来店通知IDがない場合(未来店)、新しい予約時刻で代表予約IDを取得する
                    oldRepYoyakuIdNewTime = ServiceContext.ReservationService.GetRepresentYoyakuId(cdKaisya, cdTenpo, cdVcl, cdCstmr, purposeList[0].DdRaiten, purposeList[0].TmRaiten);
                }
            }

            //旧代表予約IDの取得
            if (cdYoyaku == 0)
            {
                //重要メモ取得
                UpdateLtcFlg(cdKaisya, cdCstmr);
                // 予約IDがない場合、車両、顧客、予約時間から代表予約IDを取得(新規予約作成時)
                oldRepYoyakuIdOldTime = ServiceContext.ReservationService.GetRepresentYoyakuId(cdKaisya, cdTenpo, cdVcl, cdCstmr, oldDtYoyaku, oldTmYotei);

            }
            else
            {
                // 予約IDがある場合、引数の予約IDから代表予約IDを取得
                oldRepYoyakuIdOldTime = ServiceContext.ReservationService.GetRepresentYoyakuIdFromCdYoyaku(cdYoyaku);
            }

            if (oldRepYoyakuIdNewTime != 0)
            {
                // 旧代表予約IDリストに追加
                oldRepYoyakuIds.Add(oldRepYoyakuIdNewTime);
            }

            if (oldRepYoyakuIdOldTime != 0 && oldRepYoyakuIdOldTime != oldRepYoyakuIdNewTime)
            {
                oldRepYoyakuIds.Add(oldRepYoyakuIdOldTime);
            }

            // 新規予約ID
            decimal newYoyakuCd = 0;
            // 洗車ID
            decimal? noWash = null;

            // 来店通知IDがある場合、受付ステータスを取得
            List<PurposeModel> oldPurposeList = null;
            if (cdRtt != 0)
            {
                var notifyVisitInfo = GetRaitenTuti(cdRtt);
                dto.CdUkest = notifyVisitInfo.CdUkest;
                noWash = notifyVisitInfo.NoWash; // 洗車No:洗車キャンセル処理の判定に使用
                oldPurposeList = GetPurposeList(0, cdRtt);
            }

            foreach (var purpose in purposeList)
            {
                // 待ち外出処理（商談、試乗、L利用以外 かつ 削除フラグOFF で実施）
                // …のはずだったが、顧客管理で目的を問わず外出が設定できてしまうのでコメントアウト
                //if (!((L2Constant.TVWL221MConst.CD_MOKUTEKI.Opportunity.Equals(purpose.CdMokuteki) ||
                //    L2Constant.TVWL221MConst.CD_MOKUTEKI.TestDrive.Equals(purpose.CdMokuteki) ||
                //    L2Constant.TVWL221MConst.CD_MOKUTEKI.UseLounge.Equals(purpose.CdMokuteki))
                //    && KB_DELETE_DEL.Equals(purpose.KbDelete)))
                //{
                if (L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut.Equals(purpose.KbMatigaisyutu) || L2Constant.TVWL225TConst.FG_KYUKEIGAISYUTU.RestGoOut.Equals(purpose.FgKyukeigaisyutu))
                {
                    kbMatigaisyutu = purpose.KbMatigaisyutu;
                    fgKyukeigaisyutu = purpose.FgKyukeigaisyutu;
                    ddModori = purpose.DdModori;
                    if (!OUT_NO_TIME.Equals(purpose.TmModori))
                    {
                        tmModori = purpose.TmModori;
                    }
                    // 受付完了時には、PUSH通知を飛ばす
                    //if (L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(dto.CdUkest))
                    //{
                    if (L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut.Equals(purpose.KbMatigaisyutu))
                    {
                        dto.IsPushOutput = true;
                    }
                    //}
                }
                //}

                // サービスの場合、更新処理を行わない(SMBによる更新のみ可）
                if (L2Constant.TVWL221MConst.CD_MOKUTEKI.Service.Equals(purpose.CdMokuteki)
                    || (L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash.Equals(purpose.CdMokuteki)
                        && L1Constant.TVWL101TConst.KB_TOROKMOT.SMB.Equals(purpose.KbTorokmot)))
                {
                    continue;
                }

                if (purpose.CdRtt != 0)
                {
                    // 目的編集
                    if (!L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(dto.CdUkest))
                    {
                        // 洗車来店→洗車は、削除と追加を一度に行う
                        if (L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash.Equals(purpose.CdMokuteki) && !KB_DELETE_DEL.Equals(purpose.KbDelete))
                        {
                            ServiceContext.VisitPurposeInfo.ChangePurposeCarWashVisit(purpose.CdYoyaku, cdRtt);
                        }
                        else
                        {
                            // 受付完了以前
                            // 来店目的ワーク更新
                            newYoyakuCd = UpdateVisitPurposeWork(purpose, cdRtt);
                            dto.CdYoyaku = newYoyakuCd;
                        }
                    }
                    else
                    {
                        // 受付完了以降

                        if (purpose.CdYoyaku != 0)
                        {
                            // 来店予定リスト更新
                            UpdateReservation(purpose, TYPE_COMSTORE);
                        }
                        else
                        {
                            // 来店予定を新規作成
                            purpose.CdRtt = cdRtt;
                            purpose.TmRaiten = string.Empty; // 予約日時は空に
                            newYoyakuCd = InsertReservation(purpose, L1Constant.TVWL101TConst.KB_LYOYAKU.OmotenashiResult, L1Constant.TVWL101TConst.CD_STATUS.ComingStore);
                            dto.CdYoyaku = newYoyakuCd;
                        }
                    }
                }
                else if (purpose.CdYoyaku != 0)
                {
                    // 予約登録（更新）
                    UpdateReservation(purpose, TYPE_RESERVATION);
                }
                else
                {

                    // 予約登録（新規）
                    // 来店予定を新規作成

                    newYoyakuCd = InsertReservation(purpose, L1Constant.TVWL101TConst.KB_LYOYAKU.OmotenashiReservation, L1Constant.TVWL101TConst.CD_STATUS.NonVisit);
                    dto.CdYoyaku = newYoyakuCd;
                }

                // 商談内容
                // 商談内容の検討車種の登録処理は、ステータスに拠らないのでここで行う
                if (L2Constant.TVWL221MConst.CD_MOKUTEKI.Opportunity.Equals(purpose.CdMokuteki))
                {
                    decimal yoyakuCd = purpose.CdYoyaku;
                    if (yoyakuCd == 0)
                    {
                        yoyakuCd = newYoyakuCd;
                    }
                    if (KB_DELETE_DEL.Equals(purpose.KbDelete))
                    {
                        DeleteSyoudanNaiyou(yoyakuCd);
                    }
                    else
                    {
                        UpdateSyoudanNaiyou(purpose.SyoudanList, yoyakuCd);
                    }
                }

                // 施設予約の登録処理は、ステータスに拠らないのでここで行う
                if (L2Constant.TVWL221MConst.CD_MOKUTEKI.TestDrive.Equals(purpose.CdMokuteki) ||
                    L2Constant.TVWL221MConst.CD_MOKUTEKI.Delivery.Equals(purpose.CdMokuteki) ||
                    L2Constant.TVWL221MConst.CD_MOKUTEKI.UseLounge.Equals(purpose.CdMokuteki))
                {
                    decimal yoyakuCd = purpose.CdYoyaku;
                    if (yoyakuCd == 0)
                    {
                        yoyakuCd = newYoyakuCd;
                    }
                    if (KB_DELETE_DEL.Equals(purpose.KbDelete))
                    {
                        DeleteFacilityReservation(yoyakuCd);
                    }
                    else
                    {
                        UpdateFacilityReservation(purpose.FacilityReservationList, yoyakuCd);
                    }
                }
            }

            if (purposeList.Count > 0)
            {
                // 車両、顧客、予約時間から新代表予約IDを取得
                newRepYoyakuId = ServiceContext.ReservationService.GetRepresentYoyakuId(cdKaisya, cdTenpo, cdVcl, cdCstmr, purposeList[0].DdRaiten, purposeList[0].TmRaiten);
            }

            // メモの予約IDを更新
            foreach (var oldRepYoyakuId in oldRepYoyakuIds)
            {
                if (newRepYoyakuId != oldRepYoyakuId && newRepYoyakuId != 0)
                {
                    ServiceContext.TransferOfService.UpdateCdYoyaku(oldRepYoyakuId, newRepYoyakuId);
                }
            }

            // 来店通知が存在した場合
            if (cdRtt != 0)
            {
                // 待ち外出処理更新を実施
                PurposeModel purpose = new PurposeModel();
                purpose.CdRtt = cdRtt;
                purpose.KbMatigaisyutu = kbMatigaisyutu;
                purpose.FgKyukeigaisyutu = fgKyukeigaisyutu;
                purpose.DdModori = ddModori;
                purpose.TmModori = tmModori;
                purpose.CdKaisya = cdKaisya;
                purpose.CdTenpo = cdTenpo;
                purpose.CdCstmr = cdCstmr;
                purpose.CdVcl = cdVcl;

                UpdateRaiten(purpose);

                //洗車区分判定モデル
                SenshaKbModel sModel;
                string kbSensha = "Unspecified";

                // 洗車が伴わない目的でかつ洗車枠が取得されている場合、洗車予約のキャンセル
                if (noWash != null && noWash != 0 && !IsCarWashReservation(purposeList))
                {
                    // 枠の解除
                    ServiceContext.ReceptionService.CarWashReservationCancel(
                        cdKaisya, cdTenpo, cdRtt,
                        L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard, true);

                    if (L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(dto.CdUkest))
                    {
                        // 洗車区分判定
                        sModel = CheckKbSensha(purpose.CdKaisya, purpose.CdTenpo, purpose.CdRtt);
                        kbSensha = sModel.KbSensha;
                        if (sModel.Result)
                        {
                            // 受付完了以降、洗車のキャンセル
                            Log.Trace(string.Format("SetVehicleWashPlanLink Start. CdKaisya:{0} CdTenpo:{1} CdRtt:{2} CdVcl:{3} link:{4}", purpose.CdKaisya, purpose.CdTenpo, purpose.CdRtt, purpose.CdVcl, false));
                            var ret = this.ServiceContext.VehicleWash.SetVehicleWashPlanLink(purpose.CdKaisya, purpose.CdTenpo, purpose.CdRtt, purpose.CdVcl, false);
                            Log.Trace(string.Format("SetVehicleWashPlanLink End. ret:{0}", ret));

                            if (ret == -1)
                            {
                                // キャンセル失敗
                                throw new ApplicationException(MSG_ID_FAILED_WASH_PLAN_LINK);
                            }
                            else
                            {
                                // 対象の来店通知テーブルの洗車予約情報をクリアする
                                ret = this.DbContext.ReceptionRepository.UpdateCarWashReservInfo(purpose.CdRtt, 0, 0, string.Empty, string.Empty, string.Empty, string.Empty);
                            }
                        }
                    }
                }

                // 受付完了以降で目的コードが('20'(洗車)か'40' (サービス飛込))の場合、洗車実施（実績の紐づけ）
                // 受付完了しているか
                if (L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(dto.CdUkest))
                {
                    // 洗車
                    if (IsCarWashReservation(purposeList))
                    {
                        if (noWash == null || noWash == 0)
                        {
                            // 退店キャンセル用特別ルート

                            // 洗車枠が取得されていないかつ洗車を伴う目的が選択されている場合、
                            // 洗車枠の確保と実施（実績の紐づけ）を行う
                            this.ServiceContext.PurposeService.UpdateCarWashInfo(cdKaisya, cdTenpo, purpose.CdRtt);
                        }
                        // 休憩外出か外出で時間が入力されているか。
                        if ((L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut.Equals(kbMatigaisyutu) ||
                            L2Constant.TVWL225TConst.FG_KYUKEIGAISYUTU.RestGoOut.Equals(fgKyukeigaisyutu)) && !string.IsNullOrEmpty(tmModori))
                        {
                            // 洗車区分判定
                            sModel = CheckKbSensha(purpose.CdKaisya, purpose.CdTenpo, purpose.CdRtt, kbSensha);
                            kbSensha = sModel.KbSensha;
                            if (sModel.Result)
                            {
                                // SMB予約であるか
                                bool isYoyaku = this.DbContext.PurposeRepository.IsSmbReservation(purpose.CdRtt);
                                if (isYoyaku == false)
                                {
                                    // 洗車枠の取り直しを実施
                                    DateTime mDate;
                                    DateTime mTime;
                                    DateTime.TryParseExact(ddModori, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out mDate);
                                    DateTime.TryParseExact(tmModori, "HHmm", null, System.Globalization.DateTimeStyles.None, out mTime);

                                    DateTime WashCompTime = new DateTime(mDate.Year, mDate.Month, mDate.Day, mTime.Hour, mTime.Minute, mTime.Second);

                                    var washWaitInfo = this.ServiceContext.VehicleWash.SetReservWashKeep(cdKaisya, cdTenpo, "2", purpose.CdVcl, null, purpose.CdRtt, WashCompTime);

                                    // 取得した値で来店通知テーブルの洗車予約情報を更新
                                    this.DbContext.ReceptionRepository.UpdateCarWashReservInfo(purpose.CdRtt, 0, 0, washWaitInfo.WashNo.ToString(),
                                        washWaitInfo.WashEndTime.ToString("yyyyMMdd"), washWaitInfo.WashEndTime.ToString("HHmm"), L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard);
                                }
                            }
                        }

                        // 洗車区分判定
                        sModel = CheckKbSensha(purpose.CdKaisya, purpose.CdTenpo, purpose.CdRtt, kbSensha);
                        kbSensha = sModel.KbSensha;
                        if (sModel.Result)
                        {
                            // 実績の紐づけ
                            var ret = this.ServiceContext.VehicleWash.SetVehicleWashPlanLink(cdKaisya, cdTenpo, purpose.CdRtt, purpose.CdVcl, true);

                            if (ret == (int)VehicleWashService.LinkErr.Err)
                            {
                                // 洗車実施失敗
                                throw new ApplicationException(MSG_ID_FAILED_WASH_PLAN_LINK);
                            }
                        }
                    }
                }
                dto.IsPushPurposeChange = true;
            }
            return dto;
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
        /// 洗車予約情報キャンセル処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>処理結果</returns>
        public string CancelCarWashInfo(string cdKaisya, string cdTenpo, decimal cdRtt)
        {
            // 来店目的情報を取得
            List<PurposeModel> purposeList = GetPurposeList(0, cdRtt);

            // 結論
            //   サービス(SMB予約)の場合、従来通りの処理のままで良い
            // 理由
            //   SMB予約の場合、従来の考え方は、必ず洗車あり
            //   新しい考え方は、SMB予約の洗車区分で洗車有無を判断するのだが、
            //   洗車ありの場合は従来どおり、ここで「return "OK"」で良い
            //   洗車ないの場合だったとしも、後続処理ではNoWashの値判定を行っているため、結果的に何もしないので「return "OK"」と同じになる
            if (purposeList.Count == 0 || IsCarWashReservation(purposeList, true))
            {
                // 変更前の目的が洗車を含む場合、処理終了
                return "OK";
            }

            // 来店通知テーブルを取得
            NotifyVisitModel notifyVisitModel = this.GetRaitenTuti(cdRtt);

            // 洗車を含まない目的で洗車枠が確保されていたらキャンセルする
            if (notifyVisitModel.NoWash != null && notifyVisitModel.NoWash != 0)
            {
                // 排他チェック
                if (!this.ServiceContext.ReceptionService.CheckWelcomeExclusiveControl(notifyVisitModel))
                {
                    Log.Trace(string.Format("洗車予約情報キャンセル排他エラー cdRtt:{0}", cdRtt));
                    return "HAITA";
                }

                // 洗車予約のキャンセル
                ServiceContext.ReceptionService.CarWashReservationCancel(
                    notifyVisitModel.CdKaisya, notifyVisitModel.CdTenpo, notifyVisitModel.CdRtt,
                    L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard, true);

                if (L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(notifyVisitModel.CdUkest))
                {
                    // 洗車区分判定
                    SenshaKbModel sModel = CheckKbSensha(cdKaisya, cdTenpo, cdRtt);
                    if (sModel.Result)
                    {
                        // 受付完了以降、洗車のキャンセル
                        Log.Trace(string.Format("SetVehicleWashPlanLink Start. CdKaisya:{0} CdTenpo:{1} CdRtt:{2} CdVcl:{3} link:{4}", notifyVisitModel.CdKaisya, notifyVisitModel.CdTenpo, notifyVisitModel.CdRtt, notifyVisitModel.CdVcl, false));
                        var ret = this.ServiceContext.VehicleWash.SetVehicleWashPlanLink(notifyVisitModel.CdKaisya, notifyVisitModel.CdTenpo, notifyVisitModel.CdRtt, notifyVisitModel.CdVcl, false);
                        Log.Trace(string.Format("SetVehicleWashPlanLink End. ret:{0}", ret));

                        if (ret == -1)
                        {
                            // キャンセル失敗
                            return MSG_ID_FAILED_WASH_PLAN_LINK;
                        }
                        else
                        {
                            // 対象の来店通知テーブルの洗車予約情報をクリアする
                            ret = this.DbContext.ReceptionRepository.UpdateCarWashReservInfo(notifyVisitModel.CdRtt, 0, 0, string.Empty, string.Empty, string.Empty, string.Empty);
                        }
                    }
                }
            }
            return "OK";
        }

        /// <summary>
        /// 編集可能かどうかを確認する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cstmrCd">顧客コード</param>
        /// <param name="vclCd">車両コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="yoteiTm">予約時刻</param>
        /// <returns></returns>
        public string CheckEdit(string kaisyaCd, string tenpoCd, decimal cstmrCd, decimal vclCd, string yoyakuDt, string yoteiTm)
        {

            // 返り値
            string result = "OK";

            // 予約の取得
            var yoyakuList = DbContext.PurposeRepository.GetPurposeFromReservation(kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuDt, yoteiTm);

            if (yoyakuList == null)
            {
                result = "MSG00227004";
            }
            else
            {
                if (L1Constant.TVWL101TConst.CD_STATUS.NonVisit.Equals(yoyakuList[0].CdStatus)) // 未来店
                {
                    List<string> cdYoyakuList = new List<string>();

                    foreach (var yoyaku in yoyakuList)
                    {
                        cdYoyakuList.Add(yoyaku.CdYoyaku);
                    }

                    // 予約IDから来店通知に紐付られているかを確認し、
                    // 紐付られていたら編集不可のメッセージを返す
                    string related = DbContext.PurposeRepository.IsRelatedCdYoyaku(cdYoyakuList);

                    if ("1".Equals(related))
                    {
                        result = "MSG00227001";
                    }
                }
                else if (L1Constant.TVWL101TConst.CD_STATUS.ComingStore.Equals(yoyakuList[0].CdStatus)) // 来店中
                {
                    // 来店中は編集不可
                    result = "MSG00227002";

                }
                else if (L1Constant.TVWL101TConst.CD_STATUS.Leaving.Equals(yoyakuList[0].CdStatus)) // 退店済
                {
                    // 退店済は編集不可
                    result = "MSG00227003";
                }
            }

            return result;
        }

        /// <summary>
        /// 既存データが存在するかどうかを確認する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cstmrCd">顧客コード</param>
        /// <param name="vclCd">車両コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="yoteiTm">予約時刻</param>
        /// <returns>True/False</returns>
        public bool CheckAlive(string kaisyaCd, string tenpoCd, decimal cstmrCd, decimal vclCd, string yoyakuDt, string yoteiTm)
        {

            var list = GetYoyakuId(kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuDt, yoteiTm);

            return list.Count > 0 ? true : false;
        }

        /// <summary>
        /// 予約を物理削除する
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        public void DeleteReservation(decimal cdYoyaku)
        {
            this.DbContext.PurposeRepository.DeleteReservation(cdYoyaku, string.Empty);
        }

        /// <summary>
        /// 洗車区分の判定
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="kbSensha">洗車区分</param>
        /// <returns>洗車区分判定モデル</returns>
        public SenshaKbModel CheckKbSensha(string kaisyaCd, string tenpoCd, decimal cdRtt, string kbSensha = "Unspecified")
        {
            SenshaKbModel model = new SenshaKbModel();
            string senshaKb = kbSensha;
            //洗車区分を持っていない場合
            if (senshaKb == "Unspecified")
            {
                senshaKb = this.DbContext.PurposeRepository.GetSenshaKb(kaisyaCd, tenpoCd, cdRtt);
            }
            model.KbSensha = senshaKb;

            //洗車区分を判断
            if (string.IsNullOrEmpty(senshaKb))
            {
                model.Result = true;
            }
            else if (senshaKb == L1Constant.TVWL101TConst.KB_SENSHA.SenshaNasi)
            {
                model.Result = false;
            }
            else if (senshaKb == L1Constant.TVWL101TConst.KB_SENSHA.SenshaAri || senshaKb == L1Constant.TVWL101TConst.KB_SENSHA.EnjiniaSensha)
            {
                model.Result = true;
            }
            else
            {
                model.Result = true;
            }

            return model;
        }

        /// <summary>
		/// 腹持ちDB更新処理
		/// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>
        /// true ：更新成功／更新なし（おもてなし客） <br />
        /// false：更新失敗
        /// </returns>
        public bool Ai21ImportDBUpdate(string kaisyaCd, decimal cstmrCd)
        {
            try
            {
                // 基幹顧客IDの有無判定結果と基幹顧客IDを取得
                var isDcstmr = this.DbContext.PurposeRepository.IsDcstmr(kaisyaCd, cstmrCd);

                // 予約登録対象顧客IDに紐づくおもてなし_顧客基本テーブルの基幹顧客IDが存在しない場合（おもてなし客）は更新なし
                if (!isDcstmr.res)
                {
                    return true;
                }

                // ログイン中の販売店コードが取得できない場合はエラー
                if (string.IsNullOrEmpty(this.DbContext.HanbaitenCd) || this.DbContext.HanbaitenCd == "*****")
                {
                    throw new Exception("対象販売店コード取得エラー");
                }

                #region 取得対象テーブル情報の取得
                // ai客の判定結果を取得
                string isAiKyakuSql = this.DbContext.PurposeRepository.CreateSqlForIsAiKyaku(kaisyaCd, isDcstmr.cdDcstmr);
                DataTable dtAiKyaku = (DataTable)Task.Run(() => GetFuriwakeData(isAiKyakuSql, RetDataTypes.DataTable)).Result;
                bool isAiKyaku = dtAiKyaku.Rows.Count > 0 && dtAiKyaku.Columns.Count > 0;

                // J客の判定結果を取得
                string isJKyakuSql = this.DbContext.PurposeRepository.CreateSqlForIsJKyaku(kaisyaCd, isDcstmr.cdDcstmr);
                DataTable dtJKyaku = (DataTable)Task.Run(() => GetFuriwakeData(isJKyakuSql, RetDataTypes.DataTable)).Result;
                bool isJKyaku = dtJKyaku.Rows.Count > 0 && dtJKyaku.Columns.Count > 0;

                // ai21レプリカDBの顧客基本DB（ai客）または顧客管理DB（J客）にデータなしの場合はエラー
                if (!isAiKyaku && !isJKyaku)
                {
                    throw new Exception("テーブルグループConfig定義なし");
                }

                // テーブルIDリスト定義の取得
                string raw = ConfigurationManager.AppSettings["TBL_GROUP_AI_J_KYAKU"];
                if (string.IsNullOrWhiteSpace(raw))
                {
                    throw new Exception("テーブルグループConfig定義なし");
                }

                // 車両基本の有無判定結果を取得
                string isExistVehicleInfoSql = this.DbContext.PurposeRepository.CreateSqlForIsExistVehicleInfo(kaisyaCd, isDcstmr.cdDcstmr);
                DataTable dtVehicleInfo = (DataTable)Task.Run(() => GetFuriwakeData(isExistVehicleInfoSql, RetDataTypes.DataTable)).Result;
                bool isExistVehicleInfo = dtVehicleInfo.Rows.Count > 0 && dtVehicleInfo.Columns.Count > 0;

                // 取得対象テーブル設定時のスキップ対象を設定
                string[] skipTgtTbl_VehicleInfo = { "TBAZ017M", "TBAZ018M", "TBAZ020M", "TBAZ082M", "TBAZ086M", "TBFJ001G", "TBFJ002G", "TBFY205M", "TBTEC05G" };
                string[] skipTgtTbl_AiKyaku = { "TBTEC04G", "TBTEC05G", "TBTEC08G", "TBTEC10G", "TBTEC12G", "TBTEC13G", "TBTLC41G" };
                string[] skipTgtTbl_JKyaku = { "TBAZ000M", "TBAZ001M", "TBAZ006M", "TBAZ015M", "TBAZ016M", "TBAZ017M", "TBAZ018M", "TBAZ020M", "TBAZ082M", "TBAZ086M" };

                // 取得対象テーブルの設定
                List<string> results = new List<string>();
                HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                string[] tokens = raw.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string token in tokens)
                {
                    string t = token == null ? string.Empty : token.Trim();
                    // トリム結果がブランクならスキップ
                    if (t.Length == 0)
                    {
                        continue;
                    }
                    // 基幹顧客IDに紐づく車両基本DBデータが存在しない場合は対象テーブルをスキップ
                    if (!isExistVehicleInfo && skipTgtTbl_VehicleInfo.Contains(t))
                    {
                        continue;
                    }
                    // ai客の場合はJ客の対象テーブルをスキップ
                    if ((isAiKyaku && !isJKyaku) && skipTgtTbl_AiKyaku.Contains(t))
                    {
                        continue;
                    }
                    // J客の場合はai客の対象テーブルをスキップ
                    if ((!isAiKyaku && isJKyaku) && skipTgtTbl_JKyaku.Contains(t))
                    {
                        continue;
                    }
                    // 取得対象テーブルとして追加
                    if (seen.Add(t))
                    {
                        results.Add(t);
                    }
                }

                // 取得対象テーブルが設定されていない場合はエラー
                if (results.Count == 0)
                {
                    throw new Exception("テーブルグループConfig定義なし");
                }
                #endregion

                // ai21レプリカDB更新日時取得
                string getMjDtTargetSql = this.DbContext.PurposeRepository.CreateSqlForGetMjDtTarget();
                var arrMjDtTarget = JArray.Parse((string)Task.Run(() => GetFuriwakeData(getMjDtTargetSql, RetDataTypes.String)).Result);
                if (arrMjDtTarget.Count < 0)
                {
                    throw new Exception("ai21レプリカDB更新日時取得失敗");
                }
                string mjDtTarget = arrMjDtTarget[0]["mj_dttarget"].ToString();

                // 顧客IDに紐づくおもてなし_車両基本データを取得
                List<TVWL011TDTO> tVWL011Ts = new List<TVWL011TDTO>();
                tVWL011Ts = this.DbContext.PurposeRepository.GetVehicleInfo(kaisyaCd, cstmrCd);

                try
                {
                    foreach (string tableId in results)
                    {
                        // 取得対象テーブルIDに対応する抽出SQLを生成
                        string selectSql = this.DbContext.PurposeRepository.CreateSqlForGetTableData(tableId, kaisyaCd, isDcstmr.cdDcstmr, tVWL011Ts, mjDtTarget);
                        if (string.IsNullOrEmpty(selectSql))
                        {
                            throw new Exception("抽出SQL生成失敗");
                        }

                        // ふりわけくんAPIの実行
                        string furiwakeResData = (string)Task.Run(() => GetFuriwakeData(selectSql, RetDataTypes.String)).Result;

                        // 主キー情報の取得
                        string pkConfig = tableId + ".PK";
                        string tablePk = ConfigurationManager.AppSettings[pkConfig];
                        if (string.IsNullOrWhiteSpace(tablePk))
                        {
                            throw new Exception(string.Format("{0}: 主キー情報未定義", tableId));
                        }

                        // SQL(MERGE)文動的生成
                        string mergeSql = CreateSql(tableId, furiwakeResData, mjDtTarget);

                        // 腹持ちDBデータ登録
                        try
                        {
                            this.DbContext.PurposeRepository.mergeWorkTable(mergeSql);
                        }
                        catch (Exception)
                        {
                            throw new Exception("腹持ちテーブル取込エラー");
                        }
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Trace(ex.Message);
                return false;
            }
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// 予約リストから目的リストに変換する
        /// </summary>
        /// <param name="reservationList">予約DTO</param>
        /// <param name="notifyVisitDto">来店通知DTO</param>
        /// <returns>来店目的リスト</returns>
        private List<PurposeModel> ConvertReservationListToPurposeList(List<ReservationDTO> reservationList, TVWL225TDTO notifyVisitDto)
        {
            List<PurposeModel> list = new List<PurposeModel>();

            if (reservationList.Count > 0)
            {
                foreach (ReservationDTO dto in reservationList)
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
                    purpose.DdRaiten = notifyVisitDto.DtKenti.ToString("yyyyMMdd");
                    purpose.TmRaiten = notifyVisitDto.DtKenti.ToString("HHmm");
                    purpose.CdMokuteki = dto.CdMokuteki;
                    purpose.CdMokutekiOld = dto.CdMokuteki;
                    purpose.MjMokua = dto.MjMokua;
                    purpose.MjMokup = dto.MjMokup;
                    purpose.DdPModori = dto.DdHkyotei;
                    purpose.TmPModori = dto.TmHkyotei;
                    purpose.MjMem = dto.MjMem;
                    purpose.KbTorokmot = dto.KbTorokmot;
                    purpose.CdSmbYoyaku = dto.CdSmbyoyaku;

                    if (L2Constant.TVWL221MConst.CD_MOKUTEKI.Service.Equals(purpose.CdMokuteki))
                    {
                        // サービスの情報を取得
                        purpose.Service = CreateService(purpose.CdYoyaku);
                    }
                    purpose.KbDelete = "0";

                    // 待ち外出、戻り時間は来店通知から取得
                    // 洗車来店、目的未設定の場合、待ち外出区分をnullにする
                    //if (!(L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashVisit.Equals(notifyVisitDto.CdUmokuteki)
                    //    || L2Constant.TVWL221MConst.CD_MOKUTEKI.VisitPurposeNotSet.Equals(notifyVisitDto.CdUmokuteki)))
                    //{
                    purpose.KbMatigaisyutu = notifyVisitDto.KbUmatigaisyutu;
                    purpose.FgKyukeigaisyutu = notifyVisitDto.FgKyukeigaisyutu;
                    if (L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut.Equals(purpose.KbMatigaisyutu) || L2Constant.TVWL225TConst.FG_KYUKEIGAISYUTU.RestGoOut.Equals(purpose.FgKyukeigaisyutu))
                    {
                        purpose.DdModori = notifyVisitDto.DdUmodori;
                        purpose.TmModori = notifyVisitDto.TmUmodori;
                    }
                    //}

                    list.Add(purpose);
                }
            }
            else
            {
                PurposeModel purpose = new PurposeModel();
                purpose.DdRaiten = notifyVisitDto.DtKenti.ToString("yyyyMMdd");
                purpose.TmRaiten = notifyVisitDto.DtKenti.ToString("HHmm");

                purpose.KbMatigaisyutu = notifyVisitDto.KbUmatigaisyutu;
                purpose.FgKyukeigaisyutu = notifyVisitDto.FgKyukeigaisyutu;
                if (L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut.Equals(purpose.KbMatigaisyutu) || L2Constant.TVWL225TConst.FG_KYUKEIGAISYUTU.RestGoOut.Equals(purpose.FgKyukeigaisyutu))
                {
                    purpose.DdModori = notifyVisitDto.DdUmodori;
                    purpose.TmModori = notifyVisitDto.TmUmodori;
                }

                list.Add(purpose);
            }

            return list;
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
        private List<PurposeModel> CreatePurposeFromReservationView(string CdKaisya, string CdTenpo, decimal CdCstmr, decimal CdVcl, string DtYoyaku, string TmYotei)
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
                purpose.KbTorokmot = dto.KbTorokmot;        /*登録元区分*/
                purpose.CdSmbYoyaku = dto.CdSmbyoyaku;      /*SMB予約ID*/

                if (purpose.CdMokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.Service)
                {
                    // サービスの情報を取得
                    purpose.Service = CreateService(purpose.CdYoyaku);
                }
                purposeList.Add(purpose);
            }

            return purposeList;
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
                if (!string.IsNullOrEmpty(dto.CdRtt))
                {
                    purpose.CdRtt = decimal.Parse(dto.CdRtt);
                }

                if (purpose.CdMokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.Service)
                {
                    // サービスの情報を取得
                    purpose.Service = CreateService(purpose.CdYoyaku);
                }
                purposeList.Add(purpose);
            }

            return purposeList;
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
        /// <param name="cdYoyaku">予約コード</param>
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
        /// 来店予定を新規作成します。
        /// </summary>
        /// <param name="purpose">来店目的DTO</param>
        /// <param name="kbLyoyaku">L予約フラグ</param>
        /// <param name="cdStatus">ステータスコード</param>
        /// <returns>予約ID</returns>
        private decimal InsertReservation(PurposeModel purpose, string kbLyoyaku, string cdStatus)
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
            dto.CdRtt = purpose.CdRtt == 0 ? string.Empty : purpose.CdRtt.ToString();

            var eCareList = ServiceContext.ECareService.GetECareList(purpose.CdKaisya, purpose.CdTenpo, purpose.CdVcl, purpose.CdCstmr);
            dto.KbExtecare = (eCareList.Count == 0) ? "0" : "1";

            dto.KbExtbirth = "0";
            var yoyakuDate = DateTime.Parse(string.Format("{0}/{1}/{2}",
                dto.DtYoyaku.Substring(0, 4), dto.DtYoyaku.Substring(4, 2), dto.DtYoyaku.Substring(6, 2)));
            var cstmr = this.DbContext.CustomerDetails.GetCustomer(purpose.CdCstmr);
            var vcl = this.DbContext.CustomerDetails.GetCustomerDetailsCar(purpose.CdVcl, purpose.CdCstmr);
            string KbTemp = L0Constant.TVWL101TConst.KB_TEMP.DEFAULT;
            if (L0Constant.TVWL101TConst.KB_TEMP.TEMP.Equals(cstmr.KbTemp) && L0Constant.TVWL101TConst.KB_TEMP.TEMP.Equals(vcl.KbTemp))
            {
                KbTemp = L0Constant.TVWL101TConst.KB_TEMP.TEMP;
            }
            if (cstmr != null && !string.IsNullOrWhiteSpace(cstmr.CdDcstmr))
            {
                var birth = this.DbContext.CustomerDetails.GetCustomerBirthday(cstmr.CdKaisya, cstmr.CdDcstmr);
                if (birth != null && IsBirthdayWithinOneWeek(birth, yoyakuDate))
                {
                    dto.KbExtbirth = "1";
                }
                // おもてなし-664　本人の誕生日のみを取得するので、家族の誕生日の取得処理を削除する
                //else
                //{
                //    var list = this.DbContext.CustomerDetails.GetCustomerFamilyBirthday(cstmr.CdKaisya, cstmr.CdDcstmr, true);
                //    foreach (var fbirth in list)
                //    {
                //        if (IsBirthdayWithinOneWeek(fbirth, yoyakuDate))
                //        {
                //            dto.KbExtbirth = "1";
                //            break;
                //        }
                //    }
                //}
            }

            dto.CdStatus = cdStatus;
            dto.KbLyoyaku = kbLyoyaku;

            DbContext.PurposeRepository.InsertReservation(dto, KbTemp);
            return cdYoyaku;
        }

        /// <summary>
        /// 来店目的ワークを更新します。
        /// </summary>
        /// <param name="purpose">来店目的モデル</param>
        /// <param name="rttCd">来店通知ID</param>
        private decimal UpdateVisitPurposeWork(PurposeModel purpose, decimal rttCd)
        {
            TVWL106TDTO dto = new TVWL106TDTO();
            dto.DtRaiten = purpose.DdRaiten;
            dto.CdMokuteki = purpose.CdMokuteki;
            dto.DdHkyotei = purpose.DdPModori;
            dto.TmHkyotei = purpose.TmPModori;
            dto.MjMem = purpose.MjMem;
            dto.KbDelete = purpose.KbDelete;
            dto.CdRtt = rttCd;

            if (purpose.CdYoyaku == 0)
            {
                // 削除フラグが立っていたら作成しない
                if (KB_DELETE_DEL.Equals(dto.KbDelete))
                {
                    return 0;
                }

                // 予約ID採番
                dto.CdYoyaku = DbContext.CustomerDetails.GetYoyakuId();
                // 新規作成
                DbContext.VisitPurposeInfo.InsertVisitPurposeForEdit(dto);
                return dto.CdYoyaku;
            }
            else
            {
                dto.CdYoyaku = purpose.CdYoyaku;
                if (KB_DELETE_DEL.Equals(dto.KbDelete))
                {
                    // 削除
                    int ret = DbContext.VisitPurposeInfo.DeleteVisitPurpose(dto.CdYoyaku);
                    if (ret == 0)
                    {
                        // 更新件数が0件であれば、予約予定リストからコピー
                        DbContext.VisitPurposeInfo.CopyVisitPurpose(dto.CdYoyaku, dto.DtRaiten);
                        // 再更新
                        DbContext.VisitPurposeInfo.DeleteVisitPurpose(dto.CdYoyaku);
                    }
                }
                else
                {
                    // 更新
                    int ret = DbContext.VisitPurposeInfo.UpdatetVisitPurposeForEdit(dto);
                    if (ret == 0)
                    {
                        // 更新件数が0件であれば、予約予定リストからコピー
                        DbContext.VisitPurposeInfo.CopyVisitPurpose(dto.CdYoyaku, dto.DtRaiten);
                        // 再更新
                        DbContext.VisitPurposeInfo.UpdatetVisitPurposeForEdit(dto);
                    }
                }
                return dto.CdYoyaku;
            }
        }

        /// <summary>
        /// 来店予定を更新します。
        /// </summary>
        /// <param name="purpose">来店目的情報</param>
        /// <param name="deleteType">登録方法 "0":予約 "1":来店後</param>
        private void UpdateReservation(PurposeModel purpose, string type)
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
            dto.KbDelete = purpose.KbDelete;

            if (KB_DELETE_DEL.Equals(dto.KbDelete))
            {
                // 削除の場合は削除のみ行う
                if (TYPE_COMSTORE.Equals(type))
                {
                    // 論理削除
                    DbContext.PurposeRepository.DeleteReservation(dto);
                }
                else
                {
                    // 物理削除
                    DbContext.PurposeRepository.DeleteReservation(purpose.CdYoyaku);
                }
                return;
            }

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
                // おもてなし-664　本人の誕生日のみを取得するので、家族の誕生日の取得処理を削除する
                //else
                //{
                //    var list = this.DbContext.CustomerDetails.GetCustomerFamilyBirthday(cstmr.CdKaisya, cstmr.CdDcstmr, true);
                //    foreach (var fbirth in list)
                //    {
                //        if (IsBirthdayWithinOneWeek(fbirth, yoyakuDate))
                //        {
                //            dto.KbExtbirth = "1";
                //            break;
                //        }
                //    }
                //}
            }

            if (TYPE_RESERVATION.Equals(type))
            {
                DbContext.PurposeRepository.UpdateReservationPurpose(dto);
            }
            else
            {
                DbContext.PurposeRepository.UpdateReservationPurposeAfterComstore(dto);
            }
        }

        /// <summary>
        /// 洗車予約を行う来店目的コードか判定します。
        /// </summary>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <param name="isService">サービスを含む</param>
        /// <returns>洗車予約を行う来店目的コードの場合は true。</returns>
        private bool IsCarWashReservation(string mokutekiCd, bool isService)
        {
            if (mokutekiCd == L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash ||
                (isService && mokutekiCd == L2Constant.TVWL221MConst.CD_MOKUTEKI.Service) ||
                mokutekiCd == L2Constant.TVWL221MConst.CD_MOKUTEKI.WalkInService)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 来店目的リストの中に洗車予約を行う来店目的コードを含むか判定します。
        /// </summary>
        /// <param name="purposeList">来店目的リスト</param>
        /// <returns>洗車予約を行う来店目的コードを含む場合は true。</returns>
        private bool IsCarWashReservation(List<PurposeModel> purposeList)
        {
            foreach (PurposeModel model in purposeList)
            {
                if (KB_DELETE_DEL.Equals(model.KbDelete))
                {
                    continue;
                }

                if (IsCarWashReservation(model.CdMokuteki, false))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 来店目的リストの中に洗車予約を行う来店目的コードを含むか判定します。
        /// </summary>
        /// <param name="purposeList">来店目的リスト</param>
        /// <param name="isService">サービスを含む</param>
        /// <returns>洗車予約を行う来店目的コードを含む場合は true。</returns>
        private bool IsCarWashReservation(List<PurposeModel> purposeList, bool isService)
        {
            foreach (PurposeModel model in purposeList)
            {
                if (KB_DELETE_DEL.Equals(model.KbDelete))
                {
                    continue;
                }

                if (IsCarWashReservation(model.CdMokuteki, isService))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        ///来店通知を更新します。
        /// </summary>
        /// <param name="purpose">来店目的情報</param>
        private void UpdateRaiten(PurposeModel purpose)
        {
            TVWL225TDTO dto = new TVWL225TDTO();
            dto.CdRtt = purpose.CdRtt;
            dto.KbUmatigaisyutu = purpose.KbMatigaisyutu;
            dto.FgKyukeigaisyutu = purpose.FgKyukeigaisyutu;
            dto.DdUmodori = purpose.DdModori;
            dto.TmUmodori = purpose.TmModori;
            DbContext.PurposeRepository.UpdateRaiten(dto);
        }

        /// <summary>
        /// 誕生日が予約日から一週間以内か判定します。
        /// </summary>
        /// <param name="birthday">誕生日DTO</param>
        /// <param name="yoyaku">予約日</param>
        /// <returns>true/false</returns>
        private bool IsBirthdayWithinOneWeek(FamilyBirthdayDTO birthday, DateTime yoyaku)
        {
            DateTime date;
            if (DateTime.TryParse(FormatBirthday(birthday), out date))
            {
                // 2018/09/07 おもてなし-1007対応 ken.takeuchi START
                DateTime workDate = new DateTime(yoyaku.Year, date.Month, 1);
                DateTime check = workDate.AddDays(date.Day - 1);
                //DateTime check = new DateTime(yoyaku.Year, date.Month, date.Day);
                // 2018/09/07 おもてなし-1007対応 ken.takeuchi END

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
        /// <param name="dto">誕生日DTO</param>
        /// <returns>yyyy/MM/dd 形式にした誕生日</returns>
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
        /// 商談内容を更新
        /// </summary>
        /// <param name="list">商談情報リスト</param>
        /// <param name="yoyakuCd">予約コード</param>
        private void UpdateSyoudanNaiyou(List<SyameiModel> list, decimal yoyakuCd)
        {
            // 商談内容を削除
            DeleteSyoudanNaiyou(yoyakuCd);
            // 商談内容を更新
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    TVWL108TDTO dto = new TVWL108TDTO();
                    dto.CdYoyaku = yoyakuCd;
                    dto.NoSeq = item.seqNo.Trim();
                    dto.MjSyamei = item.carName.Trim();
                    dto.KnMeisyou = item.carGrade.Trim();
                    dto.KnHinmei = item.carColor;
                    DbContext.PurposeRepository.InsertSyoudanNaiyou(dto);
                }
            }
        }

        /// <summary>
        /// 商談内容を削除
        /// </summary>
        /// <param name="yoyakuCd">予約コード</param>
        private void DeleteSyoudanNaiyou(decimal yoyakuCd)
        {
            DbContext.PurposeRepository.DeleteSyoudanNaiyou(yoyakuCd);
        }

        /// <summary>
        /// 施設予約を更新
        /// </summary>
        /// <param name="list">施設予約リスト</param>
        /// <param name="yoyakuCd">予約コード</param>
        private void UpdateFacilityReservation(List<FacilityReservationModel> list, decimal yoyakuCd)
        {
            // 施設予約を削除
            DeleteFacilityReservation(yoyakuCd);
            // 施設予約を更新
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    FacilityReservationDTO dto = new FacilityReservationDTO();
                    dto.FacilityId = item.FacilityId;
                    dto.YoyakuId = yoyakuCd;
                    dto.DdKaisi = item.DdKaisi;
                    dto.TmKaisi = item.TmKaisi;
                    dto.DdSyuryo = item.DdSyuryo;
                    dto.TmSyuryo = item.TmSyuryo;
                    DbContext.FacilityReservation.InsertFacilityReservation(dto);
                }
            }
        }

        /// <summary>
        /// 施設予約を削除
        /// </summary>
        /// <param name="yoyakuCd">予約コード</param>
        private void DeleteFacilityReservation(decimal yoyakuCd)
        {
            DbContext.FacilityReservation.DeleteFacilityReservation(yoyakuCd);
        }

        /// <summary>
        /// 洗車予約情報更新処理（受付完了後）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="model">来店通知情報</param>
        private void UpdateCarWashInfoAfterReceptionComplete(string cdKaisya, string cdTenpo, NotifyVisitModel model)
        {
            // SMB予約の洗車の場合、NoWashは未設定
            // returnするため、洗車区分の判定も不要
            // 洗車予約が取得済みであれば処理を抜ける
            if (model.NoWash != null && model.NoWash != 0)
            {
                return;
            }
            // SMB予約であるか
            bool smbYoyaku = this.DbContext.PurposeRepository.IsSmbReservation(model.CdRtt);
            if (smbYoyaku == true)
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

        /// <summary>
        /// LtcフラグををON
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">顧客</param>
        private int UpdateLtcFlg(string cdKaisya, decimal cdCstmr)
        {
            int ret = 0;
            string ltcValue = ConfigurationManager.AppSettings["LtcValue"];
            if (!String.IsNullOrEmpty(ltcValue))
            {
                string[] ltcValues = ltcValue.Split(',');
                int i = ServiceContext.ZyuyoMemoService.CheckLTC(cdKaisya, cdCstmr, ltcValues);
                if (i > 0)
                {
                    ret = this.DbContext.CustomerDetails.UpdateLtcFlag(cdCstmr, "1");
                }
            }
            return ret;
        }

        /// <summary>
        /// ふりわけくんAPIの実行
        /// </summary>
        /// <param name="sqlText">SQLテキスト</param>
        /// <param name="type">返却するデータ種別</param>
        /// <returns>引数で指定したデータ種別</returns>
        private async Task<object> GetFuriwakeData(string sqlText, RetDataTypes type)
        {
            // サービス処理を呼び出し
            IC9L09914Service furiwakeService = new IC9L09914Service(new AppSettingsProvider(), new HttpClient());
            // リクエスト内容を作成
            IC9L09914RequestModel furiwakeRequest = new IC9L09914RequestModel
            {
                Sql = sqlText,
                CdHanbaiten = this.DbContext.HanbaitenCd
            };
            // レスポンス用の値を作成
            IC9L09914ResponseModel furiwakeResponse = await furiwakeService.ExecuteAsync(furiwakeRequest);
            // 失敗時はエラーを出力
            if (!(furiwakeResponse.StatusCode == (int)HttpStatusCode.OK))
            {
                throw new Exception("ふりわけくんデータ取得API失敗");
            }

            // 配列の準備
            DataTable dt = new DataTable();

            // 引数で指定したデータ種別に加工
            switch (type)
            {
                case RetDataTypes.DataTable:
                    // 配列の準備
                    dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResponse.Data);
                    return dt;
                case RetDataTypes.String:
                default:
                    return furiwakeResponse.Data;
            }
        }

        /// <summary>
		/// SQL(MERGE)文動的生成
		/// </summary>
        /// <param name="tableId">テーブルID</param>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="tablePk">テーブルのプライマリキー</param>
        /// <returns>テーブルデータ更新SQL</returns>
		private string createMergeSql(string tableId, string furiwakeResData, string tablePk)
        {
            List<string> columnNames = getColumnNames(furiwakeResData);
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResData);

            List<string> pkList = new List<string>();
            HashSet<string> pkSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            string[] tokens = tablePk.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < tokens.Length; i++)
            {
                string t = tokens[i] == null ? string.Empty : tokens[i].Trim();
                if (t.Length == 0) continue;
                if (pkSeen.Add(t)) pkList.Add(t);
            }

            // ON 句
            StringBuilder on = new StringBuilder();
            for (int i = 0; i < pkList.Count; i++)
            {
                if (i > 0) on.Append(" AND ");
                on.Append("main.").Append(pkList[i]).Append(" = wk.").Append(pkList[i]);
            }

            // SET句
            StringBuilder set = new StringBuilder();
            bool firstSet = true;
            for (int i = 0; i < columnNames.Count; i++)
            {
                string col = columnNames[i];
                if (IsPrimaryKey(pkList, col)) continue;
                if (!firstSet) set.Append(", ");
                set.Append("main.").Append(col).Append(" = wk.").Append(col);
                firstSet = false;
            }

            // INSERT / VALUES 句
            StringBuilder insertCols = new StringBuilder();
            StringBuilder insertVals = new StringBuilder();
            for (int i = 0; i < columnNames.Count; i++)
            {
                if (i > 0) { insertCols.Append(", "); insertVals.Append(", "); }
                insertCols.Append(columnNames[i]);
                insertVals.Append("wk.").Append(columnNames[i]);
            }

            StringBuilder sql = new StringBuilder();
            sql.Append("MERGE INTO ").Append(tableId).AppendLine(" main");
            sql.Append(" USING ").Append(dt).AppendLine(" wk");
            sql.Append(" ON (").Append(on.ToString()).AppendLine(")");
            sql.AppendLine(" WHEN MATCHED THEN");
            sql.Append(" UPDATE SET").AppendLine();
            sql.Append("  ").AppendLine(set.ToString());
            sql.AppendLine(" WHEN NOT MATCHED THEN");
            sql.Append(" INSERT (").Append(insertCols.ToString()).AppendLine(")");
            sql.Append(" VALUES (").Append(insertVals.ToString()).AppendLine(")");

            return sql.ToString();
        }

        /// <summary>
		/// APIレスポンスからColumn名を抽出
		/// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <returns>Column名</returns>
		private List<string> getColumnNames(string furiwakeResData)
        {
            JArray rows = JArray.Parse(furiwakeResData);
            JObject first = rows[0] as JObject;

            List<string> columnNames = new List<string>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (JProperty p in first.Properties())
            {
                string name = p.Name == null ? string.Empty : p.Name.Trim();
                string sample = (string)p.Value;
                if (name.Length == 0) continue;
                if (seen.Add(name)) columnNames.Add(name);
            }

            return columnNames;
        }

        /// <summary>
		/// プライマリキー判定
		/// </summary>
        /// <param name="pkList">プライマリキーリスト</param>
        /// <param name="columnName">カラム名</param>
        /// <returns>Column名</returns>
        private bool IsPrimaryKey(IList<string> pkList, string columnName)
        {
            for (int i = 0; i < pkList.Count; i++)
            {
                if (string.Equals(pkList[i], columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
        #endregion

        /// <summary>
        /// SQL生成振り分け
        /// </summary>
        /// <param name="tableId">テーブルID</param>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        private string CreateSql(string tableId, string furiwakeResData, string mjDtTarget)
        {
            switch (tableId)
            {
                case "TBAZ000M":
                    return CreateSqlTBAZ000M(furiwakeResData, mjDtTarget);
                case "TBAZ001M":
                    return createSqlTBAZ001M(furiwakeResData, mjDtTarget);
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// SQL(MERGE)文動的生成(TBAZ000M)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBAZ000M(string furiwakeResData, string mjDtTarget)
        {
            // JSON → DataTable
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResData);
            if (dt == null || dt.Rows.Count == 0)
            {
                throw new ArgumentException("JSONからDataTableが作成できないか、データが0件です。");
            }

            DataRow row = dt.Rows[0];

            // キー（大文字化したカラム名）→ 値
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (DataColumn col in dt.Columns)
            {
                // カラムの小文字を大文字に変換
                var colName = col.ColumnName.ToUpperInvariant();

                if (row[col] == DBNull.Value)
                {
                    values[colName] = null;
                }
                else
                {
                    values[colName] = row[col].ToString();
                }
            }

            // DATE型カラム
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "DD_MASENCYO",
                "DT_JOHOSAKU",
                "DT_KOSIN",
                "TM_JIKKOU",
                "TM_TORIKOMI"
            };

            // テーブル定義順
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "CD_OKYAKU",
            "CD_SETAI",
            "KN_ASYUKUME",
            "NO_KEYTEL2",
            "NO_KEYTEL1",
            "KN_OKYAKUSE",
            "KN_OKYAKUME",
            "KJ_OKYAKUM1",
            "KJ_OKYAKUM2",
            "MJ_TANSYUKU",
            "CD_JTODOFUK",
            "CD_JSIKUGUN",
            "CD_JTYOUSNA",
            "CD_JKOAZA",
            "CD_JEDABAN",
            "NO_POST",
            "KJ_JUSYOKJ1",
            "KJ_JUSYOKJ2",
            "KJ_JUSYOKJ3",
            "NO_TEL",
            "CD_NAYOSESA",
            "DD_MASENCYO",
            "KB_KYAMASYO",
            "KB_KYAMRIYU",
            "KB_KYASOBET",
            "MJ_KYAKMEMF",
            "MJ_KYAKMEM2",
            "KB_KYAMLIST",
            "DT_JOHOSAKU",
            "CD_JOHOSAKU",
            "CD_KOSINKAI",
            "CD_KOSINSYA",
            "DT_KOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
            };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBAZ000M T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は引数使用
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                }
                else
                {
                    literal = BuildLiteral(col, values, dateColumns, null);
                }

                sb.Append("        ");
                sb.Append(literal);
                sb.Append(" AS ");
                sb.Append(col);

                sb.AppendLine(i < cols.Length - 1 ? "," : "");
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA   = S.CD_KAISYA");
            sb.AppendLine("   AND T.CD_OKYAKU   = S.CD_OKYAKU");
            sb.AppendLine(")");
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");
            sb.AppendLine("        T.CD_SETAI     = S.CD_SETAI,");
            sb.AppendLine("        T.KN_ASYUKUME  = S.KN_ASYUKUME,");
            sb.AppendLine("        T.NO_KEYTEL2   = S.NO_KEYTEL2,");
            sb.AppendLine("        T.NO_KEYTEL1   = S.NO_KEYTEL1,");
            sb.AppendLine("        T.KN_OKYAKUSE  = S.KN_OKYAKUSE,");
            sb.AppendLine("        T.KN_OKYAKUME  = S.KN_OKYAKUME,");
            sb.AppendLine("        T.KJ_OKYAKUM1  = S.KJ_OKYAKUM1,");
            sb.AppendLine("        T.KJ_OKYAKUM2  = S.KJ_OKYAKUM2,");
            sb.AppendLine("        T.MJ_TANSYUKU  = S.MJ_TANSYUKU,");
            sb.AppendLine("        T.CD_JTODOFUK  = S.CD_JTODOFUK,");
            sb.AppendLine("        T.CD_JSIKUGUN  = S.CD_JSIKUGUN,");
            sb.AppendLine("        T.CD_JTYOUSNA  = S.CD_JTYOUSNA,");
            sb.AppendLine("        T.CD_JKOAZA    = S.CD_JKOAZA,");
            sb.AppendLine("        T.CD_JEDABAN   = S.CD_JEDABAN,");
            sb.AppendLine("        T.NO_POST      = S.NO_POST,");
            sb.AppendLine("        T.KJ_JUSYOKJ1  = S.KJ_JUSYOKJ1,");
            sb.AppendLine("        T.KJ_JUSYOKJ2  = S.KJ_JUSYOKJ2,");
            sb.AppendLine("        T.KJ_JUSYOKJ3  = S.KJ_JUSYOKJ3,");
            sb.AppendLine("        T.NO_TEL       = S.NO_TEL,");
            sb.AppendLine("        T.CD_NAYOSESA  = S.CD_NAYOSESA,");
            sb.AppendLine("        T.DD_MASENCYO  = S.DD_MASENCYO,");
            sb.AppendLine("        T.KB_KYAMASYO  = S.KB_KYAMASYO,");
            sb.AppendLine("        T.KB_KYAMRIYU  = S.KB_KYAMRIYU,");
            sb.AppendLine("        T.KB_KYASOBET  = S.KB_KYASOBET,");
            sb.AppendLine("        T.MJ_KYAKMEMF  = S.MJ_KYAKMEMF,");
            sb.AppendLine("        T.MJ_KYAKMEM2  = S.MJ_KYAKMEM2,");
            sb.AppendLine("        T.KB_KYAMLIST  = S.KB_KYAMLIST,");
            sb.AppendLine("        T.DT_JOHOSAKU  = S.DT_JOHOSAKU,");
            sb.AppendLine("        T.CD_JOHOSAKU  = S.CD_JOHOSAKU,");
            sb.AppendLine("        T.CD_KOSINKAI  = S.CD_KOSINKAI,");
            sb.AppendLine("        T.CD_KOSINSYA  = S.CD_KOSINSYA,");
            sb.AppendLine("        T.DT_KOSIN     = S.DT_KOSIN,");
            sb.AppendLine("        T.TM_JIKKOU    = S.TM_JIKKOU,");
            sb.AppendLine("        T.TM_TORIKOMI  = S.TM_TORIKOMI");
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");
            sb.AppendLine("        CD_HANBAITEN, CD_KAISYA, CD_OKYAKU, CD_SETAI, KN_ASYUKUME,");
            sb.AppendLine("        NO_KEYTEL2, NO_KEYTEL1, KN_OKYAKUSE, KN_OKYAKUME, KJ_OKYAKUM1,");
            sb.AppendLine("        KJ_OKYAKUM2, MJ_TANSYUKU, CD_JTODOFUK, CD_JSIKUGUN, CD_JTYOUSNA,");
            sb.AppendLine("        CD_JKOAZA, CD_JEDABAN, NO_POST, KJ_JUSYOKJ1, KJ_JUSYOKJ2,");
            sb.AppendLine("        KJ_JUSYOKJ3, NO_TEL, CD_NAYOSESA, DD_MASENCYO, KB_KYAMASYO,");
            sb.AppendLine("        KB_KYAMRIYU, KB_KYASOBET, MJ_KYAKMEMF, MJ_KYAKMEM2, KB_KYAMLIST,");
            sb.AppendLine("        DT_JOHOSAKU, CD_JOHOSAKU, CD_KOSINKAI, CD_KOSINSYA, DT_KOSIN,");
            sb.AppendLine("        TM_JIKKOU, TM_TORIKOMI");
            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");
            sb.AppendLine("        S.CD_HANBAITEN, S.CD_KAISYA, S.CD_OKYAKU, S.CD_SETAI, S.KN_ASYUKUME,");
            sb.AppendLine("        S.NO_KEYTEL2, S.NO_KEYTEL1, S.KN_OKYAKUSE, S.KN_OKYAKUME, S.KJ_OKYAKUM1,");
            sb.AppendLine("        S.KJ_OKYAKUM2, S.MJ_TANSYUKU, S.CD_JTODOFUK, S.CD_JSIKUGUN, S.CD_JTYOUSNA,");
            sb.AppendLine("        S.CD_JKOAZA, S.CD_JEDABAN, S.NO_POST, S.KJ_JUSYOKJ1, S.KJ_JUSYOKJ2,");
            sb.AppendLine("        S.KJ_JUSYOKJ3, S.NO_TEL, S.CD_NAYOSESA, S.DD_MASENCYO, S.KB_KYAMASYO,");
            sb.AppendLine("        S.KB_KYAMRIYU, S.KB_KYASOBET, S.MJ_KYAKMEMF, S.MJ_KYAKMEM2, S.KB_KYAMLIST,");
            sb.AppendLine("        S.DT_JOHOSAKU, S.CD_JOHOSAKU, S.CD_KOSINKAI, S.CD_KOSINSYA, S.DT_KOSIN,");
            sb.AppendLine("        S.TM_JIKKOU, S.TM_TORIKOMI");
            sb.AppendLine("    )");

            return sb.ToString();
        }

        private string createSqlTBAZ001M(string furiwakeResData, string mjDtTarget)
        {
            // JSON → DataTable
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResData);
            if (dt == null || dt.Rows.Count == 0)
            {
                throw new ArgumentException("JSONからDataTableが作成できないか、データが0件です。");
            }

            DataRow row = dt.Rows[0];

            // キー（大文字化したカラム名）→ 値
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (DataColumn col in dt.Columns)
            {
                var colName = col.ColumnName.ToUpperInvariant();
                if (row[col] == DBNull.Value)
                {
                    values[colName] = null;
                }
                else
                {
                    values[colName] = row[col].ToString();
                }
            }

            // DATE 型カラム
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "DD_KYASAISI",
                "DT_KOSIN",
                "TM_JIKKOU",
                "TM_TORIKOMI"
            };

            // テーブル定義順
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "CD_OKYAKU",
            "KB_SEIBETU",
            "NO_HOYUDAIS",
            "CD_GYOUSYU",
            "CD_OGUTIGRP",
            "CD_OGUTIKAI",
            "CD_OGUTITEN",
            "NO_KEITAI",
            "NO_FAX",
            "MJ_EMAIL",
            "DD_SEINEN",
            "DD_TANJYTUK",
            "CD_SYOKUGYO",
            "KI_YOSINWAK",
            "KB_KOTEIKYA",
            "DD_KYASAISI",
            "NO_TEL2",
            "DT_KOSIN",
            "NO_GAZOO",
            "CD_KYASAISI",
            "MJ_TAHEMAIL",
            "KB_RKYAKU",
            "CD_RTEN",
            "CD_RTENKYAK",
            "KB_KYJISHAN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
            };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBAZ001M T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                }
                else
                {
                    literal = BuildLiteral(col, values, dateColumns, null);
                }

                sb.Append("        ");
                sb.Append(literal);
                sb.Append(" AS ");
                sb.Append(col);

                sb.AppendLine(i < cols.Length - 1 ? "," : "");
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA   = S.CD_KAISYA");
            sb.AppendLine("   AND T.CD_OKYAKU   = S.CD_OKYAKU");
            sb.AppendLine(")");
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            // UPDATE句生成（主キー以外すべて）
            for (int i = 3; i < cols.Length; i++)
            {
                sb.Append("        T.");
                sb.Append(cols[i]);
                sb.Append(" = S.");
                sb.Append(cols[i]);

                sb.AppendLine(i < cols.Length - 1 ? "," : "");
            }

            // INSERT句
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ");
                sb.Append(cols[i]);
                sb.AppendLine(i < cols.Length - 1 ? "," : "");
            }

            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.");
                sb.Append(cols[i]);
                sb.AppendLine(i < cols.Length - 1 ? "," : "");
            }

            sb.AppendLine("    )");

            return sb.ToString();
        }

        /// <summary>
        ///  日付を変換
        /// </summary>
        /// <param name="columnName">カラム名</param>
        /// <param name="values">カラムに対する値</param>
        /// <param name="dateColumns">DATE型カラム</param>
        /// <param name="overrideRaw">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        private string BuildLiteral(string columnName, Dictionary<string, string> values, HashSet<string> dateColumns, string overrideRaw)
        {
            string raw = overrideRaw;
            if (string.IsNullOrEmpty(raw))
            {
                values.TryGetValue(columnName, out raw);
            }

            if (dateColumns.Contains(columnName))
            {
                if (string.IsNullOrWhiteSpace(raw))
                    return "NULL";

                var norm = NormalizeDate(raw).Replace("'", "''");
                return "TO_DATE('" + norm + "', 'YYYY/MM/DD HH24:MI:SS')";
            }
            else
            {
                if (raw == null)
                    return "NULL";

                return "'" + raw.Replace("'", "''") + "'";
            }
        }

        /// <summary>
        ///  日付文字列を変換
        /// </summary>
        /// <param name="raw">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        private string NormalizeDate(string raw)
        {
            var s = Regex.Replace(raw.Trim(), "\\s+", " ");

            DateTime dt;
            if (DateTime.TryParse(s, out dt))
            {
                return dt.ToString("yyyy/MM/dd HH:mm:ss");
            }

            return s;
        }
    }
}
