using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ISC9L09914Service
    {
        /// <summary>
        /// 通知履歴のデータを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>通知履歴</returns>
        List<SC9L09914NotificationHistory> GetNotificationHistoryMaster(string cdKaisya, string cdTenpo);
    }
}
