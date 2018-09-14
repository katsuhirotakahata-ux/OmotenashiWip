using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// システムURL取得　
    /// </summary>
    public class SystemUrlMasterModel
    {
        /// <summary>
        /// URL区分
        /// </summary>
        public string KbUrl{ get; set; }

        /// <summary>
        /// システムURL
        /// </summary>
        public string MjUrl{ get; set; }
    }
}
