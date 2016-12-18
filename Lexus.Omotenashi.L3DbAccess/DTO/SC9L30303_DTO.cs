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
        public decimal? idVehicle { get; set; }

        /// <summary>
        /// 顧客ID    
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal? idCustomer { get; set; }

        /// <summary>
        /// 顧客ID(チップの顧客ID)   
        /// </summary>
        [Column("CHIP_CSTMR")]
        public decimal? idCustomerChip { get; set; }
        
        /// <summary>
        /// ToDoID    
        /// </summary>
        [Column("CD_TODOID")]
        public decimal? idTodo { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal? cdYoyaku { get; set; }

        /// <summary>
        /// 予約日    
        /// </summary>
        [Column("DT_YOYAKU")]
        public string dtYoyaku { get; set; }
    }
}
