using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWashMaster;
using Lexus.Omotenashi.L0Biz.Service;


namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 洗車マスタメンテ
    /// </summary>
    public interface IVehicleWashMasterService
    {
        /// <summary>
        /// 洗車作業時間マスタを検索し、対象時間の作業人数を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="targetTime">対象時間</param>
        /// <returns></returns>
        int GetVehicleWashWorkerCount(string kaisyaCd, string tenpoCd, DateTime targetTime);

        /// <summary>
        /// 洗車作業時間マスタを検索し、時間毎の作業人数を取得する。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="targetTime">対象日</param>
        /// <returns></returns>
        List<NumberofWashWorkInfo> GetNumberofWashWorkList(string kaisyaCd, string tenpoCd, string targetDate);

        /// <summary>
        /// 洗車作業時間マスタと洗車時間枠マスタの内容を洗い替える。
        /// </summary>
        /// <param name="washWorkInfo">洗車作業時間情報</param>
        /// <returns></returns>
        int SetNumberofWashWork(List<NumberofWashWorkInfo> washWorkInfo);

        /// 洗車作業時間情報の排他チェック
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns></returns>
        bool isChangedWashTimeMaster(CommonParameter commonParam, List<WashWorkerNumInfo> washWorkerNum);

        /// <summary>
        /// 洗車作業人数情報の排他チェック
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns></returns>
        bool isChangedWashWorkerNumMaster(CommonParameter commonParam, List<NumberofWashWorkInfo> washWorkInfo);

        /// <summary>
        /// 洗車作業人数マスタ取得
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns></returns>
        List<WashWorkerNumInfo> GetWashWorkerNumList(CommonParameter commonParam);

        /// <summary>
        /// 洗車枠/作業人数登録
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns></returns>
        int SetWashWasterInfo(CommonParameter commonParam, List<NumberofWashWorkInfo> washWorkInfo, List<WashWorkerNumInfo> washWorkerNum);
    }
}
