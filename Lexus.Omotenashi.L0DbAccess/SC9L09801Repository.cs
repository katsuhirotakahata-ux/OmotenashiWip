using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// SC9L09801_マスタメンテメニューデータアクセス
    /// </summary>
    class SC9L09801Repository : BaseRepository, ISC9L09801Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L09801Repository(BaseDbAccessContext context)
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
