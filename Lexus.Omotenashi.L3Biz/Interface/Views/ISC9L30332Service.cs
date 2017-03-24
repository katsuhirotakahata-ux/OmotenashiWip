using System;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30332;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Interface.Views
{
    /// <summary>
    /// 統合画面
    /// </summary>
    public interface ISC9L30332Service
    {
        /// <summary>
        /// 初期パラメータ取得
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        SC9L30332Model GetInitParameter(CommonParameter param);
    }
}
