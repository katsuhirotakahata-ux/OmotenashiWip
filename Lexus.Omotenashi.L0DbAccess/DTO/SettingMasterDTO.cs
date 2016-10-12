using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class SettingMasterDTO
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
        /// 業務ブロックコード
        /// </summary>
        [Column("CD_GMBLOCK")]
        public string CdGmblock { get; set; }

        /// <summary>
        /// 設定値コード
        /// </summary>
        [Column("CD_SETTING")]
        public string CdSetting { get; set; }

        /// <summary>
        /// 設定値名称
        /// </summary>
        [Column("MJ_SETTING")]
        public string MjSetting { get; set; }

        /// <summary>
        /// 設定値
        /// </summary>
        [Column("MJ_SETVALUE")]
        public string MjSetvalue { get; set; }

    }
}
