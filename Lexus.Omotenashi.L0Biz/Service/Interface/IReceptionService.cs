using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 受付共通処理サービスのインターフェース
    /// </summary>
    public interface IReceptionService
    {
        /// <summary>
        /// 受付完了処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="syaryoId">車両ID</param>
        /// <param name="useKokyakuId">顧客ID(使用者)</param>
        /// <param name="uketukeId">受付ユーザーID</param>
        /// <returns>
        /// 正常終了："0"
        /// 排他エラー時："7000"
        /// </returns>
        string ReceptionCompletion(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal syaryoId, decimal useKokyakuId, string uketukeId);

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
        /// 受付情報の仮登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="raitenMokutekiCd">来店目的コード</param>
        /// <param name="raitenMokutekiName">来店目的名称</param>
        /// <param name="matiazukariKbn">待ち預り区分</param>
        /// <param name="modoriDate">引渡し希望日</param>
        /// <param name="modoriTime">引渡し希望時</param>
        /// <param name="kyukeiGaisyutuFlg">休憩外出フラグ（0:休憩外出でない、1:休憩外出である）</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns></returns>
        string ReceptionTemporarilyRegister(string kaisyaCd, string tenpoCd, decimal raitenTutiId, string raitenMokutekiCd, string raitenMokutekiName
            , string matiazukariKbn, string modoriDate, string modoriTime, string kyukeiGaisyutuFlg, decimal cdCstmr = 0, decimal cdVcl = 0);

        /// <summary>
        /// 来店客リストよりメインとなる顧客IDを取得する
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns>メイン顧客の顧客ID</returns>
        decimal GetRaitenKyakuMeinKyakuId(decimal raitenTutiId);
        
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
        /// <returns>処理結果コード</returns>
        int UpdateCarWashReservInfo(decimal cdRtt, decimal cdCstmr, decimal cdVcl, string noWash, string ddSgyoed, string tmSgyoed, string kbWashMoto);

        /// <summary>
        /// 戻り先の受付ｽﾃｰﾀｽを取得する
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns>戻り先の受付ｽﾃｰﾀｽ</returns>
        string GetUndoUketukeStatus(decimal raitenTutiId);

        /// <summary>
        /// 洗車予約の取得処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="KbWashMoto">洗車予約取得元区分</param>
        /// <returns>洗車待ち時間情報</returns>
        /// <exception cref="ArgumentException">引数必須入力エラー時に送出</exception>
        WashWaitInfo GetCarWashReservation(string cdKaisya, string cdTenpo, decimal raitenTutiId, string KbWashMoto);

        /// <summary>
        /// 洗車予約のキャンセル処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="KbWashMoto">洗車予約取得元区分</param>
        /// <param name="isForced">強制キャンセル</param>
        /// <returns>処理結果</returns>
        int CarWashReservationCancel(string cdKaisya, string cdTenpo, decimal raitenTutiId, string KbWashMoto, bool isForced = false);
        
        /// <summary>
        /// 来店通知情報削除・非通知時の受付情報のクリア処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns></returns>
        int VisitChipDelOrHttClearReceptionInfo(string cdKaisya, string cdTenpo, decimal raitenTutiId);

        /// <summary>
        /// 受付時洗車予約情報確定処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns></returns>
        int CarWashReservComplete(string cdKaisya, string cdTenpo, decimal raitenTutiId);

        /// <summary>
        /// 来店通知IDから来店通知情報を取得する(TVWL225V)
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        NotifyVisitModel GetRaitenTuti(decimal cdRtt);

        /// <summary>
        /// 来店通知IDから来店通知情報を取得する(TVWL225T)
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        NotifyVisitModel GetRaitenTutiOrg(decimal cdRtt);

        /// <summary>
        /// 同一顧客車両の来店通知情報を取得する
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>来店通知情報</returns>
        List<NotifyVisitModel> GetRaitenTutiInfoToSameCustVcl(decimal cdCstmr, decimal cdVcl, string cdKaisya, string cdTenpo);

        /// <summary>
        /// 受付ｽﾃｰﾀｽを更新する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdUkest">受付ステータス</param>
        /// <returns>戻り先の受付ｽﾃｰﾀｽ</returns>
        int UpdateUketukeStatus(decimal cdRtt, string cdUkest);

        /// <summary>
        /// 来店通知チップの復活時の無料洗車予約情報の復元処理
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        void CarWashReservReviveRttChip(decimal cdRtt);
 
        /// <summary>
        /// 顧客確定処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="FgRuijiyoyaku">類似予約有無フラグ</param>
        /// <param name="YoyakuCd">来店チップ上で選択された顧客情報に紐づく予約ID</param>
        /// <returns>
        /// 正常終了："0"
        /// </returns>
        string KokyakuKakunin(string kaisyaCd, string tenpoCd, decimal raitenTutiId, string FgRuijiyoyaku, string YoyakuCd);

        /// <summary>
        /// 対象の来店通知データを取得し該当レコードをロックする
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        /// <exception cref="ApplicationException">DBロックに失敗した場合に送出する</exception>
        NotifyVisitModel LockNotifyVisitInfo(decimal cdRtt);

        /// <summary>
        /// 受付完了しているか確認する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="rttId">来店通知ID</param>
        /// <returns></returns>
        string IsReceptionAcceptComp(decimal rttId);

        /// <summary>
        /// お出迎え中排他制御チェック
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>True:OK/False:NG</returns>
        bool CheckWelcomeExclusiveControl(decimal cdRtt);

        /// <summary>
        /// お出迎え中排他制御チェック
        /// </summary>
        /// <param name="model">来店通知Model</param>
        /// <returns>True:OK/False:NG</returns>
        bool CheckWelcomeExclusiveControl(NotifyVisitModel model);
    }
}
