using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FL_ONLN_FAIL = Lexus.Omotenashi.Common.Constant.L0Constant.TVWL041TConst.FL_ONLN_FAIL;
using FL_ONLN_STOP = Lexus.Omotenashi.Common.Constant.L0Constant.TVWL041TConst.FL_ONLN_STOP;

namespace Lexus.Omotenashi.L0Biz.Service
{
    class BC9L09906Service : BaseService<L0ServiceContext, L0DbAccessContext>, IBC9L09906Service
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public BC9L09906Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// ai21スケジュールを利用して、おもてなしスケジュールを更新する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="syncDays"></param>
        public void SyncOmtnsSchedules(string cdKaisya, int syncDays)
        {
            try
            {
                // ai21からスケジュールを取得する
                List<BC9L09906Ai21ScheduleModel> Ai21ScheduleModelList = GetAi21Schedules(cdKaisya, syncDays);
                
                // おもてなしからスケジュールを取得する
                List<BC9L09906OmtnsScheduleModel> OmtnsScheduleModelList = GetOmtnsSchedules(cdKaisya, syncDays);

                // ai21スケジュールを利用して、おもてなしスケジュールを同期する
                SyncOmtnsSchedules(Ai21ScheduleModelList, OmtnsScheduleModelList);
            }
            catch (Exception e)
            {
                bool isLoggedOnceExp = false;
                foreach (DictionaryEntry de in e.Data)
                {
                    if (de.Key.ToString() == "IsLoggedOnce")
                        isLoggedOnceExp = true;
                }

                if (isLoggedOnceExp == true)
                {
                    // 当日おもてなしのスケジュールを失敗で更新する
                    int saveCnt = UpdateOmtnsScheduleToFailure(cdKaisya);
                    if (saveCnt == 1)
                    {
                        // 新規または差異があった場合のみ更新され、その場合にのみエラーログを出力する。
                        Log.Error(e.Message);
                        Log.Error(e.StackTrace);
                    }
                }
                
                throw e;
            }
        }

        /// <summary>
        /// ai21スケジュールを利用して、おもてなしスケジュールを更新する
        /// </summary>
        /// <param name="Ai21ScheduleModelList"></param>
        /// <param name="OmtnsScheduleModelList"></param>
        public void SyncOmtnsSchedules(List<BC9L09906Ai21ScheduleModel> Ai21ScheduleModelList, List<BC9L09906OmtnsScheduleModel> OmtnsScheduleModelList)
        {
            foreach (BC9L09906Ai21ScheduleModel Ai21ScheduleModel in Ai21ScheduleModelList)
            {
                // ai21のスケジュールを利用して、対応するおもてなしのスケジュール取得する
                BC9L09906OmtnsScheduleModel OmtnsScheduleModel = 
                    OmtnsScheduleModelList.Where(n => n.CdKaisya == Ai21ScheduleModel.CdKaisya && n.DtOnlnEd == Ai21ScheduleModel.DtOnlnEd).FirstOrDefault();

                // スケジュールを同期する
                BC9L09906TVWL041TDTO TVWL041TDTO = new BC9L09906TVWL041TDTO(); ;
                if (OmtnsScheduleModel == null)
                {
                    // Insert
                    TVWL041TDTO             = new BC9L09906TVWL041TDTO();
                    TVWL041TDTO.CdKaisya    = Ai21ScheduleModel.CdKaisya;
                    TVWL041TDTO.DtOnlnEd    = Ai21ScheduleModel.DtOnlnEd;
                    TVWL041TDTO.TmOnlnEd    = Ai21ScheduleModel.TmOnlnEd;
                    TVWL041TDTO.FlOnlnFail  = Ai21ScheduleModel.FlOnlnFail;
                    TVWL041TDTO.FlOnlnStop  = Ai21ScheduleModel.FlOnlnStop;
                    this.DbContext.BC9L09906.InsertTVWL041T(TVWL041TDTO);

                }
                else
                {
                    // Update
                    if (OmtnsScheduleModel.TmOnlnEd     != Ai21ScheduleModel.TmOnlnEd ||
                        OmtnsScheduleModel.FlOnlnFail   != Ai21ScheduleModel.FlOnlnFail ||
                        OmtnsScheduleModel.FlOnlnStop   != Ai21ScheduleModel.FlOnlnStop)
                    {
                        TVWL041TDTO = new BC9L09906TVWL041TDTO();
                        TVWL041TDTO.CdKaisya = OmtnsScheduleModel.CdKaisya;
                        TVWL041TDTO.DtOnlnEd = OmtnsScheduleModel.DtOnlnEd;
                        TVWL041TDTO.TmOnlnEd = Ai21ScheduleModel.TmOnlnEd;
                        TVWL041TDTO.FlOnlnFail = Ai21ScheduleModel.FlOnlnFail;
                        TVWL041TDTO.FlOnlnStop = Ai21ScheduleModel.FlOnlnStop;
                        this.DbContext.BC9L09906.UpdateTVWL041T(TVWL041TDTO);
                    }
                }
            }
        }

