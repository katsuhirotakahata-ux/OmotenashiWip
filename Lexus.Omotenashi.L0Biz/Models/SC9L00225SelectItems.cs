using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class SC9L00225SelectItems
    {
        /// <summary>
        /// コード
        /// </summary>
        [Column("CD")]
        public string code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [Column("VALUE")]
        public string value { get; set; }

    }
}
