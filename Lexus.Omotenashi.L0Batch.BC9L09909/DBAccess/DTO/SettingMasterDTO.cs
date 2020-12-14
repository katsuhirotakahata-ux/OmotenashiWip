using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09909Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.BC9L09909DBAccess.DTO
{
    public class SettingMasterDTO
    {
        /// <summary>
        /// 設定値コード
        /// </summary>
        [Column("CD_SETTING")]
        public string SettingCode { get; set; }

        /// <summary>
        /// 設定値名称
        /// </summary>
        [Column("MJ_SETTING")]
        public string SettingKey { get; set; }

        /// <summary>
        /// 設定値
        /// </summary>
        [Column("MJ_SETVALUE")]
        public string SettingValue { get; set; }
    }
}
