using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// 基本モデルクラス
    /// </summary>
    public class BaseModel
    {
        /// <summary>
        /// プッシュ通知ユーザID（[機能ID]@[会社コード][店舗コード]）
        /// </summary>
        public string PushUserId { get; set; }
    }
}
