using System;
using System.Data.Common;
using System.Data.OracleClient;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface.Common;
using Lexus.Omotenashi.L3DbAccess.Repository.Common;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IL3PushNotifyRepository _L3PushNotify = null;
        public IL3PushNotifyRepository L3PushNotify
        {
            get { return _L3PushNotify ?? (_L3PushNotify = new L3PushNotifyRepository(_programId, UserId, _connection)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Common
{
    public class L3PushNotifyRepository : L3BaseRepository, IL3PushNotifyRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public L3PushNotifyRepository(string programId, string userId, DbConnection con)
            : base(programId, userId, con)
        {
        }
    }
}
