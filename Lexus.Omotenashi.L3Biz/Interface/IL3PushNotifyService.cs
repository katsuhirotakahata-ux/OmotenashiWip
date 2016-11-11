using Lexus.Omotenashi.L3Biz.Service.Api;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IL3PushNotifyService
    {
        /// <summary>
        /// 満席登録/取消通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cmnKey"></param>
        /// <param name="rtt"></param>
        /// <param name="cdTarea"></param>
        /// <returns></returns>
        PushResult SendNotifyTenpoAreaFull(string funcId, CommonKey cmnKey, int rtt, string cdTarea);

        /// <summary>
        /// 退店登録/取消通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cmnKey"></param>
        /// <param name="rtt"></param>
        /// <param name="kbTaiten"></param>
        /// <returns></returns>
        PushResult SendNotifyVisitorTenpoOut(string funcId, CommonKey cmnKey, int rtt, string kbTaiten);
    }
}
