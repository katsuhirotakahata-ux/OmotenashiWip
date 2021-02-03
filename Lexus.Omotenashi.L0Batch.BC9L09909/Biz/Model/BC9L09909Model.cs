using System;
using System.Collections.Generic;
using System.Globalization;
using Lexus.Omotenashi.BC9L09909Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.BC9L09909Biz.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class BC9L09909Model
    {
        /// <summary>
        /// 代表会社コード
        /// </summary>
        public string CdKaisyaTop { get; set; }

        /// <summary>
        /// ai21稼働開始時間
        /// </summary>
        public string Ai21StartTime { get; set; }

        /// <summary>
        /// バッチPG名
        /// </summary>
        public string BatchName { get; set; }

        /// <summary>
        /// バッチPGの相対パス
        /// </summary>
        public string BatchPath { get; set; }
    }
}
