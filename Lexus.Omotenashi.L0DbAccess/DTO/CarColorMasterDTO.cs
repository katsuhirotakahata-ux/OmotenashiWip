using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class CarColorMasterDTO
    {
        /// <summary>
        /// カラーコード
        /// </summary>
        [Column("CD_COLOR")]
        public string ColorCode { get; set; }

        /// <summary>
        /// カラー名称
        /// </summary>
        [Column("KJ_COLOR")]
        public string ColorName { get; set; }

    }
}