        /// <summary>
        /// ai21からスケジュールリストを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="syncDays"></param>
        /// <returns></returns>
        public List<BC9L09906Ai21ScheduleModel> GetAi21Schedules(string cdKaisya, int syncDays)
        {
            DateTime startDt = DateTime.Now;
            DateTime endDt = startDt.AddDays(syncDays);

            // XXX 後で利用するため startDt をコピーしておく
            DateTime startDtCopy = startDt;

            List<BC9L09906TBWP001MDTO> TBWP001MDTOList = this.DbContext.BC9L09906.SelectTBWP001M(cdKaisya);
            if (TBWP001MDTOList.Count <= 0)
            {
                Exception e = new Exception(string.Format("ai21 TBWP001M のDBからの取得に失敗しました。 CD_KAISYA:{0}", cdKaisya));
                e.Data.Add("IsLoggedOnce", "1");
                throw e;
            }

            List<BC9L09906TBZS001MDTO> TBZS001MDTOList = new List<BC9L09906TBZS001MDTO>();
            BC9L09906TBZS001MDTO TBZS001MDTO = null;
            TBZS001MDTO = this.DbContext.BC9L09906.SelectTBZS001M(cdKaisya, startDt.Year, startDt.Month);
            if (TBZS001MDTO == null)
            {
                Exception e = new Exception(string.Format("ai21 TBZS001M のDBからの取得に失敗しました。 CD_KAISYA:{0}, NU_SEIREKI:{1}, NU_TUKI:{2}", cdKaisya, startDt.Year, startDt.Month));
                e.Data.Add("IsLoggedOnce", "1");
                throw e;
            }

            TBZS001MDTOList.Add(TBZS001MDTO);

            // 終了日付の、年または月が違う場合
            while (startDt.Year != endDt.Year || startDt.Month != endDt.Month)
            {
                // 開始日付の月をインクリメントして再取得
                startDt = startDt.AddMonths(1);
                TBZS001MDTO = this.DbContext.BC9L09906.SelectTBZS001M(cdKaisya, startDt.Year, startDt.Month);
                TBZS001MDTOList.Add(TBZS001MDTO);
            }

            // XXX コピーしておいたものを startDt にセット
            startDt = startDtCopy;
            List<BC9L09906Ai21ScheduleModel> Ai21ScheduleModelList = new List<BC9L09906Ai21ScheduleModel>();

            // 取得日数分、繰り返す
            for (int i = 0; i <= syncDays; i++)
            {
                DateTime targetDt = startDt.AddDays(i);
                BC9L09906Ai21ScheduleModel Ai21ScheduleModel = GetAi21Schedule(cdKaisya, targetDt, TBWP001MDTOList, TBZS001MDTOList);
                Ai21ScheduleModelList.Add(Ai21ScheduleModel);
            }
            return Ai21ScheduleModelList;
        }

