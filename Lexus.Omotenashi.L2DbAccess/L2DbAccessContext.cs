using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Common;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    public class L2DbAccessContext : BaseDbAccessContext
    {
        #region 変数定義
        private INotifyVisitRepository _NotifyVisitRepository;
        #endregion

        #region コンストラクタ
        public L2DbAccessContext()
            : base()
        {
        }
        #endregion

        #region リポジトリ
        public INotifyVisitRepository NotifyVisitRepository
        {
            get { return _NotifyVisitRepository ?? (_NotifyVisitRepository = new NotifyVisitRepository(_connection)); }
        }
        #endregion
    }
}
