using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// APNs通知ユーザDTO
    /// </summary>
    public class PushAPNsUserDTO
    {
        /// <summary>
        /// 社員コード
        /// </summary>
        [Column("CD_SYAIN")]
        public string CdSyain { get; set; }
    }
}
