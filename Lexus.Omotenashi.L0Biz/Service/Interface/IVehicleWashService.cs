using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;


namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 洗車計画作成API
    /// </summary>
    public interface IVehicleWashService
    {
        /// <summary>
        /// 洗車予約登録
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdSyain"></param>
        /// <returns></returns>
        //public List<VehicleWashWaitInfo> GetVehicleWashList(VehicleWashReservationInfo info);

        /// <summary>
        /// 洗車待ち時間
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdSyain"></param>
        /// <returns></returns>
        //WashWaitInfo GetWashWaitTime(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 洗車待ち時間
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdSyain"></param>
        /// <returns></returns>
        //WashWaitInfo SetReservationWash(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 洗車待ち車両リスト
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdSyain"></param>
        /// <returns></returns>
        List<WashWaitVehicleInfo> GetVehicleWashList(string cdKaisya, string cdTenpo, string cdSyain);
    }
}
