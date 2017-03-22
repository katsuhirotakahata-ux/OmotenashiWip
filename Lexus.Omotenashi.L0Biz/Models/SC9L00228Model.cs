using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 予約登録モデル
    /// </summary>
    public class SC9L00228Model : BaseModel
    {
        /// <summary>
        /// 詳細画面共通ヘッダモデル
        /// </summary>
        public OC9L00229Model DetailCommonHeader { get; set; }
    }
}