        /// <summary>
        /// ai21からスケジュールを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="targetDt"></param>
        /// <param name="TBWP001MDTOList"></param>
        /// <param name="TBZS001MDTOList"></param>
        /// <returns></returns>
        public BC9L09906Ai21ScheduleModel GetAi21Schedule(string cdKaisya, DateTime targetDt, List<BC9L09906TBWP001MDTO> TBWP001MDTOList, List<BC9L09906TBZS001MDTO> TBZS001MDTOList)
        {
            BC9L09906Ai21ScheduleModel Ai21ScheduleModel = new BC9L09906Ai21ScheduleModel();

            // 年と月で TBZS001MDTOList を特定する
            BC9L09906TBZS001MDTO TBZS001MDTO = TBZS001MDTOList.Where(n => n.CdKaisya == cdKaisya &&
                n.NuSeireki == targetDt.Year.ToString() && n.NuTuki == targetDt.Month.ToString()).FirstOrDefault();
            if (TBZS001MDTO == null)
            {
                Exception e = new Exception(string.Format("ai21 TBZS001M リストからの取得に失敗しました。 CdKaisya:{0}, NuSeireki:{1}, NuTuki:{2}", cdKaisya, targetDt.Year, targetDt.Month));
                e.Data.Add("IsLoggedOnce", "1");
                throw e;
            }

            // カラムを動的にアクセスしてパターンを取得する
            var property = typeof(BC9L09906TBZS001MDTO).GetProperty("MjNitipt" + targetDt.Day.ToString());
            string dayPattern = property.GetValue(TBZS001MDTO).ToString();

            Ai21ScheduleModel.CdKaisya = cdKaisya;
            Ai21ScheduleModel.DtOnlnEd = targetDt.ToString("yyyyMMdd");
            Ai21ScheduleModel.FlOnlnFail = FL_ONLN_FAIL.Off;

            if (String.IsNullOrWhiteSpace(dayPattern))
            {
                // パターンカラムが空の場合、オンライン終日停止を 1:ON をセット
                Ai21ScheduleModel.FlOnlnStop = FL_ONLN_STOP.On;
            }
            else
            {
                // パターンカラムが空以外の場合、オンライン終日停止を 0:OFF をセット
                Ai21ScheduleModel.FlOnlnStop = FL_ONLN_STOP.Off;
                
                // パターンカラムを利用してパターンを取得
                BC9L09906TBWP001MDTO TBWP001MDTO = TBWP001MDTOList.Where(n => n.CdKaisya == cdKaisya && n.MjPattren == dayPattern).FirstOrDefault();
                if (TBWP001MDTO == null)
                {
                    Exception e = new Exception(string.Format("ai21 TBWP001M のリストからの取得に失敗しました。 CdKaisya:{0}, MjPattren:{1}", cdKaisya, dayPattern));
                    e.Data.Add("IsLoggedOnce", "1");
                    throw e;
                }

                int work;
                if (string.IsNullOrWhiteSpace(TBWP001MDTO.TmOnlineen) || !int.TryParse(TBWP001MDTO.TmOnlineen, out work))
                {
                    throw new Exception(string.Format("ai21 TBWP001M のリストからの取得したデータのオンライン終了時間が不正です。 CdKaisya:{0}, MjPattren:{1}, TmOnlineen:{2}", cdKaisya, dayPattern, TBWP001MDTO.TmOnlineen));
                }

                // パターンからオンライン終了時間を取得する
                Ai21ScheduleModel.TmOnlnEd = TBWP001MDTO.TmOnlineen;
            }

            return Ai21ScheduleModel;
        }

