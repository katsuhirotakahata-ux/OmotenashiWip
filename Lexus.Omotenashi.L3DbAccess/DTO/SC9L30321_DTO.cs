using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    public class SC9L30321_DTO
    {
        public class StaffSchedule
        {
            /// <summary>
            /// スケジュール詳細
            /// </summary>
            [Column("MJ_SCHEDULE")]
            public string Destination { get; set; }
            /// <summary>
            /// 終了時間
            /// </summary>
            [Column("DT_SCHEEND")]
            public string ReturnTime { get; set; }
            /// <summary>
            /// スケジュール区分
            /// </summary>
            [Column("KB_SCHEDULE")]
            public string Status { get; set; }

            public StaffSchedule()
            {
                Destination = string.Empty;
                ReturnTime = string.Empty;
                Status = string.Empty;
            }
        }
    }
}
