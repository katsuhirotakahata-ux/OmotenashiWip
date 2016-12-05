using System;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Common;
using Lexus.Omotenashi.L3DbAccess.Repository.Common;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IL3PushNotifyRepository _L3PushNotify = null;
        public IL3PushNotifyRepository L3PushNotify
        {
            get { return _L3PushNotify ?? (_L3PushNotify = new L3PushNotifyRepository(this)); }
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
        public L3PushNotifyRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// ゲートカメラコードを取得
        /// </summary>
        /// <param name="rttID"></param>
        /// <returns></returns>
        public string GetGateCameraCode(decimal rttID)
        {
            string ret = "";
            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 通知処理(GetGateCameraCode) 
                       SELECT CD_GCAMERA
                         FROM TVWL225T L225T
                        WHERE CD_RTT = :CD_RTT";

                cmd.Parameters.Add(new OracleParameter(":CD_RTT", rttID));

                var dt = new DataTable();
                this.Fill(dt, cmd);

                // ゲートカメラコードを取得する
                if (dt != null && dt.Rows.Count > 0) 
                {
                    ret = dt.Rows[0][0].ToString();
                }
            }
            return ret;
        }
    }
}
