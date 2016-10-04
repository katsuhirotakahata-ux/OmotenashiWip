using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// 来店通知APIのInterfaceクラス
    /// </summary>
    public interface INotifyVisitService
    {
        /// <summary>
        /// 来店通知関連処理用のインターフェース
        /// </summary>
        /// <param name="info">来店通知情報データクラス</param>
        /// <returns>終了コード</returns>
        string Notify(NotifyVisitInfo info);
    }
}
