using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// 受付共通処理データアクセスのインターフェース
    /// </summary>
    public interface IReceptionRepository
    {
        /// <summary>
        /// 受付完了処理
        /// </summary>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        int ReceptionCompletion(ReceptionCompletionDTO dto);

        /// <summary>
        /// 来店通知の受付ステータスチェック
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="statusList">チェック対象の受付ステータスリスト</param>
        /// <returns>
        /// 引数[raitenTutiId]に該当する来店通知の受付ステータスが引数[statusList]と一致する場合True
        /// 上記外の場合はFalse
        /// </returns>
        bool ReceptionStatusCheck(decimal raitenTutiId, string[] statusList);

        /// <summary>
        /// 受付仮登録処理
        /// </summary>
        /// <param name="dto">受付完了処理DTO</param>
        /// <returns>処理結果</returns>
        int ReceptionTemporarilyRegister(ReceptionCompletionDTO dto);
            
        /// <summary>
        /// 来店客リストよりメインとなる顧客IDを取得する
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns>メイン顧客の顧客ID</returns>
        decimal GetRaitenKyakuMeinKyakuId(decimal raitenTutiId);
        
        /// <summary>
        /// 来店通知情報を取得(TVWL225V)
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns></returns>
        DataTable GetRaitenTutiData(decimal raitenTutiId);

        /// <summary>
        /// 来店通知情報を取得(TVWL225T)
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns></returns>
        DataTable GetRaitenTutiDataOrg(decimal raitenTutiId);

        /// <summary>
        /// 来店通知テーブルの洗車予約情報(「洗車番号」「作業終了年月日」「作業終了時間」「洗車予約取得元区分」)を更新する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="noWash">洗車No</param>
        /// <param name="ddSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="tmSgyoed">作業終了時間(HHMM形式)</param>
        /// <param name="kbWashMoto">洗車予約取得元区分</param>
        /// <param name="cdKaisya">会社コード（規定値null）</param>
        /// <param name="cdTenpo">店舗コード（規定値null）</param>
        /// <returns>処理結果コード</returns>
        int UpdateCarWashReservInfo(decimal cdRtt, decimal cdCstmr, decimal cdVcl, string noWash, string ddSgyoed, string tmSgyoed, string kbWashMoto, string cdKaisya = null, string cdTenpo = null);

        /// <summary>
        /// 来店目的コードに紐付く来店目的分類を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdRaitenMokuteki">来店目的コード</param>
        /// <returns>来店目的情報</returns>
        DataTable GetKbRaitenMokuteki(string kaisyaCd, string tenpoCd, string cdRaitenMokuteki);

        /// <summary>
        /// 来店通知テーブルの受付情報(「待ち外出区分」「戻り予定日時」「戻り予定時間」)を初期化する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <returns>処理結果コード</returns>
        int ClearReceptionInfo(decimal NotifyVisitID);

        /// <summary>
        /// 来店通知情報を取得
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        DataTable GetRaitenTutiData(decimal cdCstmr, decimal cdVcl, string cdKaisya, string cdTenpo);

        /// <summary>
        /// 受付ｽﾃｰﾀｽを更新する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdUkest">受付ステータス</param>
        /// <returns>戻り先の受付ｽﾃｰﾀｽ</returns>
        int UpdateUketukeStatus(decimal cdRtt, string cdUkest);

        /// <summary>
        /// 予約情報の取得
        /// </summary>
        /// <param name="YoyakuCd">予約ID</param>
        /// <returns></returns>
        TVWL101TDTO GetYoyakuData(string YoyakuCd);

        /// <summary>
        /// 車両情報の取得
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns></returns>
        TVWL011TDTO GetSyaryoData(decimal raitenTutiId);

        /// <summary>
        /// 車両情報の更新
        /// </summary>
        /// <param name="dto">車両情報のDTO</param>
        /// <returns>処理結果</returns>
        int UpdateSyaryoData(TVWL011TDTO dto, decimal syaryoId, decimal kokyakuId);

        /// <summary>
        /// 来店通知を更新
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="syaryoId">来店通知ID</param>
        /// <param name="kokyakuId">来店通知ID</param>
        /// <returns>処理結果</returns>
        int UpdateRaitenTuti(decimal raitenTutiId, decimal syaryoId, decimal kokyakuId);
 
        /// <summary>
        /// 対象の来店通知データをロックする
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        DataTable LockNotifyVisitInfo(decimal cdRtt);
        
        /// <create>NTPS</create>
        /// <summary>
        /// 来店通知テーブル(TVWL225T)を取得する 
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        TVWL225TDTO GetRaitenTutiReal(decimal rttId);

        /// <summary>
        /// 引渡予定日時を取得する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        DataTable GetHikiwatashiYoteiDate(decimal cdRtt);
    }
}
