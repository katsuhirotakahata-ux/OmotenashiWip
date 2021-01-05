using System;
using System.Collections.Generic;
using Lexus.Omotenashi.BC9L09906DBAccess.DTO;
using Lexus.Omotenashi.BC9L09906Biz.Models;

namespace Lexus.Omotenashi.BC9L09906Biz.Interface
{
    public interface IBC9L09906Service
    {
        /// <summary>
        /// ai21スケジュールを利用して、おもてなしスケジュールを更新する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="model"></param>
        void SyncOmtnsSchedules(string cdKaisya, BC9L09906Model model);

        /// <summary>
        /// ai21スケジュールを利用して、おもてなしスケジュールを更新する
        /// </summary>
        /// <param name="Ai21ScheduleModelList"></param>
        /// <param name="OmtnsScheduleModelList"></param>
        void SyncOmtnsSchedules(List<BC9L09906Ai21ScheduleModel> Ai21ScheduleModelList, List<BC9L09906OmtnsScheduleModel> OmtnsScheduleModelList);

        /// <summary>
        /// ai21から同期対象日数分のスケジュールリストを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        List<BC9L09906Ai21ScheduleModel> GetAi21Schedules(string cdKaisya, BC9L09906Model model);

        /// <summary>
        /// ai21からスケジュールを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="targetDt"></param>
        /// <param name="TBWP001MDTOList"></param>
        /// <param name="TBZS001MDTOList"></param>
        /// <returns></returns>
        BC9L09906Ai21ScheduleModel GetAi21Schedule(string cdKaisya, DateTime targetDt, List<BC9L09906TBWP001MDTO> TBWP001MDTOList, List<BC9L09906TBZS001MDTO> TBZS001MDTOList);

        /// <summary>
        /// おもてなしからスケジュールリストを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="syncDays"></param>
        /// <returns></returns>
        List<BC9L09906OmtnsScheduleModel> GetOmtnsSchedules(string cdKaisya, int syncDays);

        /// <summary>
        // おもてなしDBのai21運用情報を設定値「代表会社コード」と同一のレコードに集約する
        /// </summary>
        /// <param name="model"></param>
        void SummarizeOmtnsSchedules(BC9L09906Model model);

        /// <summary>
        // おもてなしDBのai21運用情報を設定値「代表会社コード」と同一のレコードに集約する
        /// </summary>
        /// <param name="cdKaisyaTop"></param>
        /// <param name="targetDtStr"></param>
        /// <param name="minTmOnlnEd"></param>
        void SummarizeOmtnsSchedule(string cdKaisyaTop, string targetDtStr, int? minTmOnlnEd);
    }
}
