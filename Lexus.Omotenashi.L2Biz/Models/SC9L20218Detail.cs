using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// 洗車一覧ボード詳細
    /// </summary>
    public class SC9L20218Detail : WashWaitVehicleInfo
    {
        /// <summary>
        /// 洗車開始予定時間 
        /// </summary>
        public DateTime WashStartTime { get; set; }

        /// <summary>
        /// 洗車開始時間 
        /// </summary>
        public DateTime? WashActStartTime { get; set; }

        /// <summary>
        /// 洗車終了予定時間 
        /// </summary>
        public DateTime WashEndTime { get; set; }

        /// <summary>
        /// 洗車終了時間 
        /// </summary>
        public DateTime? WashActEndTime { get; set; }

        /// <summary>
        /// 拭き上げ開始予定時間 
        /// </summary>
        public DateTime WipeStartTime { get; set; }

        /// <summary>
        /// 拭き上げ開始時間 
        /// </summary>
        public DateTime? WipeActStartTime { get; set; }

        /// <summary>
        /// 拭き上げ終了予定時間 
        /// </summary>
        public DateTime WipeEndTime { get; set; }

        /// <summary>
        /// 拭き上げ終了時間 
        /// </summary>
        public DateTime? WipeActEndTime { get; set; }
    }
}
