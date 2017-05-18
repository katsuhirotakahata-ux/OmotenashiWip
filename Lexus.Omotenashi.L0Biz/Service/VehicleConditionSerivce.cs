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

        private const string CANCEL_PLAN = "0";          // 計画から削除
        private const string CANCEL_RECEPT = "1";        // 予約から削除
        private const string CANCEL_RAITEN = "2";        // 来店受付から削除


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
        /// 作業進捗予実取得エラー
        /// </summary>
        public enum WorkNameCnt
        {
            Service = 7,
            Wash = 5
        }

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


        #region データリスト取得




        ///// <summary>
        ///// 洗車一覧リスト取得
        ///// </summary>
        //public List<WashVehicleInfo> GetVehicleWashAllList(string cdKaisya, string cdTenpo, string user = null, string addNumber = null)
        //{

        //    var watch = Stopwatch.StartNew();
        //    Log.Trace(string.Format("Begin. cdKaisya:{0}, cdTenpo:{1}, user:{2}, addNumber:{3}", cdKaisya, cdTenpo, user, addNumber));

        //    // 必須項目チェック
        //    if (String.IsNullOrEmpty(cdKaisya))
        //        throw new ArgumentException("Argument Err (cdKaisya)");

        //    if (String.IsNullOrEmpty(cdTenpo))
        //        throw new ArgumentException("Argument Err (cdTenpo)");

        //    user = !String.IsNullOrEmpty(user) ? "%" + user + "%" : user;
        //    addNumber = !String.IsNullOrEmpty(addNumber) ? "%" + addNumber + "%" : addNumber;

        //    string targetDate = DateTime.Now.ToWashPlan();
        //    List<WashInfoDTO> list = this.DbContext.VehicleWash.GetWashInfoList(cdKaisya, cdTenpo, targetDate, user, addNumber);

        //    // 洗車計画を作成する
        //    WashWaitList data = CreateWashPlan(cdKaisya, cdTenpo, DateTime.Now, WashListType.WashAppleWatch, list);

        //    // 開始時間算出
        //    foreach (int i in Enumerable.Range(0, list.Count))
        //        list[i] = SetWorkStartTime(data.TimeTable, list[i]);

        //    // ソート条件毎に並び替え
        //    var sortlist1 = list.Where(slist => slist.odrStatus == "1").OrderBy(slist => slist.DT_WASH_START);
        //    var sortlist2 = list.Where(slist => slist.odrStatus == "2").OrderBy(slist => slist.DT_WASH_START);
        //    var sortlist3 = list.Where(slist => slist.odrStatus == "3").OrderBy(slist => slist.setExpressTime);
        //    var sortlist4 = list.Where(slist => slist.odrStatus == "4").OrderBy(slist => slist.DtWorkStart);
        //    var sortlist5 = list.Where(slist => slist.odrStatus == "5").OrderBy(slist => slist.wipeEndTime);
        //    var sortlist = sortlist1.Concat(sortlist2).Concat(sortlist3).Concat(sortlist4).Concat(sortlist5);

        //    // log出力
        //    OutputWashPlanEvidencdLog(DbContext.ProgramId, DateTime.Now, true, crtProgressLog(list, "洗車一覧リスト取得").ToString());

        //    int rowCnt = 1;
        //    int waitCnt = 1;
        //    //var sortlist = list.OrderBy(slist => slist.odrStatus).ThenBy(slist => slist.DtWorkStart);
        //    //return result.AsParallel().AsOrdered().Select(row => new WashWaitVehicleInfo()
        //    //return list.AsParallel().AsOrdered().Select(row => new WashWaitVehicleInfo()
        //    return sortlist.Select(row => new WashVehicleInfo()
        //    {
        //        riksim = row.CstmrInfo.kjRikusim,       // 陸支コード
        //        gyotai = row.CstmrInfo.cdNogyotai,      // 業態コード
        //        kbsyasyu = row.CstmrInfo.kbNosyasyu,    // 車種区分
        //        addNumber = row.CstmrInfo.NoNoseiri,    // 登録番号
        //        cdVcl = row.CcVcl,
        //        color = row.CstmrInfo.MjColor,
        //        mjSensya = row.CstmrInfo.mjSensya,    // 洗車名称
        //        mjMatigaisyutsu = row.CstmrInfo.mjMatigaisyutsu, // 待ち外出名称
        //        Hikiwatasi = row.CstmrInfo.tmHikiYotei, // 引渡時間
        //        custmrMei = row.CstmrInfo.KnOkyakume,
        //        custmrSei = row.CstmrInfo.KnOkyakuse,
        //        interiorOnly = row.CstmrInfo.FgSeiso,
        //        mainteFlg = row.CstmrInfo.FgService,                         // 整備フラグ（元々はfgServiceと同じ値をセット）
        //        model = row.CstmrInfo.MjSyasyu,
        //        rttId = row.CdRtt.HasValue ? row.CdRtt.Value : 1m,
        //        ryui = row.CstmrInfo.FgRyuui,
        //        userMei = row.CstmrInfo.KnSiyomei,
        //        userSei = row.CstmrInfo.KnSiyosei,
        //        user = row.CstmrInfo.knSiyosya,         // 使用者
        //        workEndTime = row.DtWorkComp,                       // 作業終了予定時間
        //        workStartTime = row.DtWorkStart,                    // 作業開始予定時間
        //        workActStartTime = row.CstmrInfo.workActStartTime,  // 作業開始時間
        //        workActEndTime = row.CstmrInfo.workActEndTime,      // 作業終了時間
        //        fgService = row.CstmrInfo.FgService,                // サービス判断フラグ
        //        Sntagyme = row.CstmrInfo.MjSntagyme,                // その他ご用命
        //        CdStatus = row.CstmrInfo.CdStatus,                  // 作業ステータスコード
        //        mjStatus = (row.CstmrInfo.CdStatus == L3Constant.API_CONST.CD_WASHLIST.WAIT_WASH) ? row.CstmrInfo.CdWashStat + Strings.StrConv(waitCnt++.ToString(), VbStrConv.Wide) : row.CstmrInfo.CdWashStat,
        //        IsChangeExpress = row.CstmrInfo.CdStatus == L3Constant.API_CONST.CD_WASHLIST.WAIT_WASH &&  row.CstmrInfo.FgService != "1" ? "1" : "0", 
        //        FgExpress = row.CstmrInfo.FgExpress,
        //        rowNum = rowCnt++,
        //        kentiTime = row.CstmrInfo.kentiTime,
        //        uketsukeTime = row.CstmrInfo.uketsukeTime,
        //        noWash = row.NoWash.ToString(),
        //        washPlanDate = row.DdWashplan,
        //        mjMokuteki = row.CstmrInfo.mjMokuteki,
        //        noWorkAct = row.CstmrInfo.noWorkact,
        //        maintStartTime = row.CstmrInfo.maintStartTime,
        //        maintEndTime = row.CstmrInfo.maintEndTime,
        //        washStartTime = row.CstmrInfo.washStartTime,
        //        washEndTime = row.washEndTime,
        //        wipeStartTime = row.wipeStartTime,
        //        wipeEndTime = row.wipeEndTime
        //    }).ToList();
        //    //return list.ToList();
        //    //Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
        //}
        #endregion



        #region 洗車計画








        ///// <summary>
        ///// タイムスケジュールを作成する
        ///// </summary>
        ///// <param name="cdKaisya"></param>
        ///// <param name="cdTenpo"></param>
        ///// <param name="targetDate"></param>
        //private List<TimeTable> CreateTimeSchedule(string cdKaisya, string cdTenpo, string targetDate)
        //{
        //    // 1時間当たりの洗車時時間を取得する
        //    List<WashHourMasterDTO> master = DbContext.VehicleWash.GetOneHourParameter(cdKaisya, cdTenpo, targetDate);

        //    return CreateTimeSchedule(master, targetDate);
        //}

        /// <summary>
        /// 来店単位に作業進捗の予定・実績を取得する
        /// </summary>
        /// <param name="master"></param>
        /// <param name="targetDate"></param>
        /// <returns></returns>
        public WorkSequence GetWorkSequence(string kaisyaCd, string tenpoCd, decimal rttId)
        {

            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argument Err (cdTenpo)");


            // 作業進捗予実情報
            WorkSequence ret = new WorkSequence();

            // 作業進捗予実情報作成
            WorkSequence_DTO workSequence = this.DbContext.VehicleConditionRepository.GetWorkSequence(kaisyaCd, tenpoCd, rttId);

            //作業名を取得する
            System.Array seqName;
            if (workSequence.cdUmokuteki == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE)
            {
                seqName = (WorkNameService[])Enum.GetValues(typeof(WorkNameService));
            }
            else
            {
                seqName = (WorkNameWash[])Enum.GetValues(typeof(WorkNameWash));
            }
            //string[] eName = new string[seqName.Length];
            //for (int i = 0;i< eName.Length;i++) 
            //{
            //    //作業名を名を取得する
            //    eName[i] = seqName.GetValue(i).ToString();
            //}

            for (int i = 0; i < seqName.Length; i++)
            {
                var work = new workSequenceInfo();
                work.workSeqName = seqName.GetValue(i).ToString();
                if (i == (int)WorkNameService.ご来店)
                {
                    if ((!string.IsNullOrEmpty(workSequence.DtYoyaku) || !string.IsNullOrWhiteSpace(workSequence.DtYoyaku)) && (!string.IsNullOrEmpty(workSequence.TmYotei) || !string.IsNullOrWhiteSpace(workSequence.TmYotei)))
                    {
                        work.planTime = DateTime.ParseExact(workSequence.DtYoyaku, workSequence.TmYotei, null);
                    }
                    else
                    {
                        work.planTime =  null;
                    }
                    work.resultTime = workSequence.dtKenti;
                    if (workSequence.DtMaintStart != null)
                    {
                        work.status = L3Constant.API_CONST.CD_WORKSTATUS.COMP;
                    }
                    else if (workSequence.dtKenti == null)
                    {
                        work.status = L3Constant.API_CONST.CD_WORKSTATUS.WAIT;
                    }
                    else
                    {
                        work.status = L3Constant.API_CONST.CD_WORKSTATUS.IN;
                    }
                }
                else if (seqName.Length == (int)WorkNameCnt.Service && i == (int)WorkNameService.整備開始)
                {
                    work.planTime = workSequence.DtMaintStart;
                    work.resultTime = workSequence.DtMaintStart;
                    work.status = workSequence.CdMaintStatus;
                }
                else if (seqName.Length == (int)WorkNameCnt.Service && i == (int)WorkNameService.整備完了)
                {
                    if ((!string.IsNullOrEmpty(workSequence.DdSgyoed) || !string.IsNullOrWhiteSpace(workSequence.DdSgyoed)) && (!string.IsNullOrEmpty(workSequence.TmSgyoed) || !string.IsNullOrWhiteSpace(workSequence.TmSgyoed)))
                    {
                        work.planTime = DateTime.ParseExact(workSequence.DdSgyoed, workSequence.TmSgyoed, null);
                    }
                    else
                    {
                        work.planTime = null;
                    }
                    work.resultTime = workSequence.DtMaintEnd;
                    if (workSequence.DtWashStart != null)
                    {
                        work.status = L3Constant.API_CONST.CD_WORKSTATUS.COMP;
                    }
                    else if (workSequence.CdMaintStatus != L3Constant.DB.CD_MNTSTAT.COMPLETE)
                    {
                        work.status = L3Constant.API_CONST.CD_WORKSTATUS.WAIT;
                    }
                    else
                    {
                        work.status = L3Constant.API_CONST.CD_WORKSTATUS.IN;
                    }
                }
                else if ((seqName.Length == (int)WorkNameCnt.Service && i == (int)WorkNameService.洗車開始) || (seqName.Length == (int)WorkNameCnt.Wash && i == (int)WorkNameWash.洗車開始))
                {
                    work.status = "";
                }
                else if ((seqName.Length == (int)WorkNameCnt.Service && i == (int)WorkNameService.拭上開始) || (seqName.Length == (int)WorkNameCnt.Wash && i == (int)WorkNameWash.拭上開始))
                {
                    work.status = "";
                }
                else if ((seqName.Length == (int)WorkNameCnt.Service && i == (int)WorkNameService.作業完了) || (seqName.Length == (int)WorkNameCnt.Wash && i == (int)WorkNameWash.作業完了))
                {
                    work.status = "";
                }
                else if ((seqName.Length == (int)WorkNameCnt.Service && i == (int)WorkNameService.引き渡し予定) || (seqName.Length == (int)WorkNameCnt.Wash && i == (int)WorkNameWash.引き渡し予定))
                {
                    work.status = "";
                }

                ret.workSequenceInfoList.Add(work);

            }

            foreach (int i in Enumerable.Range(0, 24))
            {
                // タイム
                //ret.workSequenceIn1foList.Add
                var work1 = new WorkSequence();
                var work = new workSequenceInfo();
            //    work.planTime = targetDate;
            //    work.resultTime = targetDate;
            //    work.workSeqName = targetDate;
                

            //    // マスタに時間データのチェック
            //    foreach (WashHourMasterDTO dto in master)
            //    {
            //        // 着工時間がある
            //        if (dto.TmWashHour == work.Param.TmWashHour)
            //        {
            //            work.Param = dto;
            //            break;
            //        }
            //    }
            //    /* 枠がないところ全時間とする */
            //    if (work.Param.NoHourSpec == 0)
            //    {
            //        var sc = new TimeSchedule();
            //        sc.StartTime = new DateTime(year, month, day, work.Param.TmWashHour, 0, 0);
            //        sc.EndTime = sc.StartTime.AddHours(1);
            //        // スケジュールを登録する
            //        work.Schedule.Add(sc);
            //    }
            //    else
            //    {
            //        // 1回の洗車に必要な時間
            //        double unitTime = work.Param.SpecTime;
            //        var start = new DateTime(year, month, day, work.Param.TmWashHour, 0, 0);
            //        // 時間当たりの枠を作成する
            //        for (int j = 0; j < work.Param.NoHourSpec; j++)
            //        {
            //            var sc = new TimeSchedule();

            //            sc.StartTime = start.AddMinutes(j * unitTime);
            //            sc.EndTime = sc.StartTime.AddMinutes(unitTime);

            //            if ((j + 1) == work.Param.NoHourSpec)
            //            {
            //                var now = new DateTime(year, month, day, work.Param.TmWashHour, 0, 0);
            //                sc.EndTime = now.AddHours(1);
            //            }

            //            // スケジュールを登録する
            //            work.Schedule.Add(sc);
            //        }
            //    }
            //    data.Add(work);
            }

            return ret;
        }
        #endregion


