using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Api;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IL3PushNotifyService
    {

        #region prototype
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
        PushResult SendNotifyVisitorChipCopy(string funcId, CommonParameter cmnParam, decimal rtt, int chipNo, string tFloor, string cdTenpoArea, string tableNo, string mode);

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
        /// 退店取消通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cmnKey"></param>
        /// <param name="rtt"></param>
        /// <param name="kbTaiten"></param>
        /// <returns></returns>
        PushResult SendNotifyVisitorTenpoOutCancel(string funcId, CommonParameter cmnParam, decimal rtt, decimal cstmrId, string kbTaiten);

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
        PushResult SendNotifyVisitorPos(string funcId, CommonKey ck, decimal rttId, decimal chipNo, string cdTareaPrev, string cdTareaNext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="cdTareaPrev"></param>
        /// <param name="cdTareaNext"></param>
        /// <param name="cdTableNoNext"></param>
        /// <returns></returns>
        PushResult SendNotifyVisitorPos(string funcId, CommonKey ck, decimal rttId, decimal chipNo, string cdTfloorPrev, string cdTareaPrev, string cdTfloorNext, string cdTareaNext, string cdTableNoNext);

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
        PushResult SendNotifyVisitorDetailUpDate(string funcId, CommonKey cmnKey, decimal rtt, string befTArea, string aftTArea);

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
        /// 作業警告通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="commonParam"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        PushResult SendNotifyWorkWarning(string funcId, CommonParameter commonParam, decimal rttId);
        #endregion

        #region Product

        #region "共通通知"
        /// <summary>
        /// お客様位置移動通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="orgTFloor"></param>
        /// <param name="orgTArea"></param>
        /// <param name="dstTFloor"></param>
        /// <param name="dstTArea"></param>
        /// <returns></returns>
        PushResult SendNotifyVisitorPos(string funcId, CommonParameter cp, decimal rttId, decimal chipNo, string orgTFloor, string orgTArea, string dstTFloor, string dstTArea, string noTable);

        /// <summary>
        /// 退店通知(一式)
        /// </summary>
        /// <param name="funcid"></param>
        /// <param name="cp"></param>
        /// <param name="rtt"></param>
        /// <param name="noChip"></param>
        /// <param name="cstmrId"></param>
        /// <param name="kbTaiten"></param>
        /// <param name="kbRChip"></param>
        void SendNotifyTaiten(string funcid, CommonParameter cp, decimal rtt, decimal noChip, decimal cstmrId, string kbTaiten, string kbRChip);

        /// <summary>
        /// 退店通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="rtt"></param>
        /// <param name="noChip"></param>
        /// <param name="cstmrId"></param>
        /// <param name="kbTaiten"></param>
        /// <returns></returns>
        PushResult SendNotifyVisitorTenpoOut(string funcId, CommonParameter cp, decimal rtt, decimal noChip, decimal cstmrId, string kbTaiten);

        /// <summary>
        /// 作業報告完了通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="rtt"></param>
        /// <param name="noChip"></param>
        /// <param name="reportKbn"> 0:作業完了、1:作業遅延、2:再呈茶指示、3:作業完了(Watch) </param>
        /// <returns></returns>
        PushResult SendNotifyWorkCompletedReport(string funcId, CommonParameter cp, decimal rtt, decimal noChip, string reportKbn);

        /// <summary>
        /// 作業報告完了通知送信(AppleWatch用)
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="rtt"></param>
        /// <param name="noChip"></param>
        /// <param name="reportKbn"> 1：作業完了、2：作業遅延、3：再呈茶 </param>
        /// <returns></returns>
        PushResult SendNotifyWorkCompletedReportWatch(string funcId, CommonParameter cp, decimal rtt, decimal noChip, string reportKbn);

        /// <summary>
        /// メモ変更通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        PushResult SendNotifyMemoModified(string funcId, CommonParameter cp, decimal rtt);
        
        #endregion

        #region 統合管理
        /// <summary>
        /// 担当者紐づけ通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        PushResult SendNotifyVisitorSetSc(string funcId, CommonParameter cp, decimal rttId, bool SetSc);

        /// <summary>
        /// SC在店設定変更通知
        /// </summary>
        PushResult SendNotifyScScheduleSet(string funcId, CommonParameter cmnKey);
        #endregion

        
        #region  外出客リスト
        /// <summary>
        /// 戻時間更新通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        PushResult SendNotifyRetuenTimeUpdate(string funcId, CommonParameter cp, decimal rtt);

        /// <summary>
        /// カギ、駐車エリアコード更新通知
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        PushResult SendNotifyKeyOrLocationUpdate(string funcId, CommonParameter cp, decimal rtt);
        #endregion

        #endregion

    }
}
