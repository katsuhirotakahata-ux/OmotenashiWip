using Lexus.Omotenashi.Common.Constant;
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
        public GeneralNotificationRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        public List<NotificationDestinationDTO> GetNotificationDestination(string kaisyaCd, string tenpoCd, string tutiCd, string subKbn)
        {
            Log.Trace("programId.." + this.ProgramId);

            //おもてなし-979 p.sandymyat 2019/01/07 upd start
            string sql =
                "SELECT CD_KAISYA, CD_TENPO, CD_TUTI, CD_PROGRAM "
                + "FROM TVWL002M "
                + "WHERE CD_KAISYA = :CD_KAISYA "
                + "  AND CD_TENPO = :CD_TENPO "
                + "  AND CD_TUTI = :CD_TUTI "
                + "  AND KB_SUB = :KB_SUB "
                + "  AND KB_TUTI = '1' ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_TUTI", tutiCd);
            command.Add(":KB_SUB", subKbn);
            //おもてなし-979 p.sandymyat 2019/01/07 upd end

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<NotificationDestinationDTO>();
            CommonUtil.SetDTOListValueFromDataTable<NotificationDestinationDTO>(list, dt);

            return list;
        }
        #endregion

        /// <summary>
        /// エリア名を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="areaCd">エリアコード</param>
        /// <returns>エリア名</returns>
        public string GetBoothName(string kaisyaCd, string tenpoCd, string areaCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT L301M.MJ_TANAMEA                 ");
                sql.AppendLine("   FROM TVWL301M L301M                   ");
                sql.AppendLine("  WHERE L301M.CD_KAISYA     = :CD_KAISYA ");
                sql.AppendLine("    AND L301M.CD_TENPO      = :CD_TENPO  ");
                sql.AppendLine("    AND L301M.CD_TAREA      = :CD_TAREA  ");

                command.CommandText = sql.ToString();

                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_TAREA", areaCd);

                Fill(dt, command);
            }

            List<BoothInfoDTO> list = new List<BoothInfoDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list.Select(x => x.MjTanamea).FirstOrDefault();
        }
    }
}
