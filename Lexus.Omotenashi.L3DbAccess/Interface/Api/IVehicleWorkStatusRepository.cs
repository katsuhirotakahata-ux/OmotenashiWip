using System;
using System.Data.Common;
using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// 作業状況APIリポジトリ
    /// </summary>
    public interface IVehicleWorkStatusRepository : IL3BaseRepository
    {

        #region 作業状況登録
        /// <summary>
        /// 引渡予定日時変更取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<MC9L30501ChangedHikiwatashiDateDTO> GetChangedHikiwatashi(string kaisyaCd, string tenpoCd, DateTime? lastUpdateDt);


        /// <summary>
        /// 作業完了予定日時変更取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<MC9L30501ChangedWorkEndDateDTO> GetChangedWorkEnd(string kaisyaCd, string tenpoCd, DateTime? lastUpdateDt);


        /// <summary>
        /// 作業実績取得（SMB）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<MC9L30501WorkStatusDTO> GetWorkStatusList(string kaisyaCd, string tenpoCd, DateTime? lastUpdateDt);

#if false
        /// <summary>
        /// 作業状況更新（おもてなし）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="updateList"></param>
        /// <returns></returns>
        void UpdeteWorkStatus(string kaisyaCd, string tenpoCd, List<string> updateList);
#endif

        /// <summary>
        /// 作業状況更新（おもてなし）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="workStatus"></param>
        /// <returns></returns>
        void UpdeteWorkStatus(string kaisyaCd, string tenpoCd, string vclCd, string workStatus);

        /// <summary>
        /// 作業実績更新（おもてなし）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="workJiseki"></param>
        /// <returns></returns>
        void UpdeteWorkJiSeki(string kaisyaCd, string tenpoCd, string vclCd, string workJiseki);

        /// <summary>
        /// 他シス連携最新更新日時取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="CdSrcSys"></param>
        /// <returns></returns>
        MC9L30501RenkeiDTO GetLastestUpdate(string kaisyaCd, string tenpoCd, int CdSrcSys);

        /// <summary>
        /// SMB最新更新日時取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        MC9L30501SMBRenkeiDTO GetLastestUpdateSMB(string kaisyaCd, string tenpoCd, DateTime? DtLastUpdate);

        /// <summary>
        /// SMB最新更新日時取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        void UpdateLastUpdate(string kaisyaCd, string tenpoCd, int CdSrcSys, DateTime? DtLastUpdate);

        #endregion
    }
}
