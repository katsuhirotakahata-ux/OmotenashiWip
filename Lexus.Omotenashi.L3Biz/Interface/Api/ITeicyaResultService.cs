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
        /// <param name="ck"></param>
        /// <param name="arg"></param>
        /// <returns>終了コード</returns>
        int Set(CommonKey ck, ServingResultInfo arg, DbTransaction txn);
    }
}
