using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    public class IC9L30919StartedWashInfoDTO
    {
        /// <summary>
        /// 洗車開始実績日時
        /// </summary>
        [Column("DT_WASHST")]
        public DateTime DtWashSt { get; set; }
    }

    public class IC9L30919GetHourSpecDTO
    {
        /// <summary>
        /// 1時間当たりの洗車作業可能台数
        /// </summary>
        [Column("NO_HOURSPEC")]
        public int noHourSpec { get; set; }
    }

}
