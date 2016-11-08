using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細のToDo項目を扱うクラス
    /// </summary>
    public class CustomerDetailsTodoModel
    {
        /// <summary>
        /// ToDoリストID
        /// </summary>
        [JsonProperty(PropertyName = "todoId")]
        public int CdTodoId { get; set; }

        /// <summary>
        /// 工程コード
        /// (1:出迎え、2:店内、3:回送、4:引渡し)
        /// </summary>
        [JsonProperty(PropertyName = "proc")]
        public string CdKotei { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        [JsonProperty(PropertyName = "content")]
        public string MjNaiyo { get; set; }

        /// <summary>
        /// 通知
        /// </summary>
        [JsonProperty(PropertyName = "notice")]
        public string MjTuti { get; set; }

        /// <summary>
        /// 担当者コード
        /// </summary>
        [JsonProperty(PropertyName = "staffCd")]
        public string CdSyain { get; set; }
    }
}