//        #region 共通処理
//        /// <summary>
//        /// log出力用にデータを変換する
//        /// </summary>
//        /// <param name="val"></param>
//        /// <returns></returns>
//        private string GetLogString(object val)
//        {
//            return val != null ? val.ToString() : "null";
//        }

//        #endregion

//        #region ログ出力
//        /// <summary>
//        /// 
//        /// </summary>
//        /// <returns></returns>
//        private StringBuilder crtStartLog(string targetDate, WashListType mode, List<WashInfoDTO> targetList)
//        {
//            StringBuilder ret = new StringBuilder();

//            ret.AppendLine(string.Format("CreateWashPlan: targetDate=\"{0}\", mode=\"{1}\"", targetDate, mode));
//            ret.AppendLine("");
//            ret.AppendLine(string.Format("[targetList]"));
//            for (int i = 0; i < targetList.Count; i++)
//                ret.AppendLine(getWashInfoLog(targetList[i]));

//            return ret;
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <returns></returns>
//        private StringBuilder crtProgressLog(List<WashInfoDTO> targetList, string title = "", string msg = "")
//        {
//            StringBuilder ret = new StringBuilder();
//            ret.AppendLine("");
//            ret.AppendLine(string.Format("[progress {0} , {1}]", "Info:" + title, (msg != "" ? "Msg:" + msg : "")));
//            for (int i = 0; i < targetList.Count; i++)
//                ret.AppendLine(getWashInfoLog(targetList[i]));

