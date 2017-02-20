using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class NotificationHistoryRepository : BaseRepository, INotificationHistoryRepository
    {
        #region コンストラクタ
        public NotificationHistoryRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 通知履歴の送信年月日のフォーマット
        /// </summary>
        private const string DD_FORMAT = "yyyyMMdd";

        /// <summary>
        /// 通知履歴の送信時間のフォーマット
        /// </summary>
        private const string TM_FORMAT = "HHmmssfff";
        #endregion

        #region メソッド
        public void CreateNotificationHistory(string kaisyaCd, string tenpoCd, string tutiCd, DateTime transDate, string tutiData)
        {
            Log.Trace("programId.." + this.ProgramId);

            using (DbCommand command = this.Connection.CreateCommand())
            {
                string sql =
                    "INSERT INTO TVWL020T ( "
                  + "       CD_KAISYA "
                  + "     , CD_TENPO "
                  + "     , CD_TUTI "
                  + "     , NO_TUTI "
                  + "     , DD_TUTI "
                  + "     , TM_TUTI "
                  + "     , MJ_TUTI "
                  + "     , DT_SAKUSEI "
                  + "     , DT_KOSIN "
                  + "     , CD_SKSISYA "
                  + "     , CD_KSNSYA "
                  + "     , CD_SKSIKINO "
                  + "     , CD_KSNKINO) "
                  + "VALUES ( "
                  + "       :CD_KAISYA1 "
                  + "     , :CD_TENPO1 "
                  + "     , :CD_TUTI1 "
                  + "     , (SELECT NVL(MAX(NO_TUTI), 0) + 1 "
                  + "           FROM TVWL020T "
                  + "          WHERE CD_KAISYA = :CD_KAISYA2 "
                  + "            AND CD_TENPO = :CD_TENPO2 "
                  + "            AND CD_TUTI = :CD_TUTI2) "
                  + "     , :DD_TUTI "
                  + "     , :TM_TUTI "
                  + "     , :MJ_TUTI "
                  + "     , SYSDATE "
                  + "     , SYSDATE "
                  + "     , :CD_SKSISYA "
                  + "     , :CD_KSNSYA "
                  + "     , :CD_SKSIKINO "
                  + "     , :CD_KSNKINO) ";

                command.CommandText = sql;
                command.Add(":CD_KAISYA1", kaisyaCd);
                command.Add(":CD_TENPO1", tenpoCd);
                command.Add(":CD_TUTI1", tutiCd);
                command.Add(":CD_KAISYA2", kaisyaCd);
                command.Add(":CD_TENPO2", tenpoCd);
                command.Add(":CD_TUTI2", tutiCd);
                command.Add(":DD_TUTI", transDate.ToString(DD_FORMAT));
                command.Add(":TM_TUTI", transDate.ToString(TM_FORMAT));
                command.Add(":MJ_TUTI", tutiData);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                this.ExecuteNonQuery(command);
            }
        }

        public List<TVWL020TDTO> GetNotificationHistory(string kaisyaCd, string tenpoCd, string tutiCd, DateTime acquisitionDate)
        {
            Log.Trace("programId.." + this.ProgramId);

            string sql =
                "SELECT MJ_TUTI "
              + "  FROM TVWL020T "
              + " WHERE CD_KAISYA = :CD_KAISYA "
              + "   AND CD_TENPO = :CD_TENPO "
              + "   AND CD_TUTI = :CD_TUTI "
              + "   AND DD_TUTI = :DD_TUTI "
              + " ORDER BY NO_TUTI ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_TUTI", tutiCd);
            command.Add(":DD_TUTI", acquisitionDate.ToString(DD_FORMAT));

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<TVWL020TDTO>();
            CommonUtil.SetDTOListValueFromDataTable<TVWL020TDTO>(list, dt);

            return list;
        }
        #endregion
    }
}
