using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 詳細画面共通ヘッダ情報サービスのインターフェース
    /// </summary>
    public interface IDetailCommonHeaderService
    {
        /// <summary>
        /// 詳細画面共通ヘッダに出力する、予約情報あるいは来店情報を読み込みます
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="nameChangeFlgScreen">名前編集フラグ（画面単位の名前編集可否）</param>
        /// <returns>詳細画面共通ヘッダ情報</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する。</exception>
        OC9L00229Model LoadDetailCommonHeaderInfo(decimal? yoyakuCd, decimal? rttCd, decimal? vclCd, decimal? cstmrCd, string tenpoCd, string nameChangeFlgScreen);

        /// <summary>
        /// 以下のDBの客さま名漢字とカナを更新します
        /// おもてなし_顧客基本、来店通知、来店予約
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kjOkyakum">お客さま名漢字</param>
        /// <param name="knOkyakuse">お客さま名カナ姓</param>
        /// <param name="knOkyakume">お客さま名カナ名</param>
        /// <returns>処理結果</returns>
        string UpdateKjOkyakum(decimal cstmrCd, decimal rttCd, string kjOkyakum, string knOkyakuse, string knOkyakume);

        /// <summary>
        /// 来店状態を取得する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店状態("0":来店受付 "1":来店中 "9":その他)</returns>
        string GetRaitenStatus(decimal cdRtt);
    }
}