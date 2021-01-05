using System;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.BC9L09906Common.MVCUtil;
using Lexus.Omotenashi.BC9L09906Common.Util;
using Lexus.Omotenashi.BC9L09906Biz.Models;
using Lexus.Omotenashi.BC9L09906Biz.Interface;
using Lexus.Omotenashi.BC9L09906Biz.Service;
using Lexus.Omotenashi.BC9L09906DBAccess;
using Lexus.Omotenashi.BC9L09906DBAccess.DTO;

using FL_ONLN_FAIL = Lexus.Omotenashi.BC9L09906Common.Constant.L0Constant.TVWL041TConst.FL_ONLN_FAIL;
using FL_ONLN_STOP = Lexus.Omotenashi.BC9L09906Common.Constant.L0Constant.TVWL041TConst.FL_ONLN_STOP;

namespace Lexus.Omotenashi.BC9L09906Biz
{
    #region サービスコンテキスト
    public partial class BC9L09906ServiceContext : BaseServiceContext
    {
        private IBC9L09906Service _BC9L09906Service = null;
        public IBC9L09906Service BC9L09906Service
        {
            get { return _BC9L09906Service ?? (_BC9L09906Service = new BC9L09906Service(this)); }
        }
    }
    #endregion
}

namespace Lexus.Omotenashi.BC9L09906Biz.Service
{
    public class BC9L09906Service : BaseService<BC9L09906ServiceContext, BC9L09906DbAccessContext>, IBC9L09906Service
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public BC9L09906Service(BC9L09906ServiceContext context)
            : base(context)
        {
        }

        /// <summary>
        /// システムの終了コード(ai21データ不足)
        /// </summary>
        private static readonly Int32 EXIT_CODE_AI21_NO_RECORD = 4000;

