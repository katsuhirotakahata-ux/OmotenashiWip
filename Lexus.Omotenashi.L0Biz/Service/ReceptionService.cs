using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Data;
using System.Data.Common;
using System.Reflection;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 受付共通処理サービス
    /// </summary>
    public class ReceptionService : BaseService<L0ServiceContext, L0DbAccessContext>, IReceptionService
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public ReceptionService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開定数
        
        /// <summary>
        /// 終了コード
        /// </summary>
        public static class ResultCode
        {
            /// <summary>
            /// 正常終了
            /// </summary>
            public static readonly string Success = "0";

            /// <summary>
            /// 受付未完了エラー
            /// </summary>
            public static readonly string ReceptionCompError = "1";

            /// <summary>
            /// 排他エラー
            /// </summary>
            public static readonly string ExclusiveError = "7000";

        }

        #endregion


        #region 公開関数
        /// <summary>
        /// 受付完了処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="syaryoId">車両ID</param>
        /// <param name="useKokyakuId">顧客ID(使用者)</param>
        /// <param name="uketukeId">受付ユーザーID</param>
        /// <returns>
        /// 正常終了："0"
        /// 排他エラー時："7000"
        /// </returns>
        public string ReceptionCompletion(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal syaryoId, decimal useKokyakuId, string uketukeId)
        {
            // 排他チェック
            string[] uketukeStaus = { L2Constant.TVWL225TConst.CD_UKEST.Untreated
                                    , L2Constant.TVWL225TConst.CD_UKEST.Welcome
                                    , L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete };

            if (!ReceptionStatusCheck(raitenTutiId, uketukeStaus))
            {
                return ResultCode.ExclusiveError;
            }

            //顧客確定処理
            //KokyakuKakunin(kaisyaCd, tenpoCd, raitenTutiId, FgRuijiyoyaku, YoyakuCd);

            ReceptionCompletionDTO dto = new ReceptionCompletionDTO()
            {
                KaisyaCd = kaisyaCd,
                TenpoCd = tenpoCd,
                RaitenTutiId = raitenTutiId,
                SyaryoId = syaryoId,
                UseKokyakuId = useKokyakuId,
                UketukeId = uketukeId
            };

            // 受付完了処理
            this.DbContext.ReceptionRepository.ReceptionCompletion(dto);

            return ResultCode.Success;
        }

        /// <summary>
        /// 来店通知の受付ステータスチェック
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="statusList">チェック対象の受付ステータスリスト</param>
        /// <returns>
        /// 引数[raitenTutiId]に該当する来店通知の受付ステータスが引数[statusList]と一致する場合True
        /// 上記外の場合はFalse
        /// </returns>
        public bool ReceptionStatusCheck(decimal raitenTutiId, string[] statusList)
        {
            if(statusList == null || statusList.Length == 0)
            {
                return true;
            }

            return this.DbContext.ReceptionRepository.ReceptionStatusCheck(raitenTutiId, statusList);
        }

        /// <summary>
        /// 受付情報の仮登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="raitenMokutekiCd">来店目的コード</param>
        /// <param name="raitenMokutekiName">来店目的名称</param>
        /// <param name="matiazukariKbn">待ち預り区分</param>
        /// <param name="modoriDate">引渡し希望日</param>
        /// <param name="modoriTime">引渡し希望時</param>
        /// <param name="kyukeiGaisyutuFlg">休憩外出フラグ（0:休憩外出でない、1:休憩外出である）</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns></returns>
        public string ReceptionTemporarilyRegister(string kaisyaCd, string tenpoCd, decimal raitenTutiId, string raitenMokutekiCd, string raitenMokutekiName
            , string matiazukariKbn, string modoriDate, string modoriTime, string kyukeiGaisyutuFlg, decimal cdCstmr = 0, decimal cdVcl = 0)
        {
            // 排他チェック
            string[] uketukeStaus = { L2Constant.TVWL225TConst.CD_UKEST.Untreated
                                    , L2Constant.TVWL225TConst.CD_UKEST.Welcome
                                    , L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete };

            if (!ReceptionStatusCheck(raitenTutiId, uketukeStaus))
            {
                return ResultCode.ExclusiveError;
            }

            ReceptionCompletionDTO dto = new ReceptionCompletionDTO()
            {
                KaisyaCd = kaisyaCd,
                TenpoCd = tenpoCd,
                RaitenTutiId = raitenTutiId,
                RaitenMokutekiCd = raitenMokutekiCd,
                RaitenMokutekiName = raitenMokutekiName,
                MatiazukariKbn = matiazukariKbn,
                ModoriDate = modoriDate,
                ModoriTime = modoriTime,
                KyukeiGaisyutuFlg = kyukeiGaisyutuFlg,
                SyaryoId = cdVcl,
                MeiKokyakuId = cdCstmr
            };

            // 受付完了処理
            this.DbContext.ReceptionRepository.ReceptionTemporarilyRegister(dto);

            return ResultCode.Success;
        }

        /// <summary>
        /// 来店客リストよりメインとなる顧客IDを取得する
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns>メイン顧客の顧客ID</returns>
        public decimal GetRaitenKyakuMeinKyakuId(decimal raitenTutiId)
        {
            return this.DbContext.ReceptionRepository.GetRaitenKyakuMeinKyakuId(raitenTutiId);
        }
        
        /// <summary>
        /// 来店通知テーブルの洗車予約情報(「洗車番号」「作業終了年月日」「作業終了時間」「洗車予約取得元区分」)を更新する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="noWash">洗車No</param>
        /// <param name="ddSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="tmSgyoed">作業終了時間(HHMM形式)</param>
        /// <param name="kbWashMoto">洗車予約取得元区分</param>
        /// <returns>処理結果コード</returns>
        public int UpdateCarWashReservInfo(decimal cdRtt, decimal cdCstmr, decimal cdVcl, string noWash, string ddSgyoed, string tmSgyoed, string kbWashMoto)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("UpdateCarWashReservInfo Begin. cdRtt:{0}, cdCstmr:{1}, cdVcl:{2}, noWash:{3}, ddSgyoed:{4}, tmSgyoed:{5}, kbWashMoto:{6}", cdRtt, cdCstmr, cdVcl, noWash, ddSgyoed, tmSgyoed, kbWashMoto));

            if (cdRtt == 0)
            {
                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", "UpdateCarWashReservInfo", watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdRtt]");
            }

            int ret = 0;

            // 来店通知情報を取得
            NotifyVisitModel notifyData = this.ServiceContext.ReceptionService.GetRaitenTuti(cdRtt);
            
            if (notifyData.CdUkest == L2Constant.TVWL225TConst.CD_UKEST.Untreated
                || notifyData.CdUkest == L2Constant.TVWL225TConst.CD_UKEST.Welcome
                || notifyData.CdUkest == L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete)
            {
                // 取得した顧客ID、取得した車両IDで洗車情報を更新
                ret = this.DbContext.ReceptionRepository.UpdateCarWashReservInfo(0, notifyData.CdCstmr, notifyData.CdVcl, noWash, ddSgyoed, tmSgyoed, kbWashMoto, notifyData.CdKaisya, notifyData.CdTenpo);
            }
            else
            {
                // 通知IDで洗車情報を更新
                ret = this.DbContext.ReceptionRepository.UpdateCarWashReservInfo(cdRtt, 0, 0, noWash, ddSgyoed, tmSgyoed, kbWashMoto);
            }

            Log.Info(string.Format("UpdateCarWashReservInfo End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return ret;
        }

        /// <summary>
        /// 戻り先の受付ｽﾃｰﾀｽを取得する
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns>戻り先の受付ｽﾃｰﾀｽ</returns>
        public string GetUndoUketukeStatus(decimal raitenTutiId)
        {
            NotifyVisitModel dto = this.GetRaitenTuti(raitenTutiId);

            // 「お出迎えスタッフコード」「受付時来店目的コード」が共に設定されている場合、受付ｽﾃｰﾀｽ「20：ウォッチ受付済」を返却
            if (!string.IsNullOrWhiteSpace(dto.CdWelst) && !string.IsNullOrWhiteSpace(dto.CdUmokuteki))
            {
                return L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete;
            }

            //「お出迎えスタッフコード」のみ設定されている場合、受付ｽﾃｰﾀｽ「10：お出迎え中」を返却
            if (!string.IsNullOrWhiteSpace(dto.CdWelst) && string.IsNullOrWhiteSpace(dto.CdUmokuteki))
            {
                return L2Constant.TVWL225TConst.CD_UKEST.Welcome;
            }

            //「受付時来店目的コード」のみ設定されている場合、受付ｽﾃｰﾀｽ「00：未処理」を返却
            if (string.IsNullOrWhiteSpace(dto.CdWelst) && !string.IsNullOrWhiteSpace(dto.CdUmokuteki))
            {
                return L2Constant.TVWL225TConst.CD_UKEST.Untreated;
            }

            return L2Constant.TVWL225TConst.CD_UKEST.Untreated;
        }

        /// <summary>
        /// 洗車予約の取得処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="KbWashMoto">洗車予約取得元区分</param>
        /// <returns>洗車待ち時間情報</returns>
        /// <exception cref="ArgumentException">引数必須入力エラー時に送出</exception>
        public WashWaitInfo GetCarWashReservation(string cdKaisya, string cdTenpo, decimal raitenTutiId, string KbWashMoto)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("GetCarWashReservation Begin. cdKaisya:{0}, cdTenpo:{1}, raitenTutiId:{2}, KbWashMoto:{3}", cdKaisya, cdTenpo, raitenTutiId, KbWashMoto));

            // 引数チェック
            if (string.IsNullOrWhiteSpace(cdKaisya))
            {
                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdKaisya]");
            }
            if (string.IsNullOrWhiteSpace(cdTenpo))
            {
                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdTenpo]");
            }
            if (raitenTutiId == 0)
            {
                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [raitenTutiId]");
            }

            // 来店通知テーブルを取得
            NotifyVisitModel raitenTutiDto = this.GetRaitenTuti(raitenTutiId);

            WashWaitInfo washWaitInfo = null;

            // 洗車予約が取得済みか判断
            if (raitenTutiDto.NoWash != null  && raitenTutiDto.NoWash != 0)
            {
                // 洗車予約取得済みの場合、来店通知テーブルに保持している作業完了日時を返却する
                string workEnd = raitenTutiDto.DdSgyoed + raitenTutiDto.TmSgyoed;
                DateTime dtWorkEnd;
                DateTime.TryParseExact(workEnd, "yyyyMMddHHmm", null, System.Globalization.DateTimeStyles.None, out dtWorkEnd);

                washWaitInfo = new WashWaitInfo()
                {
                    WashNo = (int)raitenTutiDto.NoWash,
                    WashEndTime = dtWorkEnd
                };

                Log.Trace(string.Format("GetCarWashReservation End. elapsed:{0:s\'.\'ffff}", watch.Elapsed));
                return washWaitInfo;
            }

            // 同一顧客車両の来店通知情報を取得
            var douituRttList = this.GetRaitenTutiInfoToSameCustVcl(raitenTutiDto.CdCstmr, raitenTutiDto.CdVcl, raitenTutiDto.CdKaisya, raitenTutiDto.CdTenpo);

            foreach (var item in douituRttList.Where(p => p.CdRtt != raitenTutiDto.CdRtt))
            {
                if (item.NoWash == null || item.NoWash == 0) continue;

                // 対象の来店通知情報以外の同一顧客車両の来店通知で既に洗車予約が取得されている場合
                string workEnd = item.DdSgyoed + item.TmSgyoed;
                DateTime dtWorkEnd;
                DateTime.TryParseExact(workEnd, "yyyyMMddHHmm", null, System.Globalization.DateTimeStyles.None,
                    out dtWorkEnd);
                washWaitInfo = new WashWaitInfo()
                {
                    WashNo = (int) item.NoWash,
                    WashEndTime = dtWorkEnd
                };
            }

            if (washWaitInfo == null)
            {
                // 洗車区分判定
                SenshaKbModel sModel = this.ServiceContext.PurposeService.CheckKbSensha(cdKaisya, cdTenpo, raitenTutiDto.CdRtt);
                if (sModel.Result)
                {
                    bool isSmbYoyaku = this.DbContext.PurposeRepository.IsSmbReservation(raitenTutiDto.CdRtt);
                    if (isSmbYoyaku)
                    {
                        // 引渡予定日時を取得する。
                        DataTable hikiwatashiDateTable = this.DbContext.ReceptionRepository.GetHikiwatashiYoteiDate(raitenTutiDto.CdRtt);
                        washWaitInfo = new WashWaitInfo();
                        
                        if (hikiwatashiDateTable.Rows.Count > 0)
                        {
                            // 洗車待ち時間.洗車終了予定時間 = 来店予定リストDB.引渡年月日
                            DateTime mDate;
                            DateTime mTime;
                            DateTime.TryParseExact(hikiwatashiDateTable.Rows[0]["DD_HKYOTEI"].ToString(), "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out mDate);
                            DateTime.TryParseExact(hikiwatashiDateTable.Rows[0]["TM_HKYOTEI"].ToString(), "HHmm", null, System.Globalization.DateTimeStyles.None, out mTime);

                            DateTime WashCompTime = new DateTime(mDate.Year, mDate.Month, mDate.Day, mTime.Hour, mTime.Minute, mTime.Second);

                            washWaitInfo.WashEndTime = WashCompTime;
                        }
                        return washWaitInfo;
                    }
                    else
                    {
                        // 洗車予約が未取得の場合洗車予約を作成する
                        washWaitInfo = this.ServiceContext.VehicleWash.SetFreeReservWash(cdKaisya, cdTenpo, raitenTutiId, raitenTutiDto.CdVcl);
                    }
                }
                
            }

            // 取得した値で来店通知テーブルの洗車予約情報を更新
            this.DbContext.ReceptionRepository.UpdateCarWashReservInfo(raitenTutiDto.CdRtt, raitenTutiDto.CdCstmr, raitenTutiDto.CdVcl, washWaitInfo.WashNo.ToString(), washWaitInfo.WashEndTime.ToString("yyyyMMdd"), washWaitInfo.WashEndTime.ToString("HHmm"), KbWashMoto, raitenTutiDto.CdKaisya, raitenTutiDto.CdTenpo);

            Log.Trace(string.Format("GetCarWashReservation End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            // 作業完了日時を返却する
            return washWaitInfo;
        }

        /// <summary>
        /// 洗車予約のキャンセル処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="KbWashMoto">洗車予約取得元区分</param>
        /// <param name="isForced">強制キャンセル</param>
        /// <returns>処理結果</returns>
        public int CarWashReservationCancel(string cdKaisya, string cdTenpo, decimal raitenTutiId, string KbWashMoto, bool isForced = false)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("CarWashReservationCancel Begin. cdKaisya:{0}, cdTenpo:{1}, raitenTutiId:{2}, KbWashMoto:{3}", cdKaisya, cdTenpo, raitenTutiId, KbWashMoto));

            int ret = 0;

            // 来店通知テーブルを取得
            NotifyVisitModel raitenTutiDto = this.GetRaitenTuti(raitenTutiId);

            // 予約取得元が指定されている場合
            if (!string.IsNullOrWhiteSpace(KbWashMoto))
            {
                if (L2Constant.TVWL225TConst.KB_WASHMOTO.AppleWatch.Equals(KbWashMoto))
                {
                    if (KbWashMoto != raitenTutiDto.KbWashMoto)
                    {
                        // 指定値とDB値が一致しない場合はキャンセル処理は行わない。
                        Log.Trace(string.Format("CarWashReservationCancel End. elapsed:{0} source does not match", watch.Elapsed.ToString("s'.'ffff")));
                        return ret;
                    }
                }
            }

            // SMB予約の洗車の場合、NoWashは未設定
            // returnするため、洗車区分の判定も不要
            // 洗車予約が取得済みか判断
            if (raitenTutiDto.NoWash == null || raitenTutiDto.NoWash == 0)
            {
                // 洗車予約未取得場合はキャンセル処理は行わない。
                Log.Trace(string.Format("CarWashReservationCancel End. elapsed:{0} No Reservation", watch.Elapsed.ToString("s'.'ffff")));
                return ret;
            }

            // 同一顧客車両の来店通知情報を取得
            var douituRttList = this.GetRaitenTutiInfoToSameCustVcl(raitenTutiDto.CdCstmr, raitenTutiDto.CdVcl, raitenTutiDto.CdKaisya, raitenTutiDto.CdTenpo);

            // 洗車予約の強制キャンセル 又は 削除対象の来店通知情報以外に同一顧客車両の来店通知情報が存在しない場合
            if (isForced || douituRttList.Count() == 1)
            {
                // 洗車予約のキャンセルを行う
                this.ServiceContext.VehicleWash.SetReservWashCancelRaiten(cdKaisya, cdTenpo, raitenTutiDto.CdVcl, raitenTutiDto.DdSgyoed, (int)raitenTutiDto.NoWash);

                // 同一顧客車両の来店通知テーブルの洗車予約情報をクリアする
                this.DbContext.ReceptionRepository.UpdateCarWashReservInfo(raitenTutiDto.CdRtt, raitenTutiDto.CdCstmr, raitenTutiDto.CdVcl, string.Empty, string.Empty, string.Empty, string.Empty, raitenTutiDto.CdKaisya, raitenTutiDto.CdTenpo);
            }
            
            // 対象の来店通知テーブルの洗車予約情報をクリアする
            ret = this.DbContext.ReceptionRepository.UpdateCarWashReservInfo(raitenTutiDto.CdRtt, 0, 0, string.Empty, string.Empty, string.Empty, string.Empty);
            
            Log.Trace(string.Format("CarWashReservationCancel End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
        }

        /// <summary>
        /// 来店通知情報削除・非通知時の受付情報のクリア処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns></returns>
        public int VisitChipDelOrHttClearReceptionInfo(string cdKaisya, string cdTenpo, decimal raitenTutiId)
        {
            Log.Trace(string.Format("ClearReceptionInfo Begin. cdKaisya:{0}, cdTenpo:{1}, raitenTutiId:{2}", cdKaisya, cdTenpo, raitenTutiId));
            
            int ret = 0;
            var watch = Stopwatch.StartNew();

            // 来店通知テーブルを取得
            NotifyVisitModel raitenTutiDto = this.GetRaitenTuti(raitenTutiId);

            if (raitenTutiDto.NoWash == null || raitenTutiDto.NoWash == 0)
            {
                // 洗車予約未取得場合はキャンセル処理は行わない。
                Log.Trace(string.Format("ClearReceptionInfo End. elapsed:{0} No Reservation", watch.Elapsed.ToString("s'.'ffff")));
                return ret;
            }

            // 「待ち預り区分」「戻り予定日時」「戻り予定時間」をクリアする
            ret = this.DbContext.ReceptionRepository.ClearReceptionInfo(raitenTutiId);

            Log.Trace(string.Format("ClearReceptionInfo End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
        }

        /// <summary>
        /// 受付情報変更時の洗車予約確定処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns></returns>
        public int CarWashReservComplete(string cdKaisya, string cdTenpo, decimal raitenTutiId)
        {
            Log.Trace(string.Format("CarWashReservComplete Begin. cdKaisya:{0}, cdTenpo:{1}, raitenTutiId:{2}", cdKaisya, cdTenpo, raitenTutiId));

            int ret = 0;
            var watch = Stopwatch.StartNew();

            // 来店通知テーブルを取得
            NotifyVisitModel raitenTutiDto = this.GetRaitenTuti(raitenTutiId);
            
            // 予約有無
            if (L2Constant.TVWL225TConst.FG_YOTEI.On.Equals(raitenTutiDto.FgYotei))
            {
                // 予約有りの場合、洗車予約情報を取得する
                Log.Trace(
                    string.Format("CarWashReservComplete CallFunc[VehicleWash.GetWashPlanInfo] Param(cdKaisya:{0}, cdTenpo:{1}, cdVcl:{2}, cdYoyaku:{3}, rttId:{4})"
                    , raitenTutiDto.CdKaisya, raitenTutiDto.CdTenpo, raitenTutiDto.CdVcl, raitenTutiDto.CdYoyaku, raitenTutiDto.CdRtt));
                
                List<WashPlanInfo> washPlanList = 
                    this.ServiceContext.VehicleWash.GetWashPlanInfo(raitenTutiDto.CdKaisya, raitenTutiDto.CdTenpo,
                    raitenTutiDto.CdVcl, raitenTutiDto.CdYoyaku, raitenTutiDto.CdRtt);

                // 洗車枠が存在しない 又は 複数取得される場合は何もしない
                if (washPlanList == null || washPlanList.Count == 0 || washPlanList.Count > 1 )
                {
                    Log.Trace(string.Format("CarWashReservComplete End. elapsed:{0:s\'.\'ffff}", watch.Elapsed));
                    return ret;
                }

                // SMB予約により取得された洗車枠の場合は何もしない
                if (washPlanList[0].kbLink == "01")
                {
                    Log.Trace(string.Format("CarWashReservComplete End. elapsed:{0:s\'.\'ffff}", watch.Elapsed));
                    return ret;
                }
            }

            if (string.IsNullOrWhiteSpace(raitenTutiDto.CdUmokuteki))
            {
                Log.Trace(string.Format("CarWashReservComplete End. elapsed:{0:s\'.\'ffff}", watch.Elapsed));
                return ret;
            }

            // 来店目的区分を取得
            DataTable dt = this.DbContext.ReceptionRepository.GetKbRaitenMokuteki(cdKaisya, cdTenpo, raitenTutiDto.CdUmokuteki);

            if (dt.Rows.Count == 0)
            {
                Log.Trace(string.Format("CarWashReservComplete End. elapsed:{0:s\'.\'ffff}", watch.Elapsed));
                return ret;
            }

            string kbMokuteki = dt.Rows[0]["KB_MOKUTEKI"].ToString();
            if (!L2Constant.TVWL221MConst.KB_MOKUTEKI.CarWash.Equals(kbMokuteki) && 
                !L2Constant.TVWL221MConst.KB_MOKUTEKI.Service.Equals(kbMokuteki))
            {
                // 来店目的が洗車/サービス以外の場合
                // 無料洗車をキャンセルする
                this.CarWashReservationCancel(cdKaisya, cdTenpo, raitenTutiId, string.Empty, true);
            }
            else
            {
                // 来店目的が洗車/サービスの場合
                // 外出/休憩外出かつ戻り予定日、戻り予定時間が共に設定されている場合
                if (!string.IsNullOrWhiteSpace(raitenTutiDto.DdUmodori) &&
                    !string.IsNullOrWhiteSpace(raitenTutiDto.TmUmodori) &&
                    (L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut.Equals(raitenTutiDto.KbUmatigaisyutu) ||
                    L2Constant.TVWL225TConst.FG_KYUKEIGAISYUTU.RestGoOut.Equals(raitenTutiDto.FgKyukeigaisyutu)))
                {
                    // 洗車区分判定
                    SenshaKbModel sModel = this.ServiceContext.PurposeService.CheckKbSensha(cdKaisya, cdTenpo, raitenTutiDto.CdRtt);
                    if (sModel.Result)
                    {
                        // 洗車枠の取り直しを実施
                        DateTime mDate;
                        DateTime mTime;
                        DateTime.TryParseExact(raitenTutiDto.DdUmodori, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out mDate);
                        DateTime.TryParseExact(raitenTutiDto.TmUmodori, "HHmm", null, System.Globalization.DateTimeStyles.None, out mTime);

                        DateTime WashCompTime = new DateTime(mDate.Year, mDate.Month, mDate.Day, mTime.Hour, mTime.Minute, mTime.Second);
                        WashWaitInfo washWaitInfo = this.ServiceContext.VehicleWash.SetReservWashKeep(cdKaisya, cdTenpo, "2", raitenTutiDto.CdVcl, null, raitenTutiDto.CdRtt, WashCompTime);

                        // 取得した値で来店通知テーブルの洗車予約情報を更新
                        this.DbContext.ReceptionRepository.UpdateCarWashReservInfo(raitenTutiDto.CdRtt, 0, 0, washWaitInfo.WashNo.ToString(), washWaitInfo.WashEndTime.ToString("yyyyMMdd"), washWaitInfo.WashEndTime.ToString("HHmm"), L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard);
                    }
                }
            }

            Log.Trace(string.Format("CarWashReservComplete End. elapsed:{0:s\'.\'ffff}", watch.Elapsed));
            return ret;
        }

        /// <summary>
        /// 来店通知情報を取得する(TVWL225V)
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        public NotifyVisitModel GetRaitenTuti(decimal cdRtt)
        {
            var raitenData = new NotifyVisitModel();
            var dtRaitenTuti = DbContext.ReceptionRepository.GetRaitenTutiData(cdRtt);
            if (dtRaitenTuti.Rows.Count == 0)
            {
                return raitenData;
            }

            CommonUtil.SetDTOValueFromDataTable(raitenData, dtRaitenTuti);
            return raitenData;
        }

        /// <summary>
        /// 来店通知情報を取得する(TVWL225T)
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        public NotifyVisitModel GetRaitenTutiOrg(decimal cdRtt)
        {
            var raitenData = new NotifyVisitModel();
            var dtRaitenTuti = DbContext.ReceptionRepository.GetRaitenTutiDataOrg(cdRtt);
            if (dtRaitenTuti.Rows.Count == 0)
            {
                return raitenData;
            }

            CommonUtil.SetDTOValueFromDataTable(raitenData, dtRaitenTuti);
            return raitenData;
        }


        /// <summary>
        /// 同一顧客車両の来店通知情報を取得する
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>来店通知情報</returns>
        public List<NotifyVisitModel> GetRaitenTutiInfoToSameCustVcl(decimal cdCstmr, decimal cdVcl, string cdKaisya, string cdTenpo)
        {
            var raitenDataList = new List<NotifyVisitModel>();
            // 来店通知情報の取得
            var dtRaitenTuti = DbContext.ReceptionRepository.GetRaitenTutiData(cdCstmr, cdVcl, cdKaisya, cdTenpo);
            if (dtRaitenTuti.Rows.Count == 0)
            {
                return raitenDataList;
            }

            CommonUtil.SetDTOListValueFromDataTable(raitenDataList, dtRaitenTuti);
            return raitenDataList;
        }

        /// <summary>
        /// 受付ｽﾃｰﾀｽを更新する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdUkest">受付ステータス</param>
        /// <returns>戻り先の受付ｽﾃｰﾀｽ</returns>
        public int UpdateUketukeStatus(decimal cdRtt, string cdUkest)
        {
            return DbContext.ReceptionRepository.UpdateUketukeStatus(cdRtt, cdUkest);
        }

        /// <summary>
        /// 来店通知チップの復活時の無料洗車予約情報の復元処理
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        public void CarWashReservReviveRttChip(decimal cdRtt)
        {
            // 復活対象の来店通知テーブルを取得
            var raitenTutiDto = this.GetRaitenTuti(cdRtt);

            // 同一顧客車両の来店通知情報を取得
            var douituRttList = this.GetRaitenTutiInfoToSameCustVcl(raitenTutiDto.CdCstmr, raitenTutiDto.CdVcl, raitenTutiDto.CdKaisya, raitenTutiDto.CdTenpo);

            // 復活対象の来店通知情報以外で同一顧客車両の来店通知情報が存在する場合
            if (douituRttList.Count(p => p.CdRtt != raitenTutiDto.CdRtt) < 1)
            {
                return;
            }

            var rttData = douituRttList.FirstOrDefault(p => p.CdRtt != raitenTutiDto.CdRtt);

            if (rttData == null)
            {
                return;
            }

            // 洗車予約情報の有無
            if (rttData.NoWash == null || rttData.NoWash == 0)
            {
                return;
            }

            // 洗車予約情報を引き継ぐ
            this.DbContext.ReceptionRepository.UpdateCarWashReservInfo(raitenTutiDto.CdRtt, 0, 0, rttData.NoWash.ToString(), rttData.DdSgyoed, rttData.TmSgyoed, rttData.KbWashMoto);

            // 来店目的情報を引き継ぐ
            this.ReceptionTemporarilyRegister(rttData.CdKaisya, rttData.CdTenpo, cdRtt, rttData.CdUmokuteki, rttData.MjUmokuteki, rttData.KbUmatigaisyutu, rttData.DdUmodori, rttData.TmUmodori, rttData.FgKyukeigaisyutu);
        }

        /// <summary>
        /// 顧客確定処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="FgRuijiyoyaku">類似予約有無フラグ</param>
        /// <param name="YoyakuCd">来店チップ上で選択された顧客情報に紐づく予約ID</param>
        /// <returns>
        /// 正常終了："0"
        /// </returns>
        public string KokyakuKakunin(string kaisyaCd, string tenpoCd, decimal raitenTutiId, string FgRuijiyoyaku, string YoyakuCd)
        {
            if (FgRuijiyoyaku == L2Constant.TVWL225TConst.FG_RUIJIYOYAKU.Have)
            {
                //予約情報の取得
                var yoyaku = this.DbContext.ReceptionRepository.GetYoyakuData(YoyakuCd);

                //車両情報の取得
                var syaryo = this.DbContext.ReceptionRepository.GetSyaryoData(raitenTutiId);

                //車両情報の更新
                var ret = this.DbContext.ReceptionRepository.UpdateSyaryoData(new TVWL011TDTO()
                {
                    CdNorikusi = syaryo.CdNorikusi,
                    KjRikusim = syaryo.KjRikusim,
                    KbNosyasyu = syaryo.KbNosyasyu,
                    CdNogyotai = syaryo.CdNogyotai,
                    CdNogyotaid = syaryo.CdNogyotaid,
                    NoNoseiri = syaryo.NoNoseiri,
                    MjSyamei = syaryo.MjSyamei,
                    MjColor = syaryo.MjColor,
                    DdSyotoro = syaryo.DdSyotoro,
                    CdHankaisy = syaryo.CdHankaisy,
                    CdHantenpo = syaryo.CdHantenpo,
                    MjFramekat = syaryo.MjFramekat,
                    NoFrame = syaryo.NoFrame
                }, yoyaku.CdVcl, yoyaku.CdCstmr);

                //来店通知の更新
                ret = this.DbContext.ReceptionRepository.UpdateRaitenTuti(raitenTutiId, yoyaku.CdVcl, yoyaku.CdCstmr);
            }
            return ResultCode.Success;
        }

        /// <summary>
        /// 対象の来店通知データを取得し該当レコードをロックする
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        /// <exception cref="ApplicationException">DBロックに失敗した場合に送出する</exception>
        public NotifyVisitModel LockNotifyVisitInfo(decimal cdRtt)
        {
            var raitenData = new NotifyVisitModel();
            DataTable dtRaitenTuti = DbContext.ReceptionRepository.LockNotifyVisitInfo(cdRtt);
            if (dtRaitenTuti.Rows.Count == 0)
            {
                return raitenData;
            }

            CommonUtil.SetDTOValueFromDataTable(raitenData, dtRaitenTuti);
            return raitenData;
        }

        /// <create>NTPS</create>
        /// <summary>
        /// 受付完了しているか確認する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public string IsReceptionAcceptComp(decimal rttId)
        {
            // 来店通知テーブル(TVWL225T)の情報を取得する
            TVWL225TDTO dto = this.DbContext.ReceptionRepository.GetRaitenTutiReal(rttId);

            // 受付済 or 退店済
            if ((dto.CdUkest == L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete) ||
                (dto.CdUkest == L2Constant.TVWL225TConst.CD_UKEST.Leaving))
                // 受付完了済
                return ResultCode.Success;
            else 
                // 受付未完了
                return ResultCode.ReceptionCompError;
        }

        /// <summary>
        /// お出迎え中排他制御チェック
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>True:OK/False:NG</returns>
        public bool CheckWelcomeExclusiveControl(decimal cdRtt)
        {
            NotifyVisitModel model = GetRaitenTuti(cdRtt);

            return CheckWelcomeExclusiveControl(model);
        }

        /// <summary>
        /// お出迎え中排他制御チェック
        /// </summary>
        /// <param name="model">来店通知Model</param>
        /// <returns>True:OK/False:NG</returns>
        public bool CheckWelcomeExclusiveControl(NotifyVisitModel model)
        {
            bool result = true;

            // 出迎え中の場合、NG
            if (L2Constant.TVWL225TConst.CD_UKEST.Welcome.Equals(model.CdUkest))
            {
                result = false;
            }

            return result;
        }
        #endregion
    }
}
