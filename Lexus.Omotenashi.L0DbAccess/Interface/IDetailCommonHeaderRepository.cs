using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Data;
namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// 詳細画面共通ヘッダ情報リポジトリインターフェース
    /// </summary>
    public interface IDetailCommonHeaderRepository
    {
        /// <summary>
        /// おもてなし_顧客基本、おもてなし_車両基本を元にしたヘッダー情報を取得する
        /// </summary>
        /// <param name="vclCd">車両コード</param>
        /// <param name="cstmrCd">顧客コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>ヘッダー情報（おもてなし）</returns>
        DetailCommonHeaderDTO GetOmotenashiInfo(decimal vclCd, decimal cstmrCd, string tenpoCd);

        /// <summary>
        /// 来店通知を元にしたヘッダー情報を取得する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>ヘッダー情報（来店通知）</returns>
        DetailCommonHeaderDTO GetRaitenInfo(decimal rttCd,decimal cstmrCd);

        /// <summary>
        /// 来店予定リストを元にしたヘッダー情報を取得する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>ヘッダー情報（来店予定リスト）</returns>
        DetailCommonHeaderDTO GetRaitenYoteiInfo(decimal yoyakuCd);

        /// <summary>
        /// おもてなし_顧客基本のお客さま名漢字とカナを更新します
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="kjOkyakum">お客さま名漢字</param>
        /// <param name="knOkyakuse">お客さま名カナ姓</param>
        /// <param name="knOkyakume">お客さま名カナ名</param>
        /// <returns>更新件数</returns>
        int UpdateKjOkyakum(decimal cstmrCd, string kjOkyakum, string knOkyakuse, string knOkyakume);

        /// <summary>
        /// 来店通知のお客さま名漢字、使用者名漢字、新規フラグを更新します
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kjOkyakum">お客さま名漢字</param>
        /// <param name="knOkyakuse">お客さま名カナ姓</param>
        /// <param name="knOkyakume">お客さま名カナ名</param>
        /// <param name="newFlg">新規フラグ</param>
        /// <returns>更新件数</returns>
        int UpdateKjSiyom(decimal rttCd, string kjOkyakum, string knOkyakuse, string knOkyakume, string newFlg);

        /// <summary>
        /// 来店予定リストのお客さま名漢字、使用者名漢字を更新します
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="kjOkyakum">お客さま名漢字</param>
        /// <param name="knOkyakuse">お客さま名カナ姓</param>
        /// <param name="knOkyakume">お客さま名カナ名</param>
        /// <returns>更新件数</returns>
        int UpdateKjSiyomToReservation(decimal cdCstmr, string kjOkyakum, string knOkyakuse, string knOkyakume);
    }
}