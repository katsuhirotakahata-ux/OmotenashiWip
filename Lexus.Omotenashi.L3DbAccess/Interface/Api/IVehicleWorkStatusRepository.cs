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
        List<MC9L30501ChangedHikiwatashiDateDTO> GetChangedHikiwatashi(string kaisyaCd, string tenpoCd);


        /// <summary>
        /// 作業完了予定日時変更取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<MC9L30501ChangedFinishDateDTO> GetChangedFinish(string kaisyaCd, string tenpoCd);


        /// <summary>
        /// 作業実績取得（SMB）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<MC9L30501WorkStatusDTO> GetWorkStatusList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 引渡予定日時更新（おもてなし）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="updateList"></param>
        /// <returns></returns>
        void UpdeteHikiwatashiDate(string kaisyaCd, string tenpoCd, List<string> updateList);

        /// <summary>
        /// 作業状況更新（おもてなし）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="updateList"></param>
        /// <returns></returns>
        void UpdeteWorkStatus(string kaisyaCd, string tenpoCd, List<string> updateList);

        #endregion
    }
}
