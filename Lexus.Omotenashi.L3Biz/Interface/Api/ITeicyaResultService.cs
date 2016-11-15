using System.Data.Common;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    /// <summary>
    /// 呈茶実績登録
    /// </summary>
    public interface ITeicyaResultService
    {
        /// <summary>
        /// 呈茶実績登録
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">呈茶実績データクラス</param>
        /// <returns>終了コード</returns>
        int Set(CommonKey ck, ServingResultInfo arg);
    }
}
