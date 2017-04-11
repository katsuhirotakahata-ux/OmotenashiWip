using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 来店通知情報操作データアクセス
    /// </summary>
    class VisitPurposeInfoRepository : BaseRepository, IVisitPurposeInfoRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public VisitPurposeInfoRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数



        #endregion

        #region 非公開関数



        #endregion
    }
}
