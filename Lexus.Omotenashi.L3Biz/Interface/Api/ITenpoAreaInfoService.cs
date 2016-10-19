
namespace Lexus.Omotenashi.L3Biz.Service.Interface
{

    /// <summary>
    /// ラウンジ等の空き情報を取得するAPI
    /// </summary>
    public interface ITenpoAreaInfoService
    {
        /// <summary>
        /// 店内エリアの空き情報を取得して返却する
        /// </summary>
        /// <param name="cmKey">共通キークラス</param>
        /// <returns>店内エリア空き情報取得結果クラス</returns>
        AvailablesSeats Get(CommonKey cmKey);
    }
}
