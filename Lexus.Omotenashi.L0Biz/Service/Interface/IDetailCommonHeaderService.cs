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
        /// <returns>詳細画面共通ヘッダ情報</returns>
        OC9L00229Model LoadDetailCommonHeaderInfo(decimal? yoyakuCd, decimal? rttCd, decimal? vclCd, decimal? cstmrCd, string tenpoCd);
    }
}