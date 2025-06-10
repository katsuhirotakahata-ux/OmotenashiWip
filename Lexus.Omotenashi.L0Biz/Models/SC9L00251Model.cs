using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class SC9L00251Model : BaseModel
    {
        /// <summary>
        /// 販売店コード
        /// </summary>
        public string CdHanbaiten { set; get; }
        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }
        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }
        /// <summary>
        /// 戻り先URL
        /// </summary>
        public string BackURL { get; set; }
    }
}
