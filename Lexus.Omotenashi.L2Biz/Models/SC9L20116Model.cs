using Lexus.Omotenashi.L2DbAccess.DTO;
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
        public decimal RaitenTutiId { get; set; }

        /// <summary>
        /// 来店目的コード			
        /// </summary>
        public string RaitenMokutekiCode { get; set; }

        /// <summary>
        /// 来店目的名称			
        /// </summary>
        public string RaitenMokutekiName { get; set; }

        /// <summary>
        /// 待ち/外出区分		
        /// </summary>
        public string MatiGaisyutuKbn { get; set; }

        /// <summary>
        /// 戻り予定日(dd/mm形式の文字列)	
        /// </summary>
        public string ModoriDate { get; set; }

        /// <summary>
        /// 戻り予定時間(ｈｈ/mi形式の文字列)	
        /// </summary>
        public string ModoriTime { get; set; }

        /// <summary>
        /// 処理タイプ(0：受付登録、1：受付修正)
        /// </summary>
        public string DisplayType { get; set; }

        /// <summary>
        /// 来店通知Entity	
        /// </summary>
        public TVWL225TDTO notifyEntity { get; set; }
    }
}
