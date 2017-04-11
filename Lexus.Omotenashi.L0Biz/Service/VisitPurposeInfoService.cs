using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 来店目的情報操作サービス
    /// </summary>
    public class VisitPurposeInfoService : BaseService<L0ServiceContext, L0DbAccessContext>, IVisitPurposeInfoService
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public VisitPurposeInfoService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

        

        #endregion

        #region 非公開関数



        #endregion
    }
}
