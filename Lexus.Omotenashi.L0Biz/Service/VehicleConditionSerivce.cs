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
            ご来店,
            整備開始,
            整備完了,
            洗車開始,
            拭上開始,
            作業完了,
            引き渡し予定
        }

        /// <summary>
        /// 洗車作業名
        /// </summary>
        public enum WorkNameWash
        {
            ご来店,
            洗車開始,
            拭上開始,
            作業完了,
            引き渡し予定
        }

        /// <summary>
        /// 整備作業名(洗車なし)
        /// </summary>
        public enum WorkNameServiceWithoutWash
        {
            ご来店,
            整備開始,
            整備完了,
            洗車なし,
            引き渡し予定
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
        private Array GetWorkSequenceNames(WorkSequence_DTO workSequence, out bool flgService, out bool flgWash)
        {
            Array seqName;
            if (workSequence.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE &&
                workSequence.DtDisabled != null)
            {
                //サービスの作業名
                seqName = (WorkNameServiceWithoutWash[])Enum.GetValues(typeof(WorkNameServiceWithoutWash));
                flgService = true;
                flgWash = false;
            }
            else if (workSequence.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE)
            {
                //サービスの作業名
                seqName = (WorkNameService[])Enum.GetValues(typeof(WorkNameService));
                flgService = true;
                flgWash = false;
            }
            else if (workSequence.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.WASH)
            {
                //洗車の作業名
                seqName = (WorkNameWash[])Enum.GetValues(typeof(WorkNameWash));
                flgService = false;
                flgWash = true;
            }
            else
            {
                //目的がサービスか洗車以外の場合、空の配列を作る
                seqName = (new string[] { }).ToArray();
                flgService = false;
                flgWash = false;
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
                Array seqName = GetWorkSequenceNames(workSequence, out flgService, out flgWash);

                //洗車開始・拭上開始時間を取得する
                WorkTimeInfo workTime = null;
                if (!string.IsNullOrEmpty(workSequence.DdWashPlan) || !string.IsNullOrWhiteSpace(workSequence.DdWashPlan))
                {
                    workTime = ServiceContext.VehicleWash.GetWorkTime(kaisyaCd, tenpoCd, workSequence.DdWashPlan, workSequence.DtWorkComp);
                }

                for (int i = 0; i < seqName.Length; i++)
                {
                    var work = new workSequenceInfo();
                    work.workSeqName = seqName.GetValue(i).ToString();
                    //作業順序名に合ったデータをセットする
                    if (i == (int)WorkNameService.ご来店)
                    {
                        work = GetWorkSequenceRaiten(workSequence, work);
                    }
                    else if (flgService && i == (int)WorkNameService.整備開始)
                    {
                        work = GetWorkSequenceMainteStart(workSequence, work);
                    }
                    else if (flgService && i == (int)WorkNameService.整備完了)
                    {
                        work = GetWorkSequenceMainteEnd(workSequence, work);
                    }
                    else if ((flgService && i == (int)WorkNameService.洗車開始) || (flgWash && i == (int)WorkNameWash.洗車開始))
                    {
                        work = GetWorkSequenceMainteWash(workSequence, work, workTime);
                    }
                    else if ((flgService && i == (int)WorkNameService.拭上開始) || (flgWash && i == (int)WorkNameWash.拭上開始))
                    {
                        work = GetWorkSequenceMainteWipe(workSequence, work, workTime);
                    }
                    else if ((flgService && i == (int)WorkNameService.作業完了) || (flgWash && i == (int)WorkNameWash.作業完了))
                    {
                        work = GetWorkSequenceMainteService(workSequence, work);
                    }
                    else if ((flgService && i == (int)WorkNameService.引き渡し予定) || (flgWash && i == (int)WorkNameWash.引き渡し予定))
                    {
                        work = GetWorkSequenceMainteHikiwatashi(workSequence, work);
                    }
                    else if (i == (int)WorkNameServiceWithoutWash.洗車なし)
                    {
                        // 空データ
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
