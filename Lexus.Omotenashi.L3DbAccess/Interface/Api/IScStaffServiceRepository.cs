using System;
using System.Collections.Generic;
using System.Data.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.ScStaff;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// スタッフ情報リポジトリ
    /// </summary>
    public interface IScStaffRepository : IL3BaseRepository
    {

        #region スタッフリスト
        /// <summary>
        /// SC社員リスト取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="scPstCode"></param>
        /// <param name="scCode"></param>
        /// <returns></returns>
        List<STAFF_DTO> GetStaffData(string kaisyaCd, string tenpoCd, string scPstCode, string scCode = null);

        /// <summary>
        /// スタッフのステータス一覧取得
        /// </summary>
        /// <returns></returns>
        List<STAFF_ACTION_DTO> GetStaffAction(string kaisyaCd, string tenpoCd);
        #endregion

        #region SC応対
        /// <summary>
        /// 来店通知IDを元に応対SCのリストを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        List<OUTAI_STAFF_DTO> GetOutaiStaffRtt(string kaisyaCd, string tenpoCd, decimal rttId);

        /// <summary>
        /// スタッフを元に応対SCのリストを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        List<OUTAI_STAFF_DTO> GetOutaiStaff(string kaisyaCd, string tenpoCd, string scCode);

        /// <summary>
        /// SC紐づけ解除
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        int SetOutaiStaffCancel(string kaisyaCd, string tenpoCd, decimal rttId);
        #endregion

        #region スタッフスケジュール
        /// <summary>
        /// スタッフのスケジュールを更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        int SetStaffSchedule(string kaisyaCd, string tenpoCd, StaffSchedule2T_DTO dto);

        /// <summary>
        /// スタッフのスケジュールを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        STAFF_SCHEDULE_DTO GetStaffSchedule(string kaisyaCd, string tenpoCd, string scCode);
        #endregion
    }
}
