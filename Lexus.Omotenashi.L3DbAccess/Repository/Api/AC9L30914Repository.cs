using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IAC9L30914Repository _AC9L30914 = null;
        public IAC9L30914Repository AC9L30914
        {
            get { return _AC9L30914 ?? (_AC9L30914 = new AC9L30914Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    public class AC9L30914Repository : L3BaseRepository, IAC9L30914Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public AC9L30914Repository(L3DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        #endregion

    }
}
