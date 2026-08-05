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

        /// <summary>
        /// 通知を保存します。一意制約違反の場合、リトライします。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="transDate">送信日時</param>
        /// <param name="tutiData">通知内容</param>
        /// <param name="retryMax">リトライ回数</param>
        public void CreateNotificationHistory(string kaisyaCd, string tenpoCd, string tutiCd, DateTime transDate, string tutiData, int retryMax)
        {
            Log.Trace("programId.." + this.ProgramId);

            Boolean retryFlg = true;
            int retryCount = 0;

            while (retryFlg)
            {
                retryFlg = false;

                try
                {
                    ExecuteNotificationHistory(kaisyaCd, tenpoCd, tutiCd, transDate, tutiData);
                }
                catch (Oracle.ManagedDataAccess.Client.OracleException ex)
                {
                    // 一意制約違反ならば、再度SQLを実行する。 
                    if (ex.Message.IndexOf("ORA-00001") >= 0)
                    {
                        if (retryCount < retryMax)
                        {
                            retryFlg = true;
                            retryCount = retryCount + 1;
                        }
                        else
                        {
                            throw;
                        }
                    }
                    else
                    {
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// 通知を保存します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="transDate">送信日時</param>
        /// <param name="tutiData">通知内容</param>
        private void ExecuteNotificationHistory(string kaisyaCd, string tenpoCd, string tutiCd, DateTime transDate, string tutiData)
        {

            using (DbCommand command = this.Connection.CreateCommand())
            {
                string sql =
                    "INSERT INTO TVWL020T ( "
                  + "       CD_HANBAITEN "
                  + "     , CD_KAISYA "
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
                  + "       :CD_HANBAITEN "
                  + "     , :CD_KAISYA1 "
                  + "     , :CD_TENPO1 "
                  + "     , :CD_TUTI1 "
                  + "     , (SELECT NVL(MAX(NO_TUTI), 0) + 1 "
                  + "           FROM TVWL020T "
                  + "          WHERE CD_HANBAITEN = :CD_HANBAITEN "
                  + "            AND CD_KAISYA = :CD_KAISYA2 "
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
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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


        /// <summary>
        /// 通知履歴を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCdList">通知IDリスト</param>
        /// <param name="acquisitionDate">取得日付</param>
        /// <returns>通知履歴</returns>
        public List<TVWL020TDTO> GetNotificationHistory(string kaisyaCd, string tenpoCd, List<string> tutiCdList, DateTime acquisitionDate)
        {
            Log.Trace("programId.." + this.ProgramId);
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT MJ_TUTI");
            sql.AppendLine("  FROM TVWL020T");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("   AND DD_TUTI = :DD_TUTI");
            sql.AppendLine("   AND CD_TUTI IN (");
            sql.AppendLine(string.Join(",", tutiCdList.Select(tutiCd => string.Format("'{0}'", tutiCd))));
            sql.AppendLine(")");
            sql.AppendLine(" ORDER BY TM_TUTI");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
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
