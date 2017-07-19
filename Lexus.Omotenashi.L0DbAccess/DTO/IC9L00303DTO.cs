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
        [Column("NU_BEACOMA")]
        public int NuBeacoma { get; set; }

        /// <summary>
        /// Beacon信号マイナーID
        /// </summary>
        [Column("NU_BEACOMI")]
        public int NuBeacomi { get; set; }

        /// <summary>
        /// RSSI閾値
        /// </summary>
        [Column("MJ_RSSI")]
        public int MjRssi { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTarea { get; set; }

        /// <summary>
        /// テーブルNO
        /// </summary>
        [Column("CD_TABLENO")]
        public string CdTableno { get; set; }
    }
}
