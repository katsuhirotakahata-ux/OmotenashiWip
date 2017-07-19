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
        private workSequenceInfo GetWorkSequenceMainteEnd(WorkSequence_DTO workSequence, workSequenceInfo work)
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
                if (workSequence.DtWashStart != null)
                {
                    work.status = L3Constant.API_CONST.CD_WORKSTATUS.COMP;
                }
                else
                {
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
        /// 洗車
        /// </summary>
        /// <param name="workSequence"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        private workSequenceInfo GetWorkSequenceMainteWash(WorkSequence_DTO workSequence, workSequenceInfo work, WorkTimeInfo workTime)
        {
            if (workTime == null)
            {
                work.planTime = null;
            }
            else
            {
                work.planTime = workTime.washStartTime;
            }
            work.resultTime = workSequence.DtWashStart;
            work.status = (string.IsNullOrEmpty(workSequence.CdWashStatus) == true ? L3Constant.API_CONST.CD_WORKSTATUS.WAIT : workSequence.CdWashStatus);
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
        private workSequenceInfo GetWorkSequenceMainteWipe(WorkSequence_DTO workSequence, workSequenceInfo work, WorkTimeInfo workTime)
        {
            if (workTime == null)
            {
                work.planTime = null;
            }
            else
            {
                work.planTime = workTime.wipeStartTime;
            }
            work.resultTime = workSequence.DtWipeStart;
            work.status = (string.IsNullOrEmpty(workSequence.CdWipeStatus) == true ? L3Constant.API_CONST.CD_WORKSTATUS.WAIT : workSequence.CdWipeStatus);
            work.fromFlg = true;

            return work;
        }

        /// <summary>
        /// 作業
        /// </summary>
        /// <param name="workSequence"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        private workSequenceInfo GetWorkSequenceMainteService(WorkSequence_DTO workSequence, workSequenceInfo work)
        {
            if (workSequence.DtWorkComp != System.DateTime.MinValue)
            {
                work.planTime = workSequence.DtWorkComp;
            }
            else
            {
                work.planTime = null;
            }
            work.resultTime = workSequence.DtWipeEnd;
            if (workSequence.CdWipeStatus == L3Constant.DB.CD_MNTSTAT.COMPLETE)
            {
                if (workSequence.DtTaiten != null)
                {
                    work.status = L3Constant.API_CONST.CD_WORKSTATUS.COMP;
                }
                else
                {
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
        /// 来店単位に作業進捗の予定・実績を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="mokutekiCd">目的コード</param>
        /// <returns></returns>
        public WorkSequence GetWorkSequence(string kaisyaCd, string tenpoCd, decimal rttId, string mokutekiCd)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, rttId:{2}, mokutekiCd:{3}", kaisyaCd, tenpoCd, rttId, mokutekiCd));

            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argument Err (cdTenpo)");

            if (String.IsNullOrEmpty(mokutekiCd))
                throw new ArgumentException("Argument Err (mokutekiCd)");

            bool flgService = false;
            bool flgWash = false;


            // 作業進捗予実情報
            var ret = new WorkSequence();
            ret.Result = (int)WorkSeqErr.OK;

            if (mokutekiCd == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE || mokutekiCd == L3Constant.DB_L2.CD_MOKUTEKI.WASH)
            {
                // 作業進捗予実情報作成
                SqlTraceLog(LogDiv.SQL_START, "GetWorkSequence");
                WorkSequence_DTO workSequence = DbContext.VehicleConditionRepository.GetWorkSequence(kaisyaCd, tenpoCd, rttId, mokutekiCd);
                SqlTraceLog(LogDiv.SQL_END, "GetWorkSequence");

                //作業名を取得する
                List<WorkNameService> seqName = GetWorkSequenceNames(workSequence);

                //洗車開始・拭上開始時間を取得する
                WorkTimeInfo workTime = null;
                if (!string.IsNullOrEmpty(workSequence.DdWashPlan) || !string.IsNullOrWhiteSpace(workSequence.DdWashPlan))
                {
                    workTime = ServiceContext.VehicleWash.GetWorkTime(kaisyaCd, tenpoCd, workSequence.DdWashPlan, workSequence.DtWorkComp);
                }

                for (int i = 0; i < seqName.Count; i++)
                {
                    var work = new workSequenceInfo();
                    switch (seqName[i])
                    {
                        case WorkNameService.Raiten:
                            work.workSeqName = "ご来店";
                            work = GetWorkSequenceRaiten(workSequence, work);
                            break;
                        case WorkNameService.MainteStart:
                            work.workSeqName = "整備開始";
                            work = GetWorkSequenceMainteStart(workSequence, work);
                            break;
                        case WorkNameService.MainteEnd:
                            work.workSeqName = "整備完了";
                            work = GetWorkSequenceMainteEnd(workSequence, work);
                            break;
                        case WorkNameService.WashStart:
                            work.workSeqName = "洗車開始";
                            work = GetWorkSequenceMainteWash(workSequence, work, workTime);
                            break;
                        case WorkNameService.WipeStart:
                            work.workSeqName = "拭上開始";
                            work = GetWorkSequenceMainteWipe(workSequence, work, workTime);
                            break;
                        case WorkNameService.WorkComp:
                            work.workSeqName = "作業完了";
                            work = GetWorkSequenceMainteService(workSequence, work);
                            break;
                        case WorkNameService.WashNone:
                            work.workSeqName = "洗車なし";
                            break;
                        case WorkNameService.Hikiwatasi:
                            work.workSeqName = "引き渡し予定";
                            work = GetWorkSequenceMainteHikiwatashi(workSequence, work);
                            break;
                    }
                    ret.workSequenceInfoList.Add(work);
                }
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return ret;
        }
        #endregion



        #region "ログ出力"
        /// <summary>
        /// Sqlログ出力
        /// </summary>
        /// <param name="logdiv"></param>
        /// <param name="SqlName"></param>
        private void SqlTraceLog(LogDiv logdiv, string sqlName)
        {
            // 共通メッセージ
            string msg = "機能ID:" + (this.ProgramId == null ? "<null>" : this.ProgramId) + ", ユーザID:" + UserId;
            switch (logdiv)
            {
                case LogDiv.SQL_START:
                    Log.Trace(msg + ",Sql Start [" + sqlName + "]");
                    break;
                case LogDiv.SQL_END:
                    Log.Trace(msg + ",Sql End   [" + sqlName + "]");
                    break;
            }
        }

        /// <summary>
        /// log出力用にデータを変換する
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        private string GetLogString(object val)
        {
            return val != null ? val.ToString() : "null";
        }

        #endregion
    }
}
