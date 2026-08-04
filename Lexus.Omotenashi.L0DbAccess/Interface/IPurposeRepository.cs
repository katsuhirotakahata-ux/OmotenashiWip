using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// 来店目的データアクセスのインターフェース
    /// </summary>
    public interface IPurposeRepository
    {
        /// <summary>
        /// 来店目的マスタリストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        List<MokutekiDTO> GetMokutekiMasterList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 指定された来店目的コードの来店目的情報を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMokuteki">検索する来店目的コード</param>
        /// <returns>来店目的コードが一致する来店目的情報</returns>
        MokutekiDTO GetMokutekiMaster(string cdKaisya, string cdTenpo, string cdMokuteki);

        /// <summary>
        /// その他目的入力補助マスタを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        List<OtherMokutekiMasterDTO> GetOtherMokutekiMasterList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 来店予約から来店目的情報を取得します。
        /// </summary>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        ReservationDTO GetPurposeFromReservation(decimal cdYoyaku);

        /// <summary>
        /// 来店予約から来店目的情報を取得します。(数件目的の場合)
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="DtYoyaku">来店予定年月日</param>
        /// <param name="TmYotei">来店予定時間</param>
        /// <returns></returns>
        List<ReservationDTO> GetPurposeFromReservation(string CdKaisya, string CdTenpo, decimal CdCstmr, decimal CdVcl, string DtYoyaku, string TmYotei);

        /// <summary>
        /// 来店通知から来店目的情報を取得します。
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        TVWL225TDTO GetPurposeFromRaiten(decimal cdRtt);

        /// <summary>
        /// サービスの情報を取得します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>予約予定リストDTO</returns>
        ReservationDTO GetService(decimal cdYoyaku);

        /// <summary>
        /// 来店予定を新規作成します。
        /// </summary>
        /// <param name="dto">予約予定リストDTO</param>
        void InsertReservation(ReservationDTO dto, string KbTemp);

        /// <summary>
        /// 来店予定の来店目的情報を更新します（予約）。
        /// </summary>
        /// <param name="dto">予約予定リストDTO</param>
        void UpdateReservationPurpose(ReservationDTO dto);

        /// <summary>
        /// 来店予定の来店目的情報を更新します（受付完了後）。
        /// </summary>
        /// <param name="dto"></param>
        void UpdateReservationPurposeAfterComstore(ReservationDTO dto);

        /// <summary>
        /// 来店予定リストを論理削除します。
        /// </summary>
        /// <param name="dto">予約予定リストDTO</param>
        void DeleteReservation(ReservationDTO dto);

        /// <summary>
        /// 来店予定リストを物理削除します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        void DeleteReservation(decimal cdYoyaku);

        /// <summary>
        /// 来店予定リストを物理削除します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="kbLYoyaku">L予約区分</param>
        void DeleteReservation(decimal cdYoyaku, string kbLYoyaku);

        /// <summary>
        /// 来店通知の来店目的情報を更新します。
        /// </summary>
        /// <param name="dto">来店通知DTO</param>
        void UpdateRaitenPurpose(TVWL225TDTO dto);

        /// <summary>
        /// 来店通知の待ち・外出情報を更新します。
        /// </summary>
        /// <param name="dto">来店通知DTO</param>
        void UpdateRaiten(TVWL225TDTO dto);

        /// <summary>
        /// 来店目的情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">予約年月日(YYYYMMDD形式)</param>
        /// <returns>来店目的情報リスト</returns>
        List<ReservationDTO> GetVisitPurposeData(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten);

        /// <summary>
        /// 来店予約から来店目的情報を取得します。
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>予約DTOリスト</returns>
        List<ReservationDTO> GetPurposeFromReservationWhereCdRtt(decimal cdRtt);

        /// <summary>
        /// 商談内容を取得
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        List<TVWL108TDTO> GetSyoudanNaiyou(decimal cdYoyaku);

        /// <summary>
        /// 商談内容を新規作成します。
        /// </summary>
        /// <param name="dto"></param>
        void InsertSyoudanNaiyou(TVWL108TDTO dto);

        /// <summary>
        /// 商談内容の削除処理
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns></returns>
        void DeleteSyoudanNaiyou(decimal cdYoyaku);

        /// <summary>
        /// 来店通知に予約IDが紐付られているか確認する
        /// </summary>
        /// <param name="cdYoyakuList">予約IDリスト</param>
        /// <returns>0:来店通知なし 1:来店通知あり</returns>
        string IsRelatedCdYoyaku(List<string> cdYoyakuList);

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
        /// 洗車区分を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>洗車区分</returns>
        string GetSenshaKb(string cdKaisya, string cdTenpo, decimal cdRtt);

        /// <summary>
        /// SMB予約か判定します。
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>True/False</returns>
        bool IsSmbReservation(decimal cdRtt);

        /// <summary>
        /// 基幹顧客IDの有無を判定し、判定結果と基幹顧客IDを返却する。 <br />
        /// データ取得先：おもてなし_顧客基本テーブル（TVWL010T）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>
        /// res：True/False               <br />
        /// cdDcstmr：基幹顧客ID/空文字列
        /// </returns>
        (bool res, string cdDcstmr) IsDcstmr(string cdKaisya, decimal cdCstmr);

        /// <summary>
        /// ai客判定用SQLを生成する。                           <br />
        /// データ取得先：ai21レプリカDB_顧客基本DB（TBAZ000M）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>ai客判定用SQL</returns>
        string CreateSqlForIsAiKyaku(string cdKaisya, string cdDcstmr);

        /// <summary>
        /// J客判定用SQLを生成する。                            <br />
        /// データ取得先：ai21レプリカDB_顧客管理DB（TBTEC04G）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>J客判定用SQL</returns>
        string CreateSqlForIsJKyaku(string cdKaisya, string cdDcstmr);

        /// <summary>
        /// 陸支名称から陸支コードを取得するSQLを生成する。         <br />
        /// データ取得先：陸支マスタ（TBV0213M）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <returns>陸支コード取得用SQL</returns>
        string CreateSqlForGetCdNorikusiByRikusimKj(string cdKaisya, string rikusimKj);

        /// <summary>
        /// 車両基本判定用SQLを生成する。                       <br />
        /// データ取得先：ai21レプリカDB_車両基本DB（TBAZ017M）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>車両基本判定用SQL</returns>
        string CreateSqlForIsExistVehicleInfo(string cdKaisya, string cdDcstmr);

        /// <summary>
		/// ai21レプリカDB更新日時取得用SQLを生成する。          <br />
        /// データ取得先：ai21レプリカDB_「C##GGADMIN.TBLAGMON」
		/// </summary>
        /// <returns>ai21レプリカDB更新日時取得用SQL</returns>
        string CreateSqlForGetMjDtTarget();

        /// <summary>
        /// 顧客IDに紐づくおもてなし_車両基本データを返却する。 <br />
        /// データ取得先：おもてなし_車両基本テーブル（TVWL011T）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>顧客IDに紐づくおもてなし_車両基本データ</returns>
        List<TVWL011TDTO> GetVehicleInfo(string cdKaisya, decimal cdCstmr);

        /// <summary>
        /// テーブルデータ抽出SQLを生成する。        <br />
        /// データ取得先：ai21レプリカDBの各テーブル
        /// </summary>
        /// <param name="tableId">テーブルID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <param name="tVWL011Ts">顧客IDに紐づくおもてなし_車両基本データ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns>テーブルデータ抽出SQL</returns>
        string CreateSqlForGetTableData(string tableId, string cdKaisya, string cdDcstmr, List<TVWL011TDTO> tVWL011Ts, string mjDtTarget);

        /// <summary>
		/// 腹持ちテーブルの更新
		/// </summary>
        /// <param name="mergeSql">SQLテキスト</param>
		void mergeWorkTable(string mergeSql);

        /// <summary>
        /// 車両情報取得用SQLを生成する（TBAZ017M UNION TBTEC05G）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <param name="cdNorikusi">登録NO陸支コード</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報取得SQL</returns>
        string CreateSqlForGetVehicleInfoForRefresh(
            string cdKaisya,
            string cdDcstmr,
            string cdNorikusi,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo);

        #region 来店通知用 腹持ち更新SQL生成(SQL(1)～(10))

        /// <summary>
        /// 来店通知用腹持ち更新 SQL(1)：1:1系統合取得SQLを生成する。
        /// 陸支コード変換・顧客一覧取得・I/J判定・抹消除外を内包。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="kjRikusim">登録NO陸支名称（生値）</param>
        /// <param name="noSyasyuKb">登録NO車種区分（半角SP右埋め3桁）</param>
        /// <param name="noGyotaiCd">登録NO業態コード（半角カナ変換済）</param>
        /// <param name="noSeiriNo">登録NO整理番号（0埋め4桁）</param>
        /// <param name="hanbaitenCd">販売店コード</param>
        /// <returns>SQL(1)テキスト</returns>
        string CreateSqlForRaitenTutiSql01(
            string cdKaisya,
            string kjRikusim,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo,
            string hanbaitenCd);

        /// <summary>来店通知用腹持ち更新 SQL(2)：顧客担当ＤＢ（TBAZ006M）取得SQLを生成する（ai客のみ）。</summary>
        string CreateSqlForRaitenTutiSql02(string cdKaisya, string cdOkyaku, string hanbaitenCd);

        /// <summary>来店通知用腹持ち更新 SQL(3)：重要メモＤＢ（TBTEC00G）取得SQLを生成する。</summary>
        string CreateSqlForRaitenTutiSql03(string cdKaisya, string cdOkyaku, string hanbaitenCd);

        /// <summary>来店通知用腹持ち更新 SQL(4)：登録ＮＯのみ客重要メモＤＢ（TBTLC41G）取得SQLを生成する（車両キーのみ）。</summary>
        string CreateSqlForRaitenTutiSql04(string cdKaisya, string cdNorikusi, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string hanbaitenCd);

        /// <summary>来店通知用腹持ち更新 SQL(5)：リコールメインＤＢ（TBFJ001G）取得SQLを生成する。</summary>
        string CreateSqlForRaitenTutiSql05(string cdKaisya, string cdOkyaku, string cdNorikusi, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string hanbaitenCd);

        /// <summary>来店通知用腹持ち更新 SQL(6)：リコール展開名称ＤＢ（TBFY205M）取得SQLを生成する。</summary>
        string CreateSqlForRaitenTutiSql06(string cdKaisya, string cdOkyaku, string cdNorikusi, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string hanbaitenCd);

        /// <summary>来店通知用腹持ち更新 SQL(7)：リコール管理ＤＢ（TBFJ002G）取得SQLを生成する（腹持ち更新2回目）。</summary>
        string CreateSqlForRaitenTutiSql07(string cdKaisya, string cdOkyaku, string cdNorikusi, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string hanbaitenCd);

        /// <summary>来店通知用腹持ち更新 SQL(8)：家族ＤＢ（TBAZ016M）取得SQLを生成する（腹持ち更新2回目・ai客のみ）。</summary>
        string CreateSqlForRaitenTutiSql08(string cdKaisya, string cdOkyaku, string hanbaitenCd);

        /// <summary>来店通知用腹持ち更新 SQL(9)：ＣＰＯ情報ＤＢ（TBAZ086M）取得SQLを生成する（腹持ち更新2回目・ai客のみ）。</summary>
        string CreateSqlForRaitenTutiSql09(string cdKaisya, string cdOkyaku, string cdNorikusi, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string hanbaitenCd);

        /// <summary>来店通知用腹持ち更新 SQL(10)：Ｊ家族ＤＢ（TBTEC10G）取得SQLを生成する（腹持ち更新2回目）。</summary>
        string CreateSqlForRaitenTutiSql10(string cdKaisya, string cdOkyaku, string hanbaitenCd);

        #endregion
    }
}
