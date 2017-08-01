using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;

namespace Lexus.Omotenashi.Common.MVCUtil
{
    public class BaseService<ServiceT, DbT> : MarshalByRefObject
        where ServiceT : BaseServiceContext
        where DbT : BaseDbAccessContext
    {
        #region 変数定義

        private ServiceT _serviceContext;
        private DbT _dbContext;

        #endregion
        #region コンストラクタ
        /// <summary>
        /// BaseServiceを初期化する
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public BaseService(ServiceT context)
        {
            this._serviceContext = context;
            this._dbContext = (DbT)context.DbContext;
        }

        #endregion

        #region プロパティ
        /// <summary>
        /// サービスコンテキスト
        /// </summary>
        protected ServiceT ServiceContext
        {
            get { return _serviceContext; }
        }

        /// <summary>
        /// プログラムIDを取得する。
        /// </summary>
        protected string ProgramId
        {
            get { return _serviceContext.ProgramId; }
        }

        /// <summary>
        /// ユーザIDを取得する。
        /// </summary>
        protected string UserId
        {
            get { return _serviceContext.UserId; }
        }

        /// <summary>
        /// DBアクセスコンテキスト
        /// </summary>
        protected DbT DbContext
        {
            get { return _dbContext; }
        }

        #endregion
    }
}
