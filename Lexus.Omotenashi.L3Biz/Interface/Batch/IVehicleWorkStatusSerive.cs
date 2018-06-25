using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3Biz.Models;
using System;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IVehicleWorkStatusSerive
    {
        /// <summary>
        /// 最終更新日時取得処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        void GetLastUpdateDate(CommonKey ck);

        /// <summary>
        /// 最終更新日時設定処理
        /// </summary>
        /// <param name="setDateTime">設定値</param>
        /// <returns></returns>
        void SetLastUpdateDate(DateTime setDateTime);

        /// <summary>
        /// 取得年月日設定処理
        /// </summary>
        /// <param name="setFromDate">設定値</param>
        /// <returns></returns>
        void SetFromDate(string setFromDate);

        /// <summary>
        /// 在店車両情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        void GetInStoreVehicle(CommonKey ck);

        /// <summary>
        /// 作業完了予定日時更新対象取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        List<WorkEndDateModel> GetChangedWorkEnd(CommonKey ck);

        /// <summary>
        /// 作業完了予定日時更新処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        void UpdateChangedWorkEnd(WorkEndDateModel info);


        /// <summary>
        /// 作業実績更新対象取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        List<WorkStatusModel> GetChangedWorkStatus(CommonKey ck);

        /// <summary>
        /// 作業実績更新処理
        /// </summary>
        /// <param name="CommonKey">共通クラス</param>
        /// <param name="WorkStatusModel">更新する作業実績情報モデル</param>
        /// <returns></returns>
        void UpdeteWorkJiSeki(CommonKey ck, WorkStatusModel info);


        /// <summary>
        /// 最新更新日時更新処理
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <returns>終了コード</returns>
        void UpdateLastUpdateDate(CommonKey ck);

        List<string> GetUpdateCdRttList();

        #region セルフ洗車対応

        /// <summary>
        /// 洗車中車両情報リスト取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <returns>洗車中車両情報リスト</returns>
        List<WashingCarInfoModel> GetWashingCarInfoList(CommonKey ck);

        /// <summary>
        /// 1台当たりにかかる時間（分）の取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="washminute">洗車時間（分）</param>
        /// <returns></returns>
        int GetOneCarWashMinute(CommonKey ck, int washminute);

        #endregion
    }
}
