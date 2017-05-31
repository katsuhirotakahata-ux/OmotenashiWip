using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 施設情報
    /// </summary>
    public class FacilityDTO
    {
        /// <summary>
        /// 施設コード
        /// </summary>
        [Column("CD_SISETU")]
        public decimal Id { get; set; }

        /// <summary>
        /// 施設名称
        /// </summary>
        [Column("MJ_SISETU")]
        public string Name { get; set; }

        /// <summary>
        /// 施設備考１
        /// </summary>
        [Column("MJ_BIKO1")]
        public string Sub1 { get; set; }

        /// <summary>
        /// 施設備考２
        /// </summary>
        [Column("MJ_BIKO2")]
        public string Sub2 { get; set; }
    }
}
