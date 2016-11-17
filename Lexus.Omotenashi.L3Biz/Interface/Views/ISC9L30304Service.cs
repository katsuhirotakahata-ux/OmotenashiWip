using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface.Views
{
    /// <summary>
    /// 呈茶実績登録画面のサービス
    /// </summary>
    public interface ISC9L30304Service
    {
        /// <summary>
        /// 呈茶実績画面の画面情報取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>呈茶実績登録画面モデル</returns>
        SC9L30304Model GetTeicyaJissekiInfo(CommonKey ck, int rttCd, string tAreaCd);
    }
}
