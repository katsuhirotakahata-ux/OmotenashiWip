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
        /// <param name="cp">共通キークラス</param>
        /// <returns>呈茶実績登録画面モデル</returns>
        OC9L00216Model GetTeicyaMasterInfo(CommonParameter cp);
    }
}
