using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVehicleWashRepository
    {
        #region
        /// <summary>
        /// 来店通知IDから来店情報を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        TVWL240V_DTO GetRttInfo(string kaisyaCd, string tenpoCd, decimal rttId);

        /// <summary>
        /// 来店通知IDから来店情報を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        TVWL240V_DTO GetRttInfoYoyaku(string kaisyaCd, string tenpoCd, decimal cdYoyaku);
        #endregion

        #region 洗車予定を取得する
        /// <summary>
        /// 来店通知IDを元に洗車計画情報を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        TVWL315T_DTO GetVehicleWashPlanRtt(string kaisyaCd, string tenpoCd, decimal rttId);

        /// <summary>
        /// 来店通知IDを元に洗車計画情報を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        TVWL315T_DTO GetVehicleWashPlanYoyaku(string kaisyaCd, string tenpoCd, decimal cdYoyaku);

        /// <summary>
        /// 洗車計画から洗車計画情報を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="ddWashPlan"></param>
        /// <param name="noWash"></param>
        /// <returns></returns>
        TVWL315T_DTO GetVehicleWashPlan(string kaisyaCd, string tenpoCd, string ddWashPlan, int noWash);

        /// <summary>
        /// 予約IDまたは来店通知に紐づく洗車計画を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        List<TVWL315T_DTO> GetVehicleWashPlanRttOrYoyaku(string kaisyaCd, string tenpoCd, decimal? rttId, decimal? cdYoyaku);
        #endregion

        #region 洗車予定変更
        /// <summary>
        /// 作業完了時間変更
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="workComp"></param>
        /// <param name="ddWashPlan"></param>
        /// <param name="noWash"></param>
        /// <returns></returns>
        int UpdateReservWorkComp(string kaisyaCd, string tenpoCd, string washPlan, int washNo, DateTime workComp, string SCSupport, string ddWashPlan, int noWash);

        /// <summary>
        /// 特急設定処理
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="washPlan"></param>
        /// <param name="washNo"></param>
        /// <returns></returns>
        int UpdateReservExpress(string kaisyaCd, string tenpoCd, string washPlan, int washNo);
        #endregion

        #region 洗車実績取得
        /// <summary>
        /// 来店通知から洗車実績を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        TVWL313T_DTO GetVehicleWashActual(string kaisyaCd, string tenpoCd, decimal cdVcl, decimal rttId);
        #endregion

        #region 洗車計画紐づけ
        /// <summary>
        /// 車両ステータスに洗車計画を紐づける
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="washPlan"></param>
        /// <param name="noWash"></param>
        /// <param name="rttId"></param>
        /// <param name="Link"></param>
        /// <returns></returns>
        int SetVehicleStatusLinkWashPlan(string kaisyaCd, decimal vclCd, string washPlan, int? noWash, bool Link);

        /// <summary>
        /// 車両実績に洗車計画を紐づける
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="noWorkAct"></param>
        /// <param name="washPlan"></param>
        /// <param name="noWash"></param>
        /// <param name="Link"></param>
        /// <returns></returns>
        int SetVehicleActualLinkWashPlan(string kaisyaCd, decimal vclCd, int noWorkAct, string washPlan, int? noWash, bool Link);
        #endregion

        /// <summary>
        /// 予約IDを採番する
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        int GetMaxWashNoAssign(string kaisyaCd, string tenpoCd, string ddWashPlan);

        /// <summary>
        /// 作業実績番号を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="cdVcl"></param>
        /// <returns></returns>
        //int? GetNowWorkActNo(string kaisyaCd, decimal cdVcl);
        int GetVehicleMaxActual(string kaisyaCd, decimal cdVcl, decimal rttId);


        /// <summary>
        /// 予約が車両実績と紐づいているか確認し作業実績番号を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="cdVcl"></param>
        /// <param name="ddWarkPlan"></param>
        /// <param name="WorkNo"></param>
        /// <returns></returns>
        int? GetNowWashPlanWorkActNo(string kaisyaCd, decimal cdVcl, string ddWarkPlan, int WorkNo);

        /// <summary>
        /// 予約を登録する
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        int SetReserv(TVWL315T_DTO data);

        /// <summary>
        /// 予約を更新する
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        int UpdateReserv(TVWL315T_DTO dto);

        /// <summary>
        /// 作業実績を更新する
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        int UpdateWorkActual(string kaisyaCd, string tenpoCd, decimal yoyakuId, string beforePlan, int beforeNo, string afterPlan, int afterNo);

        /// <summary>
        /// 作業実績紐付け・洗車実績初期化
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        int UpdateWorkActualWashClear(string cdKaisya, string cdTenpo, string ddwashPlan, int noWash);

        /// <summary>
        /// 車両ステータス更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="washPlan"></param>
        /// <param name="washNo"></param>
        /// <returns></returns>
        int UpdateVehicleStatus(string kaisyaCd, string tenpoCd, decimal cdVcl, string washPlan, int washNo);

        /// <summary>
        /// 予約をキャンセルする
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        int UpdateReservCancel(string kaisyaCd, string tenpoCd, string div, string washPlan, int? no_wash, decimal? cdYoyaku, decimal? rttId);
 
        /// <summary>
        /// 洗車拭上実績を登録する
        /// </summary>
        int UpdateCarWashWipeUp(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId, string cdStatusDB, string cdSyain, string statusFlg, string cdStatus, bool isService);
        int UpdateCarWashWipeUpRtt(string cdKaisya, string cdTenpo, decimal cdVcl, decimal rtt, string cdStatusDB, string cdSyain, string statusFlg, string cdStatus, bool isService, string workProcess);
        int UpdateCarWashWipeUpPlan(string cdKaisya, string cdTenpo, decimal cdVcl, string washPlan, int? washNo, string cdStatusDB, string cdSyain, string statusFlg, string cdStatus, bool isService, string workProcess);

        /// <summary>
        /// 車両ステータスを登録する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdVcl"></param>
        /// <param name="rttId"></param>
        /// <param name="cdStatus"></param>
        /// <returns></returns>
        int UpdateCarStatusWork(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId, string cdStatus);
 
        /// <summary>
        /// 洗車計画対象リスト
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="DdWashPlan">洗車計画日</param>
        /// <returns></returns>
        List<WashInfoDTO> SelectCarWashList(string cdKaisya, string cdTenpo, string DdWashPlan);

        /// <summary>
        /// 1時間あたりの洗車可能台数を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <returns></returns>
        List<WashHourMasterDTO> GetOneHourParameter(string kaisyaCd, string tenpoCd, string targetDate);

        /// <summary>
        /// 車両ステータスの洗車計画を登録/削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="div">1:登録、2:削除</param>
        /// <param name="cdVcl"></param>
        /// <param name="washPlan"></param>
        /// <param name="no_wash"></param>
        /// <returns></returns>
        int UpdateReservCancelVehicleStatus(string kaisyaCd, string tenpoCd, string div, decimal cdVcl, decimal? rttId, string washPlan, int? no_wash);

        /// <summary>
        /// 車両作業実績の洗車計画を登録/削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="div">1:登録、2:削除</param>
        /// <param name="cdVcl"></param>
        /// <param name="washPlan"></param>
        /// <param name="no_wash"></param>
        /// <returns></returns>
        int UpdateReservCancelWorkActual(string kaisyaCd, string tenpoCd, string div, decimal cdVcl, int workAct, string washPlan, int? no_wash);
        
        /// <summary>
        /// 車両作業実績の洗車計画を削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdVcl"></param>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        int UpdateReservCancelWorkActual(string kaisyaCd, string tenpoCd, decimal cdVcl, decimal cdYoyaku);

        /// <summary>
        /// 拭上待ち車両と対象の拭上作業員が作業中の車両情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <param name="syainCd"></param>
        /// <param name="kbTanmatsu"></param>
        /// <param name="kbKanryo"></param>
        /// <returns></returns>
        List<WashInfoDTO> GetWipeInfoList(string kaisyaCd, string tenpoCd, string targetDate, string syainCd, string kbTanmatsu, string kbKanryo);

        /// <summary>
        /// 洗車予約が既にあるか確認する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdVcl"></param>
        /// <param name="cdYoyaku"></param>
        /// <param name="rttId"></param>
        /// <param name="blnDtDisable"></param>     //おもてなし-1232対応
        /// <returns></returns>
        int GetWashVehicleIsPlan(string kaisyaCd, string tenpoCd, decimal cdVcl, decimal? cdYoyaku, decimal? rttId, bool blnDtDisable);

        /// <summary>
        /// 洗車待ちリスト取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        List<WashInfoDTO> GetWashInfoListAW(string kaisyaCd, string tenpoCd, string targetDate, string syainCd, string kbTanmatsu, string kbKanryo);

        /// <summary>
        /// 洗車一覧リスト取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <param name="syainCd"></param>
        /// <param name="user"></param>
        /// <param name="addNumber"></param>
        /// <returns></returns>
        List<WashInfoDTO> GetWashInfoList(string kaisyaCd, string tenpoCd, string targetDate);

        /// <summary>
        /// 洗車NO取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="washPlan"></param>
        /// <param name="cdVcl"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        TVWL315T_DTO GetWashNo(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? cdYoyaku, decimal? rttId);

        /// <summary>
        /// 洗車のアンドン情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="ddTarget"></param>
        /// <returns></returns>
        WASH_ANDON_DTO GetWashAndon(string cdKaisya, string cdTenpo, string ddTarget);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdVcl"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        TVWL306TDTO GetVehicleStatus(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId);

        /// <summary>
        /// 来店通知IDから来店者の情報を取得する
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        VisitorInfoDTO GetVisitorInfo(decimal rttId);

        /// <summary>
        /// PIM/Watch用洗車待ち時間取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>IC9L30919_PIM/Watch用洗車待ち時間取得モデルDTOリスト</returns>
        List<WashInfoDTO> GetWaitWashList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// SMB実績ステータス一覧取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="washInfoList"></param>
        /// <returns></returns>
        List<SMBINFODTO> GetVehicleSMBStatusList(string kaisyaCd, string tenpoCd, List<WashInfoDTO> washInfoList);
    }
}
