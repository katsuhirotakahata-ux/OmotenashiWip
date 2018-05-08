using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface;

namespace Lexus.Omotenashi.L3DbAccess.Repository
{
    /// <summary>
    /// セルフ洗車番号登録
    /// </summary>
    public class SC9L30918Repository : L3BaseRepository, ISC9L30918Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30918Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

    }
}
