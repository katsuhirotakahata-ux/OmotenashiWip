using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleCondition;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{

    public class VehicleConditionService : BaseService<L0ServiceContext, L0DbAccessContext>, IVehicleConditionService
    {

        #region 変数
        #endregion

        #region 定数
        private const string FUNC_ID = "AC9L30507";

        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }

        /// <summary>
        /// エラー時に返す予約情報
        /// </summary>
        private readonly WorkSequence ERROR = new WorkSequence()
        {
            Result = (int)WorkSeqErr.Err
        };

       
        /// <summary>
        /// 作業進捗予実取得エラー
        /// </summary>
        public enum WorkSeqErr
        {
            OK = 0,
            Err = -1
        }
        
        /// <summary>
        /// サービス作業名
        /// </summary>
        public enum WorkNameService
        {
            Raiten = 0,
            MainteStart,
            MainteEnd,
            WashStart,
            WipeStart,
            WashNone,
            WorkComp,
            Hikiwatasi
        }

        ///// <summary>
        ///// 作業名数
        ///// </summary>
        //public enum WorkNameCnt
        //{
        //    Service = 7,
        //    Wash = 5
        //}

        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public VehicleConditionService(L0ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 来店
        /// </summary>
        /// <param name="workSequence"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        private workSequenceInfo GetWorkSequenceRaiten(WorkSequence_DTO workSequence, workSequenceInfo work)
        {
            if ((!string.IsNullOrEmpty(workSequence.DtYoyaku) || !string.IsNullOrWhiteSpace(workSequence.DtYoyaku)) && (!string.IsNullOrEmpty(workSequence.TmYotei) || !string.IsNullOrWhiteSpace(workSequence.TmYotei)))
            {
                work.planTime = DateTime.ParseExact(workSequence.DtYoyaku + workSequence.TmYotei, "yyyyMMddHHmm", null);
            }
            else
            {
                work.planTime = null;
            }
            work.resultTime = workSequence.dtKenti;

            if (workSequence.dtKenti == null)
            {
                work.status = L3Constant.API_CONST.CD_WORKSTATUS.WAIT;
            }
            else if ((workSequence.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE && workSequence.DtMaintStart != null) || (workSequence.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH && workSequence.DtWashStart != null))
            {
                work.status = L3Constant.API_CONST.CD_WORKSTATUS.COMP;
            }
            else
            {
                work.status = L3Constant.API_CONST.CD_WORKSTATUS.IN;

            }
            work.fromFlg = false;

            return work;
        }

        /// <summary>
        /// 整備開始
        /// </summary>
        /// <param name="workSequence"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        private workSequenceInfo GetWorkSequenceMainteStart(WorkSequence_DTO workSequence, workSequenceInfo work)
        {
            if ((!string.IsNullOrEmpty(workSequence.DdSgyost) || !string.IsNullOrWhiteSpace(workSequence.DdSgyost)) && (!string.IsNullOrEmpty(workSequence.TmSgyost) || !string.IsNullOrWhiteSpace(workSequence.TmSgyost)))
            {
                work.planTime = DateTime.ParseExact(workSequence.DdSgyost + workSequence.TmSgyost, "yyyyMMddHHmm", null);
            }
            else
            {
                work.planTime = null;
            }
            work.resultTime = workSequence.DtMaintStart;
            work.status = (string.IsNullOrEmpty(workSequence.CdMaintStatus) == true ? L3Constant.API_CONST.CD_WORKSTATUS.WAIT : workSequence.CdMaintStatus);
            work.fromFlg = false;

            return work;
        }

        /// <summary>
        /// 整備完了
        /// </summary>
        /// <param name="workSequence"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        private workSequenceInfo GetWorkSequenceMainteEnd(WorkSequence_DTO workSequence, workSequenceInfo work, string kbWashMng)
        {
            if ((!string.IsNullOrEmpty(workSequence.DdSgyoed) || !string.IsNullOrWhiteSpace(workSequence.DdSgyoed)) && (!string.IsNullOrEmpty(workSequence.TmSgyoed) || !string.IsNullOrWhiteSpace(workSequence.TmSgyoed)))
            {
                work.planTime = DateTime.ParseExact(workSequence.DdSgyoed + workSequence.TmSgyoed, "yyyyMMddHHmm", null);
            }
            else
            {
                work.planTime = null;
            }
            work.resultTime = workSequence.DtMaintEnd;

            if (workSequence.CdMaintStatus == L3Constant.DB.CD_MNTSTAT.COMPLETE)
            {
                if (workSequence.DtWashStart == null && kbWashMng == L0Constant.TVWL003MConst.L0.WashManageKbn.ON)
                {
                    work.status = L3Constant.API_CONST.CD_WORKSTATUS.IN;
                }
                else
                {
                    work.status = L3Constant.API_CONST.CD_WORKSTATUS.COMP;
                }
            }
            else
            {
                work.status = L3Constant.API_CONST.CD_WORKSTATUS.WAIT;
            }
            work.fromFlg = false;

            return work;
        }

        /// <summary>
        /// 洗車
        /// </summary>
        /// <param name="workSequence"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        private workSequenceInfo GetWorkSequenceMainteWash(VehicleConditionInfo plan)
        {
            var work = new workSequenceInfo();
            work.workSeqName = "洗車開始";
            work.planTime = plan.WashStart.PlanTime;
            work.resultTime = plan.WashStart.ResultTime;
            work.status = (string.IsNullOrEmpty(plan.CdWashStatus) == true ? L3Constant.API_CONST.CD_WORKSTATUS.WAIT : plan.CdWashStatus);
            work.fromFlg = false;

            return work;
        }

        /// <summary>
        /// 拭き上げ
        /// </summary>
        /// <param name="workSequence"></param>
        /// <param name="work"></param>
        /// <param name="workTime"></param>
        /// <returns></returns>
        private workSequenceInfo GetWorkSequenceMainteWipe(VehicleConditionInfo plan)
        {

            var work = new workSequenceInfo();
            work.workSeqName = "拭上開始";
            work.planTime = plan.WipeStart.PlanTime;
            work.resultTime = plan.WipeStart.ResultTime;
            work.status = (string.IsNullOrEmpty(plan.CdWipeStatus) == true ? L3Constant.API_CONST.CD_WORKSTATUS.WAIT : plan.CdWipeStatus);
            work.fromFlg = true;

            return work;
        }

        /// <summary>
        /// 作業
        /// </summary>
        /// <param name="workSequence"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        private workSequenceInfo GetWorkSequenceMainteService(VehicleConditionInfo plan, string kbnWashMng)
        {
            var work = new workSequenceInfo();
            work.workSeqName = "作業完了";
            work.planTime = plan.WorkComp.PlanTime;
            work.resultTime = plan.WorkComp.ResultTime;

            // 洗車管理区分: ON →　拭上完了　、洗車管理区分： OFF → 整備完了　、洗車管理区分： SELF → 拭上完了
            if ((kbnWashMng == L0Constant.TVWL003MConst.L0.WashManageKbn.ON   && plan.CdWipeStatus  == L3Constant.DB.CD_MNTSTAT.COMPLETE) ||
                (kbnWashMng == L0Constant.TVWL003MConst.L0.WashManageKbn.OFF  && plan.CdMaintStatus == L3Constant.DB.CD_MNTSTAT.COMPLETE) ||
                (kbnWashMng == L0Constant.TVWL003MConst.L0.WashManageKbn.SELF && plan.CdWipeStatus  == L3Constant.DB.CD_MNTSTAT.COMPLETE))
            {
                // 退店日時が存在する場合
                if (plan.DbData.DtTaiten != null)
                {
                    // 完了とする
                    work.status = L3Constant.API_CONST.CD_WORKSTATUS.COMP;
                }
                // 洗車管理区分がON/SELF かつ 来店目的がサービス かつ 整備未完了の場合
                else if ((kbnWashMng == L0Constant.TVWL003MConst.L0.WashManageKbn.ON || kbnWashMng == L0Constant.TVWL003MConst.L0.WashManageKbn.SELF )&&
                         plan.DbData.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE &&
                         plan.DbData.DtMaintEnd == null)
                {
                    // 実施予定とする
                    work.status = L3Constant.API_CONST.CD_WORKSTATUS.WAIT;
                }
                // 何れにも該当しない場合、
                else
                {
                    // 洗車完了済みとする
                    work.status = L3Constant.API_CONST.CD_WORKSTATUS.IN;
                }
            }
            else
            {
                work.status = L3Constant.API_CONST.CD_WORKSTATUS.WAIT;
            }
            work.fromFlg = false;

            return work;
        }

        /// <summary>
        /// 引渡
        /// </summary>
        /// <param name="workSequence"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        private workSequenceInfo GetWorkSequenceMainteHikiwatashi(WorkSequence_DTO workSequence, workSequenceInfo work)
        {
            if ((!string.IsNullOrEmpty(workSequence.ddHikiYotei) || !string.IsNullOrWhiteSpace(workSequence.ddHikiYotei)) &&
                (!string.IsNullOrEmpty(workSequence.tmHikiYotei) || !string.IsNullOrWhiteSpace(workSequence.tmHikiYotei)))
            {
                if ((!string.IsNullOrEmpty(workSequence.ddUModori) || !string.IsNullOrWhiteSpace(workSequence.ddUModori)) &&
                    (!string.IsNullOrEmpty(workSequence.tmUModori) || !string.IsNullOrWhiteSpace(workSequence.tmUModori)))
                {
                    DateTime dtHikiyotei = DateTime.ParseExact(workSequence.ddHikiYotei + workSequence.tmHikiYotei, "yyyyMMddHHmm", null);
                    DateTime dtUModori = DateTime.ParseExact(workSequence.ddUModori + workSequence.tmUModori, "yyyyMMddHHmm", null);

                    work.planTime = dtHikiyotei < dtUModori ? dtUModori : dtHikiyotei;
                }
                else
                {
                    work.planTime = DateTime.ParseExact(workSequence.ddHikiYotei + workSequence.tmHikiYotei, "yyyyMMddHHmm", null);
                }
            }
            else
            {
                work.planTime = null;
            }
            work.resultTime = workSequence.DtTaiten;
            if (workSequence.DtTaiten != null)
            {
                work.status = L3Constant.API_CONST.CD_WORKSTATUS.COMP;
            }
            else
            {
                work.status = L3Constant.API_CONST.CD_WORKSTATUS.WAIT;
            }
            work.fromFlg = false;

            return work;
        }

        /// <summary>
        /// 項目名取得
        /// </summary>
        /// <param name="workSequence"></param>
        /// <param name="flgService"></param>
        /// <param name="flgWash"></param>
        /// <returns></returns>
        private List<WorkNameService> GetWorkSequenceNames(WorkSequence_DTO workSequence)
        {
            List<WorkNameService> seqName = new List<WorkNameService>();
            if (workSequence.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE &&
                workSequence.DtDisabled != null)
            {
                //サービスの作業名
                seqName = new List<WorkNameService>() { WorkNameService.Raiten,
                                                        WorkNameService.MainteStart,
                                                        WorkNameService.MainteEnd,
                                                        WorkNameService.WashNone,
                                                        WorkNameService.Hikiwatasi};
            }
            else if (workSequence.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE)
            {
                //サービスの作業名
                seqName = new List<WorkNameService>() { WorkNameService.Raiten,
                                                        WorkNameService.MainteStart,
                                                        WorkNameService.MainteEnd,
                                                        WorkNameService.WashStart,
                                                        WorkNameService.WipeStart,
                                                        WorkNameService.WorkComp,
                                                        WorkNameService.Hikiwatasi};
            }
            else if (workSequence.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH)
            {
                //洗車の作業名
                //サービスの作業名
                seqName = new List<WorkNameService>() { WorkNameService.Raiten,
                                                        WorkNameService.WashStart,
                                                        WorkNameService.WipeStart,
                                                        WorkNameService.WorkComp,
                                                        WorkNameService.Hikiwatasi};
            }
            return seqName;
        }

        /// <summary>
        /// 洗車の計画情報をセットする
        /// </summary>
        /// <param name="plan"></param>
        /// <returns></returns>
        private VehicleConditionInfo SetWashPlanInfo(CommonParameter cp, VehicleConditionInfo plan) 
        {
            try
            {
                VehicleConditionInfo work = plan;

                // 作業完了時間が不正の時は何も処理しない
                if (plan.DbData.DtWorkComp == System.DateTime.MinValue)
                    return work;

                // 作業完了時間を設定
                plan.WorkComp.PlanTime = plan.DbData.DtWorkComp;

                // 無料洗車の待ちの時
                if (plan.cdMokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH &&
                    plan.DbData.kbReserv == L3Constant.DB.KB_RESERV.FREE)
                {
                    switch (plan.CdWashStatus)
                    {
                        case L3Constant.DB.CD_WASHSTAT.WAIT:
                            // 未着手：現在枠の時間を基準にする
                            NowWashPlanInfo nowWashPlan = ServiceContext.VehicleWash.GetNowWashPlanInfo(cp, plan.rttId);
                            work.WashStart.PlanTime = nowWashPlan.DtWashStart;
                            work.WorkComp.PlanTime = nowWashPlan.DtWipeEnd;
                            break;
                        case L3Constant.DB.CD_WASHSTAT.WORKING:
                        case L3Constant.DB.CD_WASHSTAT.COMPLETE:

                            // 作業中 or 完了：洗車開始実績を基準にする
                            work.WashStart.PlanTime = plan.WashStart.ResultTime;
                            work.WorkComp.PlanTime = ServiceContext.VehicleWash.GetWorkEndTime(cp, (DateTime)plan.WashStart.PlanTime, plan.DbData.DdWashPlan);
                            break;
                    }

                    // 拭上開始時間を算出
                    WorkTimeInfo w1 = ServiceContext.VehicleWash.GetWorkTime(cp.cdKaisya, cp.cdTenpo, plan.DbData.DdWashPlan, (DateTime)work.WorkComp.PlanTime);
                    work.WipeStart.PlanTime = w1.wipeStartTime;

                }
                else
                {
                    // SMBと無洗の外出
                    if (!IsNullOrEmptyOrWhiteSpace(plan.DbData.DdWashPlan))
                    {
                        WorkTimeInfo workTime = ServiceContext.VehicleWash.GetWorkTime(cp.cdKaisya, cp.cdTenpo, plan.DbData.DdWashPlan, plan.DbData.DtWorkComp);
                        work.WashStart.PlanTime = workTime.washStartTime;
                        work.WipeStart.PlanTime = workTime.wipeStartTime;
                    }
                }

                return work;
            }
            catch (Exception ex)
            {
                //おもてなし-1098 詳細ログ出力
                Log.Error("SetWashPlanInfo:" + ex.Message);
                Log.Error(string.Format("SetWashPlanInfoエラー:"
                    +" cdKaisya:{0}, "
                    +" cdTenpo:{1}, "
                    +" cdMokuteki:{2}, "
                    +" rttId:{3}, "
                    +" WashStart.PlanTime:{4}, "
                    +" WashStart.ResultTime:{5}, "
                    +" WipeStart.PlanTime:{6}, "
                    +" WipeStart.ResultTime:{7}, "
                    +" WorkComp.PlanTime:{8}, "
                    +" WorkComp.ResultTime:{9}, "
                    +" CdWashStatus:{10},"
                    +" CdWipeStatus:{11},"
                    +" CdMaintStatus:{12},"
                    +" DbData.cdUmokuteki:{13},"
                    +" DbData.DtYoyaku:{14},"
                    +" DbData.TmYotei:{15},"
                    +" DbData.DdSgyost:{16},"
                    +" DbData.TmSgyost:{17},"
                    +" DbData.DdSgyoed:{18},"
                    +" DbData.TmSgyoed:{19},"
                    +" DbData.ddHikiYotei:{20},"
                    +" DbData.tmHikiYotei:{21},"
                    +" DbData.ddUModori:{22},"
                    +" DbData.tmUModori:{23},"
                    +" DbData.DdWashPlan:{24},"
                    +" DbData.DtWorkComp:{25},"
                    +" DbData.dtKenti:{26},"
                    +" DbData.CdMaintStatus:{27},"
                    +" DbData.DtMaintStart:{28},"
                    +" DbData.DtMaintEnd:{29},"
                    +" DbData.CdWashStatus:{30},"
                    +" DbData.DtWashStart:{31},"
                    +" DbData.CdWipeStatus:{32},"
                    +" DbData.DtWipeStart:{33},"
                    +" DbData.DtWipeEnd:{34},"
                    +" DbData.DtTaiten:{35},"
                    +" DbData.DtDisabled:{36},"
                    +" DbData.kbReserv:{37},"
                    +" DbData.kbLink:{38}", 
                    cp.cdKaisya,
                    cp.cdTenpo,
                    plan.cdMokuteki, 
                    plan.rttId,
                    plan.WashStart.PlanTime != null ? plan.WashStart.PlanTime.ToString() : "null" ,
                    plan.WashStart.ResultTime != null ? plan.WashStart.ResultTime.ToString() : "null" ,
                    plan.WipeStart.PlanTime != null ? plan.WipeStart.PlanTime.ToString() : "null" ,
                    plan.WipeStart.ResultTime != null ? plan.WipeStart.ResultTime.ToString() : "null" ,
                    plan.WorkComp.PlanTime != null ? plan.WorkComp.PlanTime.ToString() : "null" , 
                    plan.WorkComp.ResultTime != null ? plan.WorkComp.ResultTime.ToString() : "null" , 
                    plan.CdWashStatus,
                    plan.CdWipeStatus,
                    plan.CdMaintStatus,
                    plan.DbData.cdUmokuteki,
                    plan.DbData.DtYoyaku,
                    plan.DbData.TmYotei,
                    plan.DbData.DdSgyost,
                    plan.DbData.TmSgyost,
                    plan.DbData.DdSgyoed,
                    plan.DbData.TmSgyoed,
                    plan.DbData.ddHikiYotei,
                    plan.DbData.tmHikiYotei,
                    plan.DbData.ddUModori,
                    plan.DbData.tmUModori,
                    plan.DbData.DdWashPlan,
                    plan.DbData.DtWorkComp != null ? plan.DbData.DtWorkComp.ToString() : "null" ,
                    plan.DbData.dtKenti != null ? plan.DbData.dtKenti.ToString() : "null",
                    plan.DbData.CdMaintStatus,
                    plan.DbData.DtMaintStart != null ? plan.DbData.DtMaintStart.ToString() : "null",
                    plan.DbData.DtMaintEnd != null ? plan.DbData.DtMaintEnd.ToString() : "null",
                    plan.DbData.CdWashStatus,
                    plan.DbData.DtWashStart != null ? plan.DbData.DtWashStart.ToString() : "null",
                    plan.DbData.CdWipeStatus,
                    plan.DbData.DtWipeStart != null ? plan.DbData.DtWipeStart.ToString() : "null",
                    plan.DbData.DtWipeEnd != null ? plan.DbData.DtWipeEnd.ToString() : "null",
                    plan.DbData.DtTaiten != null ? plan.DbData.DtTaiten.ToString() : "null",
                    plan.DbData.DtDisabled != null ? plan.DbData.DtDisabled.ToString() : "null",
                    plan.DbData.kbReserv,
                    plan.DbData.kbLink));
                throw;
            }
        }


        /// <summary>
        /// 来店単位に作業進捗の予定・実績を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="mokutekiCd">目的コード</param>
        /// <returns></returns>
        public WorkSequence GetWorkSequence(string kaisyaCd, string tenpoCd, decimal rttId, string mokutekiCd)
        {
            CommonParameter cp = new CommonParameter("GetWorkSequence", kaisyaCd, tenpoCd);

            Log.Trace(cp.TraceStart(string.Format("rttId:{0}, mokutekiCd:{1}", rttId, mokutekiCd)));

            // 必須項目チェック
            if (String.IsNullOrEmpty(cp.cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cp.cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            if (String.IsNullOrEmpty(mokutekiCd))
                throw new ArgumentException("Argument Err (mokutekiCd)");

            // 作業進捗予実情報
            var ret = new WorkSequence();
            ret.Result = (int)WorkSeqErr.OK;

            //設定値マスタから洗車管理区分を取得
            cp.GetSettingMaster(L0Constant.TVWL003MConst.L0.CdGmBlock, new L0ServiceContext(FUNC_ID, this.ServiceContext));
            string kbWashMng = cp.GetDbSettingVal(L0Constant.TVWL003MConst.L0.CdGmBlock, L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting);

            // 来店通知ビュー．受付時来店目的コードが10：サービス、20：洗車以外の場合、
            // もしくは、洗車管理有無区分が「2: セルフ洗車」且つ、受付時来店目的コードが20：洗車であるとき、List<workSequenceInfo>は初期化状態のまま
            if (mokutekiCd == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE || (mokutekiCd == L3Constant.DB_L2.CD_MOKUTEKI.WASH && kbWashMng != L0Constant.TVWL003MConst.L0.WashManageKbn.SELF))
            {
                // 作業進捗予実情報作成
                Log.Trace(cp.TraceProgress("VehicleConditionRepository.GetWorkSequence"));
                WorkSequence_DTO workSequence = DbContext.VehicleConditionRepository.GetWorkSequence(cp.cdKaisya, cp.cdTenpo, rttId, mokutekiCd);

                //作業名を取得する
                List<WorkNameService> seqName = GetWorkSequenceNames(workSequence);

                // 計画情報格納エリア
                VehicleConditionInfo plan = new VehicleConditionInfo(rttId, mokutekiCd, workSequence, kbWashMng);


                // 洗車の計画情報を設定する
                plan = SetWashPlanInfo(cp, plan);

                for (int i = 0; i < seqName.Count; i++)
                {
                    var work = new workSequenceInfo();
                    switch (seqName[i])
                    {
                        case WorkNameService.Raiten:
                            work.workSeqName = "ご来店";
                            work = GetWorkSequenceRaiten(plan.DbData, work);
                            break;
                        case WorkNameService.MainteStart:
                            work.workSeqName = "整備開始";
                            work = GetWorkSequenceMainteStart(plan.DbData, work);
                            break;
                        case WorkNameService.MainteEnd:
                            work.workSeqName = "整備完了";
                            work = GetWorkSequenceMainteEnd(plan.DbData, work, kbWashMng);
                            break;
                        case WorkNameService.WashStart:
                            work = GetWorkSequenceMainteWash(plan);
                            break;
                        case WorkNameService.WipeStart:
                            work = GetWorkSequenceMainteWipe(plan);
                            break;
                        case WorkNameService.WorkComp:
                            work = GetWorkSequenceMainteService(plan, kbWashMng);
                            break;
                        case WorkNameService.WashNone:
                            work.workSeqName = "洗車なし";
                            break;
                        case WorkNameService.Hikiwatasi:
                            work.workSeqName = "引き渡し予定";
                            work = GetWorkSequenceMainteHikiwatashi(plan.DbData, work);
                            break;
                    }
                    ret.workSequenceInfoList.Add(work);
                }
            }

            Log.Trace(cp.TraceEnd());

            return ret;
        }

        /// <summary>
        /// null or 空文字 or 空白か判断
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        private bool IsNullOrEmptyOrWhiteSpace(string val)
        {
            return (string.IsNullOrEmpty(val) || string.IsNullOrWhiteSpace(val));
        }
        #endregion
    }
}
