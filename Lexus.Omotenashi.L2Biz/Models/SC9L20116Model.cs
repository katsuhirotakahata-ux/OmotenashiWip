using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Models
{
    public class SC9L20116Model : BaseModel
    {
        /// <summary>
        /// 会社コード				
        /// </summary>
        public string kaiyaCd { get; set; }

        /// <summary>
        /// 店舗コード			
        /// </summary>
        public string tenpoCd { get; set; }

        /// <summary>
        /// 来店通知ID			
        /// </summary>
        public decimal rttCd { get; set; }
    }
}