        /// <summary>
        /// 当日おもてなしのスケジュールを失敗で更新する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <returns></returns>
        public int UpdateOmtnsScheduleToFailure(string cdKaisya)
        {
            int saveCnt = 0;
            DateTime nowDt = DateTime.Now;
            string dtOnlnEd = nowDt.ToString("yyyyMMdd");

            try
            {
                BC9L09906TVWL041TDTO TVWL041TDTO = this.DbContext.BC9L09906.SelectTVWL041T(cdKaisya, dtOnlnEd);
                if (TVWL041TDTO == null)
                {
                    // INSERT
                    TVWL041TDTO = new BC9L09906TVWL041TDTO();
                    TVWL041TDTO.CdKaisya = cdKaisya;
                    TVWL041TDTO.DtOnlnEd = dtOnlnEd;
                    TVWL041TDTO.TmOnlnEd = "";
                    TVWL041TDTO.FlOnlnFail = FL_ONLN_FAIL.On;
                    TVWL041TDTO.FlOnlnStop = FL_ONLN_STOP.Off;
                    saveCnt = this.DbContext.BC9L09906.InsertTVWL041T(TVWL041TDTO);
                }
                else
                {
                    // UPDATE
                    if (TVWL041TDTO.FlOnlnFail == FL_ONLN_FAIL.Off)
                    {
                        TVWL041TDTO.FlOnlnFail = FL_ONLN_FAIL.On;
                        saveCnt = this.DbContext.BC9L09906.UpdateTVWL041T(TVWL041TDTO);
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }

            return saveCnt;
        }

        /// <summary>
        /// おもてなしからスケジュールリストを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="syncDays"></param>
        /// <returns></returns>
        public List<BC9L09906OmtnsScheduleModel> GetOmtnsSchedules(string cdKaisya, int syncDays)
        {
            List<BC9L09906OmtnsScheduleModel> OmtnsScheduleModelList = new List<BC9L09906OmtnsScheduleModel>();

            DateTime startDt = DateTime.Now;

            // オンライン終了日の条件リストを作成する
            List<string> dtOnlnEdList = new List<string>();

            // 取得日数分、繰り返す
            for (int i = 0; i <= syncDays; i++)
            {
                DateTime targetDt = startDt.AddDays(i);
                dtOnlnEdList.Add(targetDt.ToString("yyyyMMdd"));
            }

            // DTO -> Model コンバート
            List<BC9L09906TVWL041TDTO> TVWL041TDTOList = this.DbContext.BC9L09906.SelectTVWL041T(cdKaisya, dtOnlnEdList);
            foreach (BC9L09906TVWL041TDTO TVWL041TDTO in TVWL041TDTOList)
            {
                BC9L09906OmtnsScheduleModel OmtnsScheduleModel = new BC9L09906OmtnsScheduleModel();
                OmtnsScheduleModel.CdKaisya = TVWL041TDTO.CdKaisya;
                OmtnsScheduleModel.DtOnlnEd = TVWL041TDTO.DtOnlnEd;
                OmtnsScheduleModel.TmOnlnEd = TVWL041TDTO.TmOnlnEd;
                OmtnsScheduleModel.FlOnlnFail = TVWL041TDTO.FlOnlnFail;
                OmtnsScheduleModel.FlOnlnStop = TVWL041TDTO.FlOnlnStop;
                OmtnsScheduleModel.DtSakusei = TVWL041TDTO.DtSakusei;
                OmtnsScheduleModel.DtKosin = TVWL041TDTO.DtKosin;
                OmtnsScheduleModel.CdSksisya = TVWL041TDTO.CdSksisya;
                OmtnsScheduleModel.CdKsnsya = TVWL041TDTO.CdKsnsya;
                OmtnsScheduleModel.CdSksikino = TVWL041TDTO.CdSksikino;
                OmtnsScheduleModel.CdKsnkino = TVWL041TDTO.CdKsnkino;
                OmtnsScheduleModelList.Add(OmtnsScheduleModel);
            }
            return OmtnsScheduleModelList;
        }

        /// <summary>
        /// 当日のおもてなしのスケジュールを確認する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <returns></returns>
        public bool CheckOnOmtnsSchedule(string cdKaisya)
        {
            bool result = false;
            DateTime nowDt = DateTime.Now;
            string dtOnlnEd = nowDt.ToString("yyyyMMdd");

            try
            {
                BC9L09906TVWL041TDTO TVWL041TDTO = this.DbContext.BC9L09906.SelectTVWL041T(cdKaisya, dtOnlnEd);
                if (TVWL041TDTO != null)
                {
                    // オンライン稼働異常フラグ及び、オンライン終日停止フラグがオフ
                    if (TVWL041TDTO.FlOnlnFail == FL_ONLN_FAIL.Off &&
                        TVWL041TDTO.FlOnlnStop == FL_ONLN_STOP.Off)
                    {
                        // オンライン終了時間が取得出来る
                        if (!string.IsNullOrWhiteSpace(TVWL041TDTO.TmOnlnEd))
                        {
                            DateTime endDt;
                            if (DateTime.TryParseExact(dtOnlnEd + TVWL041TDTO.TmOnlnEd, "yyyyMMddHHmm", null, System.Globalization.DateTimeStyles.None, out endDt))
                            {
                                // 現在時刻が当日のオンライン終了時間以下の場合
                                if (nowDt <= endDt)
                                {
                                    result = true;
                                }
                            }
                            else
                            {
                                throw new Exception(string.Format("TVWL041T のオンライン終了日時が不正です。 CdKaisya:{0}, DtOnlnEd:{1}, TmOnlnEd:{2}", cdKaisya, TVWL041TDTO.DtOnlnEd, TVWL041TDTO.TmOnlnEd));
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }

            return result;
        }
    }
}
