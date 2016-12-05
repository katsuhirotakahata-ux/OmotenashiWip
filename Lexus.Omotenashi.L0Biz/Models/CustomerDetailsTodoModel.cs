using Lexus.Omotenashi.L0DbAccess.DTO;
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
        /// コンストラクタ
        /// </summary>
        public CustomerDetailsTodoModel()
        {
        }

        /// <summary>
        /// ToDoリストDTO で初期化
        /// </summary>
        /// <param name="tdo">ToDoリストDTO</param>
        public CustomerDetailsTodoModel(TodoDTO tdo)
        {
            CdTodoId = tdo.CdTodoid;
            CdKotei = tdo.CdKotei;
            MjNaiyo = tdo.MjNaiyo;
            MjTuti = tdo.MjTuti;
            CdSyain = tdo.CdSyain;
        }

        /// <summary>
        /// ToDoリストID
        /// </summary>
        [JsonProperty(PropertyName = "todoId")]
        public decimal? CdTodoId { get; set; }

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

        /// <summary>
        /// チェック
        /// </summary>
        [JsonProperty(PropertyName = "checked")]
        public bool Checked { get; set; }
    }

    /// <summary>
    /// ToDoリストの工程
    /// </summary>
    public class CustomerDetailsTodoProc
    {
        /// <summary>
        /// 出迎え
        /// </summary>
        public const string Welcome = "1";

        /// <summary>
        /// 店内
        /// </summary>
        public const string InStore = "2";

        /// <summary>
        /// 回送
        /// </summary>
        public const string Forwarding = "3";

        /// <summary>
        /// 引渡し
        /// </summary>
        public const string Delivery = "4";

        /// <summary>
        /// 全ての工程
        /// </summary>
        static private List<string> _all;

        /// <summary>
        /// 全ての工程を取得
        /// </summary>
        static public List<string> All
        {
            get
            {
                if (_all == null)
                {
                    _all = new List<string>();
                    _all.Add(Welcome);
                    _all.Add(InStore);
                    _all.Add(Forwarding);
                    _all.Add(Delivery);
                }
                return _all;
            }
        }
    }
}
