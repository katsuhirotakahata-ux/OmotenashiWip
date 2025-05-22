using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L4DbAccess;
//using Lexus.Omotenashi.L4Biz.Service.Interface;

namespace Lexus.Omotenashi.L4Biz.Service
{
    public class L4ServiceContext : BaseServiceContext
    {
        #region 変数定義
        #endregion

        public L4ServiceContext(string programId)
            : base(programId, new L4DbAccessContext(programId))
        {
        }

        public L4ServiceContext(string programId, string hanbaitenCd)
            : base(programId, new L4DbAccessContext(programId))
        {
            this.SetCdHanbaitenFunc(() => hanbaitenCd);
        }

        public L4ServiceContext(string programId, BaseDbAccessContext dbContext)
            : base(programId, dbContext)
        {
        }

        #region サービスコンテキスト取得
        #endregion
    }
}
