using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// 非通知種別情報を保持するデータクラス
    /// </summary>
    public class NonNotifyTypeData
    {
        /// <summary>
        /// 非通知種別コード
        /// </summary>
        [Column("CD_HTSYUBETU")]
        public string CdHtsyubetu { get; set; }

        /// <summary>
        /// 非通知種別名称
        /// </summary>
        [Column("MJ_HTNM")]
        public string MjHtnm { get; set; }
    }
}
