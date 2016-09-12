using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// 来店通知サービス
    /// </summary>
    public class NotifyVisitService : BaseService<L2ServiceContext, L2DbAccessContext>, INotifyVisitService
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public NotifyVisitService(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 来店通知関連処理用のインターフェース
        /// </summary>
        /// <param name="info">来店通知情報データクラス</param>
        /// <returns>終了コード</returns>
        public string Notify(NotifyVisitInfo info)
        {
            return "0";
        }


        #endregion
    }
}
