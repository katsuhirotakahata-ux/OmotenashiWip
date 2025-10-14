using Lexus.Omotenashi.L2DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Models
{
    public class SC9L20145Model : BaseModel
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 検索タイプ
        /// </summary>
        public string SearchType { get; set; }

        /// <summary>
        /// 明細部
        /// </summary>
        public List<SC9L20145Detail> Detail { get; set; }
        
        /// <summary>
        /// 排他エラーメッセージ
        /// </summary>
        public string MSG20145001 { get; set; }
    }
}
