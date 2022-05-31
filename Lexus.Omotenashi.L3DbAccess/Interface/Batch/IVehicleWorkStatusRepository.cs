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

        #region 在店車両取得
        /// <summary>
        /// 在店中車両取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="fromDate"></param>
        /// <returns></returns>
        List<InStoreVehicleDTO> GetInStoreVehicleList(string kaisyaCd, string tenpoCd, string fromDate);

        #endregion 在店車両取得

        #region 作業状況登録
        /// <summary>
        /// 作業完了予定日時取得(SMB)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<ChangedWorkEndDateDTO> GetWorkEndDateTime(string kaisyaCd, string tenpoCd, List<string> cdSMBYoyakuList);

        /// <summary>
        /// 作業実績取得（SMB）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<WorkStatusSMBDTO> GetWorkStatusSMBList(string kaisyaCd, string tenpoCd, List<string> cdSMBYoyakuList);

        
        /// <summary>
        /// 作業実績更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="maintStDt"></param>
        /// <param name="maintEndDt"></param>
        /// <param name="maintStatCd"></param>
        /// <param name="sttsWorkCd"></param>
        /// <returns></returns>maintEndDt
        void UpdeteWorkJiSeki(string kaisyaCd, string tenpoCd, string vclCd, DateTime maintStDt, DateTime? maintEndDt, string maintStatCd, string sttsWorkCd);

        /// <summary>
        /// 他シス連携最新更新日時取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="CdSrcSys"></param>
        /// <returns></returns>
        RenkeiDTO GetLastestUpdate(string kaisyaCd, string tenpoCd, int CdSrcSys);

        /// <summary>
        /// SMB最新更新日時更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        void UpdateLastUpdate(string kaisyaCd, string tenpoCd, int CdSrcSys, DateTime? DtLastUpdate);

        /// <summary>
        /// 洗車中車両情報リスト取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<WashingCarInfoDTO> GetWashingCarInfoList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 1台当たりにかかる時間（分）の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="washminute">洗車時間（分）</param>
        /// <returns></returns>
        int GetOneCarWashMinute(string kaisyaCd, string tenpoCd, int washminute);


        #endregion
    }
}