//            return ret;
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <returns></returns>
//        private StringBuilder crtEndLog(WashWaitList targetList)
//        {
//            StringBuilder ret = new StringBuilder();

//            ret.AppendLine("");
//            ret.AppendLine(string.Format("[timeSchedule]"));
//            for (int i = 0; i < targetList.TimeTable.Count; i++)
//            {
//                ret.AppendLine(string.Format("  WashPlan:{0}, hour:{1}, OneHourSpec:{2}, SpecTime:{3} "
//                                            , targetList.TimeTable[i].Param.DdWashplan
//                                            , targetList.TimeTable[i].Param.TmWashHour.ToString("00")
//                                            , targetList.TimeTable[i].Param.NoHourSpec
//                                            , targetList.TimeTable[i].Param.SpecTime));

//                for (int j = 0; j < targetList.TimeTable[i].Schedule.Count; j++)
//                {
//                    TimeSchedule tWork = targetList.TimeTable[i].Schedule[j];
//                    ret.AppendLine(string.Format("    No:" + (j + 1).ToString("00") + " st:{0}  ed:{1}", tWork.StartTime.ToString("yyyy/MM/dd HH:mm:ss"), tWork.EndTime.ToString("yyyy/MM/dd HH:mm:ss")));

//                    for (int k = 0; k < tWork.Data.Count; k++)
//                        ret.AppendLine(getWashInfoLog(tWork.Data[k]));
//                }
//            }

