using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.BC9L09906Common.DbUtil;
using Lexus.Omotenashi.BC9L09906Common.Util;

namespace Lexus.Omotenashi.BC9L09906Common.MVCUtil
{
    public abstract class BaseServiceContext
    {
        #region 変数定義
        private BaseDbAccessContext _context;
        private string _programId;
        private Func<string> _userIdFunc;
        #endregion

        public BaseServiceContext(string programId)
        {
            this._programId = programId;
        }

        public BaseServiceContext(string programId,  BaseDbAccessContext context)
            : this(programId)
        {
            this._context = context;
        }

        public BaseDbAccessContext DbContext
        {
            get { return _context; }
        }

        public string ProgramId
        {
            get { return _programId; }
        }

        public string UserId
        {
            get
            {
                if (this._userIdFunc == null)
                {
                    return "unknown";
                }
                else
                {
                    return this._userIdFunc();
                }
            }
        }

        public void SetUserIdFunc(Func<string> func)
        {
            this._userIdFunc = func;
            this._context.SetUserIdFunc(func);
            LoggerProvider.SetUserIdFunc(func);
        }

        public Func<string> UserIdFunc
        {
            get { return this._userIdFunc; }
        }

        public void Start()
        {
            this._context.BeginTransaction();
        }

        public void Success()
        {
            this._context.Commit();
        }

        public void Abort()
        {
            if (this._context != null
                && this._context.Connection != null
                && this._context.CurrentTransaction != null)
            {
                this._context.Rollback();
            }
        }
    }
}
