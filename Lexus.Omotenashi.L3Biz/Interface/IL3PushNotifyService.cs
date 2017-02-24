using System.Collections.Generic;
using Lexus.Omotenashi.L3Biz.Service.Api;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IL3PushNotifyService
    {
        /// <summary>
        /// 担当者紐づけ通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        PushResult SendNotifyVisitorSetSc(string funcId, CommonKey ck, decimal rttId);

        /// <summary>
        /// SC在店設定変更通知
        /// </summary>
        PushResult SendNotifyScScheduleSet(string funcId, CommonKey cmnKey);

        /// <summary>
        /// チップコピー通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cmnKey"></param>
        /// <param name="rtt"></param>
        /// <param name="cdTenpoArea"></param>
        /// <returns></returns>
        PushResult SendNotifyVisitorChipCopy(string funcId, CommonKey cmnKey, decimal rtt, string cdTenpoArea);

        /// <summary>
        /// 満席登録/取消通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cmnKey"></param>
        /// <param name="rtt"></param>
        /// <param name="cdTarea"></param>
        /// <returns></returns>
        PushResult SendNotifyTenpoAreaFull(string funcId, CommonKey cmnKey, string cdTarea);

        /// <summary>
        /// 呈茶通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cmnKey"></param>
        /// <param name="rtt"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        PushResult SendNotifyTeicya(string funcId, CommonKey cmnKey, decimal rtt, decimal chipNo);

        /// <summary>
        /// 退店登録通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cmnKey"></param>
        /// <param name="rtt"></param>
        /// <param name="kbTaiten"></param>
        /// <returns></returns>
        PushResult SendNotifyVisitorTenpoOut(string funcId, CommonKey cmnKey, decimal rtt, decimal noChip, decimal cstmrId, string kbTaiten);

        /// <summary>
        /// 退店取消通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cmnKey"></param>
        /// <param name="rtt"></param>
        /// <param name="kbTaiten"></param>
        /// <returns></returns>
        PushResult SendNotifyVisitorTenpoOutCancel(string funcId, CommonKey cmnKey, decimal rtt, decimal cstmrId, string kbTaiten);

        /// <summary>
        /// 店内お客様位置通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="cdTareaPrev"></param>
        /// <param name="cdTareaNext"></param>
        /// <returns></returns>
        PushResult SendNotifyVisitorPos(string funcId, CommonKey ck, decimal rttId, decimal? idVehicle, decimal chipNo, string cdTareaPrev, string cdTareaNext);
        /// <summary>
        /// TODO通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        PushResult SendNotifyTodo(string funcId, CommonKey ck, decimal rttId);
        /// <summary>
        /// お客様詳細画面 - 更新ボタン押下時の通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cmnKey"></param>
        /// <param name="rtt"></param>
        /// <param name="befTArea"></param>
        /// <param name="aftTArea"></param>
        /// <returns></returns>
        PushResult SendNotifyVisitorDetailUpDate(string funcId, CommonKey cmnKey, decimal rtt, string befTArea, string aftTArea, decimal? idVehicle);
        
        /// <summary>
        /// 洗車拭上通知
        /// </summary>
        /// <param name="funcId">機能ID</param>
        /// <param name="ck">共通キー</param>
        /// <param name="statusCd">ステイタス</param>
        /// <param name="rttId">来店通知</param>
        /// <returns></returns>
        PushResult SendNotifyCarWashWipeUp(string funcId, CommonKey ck, string statusCd, decimal rttId);

        /// <summary>
        /// 作業状況通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cmnKey"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        PushResult SendNotifyVehicleWorkStatus(string funcId, CommonKey ck, List<string> rttIdList);

        /// <summary>
        /// ＳＭＢ洗車予約通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cmnKey"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        PushResult SendNotifySMBCarWashReservation(string funcId, CommonKey ck);

        /// <summary>
        /// 車両エリア更新
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="vclId">車両ID</param>
        /// <returns></returns>
        PushResult SendNotifyVehiclePos(string funcId, CommonKey ck, decimal vclId);
        /// <summary>
        /// 回送応対通知(対Watch)込
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="vclId"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        PushResult SendNotifyKaisoAnswerWatch(string funcId, CommonKey ck, decimal vclId, string syainCd);
        /// <summary>
        /// 駐車不可台数設定通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="vclId"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        PushResult SendNotifyParkingDisable(string funcId, CommonKey ck);
        /// <summary>
        /// 回送指示通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <returns></returns>
        PushResult SendNotifyKaisoOrder(string funcId, CommonKey ck, decimal vclId);
        /// <summary>
        /// 回送指示キャンセル通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <returns></returns>
        PushResult SendNotifyKaisoOrderCancel(string funcId, CommonKey ck, decimal vclId);
        /// <summary>
        /// 納車通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        PushResult SendNotifyVehicleDelivery(string funcId, CommonKey ck, decimal vclId);
        /// <summary>
        /// 回送応対取消通知(対Watch)込
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        PushResult SendNotifyKaisoCancelWatch(string funcId, CommonKey ck, decimal vclId);
        /// <summary>
        /// 回送完了通知(対Watch)込
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="vclId"></param>
        /// <param name="pAreaCd"></param>
        /// <returns></returns>
        PushResult SendNotifyKaisoCompleteWatch(string funcId, CommonKey ck, decimal vclId, string pAreaCd);
    }
}
