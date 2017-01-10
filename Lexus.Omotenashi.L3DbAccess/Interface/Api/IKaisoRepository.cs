using System;
using System.Data.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// 回送
    /// </summary>
    public interface IKaisoRepository : IL3BaseRepository
    {
        /// <summary>
        /// 回送(指示/取消)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="idVehicle"></param>
        /// <param name="siji"></param>
        /// <param name="orgParkingArea"></param>
        /// <param name="dstParkingArea"></param>
        /// <param name="nowTime"></param>
        int SetKaisoSiji(string cdKaisya, decimal idVehicle, string siji, string orgParkingArea, string dstParkingArea, DateTime nowTime);

        /// <summary>
        /// 回送履歴登録(指示/取消)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="idVehicle"></param>
        /// <param name="rtt"></param>
        /// <param name="siji"></param>
        /// <param name="orgParkingArea"></param>
        /// <param name="dstParkingArea"></param>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        int SetKaisoSijiHistory(string cdKaisya, string cdTenpo, decimal idVehicle, decimal? rtt, string siji, string orgParkingArea, string dstParkingArea, DateTime nowTime);
    }
}
