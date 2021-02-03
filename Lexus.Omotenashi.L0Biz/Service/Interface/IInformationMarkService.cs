using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// インフォメーションマーク表示判定APIインターフェース
    /// </summary>
    public interface IInformationMarkService
    {
        /// <summary>
        /// インフォメーションマーク表示有無を取得する（単体）
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="judgeInfo"></param>
        /// <returns></returns>
        InformationMarkDisplayResultInfo CheckInformationMarkDisplay(string cdKaisya, string cdTenpo, InformationMarkDisplayJudgeInfo judgeInfo);

        /// <summary>
        /// インフォメーションマーク表示有無を取得する（複数）
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="judgeInfoList"></param>
        /// <returns></returns>
        List<InformationMarkDisplayResultInfo> CheckInformationMarkDisplay(string cdKaisya, string cdTenpo, List<InformationMarkDisplayJudgeInfo> judgeInfoList);
    }
}
