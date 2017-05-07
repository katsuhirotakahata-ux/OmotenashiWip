using System;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;

using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.ScStaff;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IScStaffRepository _scStaff = null;
        public IScStaffRepository scStaff
        {
            get { return _scStaff ?? (_scStaff = new ScStaffRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    /// <summary>
    /// 来店者ステータステーブルリポジトリ
    /// </summary>
    public class ScStaffRepository : L3BaseRepository, IScStaffRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public ScStaffRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region スタッフリスト
        #endregion

        #region SC応対
        #endregion

        #region スタッフスケジュール
        #endregion

    }
}
