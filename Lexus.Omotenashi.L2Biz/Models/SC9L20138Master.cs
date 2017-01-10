using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// スタッフ連絡先管理画面明細部を保持するデータクラス
    /// </summary>
    public class SC9L20138Master
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// コード
        /// </summary>
        [Column("CD")]
        public string cd { get; set; }

        /// <summary>
        /// 名
        /// </summary>
        [Column("VALUE")]
        public string value { get; set; }
    }
}
