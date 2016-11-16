using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L3DbAccess.DTO.SC9L30303
{
    /// <summary>
    /// お客様詳細画面用のDTO
    /// </summary>
    public class SC9L30303_DTO
    {
        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public int? cdVehicle { get; set; }

        /// <summary>
        /// 顧客ID    
        /// </summary>
        [Column("CD_CSTMR")]
        public int? cdCustomer { get; set; }
    }
}
