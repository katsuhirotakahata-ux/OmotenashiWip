using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30303;

namespace Lexus.Omotenashi.L3Biz.Service.Interface.Views
{
    /// <summary>
    /// お客様詳細画面のサービス
    /// </summary>
    public interface ISC9L30303Service
    {
        /// <summary>
        /// 共通部h人
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        SC9L30303Model GetParameter(string CdKaisya, string CdTenpo, decimal rttId, decimal noChip);
    }
}
