using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// スタッフスケジュールテーブル
    /// </summary>
    public class StaffSchedule2T_DTO : STAFF_SCHEDULE2T_DTO
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public StaffSchedule2T_DTO(string funcId, string user)
            : base(funcId, user)
        {
        }
    }
}
