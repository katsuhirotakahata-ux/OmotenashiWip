using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess
{
    class GeneralNotificationRepository : BaseRepository, IGeneralNotificationRepository
    {
        #region コンストラクタ
        public GeneralNotificationRepository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region メソッド
        public List<NotificationDestinationDTO> GetNotificationDestination(string kaisyaCd, string tenpoCd, string tutiCd)
        {
            Log.Trace("programId.." + this.ProgramId);

            string sql =
                "SELECT CD_KAISYA, CD_TENPO, CD_TUTI, CD_PROGRAM "
                + "FROM TVWL002M "
                + "WHERE CD_KAISYA = :CD_KAISYA "
                + "  AND CD_TENPO = :CD_TENPO "
                + "  AND CD_TUTI = :CD_TUTI ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_TUTI", tutiCd);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<NotificationDestinationDTO>();
            CommonUtil.SetDTOListValueFromDataTable<NotificationDestinationDTO>(list, dt);

            return list;
        }
        #endregion
    }
}
