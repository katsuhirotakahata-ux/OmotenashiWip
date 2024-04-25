using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1Biz.Models
{
    /// <summary>
    /// 来店予定取得バッチパラメータモデル
    /// </summary>
    public class GetReservationBatchParamModel
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string strKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string strTenpo { get; set; }

        /// <summary>
        /// 呼び出し元区分
        /// </summary>
        public int kbCaller { get; set; }

        /// <summary>
        /// 処理日
        /// </summary>
        public string strCurrentDate { get; set; }

        /// <summary>
        /// サーバURL(次期ICJ用)
        /// </summary>
        public string serverUrl { get; set; }

        /// <summary>
        /// セッションId(次期ICJ用)
        /// </summary>
        public string sessionId { get; set; }
    }
}
