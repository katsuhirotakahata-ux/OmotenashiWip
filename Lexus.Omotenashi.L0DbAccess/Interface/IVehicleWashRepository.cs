using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVehicleWashRepository
    {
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
        int? GetNowWorkActNo(string kaisyaCd, decimal cdVcl);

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
        /// 予約をキャンセルする
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        int UpdateReservCancel(string kaisyaCd, string tenpoCd, string div, string washPlan, int? no_wash, decimal? cdYoyaku, decimal? rttId);
 
        /// <summary>
        /// 洗車拭上実績を登録する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="cdStatus">ステータスコード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <param name="statusFlg">ステータスフラグ</param>
        /// <returns></returns>
        int UpdateCarWashWipeUp(string cdKaisya, string cdTenpo, decimal cdVcl, decimal? rttId, string cdStatus, string cdSyain, string statusFlg);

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

#if DEBUG
        /// <summary>
        /// データ取得ダミー
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdSyain"></param>
        /// <returns></returns>
        IEnumerable<TVWL313T_DTO> GetVehicleWash(string cdKaisya, string cdTenpo, string cdSyain);
#else
#endif
        /// <summary>
        /// 1時間あたりの洗車可能台数を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <returns></returns>
        List<WashHourMasterDTO> GetOneHourParameter(string kaisyaCd, string tenpoCd, string targetDate);

        /// <summary>
        /// 当日計画分の洗車リストを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <returns></returns>
        List<WashInfoDTO> GetWashVehicleList(string kaisyaCd, string tenpoCd, string targetDate);

        /// <summary>
        /// 固定の設定値マスタを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<SystemSettingDTO> GetSettingMaster(string kaisyaCd, string tenpoCd);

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
        /// 洗車待ち車両と対象の洗車作業員が作業中の車両情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="targetDate">洗車予定日</param>
        /// <returns>洗車並び替え情報</returns>
        List<WashInfoDTO> GetWashInfoList(string kaisyaCd, string tenpoCd, string targetDate, string syainCd);

        /// <summary>
        /// 拭上待ち車両と対象の拭上作業員が作業中の車両情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        List<WashInfoDTO> GetWipeInfoList(string kaisyaCd, string tenpoCd, string targetDate, string syainCd);

        /// <summary>
        /// 指定された洗車車両の個人情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="targetDate">洗車予定日</param>
        /// <param name="washNo">洗車No</param>
        /// <returns>洗車車両の顧客情報</returns>
        WashCustomerInfo GetWashVehicleCustomerInfo(string kaisyaCd, string tenpoCd, string targetDate, decimal washNo);

        /// <summary>
        /// 洗車予約が既にあるか確認する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdVcl"></param>
        /// <param name="cdYoyaku"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        int GetWashVehicleIsPlan(string kaisyaCd, string tenpoCd, decimal cdVcl, decimal? cdYoyaku, decimal? rttId);

        /// <summary>
        /// 洗車待ちリスト取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="targetDate"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        List<WashInfoDTO> GetWashInfoListAW(string kaisyaCd, string tenpoCd, string targetDate, string syainCd);

        /// <summary>
        /// 待ち外出区分取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        string GetMatiGaishutsu(string cdKaisya, string cdTenpo, decimal rttId);
    }
}