        /// <summary>
        /// ai21スケジュールを利用して、おもてなしスケジュールを更新する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="model"></param>
        public void SyncOmtnsSchedules(string cdKaisya, BC9L09906Model model)
        {
            // ai21から同期対象日数分のスケジュールリストを取得する
            List<BC9L09906Ai21ScheduleModel> Ai21ScheduleModelList = GetAi21Schedules(cdKaisya, model);
            if (Ai21ScheduleModelList == null)
            {
                // ai21からスケジュールリストが取得できなかった場合は次のくり返しへ。
                return;
            }

            // おもてなしからスケジュールリストを取得する
            List<BC9L09906OmtnsScheduleModel> OmtnsScheduleModelList = GetOmtnsSchedules(cdKaisya, model.BatchSyncDays);

            // ai21スケジュールリストを利用して、おもてなしスケジュールリストを同期する
            SyncOmtnsSchedules(Ai21ScheduleModelList, OmtnsScheduleModelList);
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
                Log.Info(string.Format("ai21非稼働状態制御(取込) ai21運用情報(おもてなし)取込開始 cdKaisya:{0}, DtOnlnEd:{1}, TmOnlnEd:{2}, FlOnlnStop:{3}", Ai21ScheduleModel.CdKaisya, Ai21ScheduleModel.DtOnlnEd, Ai21ScheduleModel.TmOnlnEd, Ai21ScheduleModel.FlOnlnStop));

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
                    this.DbContext.BC9L09906Repository.InsertTVWL041T(TVWL041TDTO);

                }
                else
                {
                    // Update
                    TVWL041TDTO = new BC9L09906TVWL041TDTO();
                    TVWL041TDTO.CdKaisya = OmtnsScheduleModel.CdKaisya;
                    TVWL041TDTO.DtOnlnEd = OmtnsScheduleModel.DtOnlnEd;
                    TVWL041TDTO.TmOnlnEd = Ai21ScheduleModel.TmOnlnEd;
                    TVWL041TDTO.FlOnlnFail = Ai21ScheduleModel.FlOnlnFail;
                    TVWL041TDTO.FlOnlnStop = Ai21ScheduleModel.FlOnlnStop;
                    this.DbContext.BC9L09906Repository.UpdateTVWL041T(TVWL041TDTO);
                }
            }
        }

        /// <summary>
        /// ai21から同期対象日数分のスケジュールリストを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public List<BC9L09906Ai21ScheduleModel> GetAi21Schedules(string cdKaisya, BC9L09906Model model)
        {
            // リトライ回数をモデルから変数へ代入
            int retryCnt = model.RetryCount;

            DateTime startDt = DateTime.Now;
            DateTime endDt = startDt.AddDays(model.BatchSyncDays);

            // くり返しの際に変更する可能性があるため startDt をコピーしておく
            DateTime startDtCopy = startDt;

            Log.Info(string.Format("ai21非稼働状態制御(取込) 本社日中運用パターン情報DB(ai21)取得開始 cdKaisya:{0}", cdKaisya));

            // ai21の本社日中運用パターン情報DBを取得
            List<BC9L09906TBWP001MDTO> TBWP001MDTOList = this.DbContext.BC9L09906Repository.SelectTBWP001M(cdKaisya, model.TnsLstnrErrCode, ref retryCnt);
            if (TBWP001MDTOList.Count == 0)
            {
                if (model.CdKaisyaIsMultiple == false)
                {
                    // 該当会社コードが複数設定されていない場合
                    Exception e = new Exception(string.Format("ai21からスケジュール情報(TBWP001M)が取得できませんでした。 CD_KAISYA:{0}", cdKaisya));
                    e.Data.Add("ExitCode", EXIT_CODE_AI21_NO_RECORD);
                    throw e;
                }
                else
                {
                    // 該当会社コードが複数設定されている場合、リトライ回数をモデルにセットし null を返して次のくり返しへ
                    model.RetryCount = retryCnt;
                    return null;
                }
            }

            // ai21の本社自動運転情報DBを1レコード・1月分ずつ取得
            List<BC9L09906TBZS001MDTO> TBZS001MDTOList = new List<BC9L09906TBZS001MDTO>();
            BC9L09906TBZS001MDTO TBZS001MDTO = null;
            do
            {
                Log.Info(string.Format("ai21非稼働状態制御(取込) 本社自動運転情報DB(ai21)取得開始 cdKaisya:{0}, year:{1}, month:{2}", cdKaisya, startDt.Year, startDt.Month));

                TBZS001MDTO = this.DbContext.BC9L09906Repository.SelectTBZS001M(cdKaisya, startDt.Year, startDt.Month, model.TnsLstnrErrCode, ref retryCnt);

                // 対象のレコードが取得出来なかった場合
                if (TBZS001MDTO == null)
                {
                    if (model.CdKaisyaIsMultiple == false)
                    {
                        // 該当会社コードが複数設定されていない場合
                        Exception e = new Exception(string.Format("ai21からスケジュール情報(TBZS001M)が取得できませんでした。 CD_KAISYA:{0}, NU_SEIREKI:{1}, NU_TUKI:{2}", cdKaisya, startDt.Year, startDt.Month));
                        e.Data.Add("ExitCode", EXIT_CODE_AI21_NO_RECORD);
                        throw e;
                    }
                    else
                    {
                        // 該当会社コードが複数設定されている場合 、リトライ回数をモデルにセットし null を返して次のくり返しへ
                        model.RetryCount = retryCnt;
                        return null;
                    }
                }
                TBZS001MDTOList.Add(TBZS001MDTO);

                // 開始日付に1ヶ月を加算する
                startDt = startDt.AddMonths(1);
            }
            // 開始年月が終了年月以下の(年または月またぎ)場合は繰り返し
            while (int.Parse(startDt.ToString("yyyyMM")) <= int.Parse(endDt.ToString("yyyyMM")));

            // くり返しを考慮しリトライ回数をモデルにセット
            model.RetryCount = retryCnt;

            // コピーしておいた startDt 元の状態に戻す
            startDt = startDtCopy;

            // 同期対象日数分のai21スケジュールモデルを作成する
            List<BC9L09906Ai21ScheduleModel> Ai21ScheduleModelList = new List<BC9L09906Ai21ScheduleModel>();
            for (int i = 0; i <= model.BatchSyncDays; i++)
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
            Log.Info(string.Format("ai21非稼働状態制御(取込) ai21スケジュールモデル作成 cdKaisya:{0}, targetDt:{1}", cdKaisya, targetDt.ToString("yyyyMMdd")));

            BC9L09906Ai21ScheduleModel Ai21ScheduleModel = new BC9L09906Ai21ScheduleModel();

            // 年と月で TBZS001MDTOList を特定する
            BC9L09906TBZS001MDTO TBZS001MDTO = TBZS001MDTOList.Where(n => n.CdKaisya == cdKaisya &&
                n.NuSeireki == targetDt.Year.ToString() && n.NuTuki == targetDt.Month.ToString()).FirstOrDefault();
            if (TBZS001MDTO == null)
            {
                throw new Exception(string.Format("TBZS001Mリストからレコードの取得に失敗しました。 CdKaisya:{0}, NuSeireki:{1}, NuTuki:{2}", cdKaisya, targetDt.Year, targetDt.Month));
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
                    throw new Exception(string.Format("TBWP001Mリストからレコードの取得に失敗しました。 CdKaisya:{0}, MjPattren:{1}", cdKaisya, dayPattern));
                }

                int work;
                if (string.IsNullOrWhiteSpace(TBWP001MDTO.TmJiduntnk) || !int.TryParse(TBWP001MDTO.TmJiduntnk, out work))
                {
                    throw new Exception(string.Format("TBWP001Mから取得した自動運転開始時間が不正です。 CdKaisya:{0}, MjPattren:{1}, TmJiduntnk:{2}", cdKaisya, dayPattern, TBWP001MDTO.TmJiduntnk));
                }

                // パターンから自動運転開始時間をオンライン終了時間にセットする
                Ai21ScheduleModel.TmOnlnEd = TBWP001MDTO.TmJiduntnk;
            }

            return Ai21ScheduleModel;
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

            Log.Info(string.Format("ai21非稼働状態制御(取込) ai21運用情報(おもてなし)取得開始 cdKaisya:{0}, startDt:{1}, syncDays:{2}", cdKaisya, startDt.ToString("yyyyMMdd"), syncDays));

            // オンライン終了日の条件リストを作成する
            List<string> dtOnlnEdList = new List<string>();

            // 取得日数分、繰り返す
            for (int i = 0; i <= syncDays; i++)
            {
                DateTime targetDt = startDt.AddDays(i);
                dtOnlnEdList.Add(targetDt.ToString("yyyyMMdd"));
            }

            // DTO -> Model コンバート
            List<BC9L09906TVWL041TDTO> TVWL041TDTOList = this.DbContext.BC9L09906Repository.SelectTVWL041T(cdKaisya, dtOnlnEdList);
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
        /// おもてなしDBのai21運用情報を設定値「代表会社コード」と同一のレコードに集約する
        /// </summary>
        /// <param name="model"></param>
        public void SummarizeOmtnsSchedules(BC9L09906Model model)
        {
            DateTime startDt = DateTime.Now;

            // バッチの同期対象日数分のくり返し
            for (int i = 0; i <= model.BatchSyncDays; i++)
            {
                DateTime targetDt = startDt.AddDays(i);
                string targetDtStr = targetDt.ToString("yyyyMMdd");

                Log.Info(string.Format("ai21非稼働状態制御(取込) ai21運用情報(おもてなし)集約開始 targetDtStr:{0}", targetDtStr));

                // おもてなしのai21運用情報の件数をチェックする
                if (this.DbContext.BC9L09906Repository.CountTVWL041T(model.CdKaisyaAry, targetDtStr) == 0)
                {
                    // 集約の対象が0件の場合はエラーとする。
                    string cdKaisya = string.Join(",", model.CdKaisyaAry);
                    Exception e = new Exception(string.Format("ai21からスケジュール情報が取得できていませんでした。 cdKaisya:{0}, targetDtStr:{1}", cdKaisya, targetDtStr));
                    e.Data.Add("ExitCode", EXIT_CODE_AI21_NO_RECORD);
                    throw e;
                }

                // おもてなしDBのai21運用情報から有効なオンライン終了時間の最小値を取得する
                int? minTmOnlnEd = this.DbContext.BC9L09906Repository.SelectTVWL041TMinTmOnlnEd(model.CdKaisyaAry, targetDtStr);

                Log.Info(string.Format("ai21非稼働状態制御(取込) ai21運用情報(おもてなし)オンライン終了時間の最小値取得 minTmOnlnEd:{0}", minTmOnlnEd));

                // おもてなしDBのai21運用情報を設定値「代表会社コード」と同一のレコードに集約する
                SummarizeOmtnsSchedule(model.CdKaisyaTop, targetDtStr, minTmOnlnEd);
            }
        }

        /// <summary>
        /// おもてなしDBのai21運用情報を設定値「代表会社コード」と同一のレコードに集約する
        /// </summary>
        /// <param name="cdKaisyaTop"></param>
        /// <param name="targetDtStr"></param>
        /// <param name="minTmOnlnEd"></param>
        public void SummarizeOmtnsSchedule(string cdKaisyaTop, string targetDtStr, int? minTmOnlnEd)
        {
            // おもてなしDBのai21運用情報から設定値「代表会社コード」と同一のレコードを取得する
            BC9L09906TVWL041TDTO TVWL041TDTO = this.DbContext.BC9L09906Repository.SelectTVWL041T(cdKaisyaTop, targetDtStr);

            Log.Info(string.Format("ai21非稼働状態制御(取込) ai21運用情報(おもてなし)代表会社コードと同一のレコードを集約 cdKaisyaTop:{0}, targetDtStr:{1}", cdKaisyaTop, targetDtStr));

            if (TVWL041TDTO != null)
            {
                // レコードを取得出来た場合、おもてなしDBの「ai21運用情報」を更新する
                if (minTmOnlnEd != null)
                {
                    TVWL041TDTO.TmOnlnEd = minTmOnlnEd.ToString();
                    TVWL041TDTO.FlOnlnStop = FL_ONLN_STOP.Off;
                }
                else
                {
                    // オンライン終了時間の最小値が取得出来なかった場合、オンライン終日停止とする
                    TVWL041TDTO.TmOnlnEd = "";
                    TVWL041TDTO.FlOnlnStop = FL_ONLN_STOP.On;
                }
                TVWL041TDTO.FlOnlnFail = FL_ONLN_FAIL.Off;
                this.DbContext.BC9L09906Repository.UpdateTVWL041T(TVWL041TDTO);
            }
            else
            {
                // レコードを取得出来なかった場合、おもてなしDBに「ai21運用情報」を挿入する
                TVWL041TDTO = new BC9L09906TVWL041TDTO();
                if (minTmOnlnEd != null)
                {
                    TVWL041TDTO.TmOnlnEd = minTmOnlnEd.ToString();
                    TVWL041TDTO.FlOnlnStop = FL_ONLN_STOP.Off;
                }
                else
                {
                    // オンライン終了時間の最小値が取得出来なかった場合、オンライン終日停止とする
                    TVWL041TDTO.TmOnlnEd = "";
                    TVWL041TDTO.FlOnlnStop = FL_ONLN_STOP.On;
                }
                TVWL041TDTO.CdKaisya = cdKaisyaTop;
                TVWL041TDTO.DtOnlnEd = targetDtStr;
                TVWL041TDTO.FlOnlnFail = FL_ONLN_FAIL.Off;
                this.DbContext.BC9L09906Repository.InsertTVWL041T(TVWL041TDTO);
            }
        }
    }
}
