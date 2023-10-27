using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 来店通知情報操作APIインターフェース
    /// </summary>
    public interface INotifyVisitInfomationService
    {
        /// <summary>
        /// 来店通知IDから来店通知テーブルの情報を取得する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>来店通知情報取得</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        NotifyVisitModel Select(decimal NotifyVisitID);

        /// <summary>
        /// 来店通知テーブルの応対SC社員コードを更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="OutaiSc">応対SC社員コード</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string UpdateOutaiSC(decimal NotifyVisitID, string OutaiSc);

        /// <summary>
        /// 来店通知テーブルの顧客情報に関連する部分を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="Kokyaku">おもてなし_顧客基本Model(名義人用)</param>
        /// <param name="Siyosha">おもてなし_顧客基本Model(使用者用)</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string UpdateCstmr(decimal NotifyVisitID, OmotenashiKokyakuModel Kokyaku, OmotenashiKokyakuModel Siyosha);

        /// <summary>
        /// 来店通知テーブルの車両情報に関連する部分を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="Syaryo">おもてなし_車両基本Model</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string UpdateVcl(decimal NotifyVisitID, OmotenashiSyaryoModel Syaryo);

        /// <summary>
        /// 来店通知テーブルの来店目的情報に関連する部分を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="UMokuteki">受付時来店目的名称</param>
        /// <param name="CdUMokuteki">来店目的コード</param>
        /// <param name="MjMem">メモ</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string UpdateMokuteki(decimal NotifyVisitID, string UMokuteki, string CdUMokuteki, string MjMem = "");

        /// <summary>
        /// 来店通知テーブルの来店目的情報に関連する部分を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="Yotei">来店予定取得APIの結果クラスのリスト</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string UpdateYotei(decimal NotifyVisitID, List<ReservationModel> Yotei);

        /// <summary>
        /// 来店通知テーブルの留意事項有無フラグを更新する
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="FgRyuui">留意事項有無フラグ※留意事項有りの場合は1、以外は0</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string UpdateRyuui(string CdKaisya, string CdTenpo, decimal CdCstmr, string FgRyuui);

        /// <summary>
        /// 来店通知テーブルの「受付時戻り予定日」「受付時戻り予定時間」「作業終了年月日」「作業終了時間」を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="DdUmodori">受付時戻り予定日(YYYYMMDD形式)</param>
        /// <param name="TmUmodori">受付時戻り予定時間(HHMM形式)</param>
        /// <param name="DdSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="TmSgyoed">作業終了時間(HHMM形式)</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string UpdateWorkEndDateTime(decimal NotifyVisitID, string DdUmodori , string TmUmodori, string DdSgyoed, string TmSgyoed);

        /// <summary>
        /// 待ち/外出（戻り時間）変更用
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="KbMatiGaisyutu">待ち外出区分（１：待ち、２：外出）</param>
        /// <param name="DdUmodori">受付時戻り予定日(YYYYMMDD形式)</param>
        /// <param name="TmUmodori">受付時戻り予定時間(HHMM形式)</param>
        /// <param name="FgKyukeiGaisyutu">休憩外出フラグ（0：休憩外出でない、1：休憩外出である）</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string UpdateMatiGaisyutu(decimal NotifyVisitID, string KbMatiGaisyutu, string DdUmodori, string TmUmodori, string FgKyukeiGaisyutu = "0");

        /// <summary>
        /// 来店通知テーブルの洗車予約情報をキャンセルする
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string CancelWashReservation(decimal NotifyVisitID);

        /// <summary>
        /// 退店処理
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="LeaveTime">退店日時</param>
        /// <param name="CancelFlag">キャンセルフラグ(0:退店、1:退店キャンセル)</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string Leave(decimal NotifyVisitID, DateTime? LeaveTime, string CancelFlag);

        /// <summary>
        /// ご用命、メモに来店通知ID紐付け処理
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string UpdateGoyomeiMemo(decimal NotifyVisitID);

        /// <summary>
        /// 来店通知テーブルの外出戻り日時を更新する処理
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="DdGmodori">外出戻り日時</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string UpdateGaisyutuModoriDataTime(decimal NotifyVisitID, DateTime? DtGmodori);

        /// <summary>
        /// 来店通知IDから予約IDを取得する
        /// </summary>
        /// <param name="CdRtt">来店通知ID</param>
        /// <returns></returns>
        decimal GetYoyakuCd(decimal CdRtt);

        /// <summary>
        /// 来店通知IDから代表予約IDを取得する
        /// </summary>
        /// <param name="CdRtt">来店通知ID</param>
        /// <returns></returns>
        decimal GetRepresentYoyakuCdFromRttCd(decimal CdRtt);


        /// <summary>
        /// 顧客情報を取得
        /// </summary>
        /// <param name="CdCstmr">顧客ID</param>
        TVWL010TDTO GetCustomerInfo(decimal CdCstmr);

        /// <summary>
        /// 車両情報を取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        TVWL011TDTO GetCarInfo(decimal CdVcl, decimal CdCstmr);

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
