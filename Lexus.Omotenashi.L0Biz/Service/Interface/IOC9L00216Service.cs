using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 呈茶実績登録画面のサービス
    /// </summary>
    public interface IOC9L00216Service
    {
        /// <summary>
        /// 呈茶実績画面の画面情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="rchipNo">チップNo</param>
        /// <returns>呈茶実績登録画面モデル</returns>
        OC9L00216Model GetTeicyaJissekiInfo(string kaisyaCd, string tenpoCd, decimal rttCd, int rchipNo);

        /// <summary>
        /// 呈茶リストの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>呈茶実績登録画面モデル</returns>
        OC9L00216Model GetTeicyaList(string kaisyaCd, string tenpoCd);
    }
}
