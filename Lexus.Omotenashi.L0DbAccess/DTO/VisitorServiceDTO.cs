using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 
    /// </summary>
    public class CustomersDTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public string rttCd { get; set; }

        /// <summary>
        /// 顔通知ID
        /// </summary>
        [Column("CD_KAOTUTI")]
        public string kaotutiCd { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public string cstmrCd { get; set; }

        /// <summary>
        /// お客様_ｶﾅ性
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string okyakuseKn { get; set; }
        
        /// <summary>
        /// お客様_ｶﾅ名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string okyakumeKn { get; set; }
        
        /// <summary>
        /// お客様名_漢字
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string okyakumKj { get; set; }
        
        /// <summary>
        /// 続柄
        /// </summary>
        [Column("KB_ZOKUGARA")]
        public string zokugaraKb { get; set; }

        /// <summary>
        /// 作成日
        /// </summary>
        [Column("DT_SAKUSEI")]
        public string sakuseiDt { get; set; }

        /// <summary>
        /// 更新日
        /// </summary>
        [Column("DT_KOSIN")]
        public string kosinDt { get; set; }

    }
}
