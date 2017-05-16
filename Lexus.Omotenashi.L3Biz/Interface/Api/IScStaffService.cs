using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.ScStaff;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    /// <summary>
    /// スタッフサービス
    /// </summary>
    public interface IScStaffService
    {

        #region スタッフリスト
        /// <summary>
        /// SCリスト取得
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        List<ScStaffModel> GetStaffData(CommonParameter cp);

        /// <summary>
        /// SCステータス一覧取得
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        List<StaffActionModel> GetStaffAction(CommonParameter cp);

        /// <summary>
        /// 外出時戻り時間リスト取得
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        OutTimeScheduleModel GetOutTimeList(CommonParameter cp);
        #endregion

        #region SC応対
        /// <summary>
        /// SC応対登録
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="sc"></param>
        /// <returns></returns>
        int SetScOutai(CommonParameter cp, decimal rttId, List<SetScInfo> sc);

        /// <summary>
        /// SC応対解除 
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        int SetScOutaiCancel(CommonParameter cp, decimal rttId);
        #endregion

        #region スタッフスケジュール
        /// <summary>
        /// SCステータス更新
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="SyainCd"></param>
        /// <param name="ActionKb"></param>
        /// <param name="ScModoriKb"></param>
        /// <param name="RetTime"></param>
        /// <returns></returns>
        int SetScStatus(CommonParameter cp, string SyainCd, string ActionKb, string ScModoriKb, string RetTime);
        #endregion

    }
}
