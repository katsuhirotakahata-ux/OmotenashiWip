using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface.Views
{
    /// <summary>
    /// 出退勤情報
    /// </summary>
    public interface ISC9L30321Service
    {
        SC9L30321Model GetStaffSchedule(CommonKey ck, string cdSyain);
        int RegistStaffSchedule(CommonKey ck, string cdSyain, string dst, string category, string startDate, string endDate);
    }
}
