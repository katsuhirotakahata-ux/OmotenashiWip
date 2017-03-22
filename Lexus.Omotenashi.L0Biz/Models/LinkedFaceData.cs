using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店通知に紐づく顔情報を保持するクラス.
    /// </summary>
    public class LinkedFaceData
    {
        /// <summary>
        /// 顔通知ID
        /// </summary>
        public decimal CdKaotuti { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 状態区分
        /// </summary>
        public string KbZokugara { get; set; }

    }
}
