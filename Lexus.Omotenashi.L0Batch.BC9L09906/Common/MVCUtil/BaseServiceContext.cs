using Lexus.Omotenashi.BC9L09906Common.DbUtil;
using Lexus.Omotenashi.BC9L09906Common.Util;
using System;

namespace Lexus.Omotenashi.BC9L09906Common.MVCUtil
{
    public abstract class BaseServiceContext
    {
        #region 変数定義
        private BaseDbAccessContext _context;
        private string _programId;
        private Func<string> _userIdFunc;
        private Func<string> _hanbaitenCdFunc;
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

        public string HanbaitenCd
        {
            get
            {
                if (this._hanbaitenCdFunc == null)
                {
                    return "*****";
                }
                else
                {
                    return this._hanbaitenCdFunc();
                }
            }
        }

        public void SetUserIdFunc(Func<string> func)
        {
            this._userIdFunc = func;
            this._context.SetUserIdFunc(func);
            LoggerProvider.SetUserIdFunc(func);
        }

        public void SetCdHanbaitenFunc(Func<string> func)
        {
            this._hanbaitenCdFunc = func;
            this._context.SetCdHanbaitenFunc(func);
        }

        public void SetCdKaisyaFunc(Func<string> func)
        {
            this._context.SetCdKaisyaFunc(func);
        }

        public void SetCdSyozotenFunc(Func<string> func)
        {
            this._context.SetCdSyozotenFunc(func);
        }

        public void SetCdDealerFunc(Func<string> func)
        {
            this._context.SetCdDealerFunc(func);
        }

        public Func<string> UserIdFunc
        {
            get { return this._userIdFunc; }
        }

        public Func<string> CdHanbaitenFunc
        {
            get { return this._hanbaitenCdFunc; }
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
