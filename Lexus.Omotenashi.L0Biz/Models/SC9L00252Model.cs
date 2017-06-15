using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models.VehicleWashMaster;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class SC9L00252Model : BaseModel
    {

        /// <summary>
        /// 作業時間設定情報
        /// </summary>
        public List<NumberofWashWorkInfo> rWorkTime { get; set; }

        /// <summary>
        /// 作業人数設定情報(追加設定)
        /// </summary>
        public List<WashWorkerNumInfo> lWashWorkerNum { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00252Model() 
        {
            lWashWorkerNum = new List<WashWorkerNumInfo>();
            rWorkTime = new List<NumberofWashWorkInfo>();
        }
    }
}
