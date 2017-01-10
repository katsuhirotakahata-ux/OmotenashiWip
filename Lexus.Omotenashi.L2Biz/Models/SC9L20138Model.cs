using Lexus.Omotenashi.L2DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Models
{
    public class SC9L20138Model : BaseModel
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
        /// 明細部
        /// </summary>
        public List<SC9L20138Detail> Detail { get; set; }

        /// <summary>
        /// 役職リスト
        /// </summary>
        public List<SC9L20138Master> YakuSyokuList { get; set; }

        /// <summary>
        /// ペアSCリスト
        /// </summary>
        public List<SC9L20138Master> PeaSyainList { get; set; }

    }
}
