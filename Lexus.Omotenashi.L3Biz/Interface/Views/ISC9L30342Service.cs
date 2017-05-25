using System.Collections.Generic;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30342;

namespace Lexus.Omotenashi.L3Biz.Interface.Views
{
    /// <summary>
    /// お客様検索結果リスト
    /// </summary>
    public interface ISC9L30342Service
    {
        /// <summary>
        /// お客様検索リスト
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="mode"></param>
        /// <param name="keyWord"></param>
        /// <returns></returns>
        SC9L30342Model GetSearchCstmrInfo(CommonParameter cp, SC9L30342Service.SearchMode mode, string keyWord);
    }
}
