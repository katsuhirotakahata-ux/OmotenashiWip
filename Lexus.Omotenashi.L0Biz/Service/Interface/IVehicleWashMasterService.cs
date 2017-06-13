using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models.VehicleWashMaster;


namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 洗車マスタメンテ
    /// </summary>
    public interface IVehicleWashMasterService
    {
        /// <summary>
        /// 洗車作業人数情報の排他チェック
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns></returns>
        bool isChangedWashMaster(CommonParameter commonParam, List<NumberofWashWorkInfo> washWorkInfo, List<WashWorkerNumInfo> washWorkerNum);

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
