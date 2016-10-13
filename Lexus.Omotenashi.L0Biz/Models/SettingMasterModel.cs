using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class SettingMasterModel
    {
        /// <summary>
        /// 設定値コード
        /// </summary>
        public string CdSetting { get; set; }

        /// <summary>
        /// 設定値名称
        /// </summary>
        public string MjSetting { get; set; }

        /// <summary>
        /// 設定値
        /// </summary>
        public string MjSetvalue { get; set; }
    }
}
