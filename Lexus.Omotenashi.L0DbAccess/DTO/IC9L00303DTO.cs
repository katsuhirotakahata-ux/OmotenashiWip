using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class IC9L00303DTO
    {
        /// <summary>
        /// BeaconUUID
        /// </summary>
        [Column("CD_UUID")]
        public string CdUuid { get; set; }

        /// <summary>
        /// Beacon信号メジャーID
        /// </summary>
        [Column("CD_MAJOR")]
        public string CdMajor { get; set; }

        /// <summary>
        /// Beacon信号マイナーID
        /// </summary>
        [Column("CD_MINOR")]
        public string CdMinor { get; set; }

        /// <summary>
        /// RSSI閾値
        /// </summary>
        [Column("MJ_RSSI")]
        public string MjRssi { get; set; }
    }
}
