using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 来店目的情報操作サービス
    /// </summary>
    public class VisitPurposeInfoService : BaseService<L0ServiceContext, L0DbAccessContext>, IVisitPurposeInfoService
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public VisitPurposeInfoService(L0ServiceContext serviceContext)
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
            /// 排他エラー
            /// </summary>
            /// <remarks>洗車を実施する目的を登録する際に、既に洗車を実施する目的が登録されている場合のエラー</remarks>
            public static readonly string CarWashExclusiveError = "7001";
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 来店目的情報を取得する
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>来店目的情報</returns>
        public VisitPurposeModel GetVisitPurposeData(decimal cdYoyaku)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("{0} Begin. Param:([cdYoyaku:{1}])", MethodBase.GetCurrentMethod().Name, cdYoyaku));

            // 引数チェック
            if (cdYoyaku == 0)
            {
                Log.Error(string.Format("{0} End. Invalid value of argument [cdYoyaku]. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdYoyaku]");
            }

            DataTable dt = DbContext.VisitPurposeInfo.GetVisitPurposeData(cdYoyaku);

            VisitPurposeModel model = new VisitPurposeModel();
            if (dt == null || dt.Rows.Count == 0)
            {
                Log.Trace(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                return model;
            }

            CommonUtil.SetDTOValueFromDataTable(model, dt);
            Log.Trace(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return model;
        }

        /// <summary>
        /// 来店目的情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店年月日(YYYYMMDD)形式</param>
        /// <returns>来店目的情報</returns>
        public List<VisitPurposeModel> GetVisitPurposeData(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("{0} Begin. Param:([cdKaisya:{1}], [cdTenpo:{2}], [cdVcl:{3}], [cdCstmr:{4}], [dtRaiten:{5}])",
                MethodBase.GetCurrentMethod().Name, cdKaisya, cdTenpo, cdVcl, cdCstmr, dtRaiten));

            // 引数チェック
            if (string.IsNullOrWhiteSpace(cdKaisya))
            {
                Log.Error(string.Format("{0} End. Invalid value of argument [cdKaisya]. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdKaisya]");
            }
            if (string.IsNullOrWhiteSpace(cdTenpo))
            {
                Log.Error(string.Format("{0} End. Invalid value of argument [cdTenpo]. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdTenpo]");
            }
            if (cdVcl == 0)
            {
                Log.Error(string.Format("{0} End. Invalid value of argument [cdVcl]. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdVcl]");
            }
            if (cdCstmr == 0)
            {
                Log.Error(string.Format("{0} End. Invalid value of argument [cdCstmr]. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdCstmr]");
            }
            if (string.IsNullOrWhiteSpace(dtRaiten))
            {
                Log.Error(string.Format("{0} End. Invalid value of argument [dtRaiten]. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [dtRaiten]");
            }

            DataTable dt = DbContext.VisitPurposeInfo.GetVisitPurposeData(cdKaisya, cdTenpo, cdVcl, cdCstmr, dtRaiten);

            List<VisitPurposeModel> model = new List<VisitPurposeModel>();
            if (dt == null || dt.Rows.Count == 0)
            {
                Log.Trace(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                return model;
            }

            CommonUtil.SetDTOListValueFromDataTable(model, dt);
            Log.Trace(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return model;
        }

        /// <summary>
        /// 来店通知情報から洗車情報の作成/更新を実施する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        public int UpdateCarWashInfo(decimal cdRtt)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("{0} Begin. Param:([cdRtt:{1}])", MethodBase.GetCurrentMethod().Name, cdRtt));

            // 引数チェック
            if (cdRtt == 0)
            {
                Log.Error(string.Format("{0} End. Invalid value of argument [cdRtt]. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdRtt]");
            }

            // 来店通知情報を取得する
            var visitData = ServiceContext.ReceptionService.GetRaitenTuti(cdRtt);
            if (visitData == null || visitData.CdRtt == 0)
            {
                Log.Error(string.Format("{0} End. TVWL240V does not exist. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("TVWL240V does not exist");
            }

            // 無料洗車枠が取得されている場合
            if (visitData.NoWash != null && visitData.NoWash != 0)
            {
                int result = 0;
                // 来店通知に紐づく来店目的が洗車のデータを取得
                var purposeList = GetVisitPurposeData(visitData.CdKaisya, visitData.CdTenpo, visitData.CdVcl, visitData.CdCstmr, visitData.DtKenti.ToString("yyyyMMdd"));
                var carWashData = purposeList.Where(p => p.CdMokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash);
                var visitPurposeModels = carWashData as IList<VisitPurposeModel> ?? carWashData.ToList();
                if (visitPurposeModels.Any())
                {
                    // 来店目的[洗車]が存在する場合は、更新する
                    result = DbContext.VisitPurposeInfo.UpdateVisitPurposeCarWash(visitPurposeModels[0].CdYoyaku, visitData.NoWash.ToString(), visitData.DdSgyoed, visitData.TmSgyoed);
                }
                else
                {
                    // 来店目的[洗車]が存在しない場合は、作成する
                    result = DbContext.VisitPurposeInfo.CreateVisitPurposeCarWash(cdRtt);
                }

                if (result != 0)
                {
                    Log.Error(string.Format("{0} End. TVWL106T DB Update Error. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                    throw new ApplicationException("TVWL106T DB Update Error");
                }
            }

            Log.Trace(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return 0;
        }

        /// <summary>
        /// 来店通知と紐づける予約情報を取得
        /// </summary>
        /// <param name="origNotifyVisitModel"></param>
        /// <returns></returns>
        public List<VisitPurposeModel> GetOrigReservation(NotifyVisitModel origNotifyVisitModel)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("{0} Begin. Param:([cdRtt:{1}])", MethodBase.GetCurrentMethod().Name, origNotifyVisitModel.CdRtt));

            // 引数チェック
            if (origNotifyVisitModel == null)
            {
                Log.Error(string.Format("{0} End. Invalid value of argument [origNotifyVisitModel]. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [origNotifyVisitModel]");
            }

            List<VisitPurposeModel> reservation = new List<VisitPurposeModel>();
            DataTable dt = new DataTable();
            dt = DbContext.NotifyVisitRepository.GetOrigReservation(origNotifyVisitModel.CdYoyaku);
            CommonUtil.SetDTOListValueFromDataTable(reservation, dt);

            if (reservation == null)
            {
                return null;
            }

            Log.Trace(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return reservation;
        }


        /// <summary>
        /// 来店通知と紐づく予約の複製先予約を取得
        /// </summary>
        /// <param name="origNotifyVisitModel"></param>
        /// <returns></returns>
        public List<VisitPurposeModel> GetCopyReservation(NotifyVisitModel origNotifyVisitModel)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("{0} Begin. Param:([cdRtt:{1}])", MethodBase.GetCurrentMethod().Name, origNotifyVisitModel.CdRtt));

            // 引数チェック
            if (origNotifyVisitModel == null)
            {
                Log.Error(string.Format("{0} End. Invalid value of argument [origNotifyVisitModel]. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [origNotifyVisitModel]");
            }

            List<VisitPurposeModel> reservation = new List<VisitPurposeModel>();
            DataTable dt = new DataTable();
            dt = DbContext.NotifyVisitRepository.GetCopyReservation(origNotifyVisitModel.CdYoyaku);
            CommonUtil.SetDTOListValueFromDataTable(reservation, dt);

            if(reservation == null)
            {
                return null;
            }

            Log.Trace(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return reservation;
        }


        /// <summary>
        /// 来店目的ワークを来店予定リストにマージし、来店目的ワークの削除を行う
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店日</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>処理結果</returns>
        /// <remarks>本メソッドは受付完了前のみ使用可能です。受付完了後に実施すると、対象予約が直近ではなく、予約当日の別時刻の予約（次の予約）になりデータに矛盾が生じます。</remarks>
        public int ReflectVistPurposeInReservation(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten, decimal cdRtt, decimal cdYoyaku)
        {
            // おもてなし-953 sh.ka 2019/11/12 START
            // 来店目的ワークから、来店予定リストにマージ（削除以外）
            VisitPurposeInfoRepositoryResultDTO ret = DbContext.VisitPurposeInfo.MergeVisitPurpose(cdKaisya, cdTenpo, cdVcl, cdCstmr, dtRaiten, cdRtt);
            if (ret.ResultCode != 0) 
            {
                return ret.ResultCode;
            }
            // おもてなし-953 sh.ka 2019/11/12 END

            // 来店目的ワークから、来店予定リストにマージ（削除）
            DbContext.VisitPurposeInfo.UpdateVisitPurposeDelete(cdKaisya, cdTenpo, cdVcl, cdCstmr, dtRaiten, cdRtt);

            // 予約予定リスト。洗車来店、洗車マージ処理
            MergeCarWashAndCarWashVisit(cdRtt);

            // ワークテーブルの削除
            DbContext.VisitPurposeInfo.DeleteVisitPurpose(cdKaisya, cdTenpo, cdVcl, cdCstmr);

            // 申し送りリストの更新
            if (cdYoyaku > 0)
            {
                // 会社コード、店舗コード、車両ID、顧客ID、予約年月日、予約時間を取得
                DataTable dt = DbContext.VisitPurposeInfo.GetReservation(cdYoyaku);

                // 新代表予約ID取得
                var representYoyakuId = ServiceContext.ReservationService.GetRepresentYoyakuId(dt.Rows[0].Field<string>("CD_KAISYA")
                    , dt.Rows[0].Field<string>("CD_TENPO")
                    , dt.Rows[0].Field<decimal>("CD_VCL")
                    , dt.Rows[0].Field<decimal>("CD_CSTMR")
                    , dt.Rows[0].Field<string>("DT_YOYAKU")
                    , dt.Rows[0].Field<string>("TM_YOTEI"));

                // 更新前予約IDと更新後予約IDが異なる場合
                if(cdYoyaku != representYoyakuId){
                    // 予約IDの更新
                    ServiceContext.TransferOfService.UpdateCdYoyaku(cdYoyaku, representYoyakuId);
                }
            }

            return 0;
        }

        /// <summary>
        /// 来店通知IDが設定された予約予定リストの中に、洗車と洗車来店があれば、洗車来店に洗車をマージする
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>処理件数</returns>
        private int MergeCarWashAndCarWashVisit(decimal cdRtt)
        {

            // 予約予定リスト。洗車来店、洗車マージ処理

            // 洗車来店、洗車のデータを取得
            DataTable dt = DbContext.VisitPurposeInfo.GetCarWashAndCarWashVisit(cdRtt);

            // 対象となる洗車来店と洗車がなければ抜ける
            if (dt.Rows.Count != 2)
            {
                return 0;
            }

            // 洗車来店に洗車のデータをマージ
            decimal carWashVisitCdYoyaku = 0;
            decimal carWashCdYoyaku = 0;
            foreach (DataRow dr in dt.Rows)
            {
                if (L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash.Equals(dr["CD_MOKUTEKI"].ToString()))
                {
                    carWashCdYoyaku = decimal.Parse(dr["CD_YOYAKU"].ToString());
                }
                else if (L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashVisit.Equals(dr["CD_MOKUTEKI"].ToString()))
                {
                    carWashVisitCdYoyaku = decimal.Parse(dr["CD_YOYAKU"].ToString());
                }
            }

            if (carWashCdYoyaku == 0 || carWashCdYoyaku == 0)
            {
                return 0;
            }
            DbContext.VisitPurposeInfo.UpdateCarWashVisitFromCarWash(carWashVisitCdYoyaku, carWashCdYoyaku);

            // 洗車データ削除
            this.ServiceContext.PurposeService.DeleteReservation(carWashCdYoyaku);

            return 1;
        }

        /// <summary>
        /// 洗車来店から洗車へ
        /// </summary>
        /// <param name="CdYoyaku">予約ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>処理結果</returns>
        public int ChangePurposeCarWashVisit(decimal CdYoyaku, decimal cdRtt)
        {
            var ret = 0;

            if (CdYoyaku != 0)
            {
                //洗車来店予約がある場合、予定リストから来店目的情報ワークへコピー
                ret = DbContext.VisitPurposeInfo.CopyBookToVisitPurposeData(CdYoyaku);
            }
            else
            {
                // 予約がない場合、洗車情報の登録のみ実施
                ret = 1;
            }

            if (ret > 0)
            {
                //来店目的情報ワークに洗車情報を登録
                TVWL106TDTO dtoN = new TVWL106TDTO();

                dtoN.CdYoyaku = DbContext.CustomerDetails.GetYoyakuId();
                dtoN.CdMokuteki = L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWash;
                dtoN.CdRtt = cdRtt;

                ret = DbContext.VisitPurposeInfo.InsertVisitPurposeForEdit(dtoN);
            }

            return ret;
        }

        /// <summary>
        /// 来店目的の一括登録を実施する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdMokutekiList">登録対象の来店目的コードリスト</param>
        /// <param name="compCdMokutekiList">登録完了した来店目的リスト</param>
        /// <returns></returns>
        public string CreateVisitPurpose(decimal cdRtt, string[] cdMokutekiList, ref List<string> compCdMokutekiList)
        {
            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cdRtt=[{0}], cdMokutekiList=[{1}])"
                , cdRtt
                , cdMokutekiList == null ? "" : string.Join(",", cdMokutekiList));
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            // 引数チェック
            if (cdRtt == 0)
            {
                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdRtt]");
            }
            if (cdMokutekiList == null || cdMokutekiList.Length == 0)
            {
                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdMokutekiList]");
            }

            // 来店通知情報を取得する
            NotifyVisitModel rttDto = this.ServiceContext.ReceptionService.GetRaitenTuti(cdRtt);

            // 来店目的情報を取得する
            DataTable dt107V = DbContext.VisitPurposeInfo.GetVisitPurposeDataFromView(rttDto.CdKaisya, rttDto.CdTenpo, rttDto.CdVcl, rttDto.CdCstmr, rttDto.DtKenti.ToString("yyyyMMdd"));

            var model = new List<VisitPurposeModel>();
            if (dt107V != null && dt107V.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(model, dt107V);
            }

            // 来店目的を作成する
            foreach (string cdMokuteki in cdMokutekiList)
            {
                //既に登録済みの場合は実施しない
                if (model.Any(p => p.CdMokuteki == cdMokuteki))
                {
                    Log.Info(string.Format("{0} Visit purpose {1} has already been registered. ", MethodBase.GetCurrentMethod().Name, cdMokuteki));
                    continue;
                }

                // 洗車を実施する来店目的か否か
                if (L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashRange.Contains(cdMokuteki))
                {
                    if (model.Any(p => L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashRange.Contains(p.CdMokuteki) && cdMokuteki != p.CdMokuteki))
                    {
                        // 自分以外で、洗車を実施する目的が既に登録されている場合
                        // 登録処理を実施せずエラーを返す。
                        Log.Info(string.Format("{0} Similar visiting purpose is registered. ", MethodBase.GetCurrentMethod().Name, cdMokuteki));
                        return ResultCode.CarWashExclusiveError;
                    }
                }

                var porposeDto = new TVWL106TDTO
                {
                    CdYoyaku = DbContext.CustomerDetails.GetYoyakuId(),
                    CdMokuteki = cdMokuteki,
                    CdRtt = cdRtt,
                    CdKaisya = rttDto.CdKaisya,
                    CdTenpo = rttDto.CdTenpo,
                    CdVcl = rttDto.CdVcl,
                    CdCstmr = rttDto.CdCstmr,
                    DtRaiten = rttDto.DtKenti.ToString("yyyyMMdd")
                };

                // 来店目的ワーク登録
                DbContext.VisitPurposeInfo.InsertVisitPurposeForEdit(porposeDto);

                // 登録完了した目的を追加
                compCdMokutekiList.Add(cdMokuteki);
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return ResultCode.Success;
        }


        /// <summary>
        /// 来店目的情報をViewから取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店年月日(YYYYMMDD)形式</param>
        /// <returns>来店目的情報</returns>
        public List<VisitPurposeModel> GetVisitPurposeDataFromView(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("{0} Begin. Param:([cdKaisya:{1}], [cdTenpo:{2}], [cdVcl:{3}], [cdCstmr:{4}], [dtRaiten:{5}])",
                MethodBase.GetCurrentMethod().Name, cdKaisya, cdTenpo, cdVcl, cdCstmr, dtRaiten));

            // 引数チェック
            if (string.IsNullOrWhiteSpace(cdKaisya))
            {
                Log.Error(string.Format("{0} End. Invalid value of argument [cdKaisya]. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdKaisya]");
            }
            if (string.IsNullOrWhiteSpace(cdTenpo))
            {
                Log.Error(string.Format("{0} End. Invalid value of argument [cdTenpo]. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdTenpo]");
            }
            if (cdVcl == 0)
            {
                Log.Error(string.Format("{0} End. Invalid value of argument [cdVcl]. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdVcl]");
            }
            if (cdCstmr == 0)
            {
                Log.Error(string.Format("{0} End. Invalid value of argument [cdCstmr]. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [cdCstmr]");
            }
            if (string.IsNullOrWhiteSpace(dtRaiten))
            {
                Log.Error(string.Format("{0} End. Invalid value of argument [dtRaiten]. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                throw new ArgumentException("Invalid value of argument [dtRaiten]");
            }

            DataTable dt = DbContext.VisitPurposeInfo.GetVisitPurposeDataFromView(cdKaisya, cdTenpo, cdVcl, cdCstmr, dtRaiten);

            List<VisitPurposeModel> model = new List<VisitPurposeModel>();
            if (dt == null || dt.Rows.Count == 0)
            {
                Log.Trace(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                return model;
            }

            CommonUtil.SetDTOListValueFromDataTable(model, dt);
            Log.Trace(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return model;
        }
        #endregion

        #region 非公開関数



        #endregion
    }
}
