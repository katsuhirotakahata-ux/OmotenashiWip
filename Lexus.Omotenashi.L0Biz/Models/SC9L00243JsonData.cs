using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店詳細_JSONモデル
    /// </summary>
    public class SC9L00243JsonData
    {
        /// <summary>
        /// 来店者通知ID
        /// </summary>
        public decimal RttId;
        
        /// <summary>
        /// 客情報
        /// </summary>
        public List<SC9L00243KyakuData> KyakuList;
     }
}