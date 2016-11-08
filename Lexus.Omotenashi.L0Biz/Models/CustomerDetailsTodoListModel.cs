using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 顧客詳細のToDoリストを扱うクラス
    /// </summary>
    public class CustomerDetailsTodoListModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsTodoListModel()
        {
            TodoList = new List<CustomerDetailsTodoModel>();
            StaffList = new List<CustomerDetailsTodoStaffModel>();
        }

        /// <summary>
        /// 会社コード
        /// </summary>
        [JsonProperty(PropertyName = "kaisyaCd")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// ToDoリストID
        /// </summary>
        [JsonProperty(PropertyName = "todoId")]
        public int CdTodoId { get; set; }

        /// <summary>
        /// ToDoリスト
        /// </summary>
        [JsonProperty(PropertyName = "todoList")]
        public List<CustomerDetailsTodoModel> TodoList { get; set; }

        /// <summary>
        /// 担当者リスト
        /// </summary>
        [JsonProperty(PropertyName = "staffList")]
        public List<CustomerDetailsTodoStaffModel> StaffList { get; set; }
    }
}
