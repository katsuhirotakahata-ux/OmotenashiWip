using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// サンプルDTO
    /// </summary>
    public class MC9L30901SampleDTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public string CdRtt { get; set; }
    }


}