//            ret.AppendLine("");
//            ret.AppendLine(string.Format("[resultList]"));
//            for (int i = 0; i < targetList.Data.Count; i++)
//                ret.AppendLine(getWashInfoLog(targetList.Data[i]));

//            return ret;
//        }

//        private string getWashInfoLog(WashInfoDTO work)
//        {
//            return string.Format("      rtt:{0}, vcl:{1}, yoyaku:{2}, washPlan:{3}, washNo:{4}, sc:{5}, reserv:{6}, start:{7}, end:{8}"
//                                     , work.CdRtt, work.CcVcl, work.CdYoyaku
//                                     , work.DdWashplan, work.NoWash
//                                     , work.KbScSupport
//                                     , work.KbReserv
//                                     , work.DtWorkStart, work.DtWorkComp);
//        }

//        /// <summary>
//        /// 洗車計画のエビデンス出力
//        /// </summary>
//        public static void OutputWashPlanEvidencdLog(string appId, DateTime rcvDate, bool fileType, string content)
//        {
//            // 出力フォルダ
//            string cfg = ConfigurationManager.AppSettings["Lexus.Omotenashi.Common.EvidenceLog.Path"];

//            // web.configが定義されてないと出力しない
//            if (cfg == null || cfg.Equals(""))
//                return;

