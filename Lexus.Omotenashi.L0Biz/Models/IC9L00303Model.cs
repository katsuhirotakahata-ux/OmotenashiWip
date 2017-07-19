using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class IC9L00303Model
    {
        /// <summary>
        /// Beacon取得数
        /// </summary>
        public int beaconNumber { get; set; }

        /// <summary>
        /// Beacon設定
        /// </summary>
        public List<IC9L00303DTO> beaconSettingList { get; set; }
    }
}
