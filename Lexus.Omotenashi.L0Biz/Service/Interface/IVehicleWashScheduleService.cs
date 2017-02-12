using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IVehicleWashScheduleService
    {
        /// <summary>
        /// 作業完了予定日時取得[洗車＆待ち](AC9L30905)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <returns>作業完了予定日時</returns>
        DateTime GetCarWashWaitSchedule(string kaisyaCd, string tenpoCd, decimal vclCd);

        /// <summary>
        /// 作業完了予定日時取得[洗車＆外出](AC9L30906)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <returns>作業完了予定日時</returns>
        DateTime GetCarWashOutSchedule(string kaisyaCd, string tenpoCd, decimal vclCd);
    }
}
