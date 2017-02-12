using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        /// 来店通知情報を取得
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns></returns>
        TVWL225TDTO GetRaitenTutiData(decimal raitenTutiId);
        
        /// <summary>
        /// 来店通知テーブルの洗車予約情報(「洗車番号」「作業終了年月日」「作業終了時間」)を更新する
        /// </summary>
        /// <param name="NotifyVisitID">来店通知ID</param>
        /// <param name="NoWash">洗車No</param>
        /// <param name="DdSgyoed">作業終了年月日(YYYYMMDD形式)</param>
        /// <param name="TmSgyoed">作業終了時間(HHMM形式)</param>
        /// <returns>処理結果コード</returns>
        int UpdateCarWashReservInfo(decimal NotifyVisitID, string NoWash, string DdSgyoed, string TmSgyoed);
    }
}
