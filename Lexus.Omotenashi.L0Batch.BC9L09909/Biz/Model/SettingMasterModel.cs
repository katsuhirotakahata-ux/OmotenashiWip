using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.BC9L09909Biz.Models
{
    public class SettingMasterModel
    {
        /// <summary>
        /// 設定コード
        /// </summary>
        public string SettingCode { get; set; }

        /// <summary>
        /// 設定名称
        /// </summary>
        public string SettingKey { get; set; }

        /// <summary>
        /// 設定値
        /// </summary>
        public string SettingValue  { get; set; }
    }
}
