using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L3DbAccess.DTO.SC9L30302
{
    /// <summary>
    /// お客様詳細画面用のDTO
    /// </summary>
    public class SC9L30302_vehicleDeliveryInfo_DTO
    {
        /// <summary>
        /// 車両の納車日
        /// </summary>
        [Column("CD_VCL")]
        public decimal? cdVcl { get; set; }

        /// <summary>
        /// 車両の納車日
        /// </summary>
        [Column("DT_DELIVERY")]
        public DateTime? dtDelivery { get; set; }

        /// <summary>
        /// 来店受付時の戻り日付
        /// </summary>
        [Column("DD_UMODORI")]
        public string ddUModori { get; set; }

        /// <summary>
        /// 来店受付時の戻り時間   
        /// </summary>
        [Column("TM_UMODORI")]
        public string tmUModori { get; set; }
        
    }
}
