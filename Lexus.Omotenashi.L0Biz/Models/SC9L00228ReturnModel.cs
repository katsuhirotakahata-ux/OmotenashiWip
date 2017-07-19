using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 予約登録戻り値モデル
    /// </summary>
    public class SC9L00228ReturnModel : BaseModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00228ReturnModel()
        {
            CdYoyaku = 0;
            CdUkest = string.Empty;
            IsPushOutput = false;
            IsPushPurposeChange = false;
        }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 受付ステータス
        /// </summary>
        public string CdUkest { get; set; }

        /// <summary>
        /// 外出時のPUSH可否
        /// </summary>
        public bool IsPushOutput { get; set; }

        /// <summary>
        /// 目的変更時のPUSH可否（受付完了）
        /// </summary>
        public bool IsPushPurposeChange { get; set; }

    }
}
