using System.Collections.Generic;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface.Views
{
    /// <summary>
    /// 出退勤情報
    /// </summary>
    public interface ISC9L30321Service
    {
        /// <summary>
        /// スケジュール取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="cdSyain"></param>
        /// <returns></returns>
        SC9L30321Model GetStaffSchedule(CommonKey ck, string cdSyain);

        /// <summary>
        /// スケジュール登録
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="cdSyain"></param>
        /// <param name="dst"></param>
        /// <param name="category"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        int RegistStaffSchedule(CommonKey ck, string cdSyain, string dst, string category, string startDate, string endDate);
    }
}
