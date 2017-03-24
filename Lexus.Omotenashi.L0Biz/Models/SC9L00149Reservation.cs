using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店詳細_予約情報モデル
    /// </summary>
    public class SC9L00149Reservation : BaseModel
    {
        /// <summary>
        /// 来店予約時刻(mm:dd)
        /// </summary>
        public string DtYoyaku { get; set; }

        /// <summary>
        /// 担当TS
        /// </summary>
        public string TantoTs { get; set; }

        /// <summary>
        /// 明細部
        /// </summary>
        public List<SC9L00149ReservationDetail> Detail { get; set; }

    }
}