//            string folderPath = Path.Combine(cfg, DateTime.Now.ToString("yyyyMMdd"), appId);

//            // フォルダがない場合は作成する
//            if (!Directory.Exists(folderPath))
//                Directory.CreateDirectory(@folderPath);




//            // ファイル名
//            string fileName = Path.Combine(folderPath, rcvDate.ToString("yyyyMMdd_HH00") + "_WashPlan.txt");
//            try
//            {
//                // ファイルに書き込む
//                using (LockStreamWriter evidence = new LockStreamWriter(fileName, true))
//                {
//                    evidence.WriteLine(string.Format("----{0} {1}--------------------------------------------------------------"
//                                       , "WashPlan Log Output Start", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.ffff")));
//                    evidence.WriteLine(content);
//                }
//            }
//            catch (Exception ex)
//            {
//                Log.Error(string.Format("wash plan. evidence output err : appid:{0}, message:{1}", appId, ex.Message));
//            }
//        }

//#if DEBUG
//        // デバッグ用情報出力
//        private static string ToDebugStr(TimeSchedule s)
//        {
//            var b = string.Format("|{0}|{1}|", s.StartTime.ToString("HH:mm:ss"), s.EndTime.ToString("HH:mm:ss"));
//            if (s.Used)
//            {
//                var f = s.Data.First();
//                b += string.Format("洗車No.{0} {1}引渡予定 {2}|", f.NoWash.ToString("00"), f.DtWorkComp.ToString("HH:mm:ss"), f.KbReserv == "02" ? "予約" : "無料");
//            }
//            else
//            {
//                b += "空き            |";
//            }
//            return (b += s.IsInTime(DateTime.Now) ? "<現在時間>" : "");
//        }
//#endif
//        #endregion
        #endregion
    }
}
