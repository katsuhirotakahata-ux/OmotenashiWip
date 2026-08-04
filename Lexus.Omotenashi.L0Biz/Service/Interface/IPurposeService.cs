using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 来店目的確認・登録サービスのインターフェース
    /// </summary>
    public interface IPurposeService
    {
        /// <summary>
        /// 予約IDを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="tmYotei">予約時刻</param>
        /// <returns>予約IDリスト</returns>
        List<decimal> GetYoyakuId(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string dtYoyaku, string tmYotei);

        /// <summary>
        /// 予約IDから来店通知IDを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>来店通知ID</returns>
        decimal? GetRaitenTutiIdByYoyakuId(string cdKaisya, string cdTenpo, decimal cdYoyaku);

        /// <summary>
        /// 顧客IDから最新の来店通知IDを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>来店通知ID</returns>
        decimal? GetRaitenTutiIdByCdCstmr(string cdKaisya, string cdTenpo, decimal cdCstmr);

        /// <summary>
        /// 来店目的マスタリストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        List<MokutekiMasterModel> GetMokutekiMasterList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 指定された来店目的コードの来店目的情報を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMokuteki">来店目的コード</param>
        /// <returns>来店目的コードが一致する来店目的情報</returns>
        MokutekiMasterModel GetMokutekiMaster(string cdKaisya, string cdTenpo, string cdMokuteki);

        /// <summary>
        /// その他目的入力補助マスタを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        List<OtherMokutekiMasterModel> GetOtherMokutekiMasterList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 時間表示間隔を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        int GetTimeInterval(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 来店目的情報リストを取得します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店目的リスト</returns>
        List<PurposeModel> GetPurposeList(decimal cdYoyaku, decimal cdRtt);

        /// <summary>
        /// 来店目的情報リストを取得します。
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="DtYoyaku">来店予定年月日</param>
        /// <param name="TmYotei">来店予定時間</param>
        /// <returns>来店目的リスト</returns>
        List<PurposeModel> GetPurposeList(string CdKaisya, string CdTenpo, decimal CdCstmr, decimal CdVcl, string DtYoyaku, string TmYotei);

        /// <summary>
        /// 来店目的情報を更新します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="purposeList">来店目的リスト</param>
        /// <returns>新規予約を作成した場合は予約ID。それ以外の場合は 0</returns>
        SC9L00228ReturnModel UpdatePurposeList(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, decimal cdRtt, decimal cdYoyaku, List<PurposeModel> purposeList);

        /// <summary>
        /// 予約年月日を取得します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>予約年月日</returns>
        string GetDtYoyaku(decimal yoyakuCd);

        /// <summary>
        /// 予約時刻を取得します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>予約時刻</returns>
        string GetTmYotei(decimal yoyakuCd);

        /// <summary>
        /// 洗車予約情報更新処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        void UpdateCarWashInfo(string cdKaisya, string cdTenpo, decimal cdRtt);

        /// <summary>
        /// 洗車予約情報キャンセル処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>処理結果</returns>
        string CancelCarWashInfo(string cdKaisya, string cdTenpo, decimal cdRtt);

        /// <summary>
        /// 編集可能かどうかを確認する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cstmrCd">顧客コード</param>
        /// <param name="vclCd">車両コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="yoteiTm">予約時刻</param>
        /// <returns></returns>
        string CheckEdit(string kaisyaCd, string tenpoCd, decimal cstmrCd, decimal vclCd, string yoyakuDt, string yoteiTm);


        /// <summary>
        /// 既存データが存在するかどうかを確認する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cstmrCd">顧客コード</param>
        /// <param name="vclCd">車両コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="yoteiTm">予約時刻</param>
        /// <returns>True/False</returns>
        bool CheckAlive(string kaisyaCd, string tenpoCd, decimal cstmrCd, decimal vclCd, string yoyakuDt, string yoteiTm);

        /// <summary>
        /// 予約を物理削除する
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        void DeleteReservation(decimal cdYoyaku);

        /// <summary>
        /// 洗車区分の判定
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="kbSensha">洗車区分</param>
        /// <returns>洗車区分判定モデル</returns>
        SenshaKbModel CheckKbSensha(string kaisyaCd, string tenpoCd, decimal cdRtt, string kbSensha = "Unspecified");

        /// <summary>
		/// 腹持ちDB更新処理
		/// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>
        /// true ：更新成功／更新なし（おもてなし客） <br />
        /// false：更新失敗
        /// </returns>
        bool Ai21ImportDBUpdate(string kaisyaCd, decimal cstmrCd);

        /// <summary>
        /// ai21／i-CROP-J 取込DB更新（基幹顧客ID直接版）
        /// IsDcstmr／GetVehicleInfo／ai客判定／J客判定を呼ばず、
        /// 引数で受けた値を直接使用する。
        /// 車両情報は内部で TBAZ017M／TBTEC05G から取得する。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID（IC9L20101 では CD_OKYAKU を渡す）</param>
        /// <param name="kbnKyaku">客区分（"I"=ai客、"J"=J客）</param>
        /// <param name="cdNorikusi">登録NO陸支コード</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>true：更新成功（または対象なしスキップ）／false：更新失敗</returns>
        bool Ai21ImportDBUpdateByDcstmr(
            string kaisyaCd,
            string cdDcstmr,
            string kbnKyaku,
            string cdNorikusi,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo);

        /// <summary>
        /// ai21／i-CROP-J 取込DB更新（SC9L00225 顧客車両リスト行選択用）        <br />
        /// cdDcstmr で TBAZ000M（ai客）・TBTEC04G（J客）の存在を確認し、        <br />
        /// 存在するテーブルの客区分ごとに Ai21ImportDBUpdateByDcstmr を呼び出す。<br />
        /// 両テーブルに存在する場合は ai客・J客の両方を更新する。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <param name="rikusimKj">登録NO陸支名称（内部で陸支コードに変換）</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>true：更新成功（または対象なしスキップ）／false：更新失敗</returns>
        bool Ai21ImportDBUpdateForCstVdlRow(
            string kaisyaCd,
            string cdDcstmr,
            string rikusimKj,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo);

        /// <summary>
        /// 来店通知用 腹持ち更新（1回目：通知前）。<br />
        /// SQL(1)で1:1系11テーブルを統合取得（陸支コード変換・顧客一覧取得・I/J判定・抹消除外を内包）し、<br />
        /// 続けてSQL(2)～(6)を実行して腹持ちテーブルへMERGEする。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="kjRikusim">登録NO陸支名称（生値）</param>
        /// <param name="noSyasyuKb">登録NO車種区分（半角SP右埋め3桁）</param>
        /// <param name="noGyotaiCd">登録NO業態コード（半角カナ変換済）</param>
        /// <param name="noSeiriNo">登録NO整理番号（0埋め4桁）</param>
        /// <returns>腹持ち更新コンテキスト（対象なし・失敗時はnull）</returns>
        RaitenTutiHaramochiContext Ai21ImportDBUpdateForRaitenTutiPre(
            string kaisyaCd,
            string kjRikusim,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo);

        /// <summary>
        /// 来店通知用 腹持ち更新（2回目：通知後）。<br />
        /// 1回目のコンテキストをもとに残りテーブルSQL(7)～(10)を実行して腹持ちテーブルへMERGEする。
        /// </summary>
        /// <param name="ctx">1回目更新で取得したコンテキスト（nullの場合は何もせずtrue）</param>
        /// <returns>true：更新成功（または対象なしスキップ）／false：更新失敗</returns>
        bool Ai21ImportDBUpdateForRaitenTutiPost(RaitenTutiHaramochiContext ctx);
    }
}
