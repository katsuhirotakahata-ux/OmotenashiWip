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
        DetailCommonHeaderDTO GetRaitenInfo(decimal rttCd);

        /// <summary>
        /// 来店予定リストを元にしたヘッダー情報を取得する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>ヘッダー情報（来店予定リスト）</returns>
        DetailCommonHeaderDTO GetRaitenYoteiInfo(decimal yoyakuCd);
    }
}