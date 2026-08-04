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

        /// <summary>
        /// LTCフラグ(ON)
        /// </summary>
        private const string LTCFLG = "1";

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
                string[] skipTgtTbl_VehicleInfo = { "TBAZ017M", "TBAZ018M", "TBAZ020M", "TBAZ086M", "TBFJ001G", "TBFJ002G", "TBFY205M", "TBTEC05G" };
                string[] skipTgtTbl_AiKyaku = { "TBTEC04G", "TBTEC05G", "TBTEC08G", "TBTEC10G", "TBTEC12G", "TBTEC13G", "TBTLC41G" };
                string[] skipTgtTbl_JKyaku = { "TBAZ000M", "TBAZ001M", "TBAZ006M", "TBAZ015M", "TBAZ016M", "TBAZ017M", "TBAZ018M", "TBAZ020M", "TBAZ086M" };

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

                        // ふりわけくんのレスポンスデータがない場合
                        if (furiwakeResData == "[ ]")
                        {
                            continue;
                        }

                        var list = JsonConvert.DeserializeObject<List<dynamic>>(furiwakeResData);
                        for (int i = 0; i < list.Count; i++)
                        {
                            var item = list[i];
                            // 主キー情報の取得
                            string pkConfig = tableId + ".PK";
                            string tablePk = ConfigurationManager.AppSettings[pkConfig];
                            if (string.IsNullOrWhiteSpace(tablePk))
                            {
                                throw new Exception(string.Format("{0}: 主キー情報未定義", tableId));
                            }

                            string jsonFormat = "[" + JsonConvert.SerializeObject(item) + "]";

                            // SQL(MERGE)文動的生成
                            string mergeSql = CreateSql(tableId, jsonFormat, mjDtTarget);

                            if (string.IsNullOrWhiteSpace(mergeSql))
                            {
                                throw new Exception(string.Format("テーブルID:{0}がマージSQL対象にありません", tableId));
                            }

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

        /// <summary>
        /// ai21／i-CROP-J 取込DB更新（基幹顧客ID直接版
        /// 既存 Ai21ImportDBUpdate と異なり、IsDcstmr／GetVehicleInfo／ai客・J客判定 SQL は呼ばず、引数で受けた値を直接使用する。
        /// 車両情報は TBAZ017M／TBTEC05G の UNION 検索で取得し取得結果を後続のテーブル別取得SQL（CreateSqlForGetTableData）の引数として使用。
        /// IC9L20101（ナンバー通知）から、おもてなし顧客IDを介さずに直接呼び出す用途。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID（CD_OKYAKU と同義）</param>
        /// <param name="kbnKyaku">客区分（"I"=ai客、"J"=J客）</param>
        /// <param name="cdNorikusi">登録NO陸支コード</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>
        /// true ：更新成功／更新なし<br />
        /// false：更新失敗
        /// </returns>
        public bool Ai21ImportDBUpdateByDcstmr(
            string kaisyaCd,
            string cdDcstmr,
            string kbnKyaku,
            string cdNorikusi,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo)
        {
            try
            {
                // 基幹顧客IDが空の場合は更新なし扱い
                if (string.IsNullOrEmpty(cdDcstmr))
                {
                    return true;
                }

                // ログイン中の販売店コードが取得できない場合はエラー
                if (string.IsNullOrEmpty(this.DbContext.HanbaitenCd) || this.DbContext.HanbaitenCd == "*****")
                {
                    throw new Exception("対象販売店コード取得エラー");
                }

                // 客区分から ai/J 判定フラグを設定（呼び元で判定済の値を信頼）
                bool isAiKyaku = "I".Equals(kbnKyaku, StringComparison.OrdinalIgnoreCase);
                bool isJKyaku = "J".Equals(kbnKyaku, StringComparison.OrdinalIgnoreCase);

                // 不正な客区分の場合はエラー
                if (!isAiKyaku && !isJKyaku)
                {
                    throw new Exception("不正な客区分: kbnKyaku=" + (kbnKyaku ?? "null"));
                }

                #region 取得対象テーブル情報の取得

                // テーブルIDリスト定義の取得
                string raw = ConfigurationManager.AppSettings["TBL_GROUP_AI_J_KYAKU"];
                if (string.IsNullOrWhiteSpace(raw))
                {
                    throw new Exception("テーブルグループConfig定義なし");
                }

                // 車両情報取得（TBAZ017M UNION TBTEC05G）
                string getVehicleInfoSql = this.DbContext.PurposeRepository.CreateSqlForGetVehicleInfoForRefresh(
                    kaisyaCd, cdDcstmr, cdNorikusi, noSyasyuKb, noGyotaiCd, noSeiriNo);
                DataTable dtVehicleInfo = (DataTable)Task.Run(() => GetFuriwakeData(getVehicleInfoSql, RetDataTypes.DataTable)).Result;
                bool isExistVehicleInfo = dtVehicleInfo.Rows.Count > 0 && dtVehicleInfo.Columns.Count > 0;

                // 取得対象テーブル設定時のスキップ対象を設定
                string[] skipTgtTbl_VehicleInfo = { "TBAZ017M", "TBAZ018M", "TBAZ020M", "TBAZ086M", "TBFJ001G", "TBFJ002G", "TBFY205M", "TBTEC05G" };
                string[] skipTgtTbl_AiKyaku = { "TBTEC04G", "TBTEC05G", "TBTEC08G", "TBTEC10G", "TBTEC12G", "TBTEC13G", "TBTLC41G" };
                string[] skipTgtTbl_JKyaku = { "TBAZ000M", "TBAZ001M", "TBAZ006M", "TBAZ015M", "TBAZ016M", "TBAZ017M", "TBAZ018M", "TBAZ020M", "TBAZ086M" };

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
                string mjDtTarget = arrMjDtTarget[0]["mj_dttarget"]?.ToString()
                 ?? arrMjDtTarget[0]["MJ_DTTARGET"]?.ToString();


                // 車両情報を List<TVWL011TDTO> にセット
                // （CreateSqlForGetTableData の TBFJ001G／TBFJ002G／TBFY205M／TBTLC41G で使用される）
                List<TVWL011TDTO> tVWL011Ts = new List<TVWL011TDTO>();
                if (dtVehicleInfo != null && dtVehicleInfo.Rows.Count > 0)
                {
                    foreach (DataRow row in dtVehicleInfo.Rows)
                    {
                        TVWL011TDTO dto = new TVWL011TDTO();
                        if (row.Table.Columns.Contains("CD_KAISYA") && row["CD_KAISYA"] != DBNull.Value) dto.CdKaisya = row["CD_KAISYA"].ToString();
                        if (row.Table.Columns.Contains("CD_NORIKUSI") && row["CD_NORIKUSI"] != DBNull.Value) dto.CdNorikusi = row["CD_NORIKUSI"].ToString();
                        if (row.Table.Columns.Contains("KB_NOSYASYU") && row["KB_NOSYASYU"] != DBNull.Value) dto.KbNosyasyu = row["KB_NOSYASYU"].ToString();
                        if (row.Table.Columns.Contains("CD_NOGYOTAI") && row["CD_NOGYOTAI"] != DBNull.Value) dto.CdNogyotai = row["CD_NOGYOTAI"].ToString();
                        if (row.Table.Columns.Contains("NO_NOSEIRI") && row["NO_NOSEIRI"] != DBNull.Value) dto.NoNoseiri = row["NO_NOSEIRI"].ToString();
                        if (row.Table.Columns.Contains("MJ_FRAMEKAT") && row["MJ_FRAMEKAT"] != DBNull.Value) dto.MjFramekat = row["MJ_FRAMEKAT"].ToString();
                        if (row.Table.Columns.Contains("NO_FRAME") && row["NO_FRAME"] != DBNull.Value) dto.NoFrame = row["NO_FRAME"].ToString();
                        tVWL011Ts.Add(dto);
                    }
                }

                try
                {
                    foreach (string tableId in results)
                    {
                        // 取得対象テーブルIDに対応する抽出SQLを生成
                        string selectSql = this.DbContext.PurposeRepository.CreateSqlForGetTableData(tableId, kaisyaCd, cdDcstmr, tVWL011Ts, mjDtTarget);
                        if (string.IsNullOrEmpty(selectSql))
                        {
                            throw new Exception("抽出SQL生成失敗");
                        }

                        // ふりわけくんAPIの実行
                        string furiwakeResData = (string)Task.Run(() => GetFuriwakeData(selectSql, RetDataTypes.String)).Result;

                        // ふりわけくんのレスポンスデータがない場合
                        if (furiwakeResData == "[ ]")
                        {
                            continue;
                        }

                        var list = JsonConvert.DeserializeObject<List<dynamic>>(furiwakeResData);
                        for (int i = 0; i < list.Count; i++)
                        {
                            var item = list[i];
                            // 主キー情報の取得
                            string pkConfig = tableId + ".PK";
                            string tablePk = ConfigurationManager.AppSettings[pkConfig];
                            if (string.IsNullOrWhiteSpace(tablePk))
                            {
                                throw new Exception(string.Format("{0}: 主キー情報未定義", tableId));
                            }

                            string jsonFormat = "[" + JsonConvert.SerializeObject(item) + "]";

                            // SQL(MERGE)文動的生成
                            string mergeSql = CreateSql(tableId, jsonFormat, mjDtTarget);

                            if (string.IsNullOrWhiteSpace(mergeSql))
                            {
                                throw new Exception(string.Format("テーブルID:{0}がマージSQL対象にありません", tableId));
                            }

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

        /// <summary>
        /// ai21／i-CROP-J 取込DB更新（SC9L00225 顧客車両リスト行選択用）        <br />
        /// cdDcstmr で TBAZ000M（ai客）・TBTEC04G（J客）の存在を確認し、        <br />
        /// 存在するテーブルの客区分ごとに Ai21ImportDBUpdateByDcstmr を呼び出す。<br />
        /// 両テーブルに存在する場合は ai客・J客の両方を更新する。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <param name="rikusimKj">登録NO陸支名称（内部で陸支コードに変換）</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>true：更新成功（または対象なしスキップ）／false：更新失敗</returns>
        public bool Ai21ImportDBUpdateForCstVdlRow(
            string kaisyaCd,
            string cdDcstmr,
            string rikusimKj,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo)
        {
            try
            {
                // 基幹顧客IDが空の場合は更新なし扱い
                if (string.IsNullOrEmpty(cdDcstmr))
                {
                    return true;
                }

                // ① kbnKyaku 判定（TBAZ000M: ai客 / TBTEC04G: J客）
                string isAiKyakuSql = this.DbContext.PurposeRepository.CreateSqlForIsAiKyaku(kaisyaCd, cdDcstmr);
                DataTable dtAiKyaku = (DataTable)Task.Run(() => GetFuriwakeData(isAiKyakuSql, RetDataTypes.DataTable)).Result;
                bool isAiKyaku = dtAiKyaku.Rows.Count > 0 && dtAiKyaku.Columns.Count > 0;

                string isJKyakuSql = this.DbContext.PurposeRepository.CreateSqlForIsJKyaku(kaisyaCd, cdDcstmr);
                DataTable dtJKyaku = (DataTable)Task.Run(() => GetFuriwakeData(isJKyakuSql, RetDataTypes.DataTable)).Result;
                bool isJKyaku = dtJKyaku.Rows.Count > 0 && dtJKyaku.Columns.Count > 0;

                // どちらにも存在しない場合は更新なし（おもてなし客）
                if (!isAiKyaku && !isJKyaku)
                {
                    return true;
                }

                // ② rikusimKj → cdNorikusi 変換（TBV0213M）
                //    取得できない場合は空文字のまま（車両情報なし扱いで処理続行）
                string getCdNorikusiSql = this.DbContext.PurposeRepository
                    .CreateSqlForGetCdNorikusiByRikusimKj(kaisyaCd, rikusimKj);
                var arrNorikusi = JArray.Parse(
                    (string)Task.Run(() => GetFuriwakeData(getCdNorikusiSql, RetDataTypes.String)).Result);
                string cdNorikusi = arrNorikusi.Count > 0
                    ? (arrNorikusi[0]["cd_rikusi"] ?? arrNorikusi[0]["CD_RIKUSI"])?.ToString()?.Trim()
                      ?? string.Empty
                    : string.Empty;

                // ③ 腹持ちDB更新（ai客・J客それぞれ Ai21ImportDBUpdateByDcstmr を呼出）
                bool result = true;
                if (isAiKyaku)
                {
                    result &= Ai21ImportDBUpdateByDcstmr(
                        kaisyaCd, cdDcstmr, "I", cdNorikusi, noSyasyuKb, noGyotaiCd, noSeiriNo);
                }
                if (isJKyaku)
                {
                    result &= Ai21ImportDBUpdateByDcstmr(
                        kaisyaCd, cdDcstmr, "J", cdNorikusi, noSyasyuKb, noGyotaiCd, noSeiriNo);
                }
                return result;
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
            L0ServiceContext l0ServiceContext = new L0ServiceContext(this.ServiceContext.ProgramId, this.ServiceContext.HanbaitenCd);
            var data = l0ServiceContext.GetRiyouHanbaitenMasterService.GetConfigValue("CD_LTCFLG");
            string ltcValue = (LTCFLG).Equals(data["CD_LTCFLG"].ToString()) ? "LTC" : null;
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
                    return CreateSqlTBAZ001M(furiwakeResData, mjDtTarget);
                case "TBAZ006M":
                    return CreateSqlTBAZ006M(furiwakeResData, mjDtTarget);
                case "TBAZ015M":
                    return CreateSqlTBAZ015M(furiwakeResData, mjDtTarget);
                case "TBAZ016M":
                    return CreateSqlTBAZ016M(furiwakeResData, mjDtTarget);
                case "TBAZ017M":
                    return CreateSqlTBAZ017M(furiwakeResData, mjDtTarget);
                case "TBAZ018M":
                    return CreateSqlTBAZ018M(furiwakeResData, mjDtTarget);
                case "TBAZ020M":
                    return CreateSqlTBAZ020M(furiwakeResData, mjDtTarget);
                case "TBAZ086M":
                    return CreateSqlTBAZ086M(furiwakeResData, mjDtTarget);
                case "TBFJ001G":
                    return CreateSqlTBFJ001G(furiwakeResData, mjDtTarget);
                case "TBFJ002G":
                    return CreateSqlTBFJ002G(furiwakeResData, mjDtTarget);
                case "TBFY205M":
                    return CreateSqlTBFY205M(furiwakeResData, mjDtTarget);
                case "TBTEC00G":
                    return CreateSqlTBTEC00G(furiwakeResData, mjDtTarget);
                case "TBTEC04G":
                    return CreateSqlTBTEC04G(furiwakeResData, mjDtTarget);
                case "TBTEC05G":
                    return CreateSqlTBTEC05G(furiwakeResData, mjDtTarget);
                case "TBTEC08G":
                    return CreateSqlTBTEC08G(furiwakeResData, mjDtTarget);
                case "TBTEC10G":
                    return CreateSqlTBTEC10G(furiwakeResData, mjDtTarget);
                case "TBTEC12G":
                    return CreateSqlTBTEC12G(furiwakeResData, mjDtTarget);
                case "TBTEC13G":
                    return CreateSqlTBTEC13G(furiwakeResData, mjDtTarget);
                case "TBTLC41G":
                    return CreateSqlTBTLC41G(furiwakeResData, mjDtTarget);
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

        private string CreateSqlTBAZ001M(string furiwakeResData, string mjDtTarget)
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
        /// SQL(MERGE)文動的生成(TBAZ006M)
        /// </summary>
        /// <param name="furiwakeResData"></param>
        /// <param name="mjDtTarget"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBAZ006M(string furiwakeResData, string mjDtTarget)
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
            "KB_TANTOBUN",
            "CD_STAFFTEN",
            "CD_STAFF",
            "CD_SVTENPO",
            "DT_KOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBAZ006M T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget を優先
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
            sb.AppendLine("   AND T.KB_TANTOBUN = S.KB_TANTOBUN");
            sb.AppendLine(")");
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            // 主キー以外を UPDATE
            for (int i = 4; i < cols.Length; i++)
            {
                sb.Append("        T.");
                sb.Append(cols[i]);
                sb.Append(" = S.");
                sb.Append(cols[i]);
                sb.AppendLine(i < cols.Length - 1 ? "," : "");
            }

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
        /// SQL(MERGE)文動的生成(TBAZ000M)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBAZ015M(string furiwakeResData, string mjDtTarget)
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
                string colName = col.ColumnName.ToUpperInvariant();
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
            "CD_SIRIAIKY",
            "CD_KYAKANKE",
            "CD_SIRIAISY",
            "CD_SYAINKAN",
            "MJ_KYAMEMO1",
            "MJ_KYAMEMO2",
            "CD_SYUMI1",
            "CD_SYUMI2",
            "KB_KYAYOBI1",
            "KB_KYAYOBI2",
            "KB_KYAYOBI3",
            "KB_KYAYOBI4",
            "KB_KYAYOBI5",
            "KB_KYAYOBI6",
            "KB_KYAYOBI7",
            "KB_KYAYOBI8",
            "KB_KYAYOBI9",
            "KB_KYAYOB10",
            "DD_JAFMANRY",
            "DD_MENKYOKO",
            "DD_KEKKON",
            "DD_KYAYOBI1",
            "DD_KYAYOBI2",
            "DD_KYAYOBI3",
            "DD_KYAYOBI4",
            "DD_KYAYOBI5",
            "KB_FREEST1",
            "KB_FREEST2",
            "KB_FREEST3",
            "KB_FREEST4",
            "KB_FREEST5",
            "SU_SYKAISAK",
            "DT_KOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBAZ015M T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING (SELECT … FROM dual) 部分
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget を優先して使用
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

            // 主キー以外を UPDATE 対象にする（インデックス 3 以降）
            for (int i = 3; i < cols.Length; i++)
            {
                sb.Append("        T.");
                sb.Append(cols[i]);
                sb.Append(" = S.");
                sb.Append(cols[i]);
                sb.AppendLine(i < cols.Length - 1 ? "," : "");
            }

            // INSERT 句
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
        /// SQL(MERGE)文動的生成(TBAZ000M)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBAZ016M(string furiwakeResData, string mjDtTarget)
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
                string colName = col.ColumnName.ToUpperInvariant();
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
            "NO_TABLE",
            "KJ_SEIMEI",
            "DD_SEINEN",
            "CD_ZOKUGARA",
            "KB_MENKYOUM",
            "KB_SYOKUUMU",
            "DT_KOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBAZ016M T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING (SELECT … FROM dual) 部分
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget を優先して使用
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
            sb.AppendLine("   AND T.NO_TABLE    = S.NO_TABLE");
            sb.AppendLine(")");
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            // 主キー以外を UPDATE 対象にする（インデックス 4 以降）
            for (int i = 4; i < cols.Length; i++)
            {
                sb.Append("        T.");
                sb.Append(cols[i]);
                sb.Append(" = S.");
                sb.Append(cols[i]);
                sb.AppendLine(i < cols.Length - 1 ? "," : "");
            }

            // INSERT 句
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
        /// SQL(MERGE)文動的生成(TBAZ000M)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBAZ017M(string furiwakeResData, string mjDtTarget)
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
                string colName = col.ColumnName.ToUpperInvariant();
                if (row[col] == DBNull.Value)
                {
                    values[colName] = null;
                }
                else
                {
                    values[colName] = row[col].ToString();
                }
            }

            // DATE 型カラム（本当に DATE のものだけ）
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DD_SYODOTOR",
            "DD_SYKNMANR",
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
            "CD_NORIKUSI",
            "KB_NOSYASYU",
            "CD_NOGYOTAI",
            "NO_NOSEIRI",
            "KB_KEI",
            "KB_SYASYU",
            "CD_MAKER",
            "MJ_HAIGASU",
            "MJ_KATASIKI",
            "MJ_DUOSEIKI",
            "MJ_ENGINKAT",
            "NO_KATARUIB",
            "CD_21SYAMEI",
            "MJ_SYAMEI",
            "CD_COLOR",
            "CD_TRIM",
            "KB_SINCYU",
            "KB_GYOCYOK",
            "KB_JYOUTORA",
            "KB_YOTO",
            "KB_OEM",
            "KB_JURYO",
            "DD_SEISANTU",
            "DD_SYODOTOR",
            "DD_SYKNMANR",
            "DD_SYKNTUKI",
            "NO_SYKNKIKA",
            "MJ_FRAMEKAT",
            "NO_FRAME",
            "NO_DUOSYADA",
            "KB_TOKUSO",
            "KB_TEITEN",
            "KB_NENRYO",
            "KB_MISSION",
            "NO_SYAKEY",
            "KB_MNTKEIYA",
            "NO_EDABAN",
            "NU_SOTEZERT",
            "DD_MNTKIJUN",
            "KB_LEASEKT",
            "KB_MNTLSKEI",
            "KB_JISYASAK",
            "KB_JISYAMOT",
            "NO_HOSYOKM",
            "CD_KANRIKAI",
            "DD_MASENCYO",
            "KB_SYAMASSY",
            "KB_SYAMASYO",
            "KB_SYAMLIST",
            "CD_KYUOKYAK",
            "DT_JOHOSAKU",
            "CD_JOHOSAKU",
            "CD_KOSINSYA",
            "DT_KOSIN",
            "CD_SYASYU",
            "CD_SIYO1",
            "CD_SIYO2",
            "CD_SIYO3",
            "CD_SIYO4",
            "CD_SIYO5",
            "CD_SIYO6",
            "CD_SIYO7",
            "CD_SIYO8",
            "CD_SIYO9",
            "CD_SIYO10",
            "NO_SYOSYKNK",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBAZ017M T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING (SELECT … FROM dual) 部分
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget を優先して使用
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
            sb.AppendLine("   AND T.CD_NORIKUSI = S.CD_NORIKUSI");
            sb.AppendLine("   AND T.KB_NOSYASYU = S.KB_NOSYASYU");
            sb.AppendLine("   AND T.CD_NOGYOTAI = S.CD_NOGYOTAI");
            sb.AppendLine("   AND T.NO_NOSEIRI  = S.NO_NOSEIRI");
            sb.AppendLine(")");
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            // 主キー以外を UPDATE 対象にする（インデックス 7 以降）
            for (int i = 7; i < cols.Length; i++)
            {
                sb.Append("        T.");
                sb.Append(cols[i]);
                sb.Append(" = S.");
                sb.Append(cols[i]);
                sb.AppendLine(i < cols.Length - 1 ? "," : "");
            }

            // INSERT 句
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
        /// SQL(MERGE)文動的生成(TBAZ018M)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBAZ018M(string furiwakeResData, string mjDtTarget)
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
                string colName = col.ColumnName.ToUpperInvariant();
                if (row[col] == DBNull.Value)
                {
                    values[colName] = null;
                }
                else
                {
                    values[colName] = row[col].ToString();
                }
            }

            // DATE 型カラム（本当に DATE のものだけ）
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DD_CYUTOROK",
            "DD_SYASAISI",
            "DT_KOSIN",
            "DD_SAISINNK",
            "DD_NOUSYA",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            // テーブル定義順（DDLの定義順）
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "CD_OKYAKU",
            "CD_NORIKUSI",
            "KB_NOSYASYU",
            "CD_NOGYOTAI",
            "NO_NOSEIRI",
            "KJ_MEIGIME1",
            "KJ_MEIGIME2",
            "CD_MEIGIJU1",
            "CD_MEIGIJU2",
            "CD_MEIGIJU3",
            "CD_MEIGIJU4",
            "NO_MEIGIPOS",
            "KJ_MEIGIJU1",
            "KJ_MEIGIJU2",
            "KJ_MEIGIJU3",
            "CD_SYOYUSYA",
            "CD_KAINUSI",
            "MJ_SIYOSYA",
            "NO_CYUMON",
            "CD_HANKAISY",
            "CD_HANTENPO",
            "CD_HANSTAFF",
            "KB_CYUHOSYO",
            "NO_CYUHOSYO",
            "DD_CYUHOSYO",
            "DD_CYUTOROK",
            "KB_TATENIRA",
            "KB_SYADM",
            "KB_SYALIST",
            "KB_SYATEL",
            "KB_SYAEMAIL",
            "MJ_SYASRIYU",
            "KB_KAPKANSA",
            "DD_KANSAIYO",
            "KB_SJOKYO",
            "DD_KANSAI",
            "DD_SYASAISI",
            "DT_KOSIN",
            "KJ_KAINUSI",
            "CD_MEIGIJU5",
            "DD_SAISINNK",
            "NU_SAISINKM",
            "CD_HOKGAISY",
            "NO_SYOUKEN",
            "NO_EDABAN",
            "DD_HOKMANKI",
            "KB_HUHO",
            "NO_CYUHONO",
            "DD_NOUSYA",
            "CD_SYASAISI",
            "KB_SYAKOTEI",
            "NU_TIREZMFL",
            "NU_TIREZMFR",
            "NU_TIREZMRL",
            "NU_TIREZMRR",
            "NU_TIREZMSP",
            "NU_BRAKZAFL",
            "NU_BRAKZAFR",
            "NU_BRAKZARL",
            "NU_BRAKZARR",
            "CD_IKANMHAN",
            "CD_IKANSHAN",
            "CD_IKANSTEN",
            "DD_IKAN",
            "CD_IKANSYRY",
            "KB_IKANMUTE",
            "KB_SYRYSKBT",
            "DD_TIRENYU",
            "NU_WINTIRFL",
            "NU_WINTIRFR",
            "NU_WINTIRRL",
            "NU_WINTIRRR",
            "DD_WINTIRNY",
            "DD_BRAKZANY",
            "KB_8NO",
            "KB_TBFUTAUM",
            "DD_TVHVHOSY",
            "CD_UMISYRID",
            "CD_RTEN",
            "KB_RTENSYAR",
            "CD_RSYRTOID",
            "MJ_FMSEND",
            "CD_OLDFMS",
            "KB_SINITKYK",
            "KB_KINTO",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBAZ018M T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING (SELECT … FROM dual) 部分
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget を優先して使用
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
            sb.AppendLine("   AND T.CD_NORIKUSI = S.CD_NORIKUSI");
            sb.AppendLine("   AND T.KB_NOSYASYU = S.KB_NOSYASYU");
            sb.AppendLine("   AND T.CD_NOGYOTAI = S.CD_NOGYOTAI");
            sb.AppendLine("   AND T.NO_NOSEIRI  = S.NO_NOSEIRI");
            sb.AppendLine(")");
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            // 主キー以外を UPDATE 対象にする（インデックス 7 以降）
            for (int i = 7; i < cols.Length; i++)
            {
                sb.Append("        T.");
                sb.Append(cols[i]);
                sb.Append(" = S.");
                sb.Append(cols[i]);
                sb.AppendLine(i < cols.Length - 1 ? "," : "");
            }

            // INSERT 句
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
        /// SQL(MERGE)文動的生成(TBAZ020M)
        /// </summary>
        /// <param name="furiwakeResData"></param>
        /// <param name="mjDtTarget"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBAZ020M(string furiwakeResData, string mjDtTarget)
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
                string colName = col.ColumnName.ToUpperInvariant();

                if (row[col] == DBNull.Value)
                    values[colName] = null;
                else
                    values[colName] = row[col].ToString();
            }

            // DATE 型カラム
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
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
            "CD_NORIKUSI",
            "KB_NOSYASYU",
            "CD_NOGYOTAI",
            "NO_NOSEIRI",
            "MJ_SYAMEMO1",
            "MJ_SYAMEMO2",
            "KB_SYAYOBI1",
            "KB_SYAYOBI2",
            "KB_SYAYOBI3",
            "KB_SYAYOBI4",
            "KB_SYAYOBI5",
            "KB_SYAYOBI6",
            "KB_SYAYOBI7",
            "KB_SYAYOBI8",
            "KB_SYAYOBI9",
            "KB_SYAYOB10",
            "DT_KOSIN",
            "KB_FREEST1",
            "KB_FREEST2",
            "KB_FREEST3",
            "KB_FREEST4",
            "KB_FREEST5",
            "KB_FREEST6",
            "KB_FREEST7",
            "KB_FREEST8",
            "KB_FREEST9",
            "KB_FREEST10",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBAZ020M T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING SELECT 部
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                // TM_TORIKOMI は引数を優先使用
                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                }
                else
                {
                    literal = BuildLiteral(col, values, dateColumns, null);
                }

                sb.Append("        ")
                  .Append(literal)
                  .Append(" AS ")
                  .Append(col);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");

            // 主キー条件
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA   = S.CD_KAISYA");
            sb.AppendLine("   AND T.CD_OKYAKU   = S.CD_OKYAKU");
            sb.AppendLine("   AND T.CD_NORIKUSI = S.CD_NORIKUSI");
            sb.AppendLine("   AND T.KB_NOSYASYU = S.KB_NOSYASYU");
            sb.AppendLine("   AND T.CD_NOGYOTAI = S.CD_NOGYOTAI");
            sb.AppendLine("   AND T.NO_NOSEIRI  = S.NO_NOSEIRI");
            sb.AppendLine(")");

            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            // 主キー以外の UPDATE
            for (int i = 7; i < cols.Length; i++)
            {
                sb.Append("        T.")
                  .Append(cols[i])
                  .Append(" = S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            // INSERT
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    )");

            return sb.ToString();
        }

        /// <summary>
        /// SQL(MERGE)文動的生成(TBAZ086M)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBAZ086M(string furiwakeResData, string mjDtTarget)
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
                string colName = col.ColumnName.ToUpperInvariant();
                if (row[col] == DBNull.Value)
                    values[colName] = null;
                else
                    values[colName] = row[col].ToString();
            }

            // DATE 型カラム
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DT_KOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            // テーブル定義順（DDL順）
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "CD_OKYAKU",
            "CD_NORIKUSI",
            "KB_NOSYASYU",
            "CD_NOGYOTAI",
            "NO_NOSEIRI",
            "NO_CYUMON",
            "DD_CPOKISAN",
            "CD_URITENPO",
            "CD_21SYAMEI",
            "MJ_FRAMEKAT",
            "NO_FRAME",
            "DT_KOSIN",
            "DD_CPOMPCYU",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBAZ086M T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING (SELECT … FROM dual)
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget を優先
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                }
                else
                {
                    literal = BuildLiteral(col, values, dateColumns, null);
                }

                sb.Append("        ")
                  .Append(literal)
                  .Append(" AS ")
                  .Append(col);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");

            // 主キー条件
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA   = S.CD_KAISYA");
            sb.AppendLine("   AND T.CD_OKYAKU   = S.CD_OKYAKU");
            sb.AppendLine("   AND T.CD_NORIKUSI = S.CD_NORIKUSI");
            sb.AppendLine("   AND T.KB_NOSYASYU = S.KB_NOSYASYU");
            sb.AppendLine("   AND T.CD_NOGYOTAI = S.CD_NOGYOTAI");
            sb.AppendLine("   AND T.NO_NOSEIRI  = S.NO_NOSEIRI");
            sb.AppendLine("   AND T.NO_CYUMON   = S.NO_CYUMON");
            sb.AppendLine(")");

            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            // 主キー以外を UPDATE 対象（インデックス 8 以降）
            for (int i = 8; i < cols.Length; i++)
            {
                sb.Append("        T.")
                  .Append(cols[i])
                  .Append(" = S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            // INSERT 句
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    )");

            return sb.ToString();
        }

        /// <summary>
        /// SQL(MERGE)文動的生成(TBFJ001G()
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBFJ001G(string furiwakeResData, string mjDtTarget)
        {
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResData);
            if (dt == null || dt.Rows.Count == 0)
                throw new ArgumentException("JSON → DataTable が空です。");

            DataRow row = dt.Rows[0];

            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (DataColumn col in dt.Columns)
            {
                string key = col.ColumnName.ToUpperInvariant();
                values[key] = row[col] == DBNull.Value ? null : row[col].ToString();
            }

            // DATE 型カラム
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DD_JISIDATE",
            "DD_SYAKOSIN",
            "DD_SYSKOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            // DDL順カラム一覧
            string[] cols =
            {
            "CD_HANBAITEN","CD_KAISYA","NO_SEIRI","MJ_FRAMEKAT","NO_FRAME",
            "NO_KANRI","CD_FLWTENP","CD_EIGYUSTA","CD_VICSEIST","KB_HOJYOUMU",
            "DD_TOURSINS","KB_SINCYU","CD_YOUTO","KJ_ATUHANME","KB_KOSIN",
            "KB_MASSYO","KB_JISSI","CD_JISIHANT","CD_JISITENP","DD_JISIDATE",
            "NO_RENRAKU","MJ_JISIHANT","KB_DMHENKYA","CD_SVTENPO","CD_STAFFTEN",
            "CD_VICSSARV","CD_VICSSTAF","MJ_FUKENKET","MJ_SIKUGKET","MJ_TYUSONKT",
            "MJ_TYUSAZKT","MJ_KOAZAKET","MJ_TEIMBNKT","NO_VICSJYU","NO_VICSTOU",
            "CD_VICSJYU","KJ_VICSNA1","KJ_VICSNA2","KJ_VICSJYU1","KJ_VICSJYU2",
            "CD_SYADBJYS","NO_SYADBPST","NO_SYADBTEL","KJ_SYADBJY1","KJ_SYADBJY2",
            "KJ_SYADBJY3","KJ_SYADBOK1","KJ_SYADBOK2","DD_SYAKOSIN","KB_HONKJYOT",
            "CD_SIHONJYU","NO_SIHONPST","NU_SIHONHUK","NU_SIHONSKG","NU_SIHONTYS",
            "NU_SIHONAZA","NU_SIHONKOA","NU_SIHONTYM","KJ_SIHONJY1","KJ_SIHONJY2",
            "KJ_TANSTAFF","KB_SAISIN","MJ_TORONOHF","MJ_MASSYKBF","MJ_SYADBJYF",
            "MJ_SYADBOKF","MJ_SYADBTEF","MJ_RISMJSYF","MJ_RISMSIMF","MJ_HONKJYF",
            "MJ_OKAYKOFL","MJ_TTPJIPRF","KB_DMPRINT","KB_DMSOUFU","CD_DMSOUTEN",
            "KB_LPRYOUHI","SU_TOTALANK","NO_SSEIRI1","KB_SJISSI1","NO_SSEIRI2",
            "KB_SJISSI2","NO_SSEIRI3","KB_SJISSI3","NO_SSEIRI4","KB_SJISSI4",
            "NO_SSEIRI5","KB_SJISSI5","NO_SSEIRI6","KB_SJISSI6","NO_SSEIRI7",
            "KB_SJISSI7","NO_SSEIRI8","KB_SJISSI8","NO_SSEIRI9","KB_SJISSI9",
            "NO_SSEIRI10","KB_SJISSI10","DD_SYSKOSIN","TM_JIKKOU","TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBFJ001G T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING SELECT
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col == "TM_TORIKOMI")
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                else
                    literal = BuildLiteral(col, values, dateColumns, null);

                sb.Append("        ")
                  .Append(literal)
                  .Append(" AS ")
                  .Append(col);

                if (i < cols.Length - 1) sb.Append(",");
                sb.AppendLine();
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");

            // 主キー条件
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA   = S.CD_KAISYA");
            sb.AppendLine("   AND T.NO_SEIRI    = S.NO_SEIRI");
            sb.AppendLine("   AND T.MJ_FRAMEKAT = S.MJ_FRAMEKAT");
            sb.AppendLine("   AND T.NO_FRAME    = S.NO_FRAME");
            sb.AppendLine(")");

            // UPDATE
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            for (int i = 5; i < cols.Length; i++)
            {
                sb.Append("        T.")
                  .Append(cols[i])
                  .Append(" = S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1) sb.Append(",");
                sb.AppendLine();
            }

            // INSERT
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ").Append(cols[i]);
                if (i < cols.Length - 1) sb.Append(",");
                sb.AppendLine();
            }

            sb.AppendLine("    ) VALUES (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.").Append(cols[i]);
                if (i < cols.Length - 1) sb.Append(",");
                sb.AppendLine();
            }

            sb.AppendLine("    )");

            return sb.ToString();
        }

        /// <summary>
        /// SQL(MERGE)文動的生成(TBFJ002G)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBFJ002G(string furiwakeResData, string mjDtTarget)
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
                string key = col.ColumnName.ToUpperInvariant();
                values[key] = row[col] == DBNull.Value ? null : row[col].ToString();
            }

            // DATE 型カラム
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DD_RECALLST",
            "DD_RECALLDT",
            "DD_WARNINGS",
            "DD_SYSKOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            // DDL順カラム一覧
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "NO_SEIRI",
            "NO_TOGOSEI",
            "KJ_RECALLME",
            "DD_RECALLST",
            "KB_SASIDASI",
            "KB_FLWTENP",
            "NO_HONBUPST",
            "KJ_HONBUJYU",
            "KJ_KAISYA",
            "NO_HONBUTEL",
            "NO_KARISEI",
            "DD_RECALLDT",
            "KB_SISAUMU",
            "MJ_YUSENJYU",
            "KB_KOUKAI",
            "KB_MSGSYUTU",
            "KB_LISTOUT",
            "KB_REKUSASU",
            "DD_WARNINGS",
            "DD_MLSOYUKO",
            "DD_SYSKOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBFJ002G T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING (SELECT … FROM dual)
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget を優先
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                }
                else
                {
                    literal = BuildLiteral(col, values, dateColumns, null);
                }

                sb.Append("        ")
                  .Append(literal)
                  .Append(" AS ")
                  .Append(col);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");

            // 主キー条件
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA   = S.CD_KAISYA");
            sb.AppendLine("   AND T.NO_SEIRI    = S.NO_SEIRI");
            sb.AppendLine(")");

            // UPDATE
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            for (int i = 3; i < cols.Length; i++)
            {
                sb.Append("        T.")
                  .Append(cols[i])
                  .Append(" = S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            // INSERT
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");
            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }
            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");
            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }
            sb.AppendLine("    )");

            return sb.ToString();
        }

        /// <summary>
        /// SQL(MERGE)文動的生成(TBFY205M)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBFY205M(string furiwakeResData, string mjDtTarget)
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
                string key = col.ColumnName.ToUpperInvariant();
                values[key] = row[col] == DBNull.Value ? null : row[col].ToString();
            }

            // DATE 型カラム
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DD_TEKKIKST",
            "DD_TEKKIKED",
            "DD_TEKKIKS2",
            "DD_TEKKIKE2",
            "DD_TEKKIKS3",
            "DD_TEKKIKE3",
            "DD_WARNINGS",
            "DD_PRINTSTR",
            "DD_SAISINUP",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            // DDL順カラム一覧
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "NO_SEIRI",
            "KB_SIHARAI",
            "MJ_FRAMEKAT",
            "KJ_RECALLME",
            "DD_TEKKIKST",
            "DD_TEKKIKED",
            "NU_HOSJIKIN",
            "SU_TUKIKR1",
            "SU_TUKIMD1",
            "NU_SOKOKKR1",
            "NU_SOKOKMD1",
            "DD_TEKKIKS2",
            "DD_TEKKIKE2",
            "NU_HOSJIKIG",
            "SU_TUKIKR2",
            "SU_TUKIMD2",
            "NU_SOKOKKR2",
            "NU_SOKOKMD2",
            "DD_TEKKIKS3",
            "DD_TEKKIKE3",
            "KI_GIJYUTU3",
            "SU_TUKIKR3",
            "SU_TUKIMD3",
            "NU_SOKOKKR3",
            "NU_SOKOKMD3",
            "KB_KOUKAI",
            "KJ_GENSYO",
            "TM_MINSAGYO",
            "TM_MAXSAGYO",
            "NO_KARISEI",
            "KJ_SAGYNAI1",
            "KJ_SAGYNAI2",
            "KJ_SAGYNAI3",
            "DD_WARNINGS",
            "DD_PRINTSTR",
            "DD_SAISINUP",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBFY205M T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING (SELECT … FROM dual)
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget を優先
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                }
                else
                {
                    literal = BuildLiteral(col, values, dateColumns, null);
                }

                sb.Append("        ")
                  .Append(literal)
                  .Append(" AS ")
                  .Append(col);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");

            // 主キー条件
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA   = S.CD_KAISYA");
            sb.AppendLine("   AND T.NO_SEIRI    = S.NO_SEIRI");
            sb.AppendLine("   AND T.KB_SIHARAI  = S.KB_SIHARAI");
            sb.AppendLine("   AND T.MJ_FRAMEKAT = S.MJ_FRAMEKAT");
            sb.AppendLine(")");

            // UPDATE
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            for (int i = 5; i < cols.Length; i++)
            {
                sb.Append("        T.")
                  .Append(cols[i])
                  .Append(" = S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            // INSERT
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");
            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }
            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");
            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }
            sb.AppendLine("    )");

            return sb.ToString();
        }

        /// <summary>
        /// SQL(MERGE)文動的生成(TBTEC00G)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBTEC00G(string furiwakeResData, string mjDtTarget)
        {
            // JSON → DataTable
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResData);
            if (dt == null || dt.Rows.Count == 0)
            {
                throw new ArgumentException("JSONからDataTableが作成できないか、データが0件です。");
            }

            DataRow row = dt.Rows[0];

            // キー（大文字カラム名）→ 値
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn col in dt.Columns)
            {
                string key = col.ColumnName.ToUpperInvariant();
                values[key] = row[col] == DBNull.Value ? null : row[col].ToString();
            }

            // DATE / TIMESTAMP 型カラム
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DT_SAKUSEI",
            "DT_KOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            // DDL順カラム一覧
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "CD_OKYAKU",
            "CD_ZYUYOMEM",
            "MJ_ZYUYOMEM",
            "DD_JYMTKYMD",
            "TM_SAKUSEI",
            "CD_WRITESTF",
            "CD_KYUOKYAK",
            "MJ_NAYOMASY",
            "DT_SAKUSEI",
            "DT_KOSIN",
            "CD_SKSISYA",
            "CD_KSNSYA",
            "CD_SKSIAPP",
            "CD_KSNAPP",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBTEC00G T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING (SELECT … FROM dual)
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget を優先
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                }
                else
                {
                    literal = BuildLiteral(col, values, dateColumns, null);
                }

                sb.Append("        ")
                  .Append(literal)
                  .Append(" AS ")
                  .Append(col);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");

            // 主キー条件
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA   = S.CD_KAISYA");
            sb.AppendLine("   AND T.CD_OKYAKU   = S.CD_OKYAKU");
            sb.AppendLine("   AND T.CD_ZYUYOMEM = S.CD_ZYUYOMEM");
            sb.AppendLine(")");

            // UPDATE
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            // 主キー以外（インデックス 4 以降）を UPDATE
            for (int i = 4; i < cols.Length; i++)
            {
                sb.Append("        T.")
                  .Append(cols[i])
                  .Append(" = S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            // INSERT
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    )");

            return sb.ToString();
        }

        /// <summary>
        /// SQL(MERGE)文動的生成(TBTEC04G)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBTEC04G(string furiwakeResData, string mjDtTarget)
        {
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResData);
            if (dt == null || dt.Rows.Count == 0)
                throw new ArgumentException("JSONからDataTableが生成できない、またはデータが0件です。");

            DataRow row = dt.Rows[0];

            // 値格納
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn col in dt.Columns)
            {
                string key = col.ColumnName.ToUpperInvariant();
                values[key] = row[col] == DBNull.Value ? null : row[col].ToString();
            }

            // DATE/TIMESTAMP
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DT_SAKUSEI",
            "DT_KOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            // DDL順のカラム一覧
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "CD_OKYAKU",
            "KB_JITASYA",
            "KN_ASYUKUME",
            "NO_KEYTEL2",
            "NO_KEYTEL1",
            "NO_KEYTEL4",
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
            "KB_KOTEIKYA",
            "KB_KYASOBET",
            "MJ_EMAIL1",
            "MJ_EMAIL2",
            "MJ_GAZOOML",
            "NO_GAZOO",
            "KB_KYAJYOSY",
            "KB_KYAMASSY",
            "KB_KYAMASYO",
            "MJ_NAYOMASY",
            "DT_SAKUSEI",
            "DT_KOSIN",
            "CD_SKSISYA",
            "CD_KSNSYA",
            "CD_SKSIAPP",
            "CD_KSNAPP",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBTEC04G T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // SELECT句生成
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget 優先
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                }
                else
                {
                    literal = BuildLiteral(col, values, dateColumns, null);
                }

                sb.Append("        ")
                  .Append(literal)
                  .Append(" AS ")
                  .Append(col);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");

            // 主キー
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA    = S.CD_KAISYA");
            sb.AppendLine("   AND T.CD_OKYAKU    = S.CD_OKYAKU");
            sb.AppendLine(")");

            // UPDATE
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            for (int i = 3; i < cols.Length; i++) // 3以降＝主キー以外
            {
                sb.Append("        T.")
                  .Append(cols[i])
                  .Append(" = S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");
                sb.AppendLine();
            }

            // INSERT
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ").Append(cols[i]);
                if (i < cols.Length - 1) sb.Append(",");
                sb.AppendLine();
            }

            sb.AppendLine("    ) VALUES (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.").Append(cols[i]);
                if (i < cols.Length - 1) sb.Append(",");
                sb.AppendLine();
            }

            sb.AppendLine("    )");

            return sb.ToString();
        }

        /// <summary>
        /// SQL(MERGE)文動的生成(TBAZ000M)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBTEC05G(string furiwakeResData, string mjDtTarget)
        {
            // JSON → DataTable
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResData);
            if (dt == null || dt.Rows.Count == 0)
            {
                throw new ArgumentException("JSONからDataTableが作成できないか、データが0件です。");
            }

            DataRow row = dt.Rows[0];

            // JSON キー（大文字化）→ 値
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn col in dt.Columns)
            {
                string key = col.ColumnName.ToUpperInvariant();
                values[key] = row[col] == DBNull.Value ? null : row[col].ToString();
            }

            // DATE / TIMESTAMP 型カラム
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DD_CHUKOTRK",
            "DT_SAKUSEI",
            "DT_KOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            // DDL順のカラム一覧
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "CD_OKYAKU",
            "CD_NORIKUSI",
            "KB_NOSYASYU",
            "CD_NOGYOTAI",
            "NO_NOSEIRI",
            "KB_JITASYA",
            "MJ_KATASIKI",
            "MJ_ENGINKAT",
            "NO_SYADAI",
            "MJ_FRAMEKAT",
            "NO_FRAME",
            "MJ_DUOSEIKI",
            "NO_DUOSYADA",
            "DD_SEISANTU",
            "CD_COLOR",
            "CD_TRIM",
            "KB_MISSION",
            "KB_OEM",
            "KB_KYAJYOSY",
            "CD_KYUOKYAK",
            "KB_SINCYU",
            "CD_MAKER",
            "CD_21SYAMEI",
            "MJ_SYAMEI",
            "KB_GYOCYOK",
            "DD_SYOTORO",
            "DD_SYAKENMN",
            "DD_CHUKOTRK",
            "NU_CHUKOKM",
            "DD_SAISINNK",
            "NU_SINYKOKM",
            "KB_SAISINNK",
            "CD_SAISINNT",
            "CD_HOKGAISY",
            "NO_SYOUKEN",
            "NO_EDABAN",
            "DD_HOKMANKI",
            "KB_SYAKOTEI",
            "KB_SYASOBET",
            "KB_CARDHAKO",
            "KB_SYAMASSY",
            "KB_SYAMASYO",
            "MJ_NAYOMASY",
            "KB_NYUKOKAT",
            "CD_KONYKTAI",
            "CD_SIYOBASH",
            "CD_CALLFUKA",
            "DD_CALLFUKT",
            "DD_SYAZYOSK",
            "DT_SAKUSEI",
            "DT_KOSIN",
            "CD_SKSISYA",
            "CD_KSNSYA",
            "CD_SKSIAPP",
            "CD_KSNAPP",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBTEC05G T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING (SELECT … FROM dual)
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget を優先
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                }
                else
                {
                    literal = BuildLiteral(col, values, dateColumns, null);
                }

                sb.Append("        ")
                  .Append(literal)
                  .Append(" AS ")
                  .Append(col);

                if (i < cols.Length - 1)
                    sb.Append(",");
                sb.AppendLine();
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");

            // 主キー条件
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA   = S.CD_KAISYA");
            sb.AppendLine("   AND T.CD_OKYAKU   = S.CD_OKYAKU");
            sb.AppendLine("   AND T.CD_NORIKUSI = S.CD_NORIKUSI");
            sb.AppendLine("   AND T.KB_NOSYASYU = S.KB_NOSYASYU");
            sb.AppendLine("   AND T.CD_NOGYOTAI = S.CD_NOGYOTAI");
            sb.AppendLine("   AND T.NO_NOSEIRI  = S.NO_NOSEIRI");
            sb.AppendLine(")");

            // UPDATE（主キー以外：インデックス 7 以降）
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            for (int i = 7; i < cols.Length; i++)
            {
                sb.Append("        T.")
                  .Append(cols[i])
                  .Append(" = S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");
                sb.AppendLine();
            }

            // INSERT
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");
            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ")
                  .Append(cols[i]);
                if (i < cols.Length - 1)
                    sb.Append(",");
                sb.AppendLine();
            }
            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");
            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.")
                  .Append(cols[i]);
                if (i < cols.Length - 1)
                    sb.Append(",");
                sb.AppendLine();
            }
            sb.AppendLine("    )");

            return sb.ToString();
        }

        /// <summary>
        /// SQL(MERGE)文動的生成(TBTEC08G)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBTEC08G(string furiwakeResData, string mjDtTarget)
        {
            // JSON → DataTable
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResData);
            if (dt == null || dt.Rows.Count == 0)
            {
                throw new ArgumentException("JSONからDataTableが作成できないか、データが0件です。");
            }

            DataRow row = dt.Rows[0];

            // JSON キー（大文字化）→ 値
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn col in dt.Columns)
            {
                string key = col.ColumnName.ToUpperInvariant();
                values[key] = row[col] == DBNull.Value ? null : row[col].ToString();
            }

            // DATE / TIMESTAMP カラム
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DT_SAKUSEI",
            "DT_KOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            // DDL順のカラム一覧
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "CD_OKYAKU",
            "KB_SEIBETU",
            "CD_GYOUSYU",
            "CD_OGUTIGRP",
            "CD_OGUTIKAI",
            "CD_OGUTITEN",
            "NO_KEITAI",
            "NO_FAX",
            "DD_SEINEN",
            "DD_TANJYTUK",
            "CD_SYOKUGYO",
            "NO_TEL2",
            "CD_JTTENPO",
            "CD_JTSTAFF",
            "KJ_KINMUMEI",
            "CD_KINOKYAK",
            "NO_KINMUTEL",
            "KJ_KINJUSY1",
            "KJ_KINJUSY2",
            "KJ_KINJUSY3",
            "KN_KINMUMEI",
            "NO_KINMUFAX",
            "CD_KINGYOSY",
            "CD_KINJUSY1",
            "CD_KINJUSY2",
            "CD_KINJUSY3",
            "CD_KINJUSY4",
            "CD_KINJUSY5",
            "NO_KINMUPOS",
            "CD_KINTERIT",
            "CD_KYUOKYAK",
            "MJ_NAYOMASY",
            "KB_KYAHASEI",
            "DT_SAKUSEI",
            "DT_KOSIN",
            "CD_SKSISYA",
            "CD_KSNSYA",
            "CD_SKSIAPP",
            "CD_KSNAPP",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBTEC08G T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING (SELECT ... FROM dual)
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget 優先
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                }
                else
                {
                    literal = BuildLiteral(col, values, dateColumns, null);
                }

                sb.Append("        ")
                  .Append(literal)
                  .Append(" AS ")
                  .Append(col);

                if (i < cols.Length - 1)
                    sb.Append(",");
                sb.AppendLine();
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");

            // 主キー条件
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA   = S.CD_KAISYA");
            sb.AppendLine("   AND T.CD_OKYAKU   = S.CD_OKYAKU");
            sb.AppendLine(")");

            // UPDATE（主キー以外：インデックス 3 以降）
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            for (int i = 3; i < cols.Length; i++)
            {
                sb.Append("        T.")
                  .Append(cols[i])
                  .Append(" = S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");
                sb.AppendLine();
            }

            // INSERT
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");
            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ").Append(cols[i]);
                if (i < cols.Length - 1) sb.Append(",");
                sb.AppendLine();
            }
            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");
            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.").Append(cols[i]);
                if (i < cols.Length - 1) sb.Append(",");
                sb.AppendLine();
            }
            sb.AppendLine("    )");

            return sb.ToString();
        }

        /// <summary>
        /// SQL(MERGE)文動的生成(TBAZ000M)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBTEC10G(string furiwakeResData, string mjDtTarget)
        {
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResData);

            if (dt == null || dt.Rows.Count == 0)
                throw new ArgumentException("JSONからDataTableが作成できないか、データが0件です。");

            DataRow row = dt.Rows[0];

            // キー → 値
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn col in dt.Columns)
            {
                values[col.ColumnName.ToUpperInvariant()] =
                    row[col] == DBNull.Value ? null : row[col].ToString();
            }

            // DATE/TIMESTAMP
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DT_SAKUSEI",
            "DT_KOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            // DDL順に揃えたカラム
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "CD_OKYAKU",
            "NO_TABLE",
            "KJ_SEIMEI",
            "DD_SEINEN",
            "CD_ZOKUGARA",
            "KB_MENKYOUM",
            "KB_SYOKUUMU",
            "CD_KYUOKYAK",
            "MJ_NAYOMASY",
            "DT_SAKUSEI",
            "DT_KOSIN",
            "CD_SKSISYA",
            "CD_KSNSYA",
            "CD_SKSIAPP",
            "CD_KSNAPP",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBTEC10G T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING SELECT 句
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];

                // TM_TORIKOMI のみ引数を優先
                string literal = col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase)
                    ? BuildLiteral(col, values, dateColumns, mjDtTarget)
                    : BuildLiteral(col, values, dateColumns, null);

                sb.Append("        ").Append(literal).Append(" AS ").Append(col);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");

            // 主キー
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA    = S.CD_KAISYA");
            sb.AppendLine("   AND T.CD_OKYAKU    = S.CD_OKYAKU");
            sb.AppendLine("   AND T.NO_TABLE     = S.NO_TABLE");
            sb.AppendLine(")");

            // UPDATE（主キー以外：インデックス 4 以降）
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            for (int i = 4; i < cols.Length; i++)
            {
                sb.Append("        T.")
                  .Append(cols[i])
                  .Append(" = S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            // INSERT
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ").Append(cols[i]);
                if (i < cols.Length - 1)
                    sb.Append(",");
                sb.AppendLine();
            }

            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.").Append(cols[i]);
                if (i < cols.Length - 1)
                    sb.Append(",");
                sb.AppendLine();
            }

            sb.AppendLine("    )");

            return sb.ToString();
        }

        /// <summary>
        /// SQL(MERGE)文動的生成(TBTEC12G)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBTEC12G(string furiwakeResData, string mjDtTarget)
        {
            // JSON → DataTable
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResData);
            if (dt == null || dt.Rows.Count == 0)
            {
                throw new ArgumentException("JSONからDataTableが作成できないか、データが0件です。");
            }

            DataRow row = dt.Rows[0];

            // JSONキー（大文字）→ 値
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn col in dt.Columns)
            {
                string key = col.ColumnName.ToUpperInvariant();
                values[key] = row[col] == DBNull.Value ? null : row[col].ToString();
            }

            // DATE / TIMESTAMP カラム
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DT_SAKUSEI",
            "DT_KOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            // DDL順のカラム一覧
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "CD_OKYAKU",
            "CD_NORIKUSI",
            "KB_NOSYASYU",
            "CD_NOGYOTAI",
            "NO_NOSEIRI",
            "MJ_SYAMEMO1",
            "MJ_SYAMEMO2",
            "KB_SYAYOBI1",
            "KB_SYAYOBI2",
            "KB_SYAYOBI3",
            "KB_SYAYOBI4",
            "KB_SYAYOBI5",
            "KB_SYAYOBI6",
            "KB_SYAYOBI7",
            "KB_SYAYOBI8",
            "KB_SYAYOBI9",
            "KB_SYAYOB10",
            "KB_SFREEST1",
            "KB_SFREEST2",
            "KB_SFREEST3",
            "KB_SFREEST4",
            "KB_SFREEST5",
            "KB_SFREEST6",
            "KB_SFREEST7",
            "KB_SFREEST8",
            "KB_SFREEST9",
            "KB_SFREES10",
            "CD_KYUOKYAK",
            "MJ_NAYOMASY",
            "DT_SAKUSEI",
            "DT_KOSIN",
            "CD_SKSISYA",
            "CD_KSNSYA",
            "CD_SKSIAPP",
            "CD_KSNAPP",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBTEC12G T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING (SELECT ... FROM dual)
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget を優先
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                }
                else
                {
                    literal = BuildLiteral(col, values, dateColumns, null);
                }

                sb.Append("        ")
                  .Append(literal)
                  .Append(" AS ")
                  .Append(col);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");

            // 主キー条件
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA   = S.CD_KAISYA");
            sb.AppendLine("   AND T.CD_OKYAKU   = S.CD_OKYAKU");
            sb.AppendLine("   AND T.CD_NORIKUSI = S.CD_NORIKUSI");
            sb.AppendLine("   AND T.KB_NOSYASYU = S.KB_NOSYASYU");
            sb.AppendLine("   AND T.CD_NOGYOTAI = S.CD_NOGYOTAI");
            sb.AppendLine("   AND T.NO_NOSEIRI  = S.NO_NOSEIRI");
            sb.AppendLine(")");

            // UPDATE（主キー以外：インデックス 7 以降）
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            for (int i = 7; i < cols.Length; i++)
            {
                sb.Append("        T.")
                  .Append(cols[i])
                  .Append(" = S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");
                sb.AppendLine();
            }

            // INSERT
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    )");

            return sb.ToString();
        }

        /// <summary>
        /// SQL(MERGE)文動的生成(TBTEC13G)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBTEC13G(string furiwakeResData, string mjDtTarget)
        {
            // JSON → DataTable
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResData);
            if (dt == null || dt.Rows.Count == 0)
            {
                throw new ArgumentException("JSONからDataTableが作成できないか、データが0件です。");
            }

            DataRow row = dt.Rows[0];

            // JSONキー（大文字）→ 値
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn col in dt.Columns)
            {
                string key = col.ColumnName.ToUpperInvariant();
                values[key] = row[col] == DBNull.Value ? null : row[col].ToString();
            }

            // DATE / TIMESTAMP カラム
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DT_SAKUSEI",
            "DT_KOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            // DDL順のカラム一覧
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "CD_OKYAKU",
            "CD_SIRIAIKY",
            "CD_KYAKANKE",
            "CD_SIRIAISY",
            "CD_SYAINKAN",
            "MJ_KYAMEMO1",
            "MJ_KYAMEMO2",
            "CD_SYUMI1",
            "CD_SYUMI2",
            "KB_KYAYOBI1",
            "KB_KYAYOBI2",
            "KB_KYAYOBI3",
            "KB_KYAYOBI4",
            "KB_KYAYOBI5",
            "KB_KYAYOBI6",
            "KB_KYAYOBI7",
            "KB_KYAYOBI8",
            "KB_KYAYOBI9",
            "KB_KYAYOB10",
            "DD_JAFMANRY",
            "DD_MENKYOKO",
            "DD_KEKKON",
            "DD_KYAYOBI1",
            "DD_KYAYOBI2",
            "DD_KYAYOBI3",
            "DD_KYAYOBI4",
            "DD_KYAYOBI5",
            "KB_KFREEST1",
            "KB_KFREEST2",
            "KB_KFREEST3",
            "KB_KFREEST4",
            "KB_KFREEST5",
            "SU_SYKAISAK",
            "MJ_KYAKMEMF",
            "MJ_KYAKMEM2",
            "KB_TOKKI",
            "CD_TOKKIRIY",
            "CD_KYUOKYAK",
            "MJ_NAYOMASY",
            "DT_SAKUSEI",
            "DT_KOSIN",
            "CD_SKSISYA",
            "CD_KSNSYA",
            "CD_SKSIAPP",
            "CD_KSNAPP",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBTEC13G T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget を優先
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                }
                else
                {
                    literal = BuildLiteral(col, values, dateColumns, null);
                }

                sb.Append("        ")
                  .Append(literal)
                  .Append(" AS ")
                  .Append(col);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");

            // 主キー条件
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA   = S.CD_KAISYA");
            sb.AppendLine("   AND T.CD_OKYAKU   = S.CD_OKYAKU");
            sb.AppendLine(")");

            // UPDATE（主キー以外：インデックス 3 以降）
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            for (int i = 3; i < cols.Length; i++)
            {
                sb.Append("        T.")
                  .Append(cols[i])
                  .Append(" = S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");
                sb.AppendLine();
            }

            // INSERT
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    )");

            return sb.ToString();
        }

        /// <summary>
        /// SQL(MERGE)文動的生成(TBTLC41G)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBTLC41G(string furiwakeResData, string mjDtTarget)
        {
            // JSON → DataTable
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResData);
            if (dt == null || dt.Rows.Count == 0)
            {
                throw new ArgumentException("JSONからDataTableが作成できないか、データが0件です。");
            }

            DataRow row = dt.Rows[0];

            // JSONキー（大文字）→ 値
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn col in dt.Columns)
            {
                string key = col.ColumnName.ToUpperInvariant();
                values[key] = row[col] == DBNull.Value ? null : row[col].ToString();
            }

            // DATE / TIMESTAMP カラム
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DT_SAKUSEI",
            "DT_KOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            // DDL順のカラム一覧
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "CD_NORIKUSI",
            "KB_NOSYASYU",
            "CD_NOGYOTAI",
            "NO_NOSEIRI",
            "CD_ZYUYOMEM",
            "MJ_ZYUYOMEM",
            "DD_JYMTKYMD",
            "TM_SAKUSEI",
            "CD_WRITESTF",
            "DT_SAKUSEI",
            "DT_KOSIN",
            "CD_SKSISYA",
            "CD_KSNSYA",
            "CD_SKSIAPP",
            "CD_KSNAPP",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBTLC41G T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING (SELECT ... FROM dual)
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget を優先
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                }
                else
                {
                    literal = BuildLiteral(col, values, dateColumns, null);
                }

                sb.Append("        ")
                  .Append(literal)
                  .Append(" AS ")
                  .Append(col);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");

            // 主キー条件
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA   = S.CD_KAISYA");
            sb.AppendLine("   AND T.CD_NORIKUSI = S.CD_NORIKUSI");
            sb.AppendLine("   AND T.KB_NOSYASYU = S.KB_NOSYASYU");
            sb.AppendLine("   AND T.CD_NOGYOTAI = S.CD_NOGYOTAI");
            sb.AppendLine("   AND T.NO_NOSEIRI  = S.NO_NOSEIRI");
            sb.AppendLine("   AND T.CD_ZYUYOMEM = S.CD_ZYUYOMEM");
            sb.AppendLine(")");

            // UPDATE（主キー以外：インデックス 7 以降）
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            for (int i = 7; i < cols.Length; i++)
            {
                sb.Append("        T.")
                  .Append(cols[i])
                  .Append(" = S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");
                sb.AppendLine();
            }

            // INSERT
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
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

        #region 来店通知用 腹持ち更新（IC9L20101 SQL(1)～(10)）

        /// <summary>
        /// 来店通知用 腹持ち更新（1回目：通知前）。<br/>
        /// SQL(1)で1:1系11テーブルを統合取得（陸支コード変換・顧客一覧取得・I/J判定・抹消除外を内包）し、<br/>
        /// 続けてSQL(2)～(6)（1:n系）を実行して腹持ちテーブルへMERGEする。<br/>
        /// 取得した顧客リスト・陸支コード・レプリカDB更新日時はコンテキストとして返し、2回目更新で使用する。<br/>
        /// 例外発生時はログ出力のみ行いnullを返す（来店通知の機能継続を優先）。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="kjRikusim">登録NO陸支名称（生値）</param>
        /// <param name="noSyasyuKb">登録NO車種区分（半角SP右埋め3桁）</param>
        /// <param name="noGyotaiCd">登録NO業態コード（半角カナ変換済）</param>
        /// <param name="noSeiriNo">登録NO整理番号（0埋め4桁）</param>
        /// <returns>腹持ち更新コンテキスト（対象なし・失敗時はnull）</returns>
        public RaitenTutiHaramochiContext Ai21ImportDBUpdateForRaitenTutiPre(
            string kaisyaCd,
            string kjRikusim,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo)
        {
            try
            {
                // ログイン中の販売店コードが取得できない場合はエラー
                if (string.IsNullOrEmpty(this.DbContext.HanbaitenCd) || this.DbContext.HanbaitenCd == "*****")
                {
                    throw new Exception("対象販売店コード取得エラー");
                }
                string hanbaitenCd = this.DbContext.HanbaitenCd;

                // ai21レプリカDB更新日時取得
                // 取得失敗時は例外とせずエラーログのみ出力し、既定値(1900/01/01)で後続処理を継続する
                string mjDtTarget = null;
                try
                {
                    string getMjDtTargetSql = this.DbContext.PurposeRepository.CreateSqlForGetMjDtTarget();
                    var arrMjDtTarget = JArray.Parse((string)Task.Run(() => GetFuriwakeData(getMjDtTargetSql, RetDataTypes.String)).Result);
                    if (arrMjDtTarget.Count > 0)
                    {
                        mjDtTarget = arrMjDtTarget[0]["mj_dttarget"]?.ToString()
                            ?? arrMjDtTarget[0]["MJ_DTTARGET"]?.ToString();
                    }
                }
                catch (Exception mjEx)
                {
                    Log.Error("来店通知腹持ち更新(1回目)：ai21レプリカDB更新日時取得でエラーが発生");
                    Log.Error(mjEx.Message);
                    Log.Error(mjEx.StackTrace);
                }
                if (string.IsNullOrWhiteSpace(mjDtTarget))
                {
                    Log.Error("来店通知腹持ち更新(1回目)：ai21レプリカDB更新日時が取得できないため既定値(1900/01/01)で処理を継続");
                    mjDtTarget = "1900/01/01";
                }

                // SQL(1)：1:1系統合取得（陸支コード変換・顧客一覧・I/J判定を内包）
                string sql01 = this.DbContext.PurposeRepository.CreateSqlForRaitenTutiSql01(
                    kaisyaCd, kjRikusim, noSyasyuKb, noGyotaiCd, noSeiriNo, hanbaitenCd);
                string resData01 = (string)Task.Run(() => GetFuriwakeData(sql01, RetDataTypes.String)).Result;
                if (string.IsNullOrWhiteSpace(resData01) || resData01 == "[ ]")
                {
                    Log.Info("来店通知腹持ち更新(1回目)：SQL(1)該当なし（陸支変換不可・顧客なし・抹消済）のためスキップ");
                    return null;
                }
                JArray rows = JArray.Parse(resData01);
                if (rows.Count == 0)
                {
                    Log.Info("来店通知腹持ち更新(1回目)：SQL(1)該当なしのためスキップ");
                    return null;
                }

                var ctx = new RaitenTutiHaramochiContext
                {
                    KaisyaCd = kaisyaCd,
                    NoSyasyuKb = noSyasyuKb,
                    NoGyotaiCd = noGyotaiCd,
                    NoSeiriNo = noSeiriNo,
                    MjDtTarget = mjDtTarget
                };

                // SQL(1)の分配対象（J客判定行はai系テーブルをスキップ＝客区分別更新マトリクス準拠）
                string[] jSideTables = { "TBTEC05G", "TBTEC04G", "TBTEC08G", "TBTEC13G", "TBTEC12G" };
                string[] aiSideTables = { "TBAZ000M", "TBAZ001M", "TBAZ015M", "TBAZ017M", "TBAZ018M", "TBAZ020M" };

                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (JToken rowToken in rows)
                {
                    JObject row = rowToken as JObject;
                    if (row == null)
                    {
                        continue;
                    }

                    string kbnKyaku = GetRaitenTutiJsonValue(row, "KBN_KYAKU");
                    string cdOkyaku = GetRaitenTutiJsonValue(row, "KEY_CD_OKYAKU");
                    string cdNorikusi = GetRaitenTutiJsonValue(row, "KEY_CD_NORIKUSI");
                    if (string.IsNullOrWhiteSpace(kbnKyaku) || string.IsNullOrWhiteSpace(cdOkyaku))
                    {
                        continue;
                    }

                    // 陸支コード（SQL(1)で解決済み）をコンテキストへ保持
                    if (string.IsNullOrEmpty(ctx.CdNorikusi))
                    {
                        ctx.CdNorikusi = cdNorikusi;
                    }

                    // 顧客リスト（重複除去）
                    if (seen.Add(cdOkyaku.Trim() + "|" + kbnKyaku.Trim()))
                    {
                        ctx.OkyakuList.Add(new RaitenTutiOkyakuInfo
                        {
                            CdOkyaku = cdOkyaku.Trim(),
                            KbnKyaku = kbnKyaku.Trim()
                        });
                    }

                    // 1:1系テーブルへのMERGE分配
                    foreach (string tableId in jSideTables)
                    {
                        MergeRaitenTutiPrefixRow(row, tableId, hanbaitenCd, mjDtTarget);
                    }
                    if ("I".Equals(kbnKyaku.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        foreach (string tableId in aiSideTables)
                        {
                            MergeRaitenTutiPrefixRow(row, tableId, hanbaitenCd, mjDtTarget);
                        }
                    }
                }

                if (ctx.OkyakuList.Count == 0)
                {
                    Log.Info("来店通知腹持ち更新(1回目)：対象顧客なしのためスキップ");
                    return null;
                }

                // SQL(4)：登録ＮＯのみ客重要メモ（車両キーのみのためリクエスト単位1回）
                RunRaitenTutiTableSql("TBTLC41G",
                    this.DbContext.PurposeRepository.CreateSqlForRaitenTutiSql04(
                        kaisyaCd, ctx.CdNorikusi, noSyasyuKb, noGyotaiCd, noSeiriNo, hanbaitenCd),
                    mjDtTarget);

                // SQL(2)(3)(5)(6)：顧客×客区分ごと
                foreach (RaitenTutiOkyakuInfo okyaku in ctx.OkyakuList)
                {
                    bool isAiKyaku = "I".Equals(okyaku.KbnKyaku, StringComparison.OrdinalIgnoreCase);

                    // SQL(2)：顧客担当ＤＢ（ai客のみ）
                    if (isAiKyaku)
                    {
                        RunRaitenTutiTableSql("TBAZ006M",
                            this.DbContext.PurposeRepository.CreateSqlForRaitenTutiSql02(
                                kaisyaCd, okyaku.CdOkyaku, hanbaitenCd),
                            mjDtTarget);
                    }

                    // SQL(3)：重要メモＤＢ
                    RunRaitenTutiTableSql("TBTEC00G",
                        this.DbContext.PurposeRepository.CreateSqlForRaitenTutiSql03(
                            kaisyaCd, okyaku.CdOkyaku, hanbaitenCd),
                        mjDtTarget);

                    // SQL(5)：リコールメインＤＢ
                    RunRaitenTutiTableSql("TBFJ001G",
                        this.DbContext.PurposeRepository.CreateSqlForRaitenTutiSql05(
                            kaisyaCd, okyaku.CdOkyaku, ctx.CdNorikusi, noSyasyuKb, noGyotaiCd, noSeiriNo, hanbaitenCd),
                        mjDtTarget);

                    // SQL(6)：リコール展開名称ＤＢ
                    RunRaitenTutiTableSql("TBFY205M",
                        this.DbContext.PurposeRepository.CreateSqlForRaitenTutiSql06(
                            kaisyaCd, okyaku.CdOkyaku, ctx.CdNorikusi, noSyasyuKb, noGyotaiCd, noSeiriNo, hanbaitenCd),
                        mjDtTarget);
                }

                Log.Info(string.Format("来店通知腹持ち更新(1回目)完了 対象顧客={0}", ctx.OkyakuList.Count));
                return ctx;
            }
            catch (Exception ex)
            {
                // 腹持ち更新失敗はログ出力のみ（古い腹持ちのまま後続処理を継続させる）
                Log.Error("来店通知腹持ち更新(1回目)失敗");
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// 来店通知用 腹持ち更新（2回目：通知後）。<br/>
        /// 1回目のコンテキストをもとに、残りテーブルSQL(7)～(10)を実行して腹持ちテーブルへMERGEする。<br/>
        /// 例外発生時はログ出力のみ行いfalseを返す。
        /// </summary>
        /// <param name="ctx">1回目更新で取得したコンテキスト（nullの場合は何もせずtrue）</param>
        /// <returns>true：更新成功（または対象なしスキップ）／false：更新失敗</returns>
        public bool Ai21ImportDBUpdateForRaitenTutiPost(RaitenTutiHaramochiContext ctx)
        {
            if (ctx == null || ctx.OkyakuList == null || ctx.OkyakuList.Count == 0)
            {
                return true;
            }

            try
            {
                // ログイン中の販売店コードが取得できない場合はエラー
                if (string.IsNullOrEmpty(this.DbContext.HanbaitenCd) || this.DbContext.HanbaitenCd == "*****")
                {
                    throw new Exception("対象販売店コード取得エラー");
                }
                string hanbaitenCd = this.DbContext.HanbaitenCd;

                // SQL(7)～(10)：顧客×客区分ごと
                foreach (RaitenTutiOkyakuInfo okyaku in ctx.OkyakuList)
                {
                    bool isAiKyaku = "I".Equals(okyaku.KbnKyaku, StringComparison.OrdinalIgnoreCase);

                    // SQL(7)：リコール管理ＤＢ
                    RunRaitenTutiTableSql("TBFJ002G",
                        this.DbContext.PurposeRepository.CreateSqlForRaitenTutiSql07(
                            ctx.KaisyaCd, okyaku.CdOkyaku, ctx.CdNorikusi, ctx.NoSyasyuKb, ctx.NoGyotaiCd, ctx.NoSeiriNo, hanbaitenCd),
                        ctx.MjDtTarget);

                    if (isAiKyaku)
                    {
                        // SQL(8)：家族ＤＢ（ai客のみ）
                        RunRaitenTutiTableSql("TBAZ016M",
                            this.DbContext.PurposeRepository.CreateSqlForRaitenTutiSql08(
                                ctx.KaisyaCd, okyaku.CdOkyaku, hanbaitenCd),
                            ctx.MjDtTarget);

                        // SQL(9)：ＣＰＯ情報ＤＢ（ai客のみ）
                        RunRaitenTutiTableSql("TBAZ086M",
                            this.DbContext.PurposeRepository.CreateSqlForRaitenTutiSql09(
                                ctx.KaisyaCd, okyaku.CdOkyaku, ctx.CdNorikusi, ctx.NoSyasyuKb, ctx.NoGyotaiCd, ctx.NoSeiriNo, hanbaitenCd),
                            ctx.MjDtTarget);
                    }

                    // SQL(10)：Ｊ家族ＤＢ
                    RunRaitenTutiTableSql("TBTEC10G",
                        this.DbContext.PurposeRepository.CreateSqlForRaitenTutiSql10(
                            ctx.KaisyaCd, okyaku.CdOkyaku, hanbaitenCd),
                        ctx.MjDtTarget);
                }

                Log.Info(string.Format("来店通知腹持ち更新(2回目)完了 対象顧客={0}", ctx.OkyakuList.Count));
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("来店通知腹持ち更新(2回目)失敗");
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                return false;
            }
        }

        /// <summary>
        /// 来店通知用 腹持ち更新：テーブル単位の抽出SQLをふりわけくんAPIで実行し、
        /// レスポンス行ごとにMERGE SQLを生成して腹持ちテーブルへ取り込む。
        /// </summary>
        /// <param name="tableId">テーブルID</param>
        /// <param name="selectSql">抽出SQL</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時（TM_TORIKOMIに使用）</param>
        private void RunRaitenTutiTableSql(string tableId, string selectSql, string mjDtTarget)
        {
            // ふりわけくんAPIの実行
            string furiwakeResData = (string)Task.Run(() => GetFuriwakeData(selectSql, RetDataTypes.String)).Result;

            // ふりわけくんのレスポンスデータがない場合
            if (string.IsNullOrWhiteSpace(furiwakeResData) || furiwakeResData == "[ ]")
            {
                return;
            }

            JArray rows = JArray.Parse(furiwakeResData);
            foreach (JToken item in rows)
            {
                string jsonFormat = "[" + JsonConvert.SerializeObject(item) + "]";

                // SQL(MERGE)文動的生成
                string mergeSql = CreateSql(tableId, jsonFormat, mjDtTarget);
                if (string.IsNullOrWhiteSpace(mergeSql))
                {
                    throw new Exception(string.Format("テーブルID:{0}がマージSQL対象にありません", tableId));
                }

                // 腹持ちDBデータ登録
                this.DbContext.PurposeRepository.mergeWorkTable(mergeSql);
            }
        }

        /// <summary>
        /// 来店通知用 腹持ち更新：SQL(1)のレスポンス1行から指定テーブルの列（テーブルID_列名）を
        /// 切り出し、CD_HANBAITEN・TM_JIKKOUを付与して腹持ちテーブルへMERGEする。<br/>
        /// LEFT JOIN未ヒット（CD_KAISYAがNULL）の場合は取込対象外としてスキップする。
        /// </summary>
        /// <param name="row">SQL(1)のレスポンス1行</param>
        /// <param name="tableId">テーブルID（プレフィックス）</param>
        /// <param name="hanbaitenCd">販売店コード</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        private void MergeRaitenTutiPrefixRow(JObject row, string tableId, string hanbaitenCd, string mjDtTarget)
        {
            string prefix = tableId + "_";
            JObject obj = new JObject();
            foreach (JProperty p in row.Properties())
            {
                if (p.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    obj[p.Name.Substring(prefix.Length).ToUpperInvariant()] = p.Value;
                }
            }

            // LEFT JOIN未ヒット判定（全テーブル共通の必須キーCD_KAISYAで判定）
            JToken keyToken;
            if (!obj.TryGetValue("CD_KAISYA", StringComparison.OrdinalIgnoreCase, out keyToken))
            {
                return;
            }
            if (keyToken == null || keyToken.Type == JTokenType.Null || string.IsNullOrWhiteSpace(keyToken.ToString()))
            {
                return;
            }

            // 腹持ち付加項目（CD_HANBAITEN・TM_JIKKOU。TM_TORIKOMIはMERGE生成時にmjDtTargetから付与）
            obj["CD_HANBAITEN"] = hanbaitenCd;
            JToken jikkouToken;
            if (row.TryGetValue("TM_JIKKOU", StringComparison.OrdinalIgnoreCase, out jikkouToken))
            {
                obj["TM_JIKKOU"] = jikkouToken;
            }

            string jsonFormat = "[" + obj.ToString(Newtonsoft.Json.Formatting.None) + "]";

            // SQL(MERGE)文動的生成
            string mergeSql = CreateSql(tableId, jsonFormat, mjDtTarget);
            if (string.IsNullOrWhiteSpace(mergeSql))
            {
                throw new Exception(string.Format("テーブルID:{0}がマージSQL対象にありません", tableId));
            }

            // 腹持ちDBデータ登録
            this.DbContext.PurposeRepository.mergeWorkTable(mergeSql);
        }

        /// <summary>
        /// JSONオブジェクトから指定名（大文字小文字無視）の値を文字列で取得する。
        /// </summary>
        /// <param name="row">JSONオブジェクト</param>
        /// <param name="name">プロパティ名</param>
        /// <returns>値（存在しない・NULLの場合はnull）</returns>
        private string GetRaitenTutiJsonValue(JObject row, string name)
        {
            JToken token;
            if (row.TryGetValue(name, StringComparison.OrdinalIgnoreCase, out token))
            {
                if (token != null && token.Type != JTokenType.Null)
                {
                    return token.ToString();
                }
            }
            return null;
        }

        #endregion
    }

    /// <summary>
    /// 来店通知用 腹持ち更新コンテキスト。<br/>
    /// 1回目更新（Ai21ImportDBUpdateForRaitenTutiPre）で設定し、
    /// 2回目更新（Ai21ImportDBUpdateForRaitenTutiPost）へ引き回す。
    /// </summary>
    public class RaitenTutiHaramochiContext
    {
        /// <summary>会社コード</summary>
        public string KaisyaCd { get; set; }

        /// <summary>登録NO陸支コード（SQL(1)で解決済み）</summary>
        public string CdNorikusi { get; set; }

        /// <summary>登録NO車種区分（半角SP右埋め3桁）</summary>
        public string NoSyasyuKb { get; set; }

        /// <summary>登録NO業態コード（半角カナ変換済）</summary>
        public string NoGyotaiCd { get; set; }

        /// <summary>登録NO整理番号（0埋め4桁）</summary>
        public string NoSeiriNo { get; set; }

        /// <summary>ai21レプリカDB更新日時（MJ_DTTARGET）</summary>
        public string MjDtTarget { get; set; }

        /// <summary>対象顧客リスト（CD_OKYAKU＋客区分）</summary>
        public List<RaitenTutiOkyakuInfo> OkyakuList { get; set; } = new List<RaitenTutiOkyakuInfo>();
    }

    /// <summary>
    /// 来店通知用 腹持ち更新の対象顧客情報。
    /// </summary>
    public class RaitenTutiOkyakuInfo
    {
        /// <summary>基幹顧客コード（CD_OKYAKU）</summary>
        public string CdOkyaku { get; set; }

        /// <summary>客区分（"I"=ai客（ai+J）／"J"=Jのみ客）</summary>
        public string KbnKyaku { get; set; }
    }
}
