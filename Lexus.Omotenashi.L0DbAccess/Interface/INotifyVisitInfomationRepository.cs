using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// 来店通知情報操作APIインターフェース
    /// </summary>
    public interface INotifyVisitInfomationRepository
    {
        /// <summary>
        /// 来店通知テーブルを取得(TVWL225V)
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        DataTable GetNotifyVisitInfo(decimal NotifyVisitID);

        /// <summary>
        /// 来店通知テーブルを取得(TVWL225T)
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        DataTable GetNotifyVisitInfoOrg(decimal NotifyVisitID);

        /// <summary>
        /// 来店通知テーブルの応対SC社員コードを更新
        /// </summary>
        /// <param name="dto">来店通知DTO</param>
        /// <returns>処理結果</returns>
        int UpdateOutaiSC(TVWL225TDTO dto);

        /// <summary>
        /// 来店通知テーブルの顧客情報に関連する部分を更新
        /// </summary>
        /// <param name="dto">来店通知DTO</param>
        /// <param name="fgSiyosya">使用者情報有無</param>
        /// <returns>処理結果</returns>
        int UpdateCustomerInfo(TVWL225TDTO dto, bool fgSiyosya);
        
        /// <summary>
        /// 来店客リストを作成する
        /// </summary>
        /// <param name="raitenKyakuDto">来店客リストDTO</param>
        /// <param name="raitenTutiDto">来店通知DTO</param>
        /// <param name="csutomerId">顧客ID</param>
        /// <param name="fgSiyosya">使用者情報有無</param>
        /// <returns></returns>
        int InsertTVWL227T(TVWL227TDTO raitenKyakuDto, TVWL225TDTO raitenTutiDto, decimal csutomerId, bool fgSiyosya);
        
        /// <summary>
        /// 来店_客リスト(ご本人)を取得
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns>来店_客リストDTO</returns>
        TVWL227TDTO GetPrincipalVisitCustomerList(decimal raitenTutiId);
        
        /// <summary>
        /// 来店_客リストを削除
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns></returns>
        int DeleteTVWL227T(decimal raitenTutiId, decimal kaoTutiId);

        /// <summary>
        /// 来店通知テーブルの車両情報に関連する部分
        /// </summary>
        /// <param name="dto">来店通知DTO</param>
        /// <returns>処理結果</returns>
        int UpdateVclInfo(TVWL225TDTO dto);

        /// <summary>
        /// スタッフマスタView取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="CdStuff">スタッフコード</param>
        /// <returns>来店通知情報</returns>
        DataTable GetStaffMaster(string CdKaisya, string CdTenpo, string CdStuff);

        /// <summary>
        /// 共通店舗DB取得
        /// </summary>
        /// <param name="CdKaisya">販売会社コード</param>
        /// <param name="CdTenpo">販売店舗コード</param>
        /// <returns>来店通知情報</returns>
        DataTable GetTenpoInfo(string CdKaisya, string CdTenpo);

        /// <summary>
        /// 来店通知テーブルの目的名称と目的コードを更新する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <param name="mokutekiMj">来店目的名称</param>
        /// <param name="MjMem">メモ</param>
        /// <returns>処理結果</returns>
        int UpdateMokutekiInfo(decimal rttCd, string mokutekiCd, string mokutekiMj, string MjMem);

        /// <summary>
        /// 来店目的情報に関連する部分を更新する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="yoyakuFg">複数予約フラグ</param>
        /// <param name="rtmokutekiMj">来店通知来店目的名称</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <param name="mokutekiMj">来店目的名称</param>
        /// <param name="todoId">TODOID</param>
        /// <param name="ddSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="tmSgyoed">作業終了時間(HHMM形式)</param>
        /// <returns>処理結果</returns>
        int UpdateYoteiInfo(decimal rttCd, string yoyakuCd, string yoyakuFg, string rtmokutekiMj, string mokutekiCd, string mokutekiMj, string todoId, string ddSgyoed, string tmSgyoed);

        /// <summary>
        /// 来店通知テーブルの留意事項有無フラグを更新する
        /// 指定された顧客IDの来店中の来店通知テーブルを更新対象とする。
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="FgRyuui">留意事項有無フラグ</param>
        /// <returns>処理結果コード</returns>
        int UpdateRyuuiInfo(string CdKaisya, string CdTenpo, decimal CdCstmr, string FgRyuui);

        /// <summary>
        /// 来店通知テーブルの「作業終了年月日」「作業終了時間」を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="DdUmodori">受付時戻り予定日(YYYYMMDD形式)</param>
        /// <param name="TmUmodori">受付時戻り予定時間(HHMM形式)</param>
        /// <param name="DdSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="TmSgyoed">作業終了時間(HHMM形式)</param>
        /// <returns>処理結果コード</returns>
        int UpdateWorkEndDateTimeInfo(decimal NotifyVisitID, string DdUmodori , string TmUmodori, string DdSgyoed, string TmSgyoed);

        /// <summary>
        /// 来店通知テーブルの「待ち外出区分」「受付時戻り日・時刻」「休憩外出フラグ」を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="KbMatiGaisyutu">待ち外出区分（１：待ち、２：外出）</param>
        /// <param name="DdUmodori">受付時戻り予定日(YYYYMMDD形式)</param>
        /// <param name="TmUmodori">受付時戻り予定時間(HHMM形式)</param>
        /// <param name="FgKyukeiGaisyutu">休憩外出フラグ（０：休憩外出でない、１：休憩外出である）</param>
        /// <returns>処理結果コード</returns>
        int UpdateMatiGaisyutu(decimal NotifyVisitID, string KbMatiGaisyutu, string DdUmodori, string TmUmodori, string FgKyukeiGaisyutu);

        /// <summary>
        /// 来店通知テーブルの洗車予約情報をキャンセルする
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>処理結果コード</returns>
        int UpdateWashReservationCancel(decimal NotifyVisitID);

        /// <summary>
        /// 退店日時を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="LeaveTime">退店日時</param>
        /// <returns>処理結果コード</returns>
        int UpdateTaitenDt(decimal NotifyVisitID, DateTime? LeaveTime);

        /// <summary>
        /// ご用命リストテーブルにステータスを更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="StatusCD">ステータス</param>
        /// <param name="GoyoumeiId">来店通知ID</param>
        /// <returns>処理結果コード</returns>
        int UpdateTVWL021TStatusCD(decimal NotifyVisitID, string StatusCD, string GoyoumeiId);

        /// <summary>
        /// 申し送りリストテーブルにステータスを更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="StatusCD">ステータス</param>
        /// <returns>処理結果コード</returns>
        int UpdateTVWL022TStatusCD(decimal NotifyVisitID, string StatusCD);

        /// <summary>
        /// ご用命リストテーブルのステータスを更新する（退店処理用）
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="cancel">キャンセル有無</param>
        /// <returns>処理結果コード</returns>
        int UpdateTVWL021TStatusCDLeave(decimal NotifyVisitID, bool cancel);

        /// <summary>
        /// 申し送りリストテーブルのステータスを更新する（退店処理用）
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="cancel">キャンセル有無</param>
        /// <returns>処理結果コード</returns>
        int UpdateTVWL022TStatusCDLeave(decimal NotifyVisitID, bool cancel);

        /// <summary>
        /// 申し送りリストテーブルに来店通知IDを更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>処理結果コード</returns>
        int UpdateTVWL022TCdRtuke(decimal NotifyVisitID);

        /// <summary>
        /// 外出戻り日時を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="DtGmodori">外出戻り日時</param>
        /// <returns>処理結果コード</returns>
        int UpdateGaisyutuModoriDt(decimal NotifyVisitID, DateTime? DtGmodori);
        
        /// <summary>
        /// 受付完了時に更新対象となるご用命情報を取得する。
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>受付完了時に更新対象となるご用命情報を</returns>
        DataTable GetUpdateTargetGoyomeiIdReceptionCompletion(decimal NotifyVisitID);

        /// <summary>
        /// 来店通知IDから予約IDを取得する
        /// </summary>
        /// <param name="CdRtt">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        DataTable GetYoyakuCd(decimal CdRtt);

        /// <summary>
        /// 顧客情報を取得
        /// </summary>
        /// <param name="CdCstmr">顧客ID</param>
        DataTable GetCustomerInfo(decimal CdCstmr);

        /// <summary>
        /// 車両情報を取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        DataTable GetCarInfo(decimal CdVcl, decimal CdCstmr);

        /// <summary>
        /// 来店状況として「来店中」または「再来店」の判断をするための情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd"></param>
        /// <param name="CdVcl"></param>
        /// <param name="CdCstmr"></param>
        /// <returns></returns>
        DataTable GetRaitenStatusInfo(string kaisyaCd, string tenpoCd, decimal CdVcl, decimal CdCstmr);

    }
}
