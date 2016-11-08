using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細のToDo担当者を扱うクラス
    /// </summary>
    public class CustomerDetailsTodoStaffModel
    {
        /// <summary>
        /// 担当者コード
        /// </summary>
        [JsonProperty(PropertyName = "staffCd")]
        public string CdSyain { get; set; }

        /// <summary>
        /// 担当者名
        /// </summary>
        [JsonProperty(PropertyName = "staffName")]
        public string KjSyainMei { get; set; }
    }
}
