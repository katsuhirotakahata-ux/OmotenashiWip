using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Common
{
    public interface IVisitorRepository
    {
        #region シーケンス情報取得
        /// <summary>
        /// 車両移動履歴テーブルの移動SEQ_NOの最大値を取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="txn"></param>
        /// <returns>移動SEQ_NOの最大値</returns>
        int GetMaxTeicyaJissekiRirekiSeqNo(string funcId, string kaisyaCd, string tenpoCd, int rttCd, DbTransaction txn);

         /// <summary>
        /// 呈茶指示履歴テーブルの指示SEQ_NOの最大値を取得
        /// </summary>
        /// <param name="funcId"></param> 
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="seqNo"></param>
        /// <param name="txn"></param>
        /// <returns>指示SEQ_NOの最大値</returns>
        int GetMaxSeqNoSiji(string funcId,
                            string kaisyaCd,
                            string tenpoCd,
                               int rttCd,
                               int seqNo,
                     DbTransaction txn);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="syainCd"></param>
        /// <param name="date"></param>
        /// <param name="txn"></param>
        /// <returns></returns>
        int GetMaxSeqNoStaffSchedule(string funcId,
                                     string kaisyaCd,
                                     string tenpoCd,
                                     string syainCd,
                                     DateTime date,
                                     DbTransaction txn);
        #endregion

        /// <summary>
        /// スタッフ行動マスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        IEnumerable<StaffActionM_DTO> GetStaffActions(string funcId, string cdKaisya, string cdTenpo);

        /// <summary>
        /// スケジュール登録
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="seqNo"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        int InsertStaffSchedule(string kaisyaCd, string tenpoCd, StaffScheduleT_DTO dto);
    }
}
