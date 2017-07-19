using System;
using System.Collections.Generic;
using System.Globalization;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.MC9L30343Biz.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class MC9L30343Model
    {
        /// <summary>
        /// 退店客リスト
        /// </summary>
        public List<MC9L30343Cstmr> list { get; set; }

        public MC9L30343Model() 
        {
            list = new List<MC9L30343Cstmr>();
        }

    }

    public class MC9L30343Cstmr 
    {

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal cdRtt { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public int noChip { get; set; }

        /// <summary>
        /// チップ区分
        /// </summary>
        public string kbChip { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal cstmrId { get; set; }
    }

}
