using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IBC9L09906Service
    {
        /// <summary>
        /// ai21スケジュールを利用して、おもてなしスケジュールを更新する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="syncDays"></param>
        void SyncOmtnsSchedules(string cdKaisya, int syncDays);

        /// <summary>
        /// ai21スケジュールを利用して、おもてなしスケジュールを更新する
        /// </summary>
        /// <param name="Ai21ScheduleModelList"></param>
        /// <param name="OmtnsScheduleModelList"></param>
        void SyncOmtnsSchedules(List<BC9L09906Ai21ScheduleModel> Ai21ScheduleModelList, List<BC9L09906OmtnsScheduleModel> OmtnsScheduleModelList);

        /// <summary>
        /// ai21からスケジュールリストを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="syncDays"></param>
        /// <returns></returns>
        List<BC9L09906Ai21ScheduleModel> GetAi21Schedules(string cdKaisya, int syncDays);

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
        /// 当日おもてなしのスケジュールを失敗で更新する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <returns></returns>
        int UpdateOmtnsScheduleToFailure(string cdKaisya);

        /// <summary>
        /// おもてなしからスケジュールリストを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="syncDays"></param>
        /// <returns></returns>
        List<BC9L09906OmtnsScheduleModel> GetOmtnsSchedules(string cdKaisya, int syncDays);

        /// <summary>
        /// 当日のおもてなしのスケジュールを確認する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <returns></returns>
        bool CheckOnOmtnsSchedule(string cdKaisya);
    }
}
