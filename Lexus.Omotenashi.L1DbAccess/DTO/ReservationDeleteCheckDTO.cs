using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    public class ReservationDeleteCheckDTO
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
        /// 予約ID
        /// </summary>
        [Column("NO_YOYAKUID")]
        public string CdYoyaku { get; set; }

        /// <summary>
        /// 更新日
        /// </summary>
        [Column("DT_KOSIN")]
        public string DtKosin { get; set; }
    }
}
