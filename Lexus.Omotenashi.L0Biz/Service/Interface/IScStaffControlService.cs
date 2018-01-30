using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IScStaffControlService
    {
        /// <summary>
        /// SC応対スタッフ解除
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="scCode"></param>
        /// <returns></returns>
        List<decimal> SetScOutaiStaffCancel(CommonParameter cp, string scCode);

        /// <summary>
        /// SC応対解除 
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        int SetScOutaiCancel(CommonParameter cp, decimal rttId);
        
        #region スタッフスケジュール
        /// <summary>
        /// スタッフのスケジュールを更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        int SetStaffSchedule(CommonParameter cp, STAFF_SCHEDULE2T_DTO dto);
        #endregion
    }
}
