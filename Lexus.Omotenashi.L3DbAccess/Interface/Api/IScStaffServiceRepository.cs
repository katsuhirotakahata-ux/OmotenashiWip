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

    }
}
