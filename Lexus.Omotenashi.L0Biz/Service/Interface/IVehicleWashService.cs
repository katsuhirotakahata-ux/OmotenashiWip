using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service;


namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 洗車計画作成API
    /// </summary>
    public interface IVehicleWashService
    {
        /// <summary>
        /// 洗車待ち時間取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdSyain"></param>
        /// <returns></returns>
        int GetWashWaitTime(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 無料洗車予約 + 待ち時間取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        WashWaitInfo SetFreeReservWash(string cdKaisya, string cdTenpo, decimal rttId, decimal cdVcl);

        /// <summary>
        /// 洗車計画と実績テーブルを紐づける
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="cdVcl"></param>
        /// <returns></returns>
        int SetVehicleWashPlanLink(string cdKaisya, string cdTenpo, decimal rttId, decimal cdVcl, bool link);

        /// <summary>
        /// 洗車作業実績の初期化
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        int ClearWorkActualWash(string cdKaisya, string cdTenpo, string ddwashPlan, int noWash);

        /// <summary>
        /// サービス洗車予約(SMB予約用)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdYoyaku"></param>
        /// <param name="cdVcl"></param>
        /// <param name="cdRtt"></param>
        /// <param name="WashCompTime"></param>
        /// <param name="ddSeibiComp"></param>
        /// <param name="tmSeibiComp"></param>
        /// <param name="ddHYotei"></param>
        /// <param name="tmHYotei"></param>
        /// <param name="cdJisekiSt"></param>
        /// <param name="dtDisable"></param>
        /// <param name="flRestore"></param>
        /// <param name="kbSensha"></param>
        /// <returns></returns>
        // おもてなし-1300 add start 項目追加
        //int SetReservWashSMB(string cdKaisya, string cdTenpo, decimal cdYoyaku, decimal cdVcl, decimal? rttId,
        //                     DateTime WashCompTime, string ddSeibiComp, string tmSeibiComp, string ddHYotei, string tmHYotei,
        //                     string CdJisekiSt, DateTime? dtDisable, string flRestore);
        int SetReservWashSMB(string cdKaisya, string cdTenpo, decimal cdYoyaku, decimal cdVcl, decimal? rttId,
                     DateTime WashCompTime, string ddSeibiComp, string tmSeibiComp, string ddHYotei, string tmHYotei,
                     string CdJisekiSt, DateTime? dtDisable, string flRestore, string kbSensha);
        // おもてなし-1300 add end 項目追加
        /// <summary>
        /// サービス洗車予約(預り用)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="div"></param>
        /// <param name="cdVcl"></param>
        /// <param name="cdYoyaku"></param>
        /// <param name="rttId"></param>
        /// <param name="washCompTime"></param>
        /// <returns></returns>
        WashWaitInfo SetReservWashKeep(string cdKaisya, string cdTenpo, string div, decimal cdVcl, decimal? cdYoyaku, decimal? rttId, DateTime washCompTime);

        /// <summary>
        /// サービス洗車予約(詳細用)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="targetDate">対象日時</param>
        /// <returns>null:予約枠が取得できなかった場合</returns>
        WashWaitInfo SetReservDetail(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdYoyaku, DateTime targetDate);

        /// <summary>
        /// 外出時洗車枠取り直し
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <param name="RttId">来店通知ID</param>
        /// <param name="RtDate">外出戻り時間</param>
        /// <returns>洗車待ち時間クラス</returns>
        WashWaitInfo SetReservWashRetake(CommonParameter cp, decimal RttId, DateTime? RtDate);

        /// <summary>
        /// 特急枠取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns>正常終了:0、異常時0以外</returns>
        int SetExpressVehicleWash(string cdKaisya, string cdTenpo, decimal rttId, decimal cdVcl);

        /// <summary>
        /// 予約キャンセル(洗車予約データより)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="washPlan"></param>
        /// <param name="washNo"></param>
        /// <returns></returns>
        int SetReservWashCancel(string cdKaisya, string cdTenpo, decimal cdVcl, string washPlan, int washNo);

        /// <summary>
        /// SMB洗車予約キャンセル
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdVcl"></param>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        int SetReservWashCancelSMB(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdYoyaku);

        /// <summary>
        /// 予約キャンセル(受付完了前の洗車予約を洗車予約データからキャンセルする)
        /// 受付専用処理のため、他での使用禁止(お出迎えと×を押した時の処理)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="washPlan"></param>
        /// <param name="washNo"></param>
        /// <returns></returns>
        int SetReservWashCancelRaiten(string cdKaisya, string cdTenpo, decimal cdVcl, string washPlan, int washNo);

        /// <summary>
        /// 予約キャンセル(予約ID or 来店通知ID)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="div">0:両方、1:予約IDで削除、2:来店通知IDで削除</param>
        /// <param name="cdYoyaku"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        int SetReservWashCancel(string cdKaisya, string cdTenpo, string div, decimal cdVcl, decimal? cdYoyaku, decimal? rttId);

        /// <summary>
        /// 洗車アンドン情報取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        VehicleWashNumberModel GetVehicleWashNumber(string cdKaisya, string cdTenpo);

        
        /// <summary>
        /// 洗車待ち車両リスト
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdSyain"></param>
        /// <param name="kbTanmatsh"></param>
        /// <param name="kbKanryo"></param>
        /// <returns></returns>
        List<WashWaitVehicleInfo> GetVehicleWashList(string cdKaisya, string cdTenpo, string cdSyain, string kbTanmatsh = "0", string kbKanryo = "0");
        //List<WashWaitVehicleInfo> GetVehicleWashList(string cdKaisya, string cdTenpo, string cdSyain, string kbTanmatsh = "0");



        /// <summary>
        /// 拭き上げ待ち車両リスト
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdSyain"></param>
        /// <returns></returns>
        List<WashWaitVehicleInfo> GetVehicleWipeList(string cdKaisya, string cdTenpo, string cdSyain, string kbTanmatsh = "0", string kbKanryo = "0");
        //List<WashWaitVehicleInfo> GetVehicleWipeList(string cdKaisya, string cdTenpo, string cdSyain, string kbTanmatsh = "0");

        /// <summary>
        /// 洗車待ち車両リスト
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdSyain"></param>
        /// <param name="user"></param>
        /// <param name="addNumber"></param>
        /// <returns></returns>
        List<WashVehicleInfo> GetVehicleWashAllList(string cdKaisya, string cdTenpo, string user = null, string addNumber = null);

        /// <summary>
        /// 洗車拭上実績登録
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdVcl"></param>
        /// <param name="rttId"></param>
        /// <param name="cdStatus"></param>
        /// <param name="cdSyain"></param>
        /// <returns></returns>
        int SetResultWash(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId, string cdStatus, string cdSyain);
        
        /// <summary>
        /// 洗車拭上実績登録呼び出し・通知送信
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdVcl"></param>
        /// <param name="rttId"></param>
        /// <param name="cdStatus"></param>
        /// <param name="cdSyain"></param>
        /// <returns></returns>
        int SendResultWash(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId, string cdStatus, string cdSyain);

        /// <summary>
        /// 洗車開始時間と拭上開始時間を算出する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="ddWashPlan">洗車計画日</param>
        /// <param name="dtWorkComp">作業終了予定時間</param>
        /// <returns></returns>
        WorkTimeInfo GetWorkTime(string cdKaisya, string cdTenpo, string ddWashPlan, DateTime dtWorkComp);

        /// <summary>
        /// 洗車開始時間から洗車完了時間を算出する
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="StartTime"></param>
        /// <param name="targetDate"></param>
        /// <returns></returns>
        DateTime GetWorkEndTime(CommonParameter cp, DateTime StartTime, string targetDate);

        /// <summary>
        /// 洗車情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdVcl"></param>
        /// <param name="cdYoyaku"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        List<WashPlanInfo> GetWashPlanInfo(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? cdYoyaku, decimal? rttId);

        /// <summary>
        /// 洗車予約無効化
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="washplan"></param>
        /// <param name="washNo"></param>
        /// <param name="disable"></param>
        /// <returns></returns>
        int SetReservWashDisable(string cdKaisya, string cdTenpo, string washplan, int washNo, bool disable);

        /// <summary>
        /// 洗車有無切替
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="washplan"></param>
        /// <param name="washNo"></param>
        /// <param name="disable"></param>
        /// <returns>更新件数</returns>
        /// <remarks>SetReservWashDisableの改造版。洗車有無を切り替えない場合にエラーとしない点と発生例外を分けている点が異なる。</remarks>
        int SwitchReservWash(string cdKaisya, string cdTenpo, string washplan, int washNo, bool disable);

        /// <summary>
        /// 現在枠の洗車計画を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        NowWashPlanInfo GetNowWashPlanInfo(CommonParameter cp, decimal rttId);

        /// <summary>
        /// 洗車計画をdecimalにコンバート
        /// </summary>
        /// <param name="washPlan"></param>
        /// <param name="washNo"></param>
        /// <returns></returns>
        decimal ecodeWashPlan(ConvertWashPlan data);

        /// <summary>
        /// セルフ洗車/サービス洗車一覧取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="washTime"></param>
        /// <returns></returns>
        WashWaitList GetSelfAndServiceVechileWashInfoList(string cdKaisya, string cdTenpo, int washTime);
    }
}
