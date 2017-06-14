using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO.VehicleWashMaster
{
    /// <summary>
    /// 洗車作業時間マスタDTO
    /// </summary>
    public class TVWL321M_DTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        ///// <summary>
        ///// 洗車枠計画日
        ///// </summary>
        //[Column("DD_WASHSPEC")]
        //public string DdWashSpec { get; set; }

        /// <summary>
        /// 洗車枠設定番号
        /// </summary>
        [Column("NO_WSETTING")]
        public int NoSetting { get; set; }

        /// <summary>
        /// 基本設定フラグ
        /// </summary>
        [Column("FL_WDEFAULT")]
        public string FlWDefault { get; set; }

        /// <summary>
        /// 洗車枠開始時間
        /// </summary>
        [Column("DT_WSPECST")]
        public string DtWSpecSt { get; set; }

        /// <summary>
        /// 洗車枠終了時間
        /// </summary>
        [Column("DT_WSPECED")]
        public string DtWSpecEd { get; set; }

        /// <summary>
        /// 1時間あたりの作業人数
        /// </summary>
        [Column("NO_WPEOPLE")]
        public int NoWPeople { get; set; }
    }

    /// <summary>
    /// 洗車能力マスタ
    /// </summary>
    public class TVWL314M_DTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string DdWashplan { get; set; }

        /// <summary>
        /// 洗車計画時間
        /// </summary>
        [Column("TM_WASHHOUR")]
        public int TmWashHour { get; set; }

        /// <summary>
        /// 1時間あたりの洗車作業可能台数
        /// </summary>
        [Column("NO_HOURSPEC")]
        public int NoHourSpec { get; set; }

        /// <summary>
        /// 1時間あたりの作業人数
        /// </summary>
        [Column("NO_WPEOPLE")]
        public int NoWPeople { get; set; }
    }
}

