using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L1DbAccess.Interface;

namespace Lexus.Omotenashi.L1DbAccess
{
    class SC9L10101Repository : BaseRepository, ISC9L10101Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L10101Repository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 来店予定リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyskuDt">予約年月日</param>
        /// <returns>来店予定リスト</returns>
        public DataTable GetReservationList(string kaisyaCd, string tenpoCd, string yoyskuDt)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT TVWL101T.CD_YOYAKU");
                sql.AppendLine("     , TVWL101T.TM_YOTEI");
                sql.AppendLine("     , TVWL101T.KN_OKYAKUSE");
                sql.AppendLine("     , TVWL101T.KN_OKYAKUME");
                sql.AppendLine("     , TVWL101T.KJ_OKYAKUM1");
                sql.AppendLine("     , TVWL101T.KJ_OKYAKUM2");
                sql.AppendLine("     , TVWL101T.MJ_SIYOSYA");
                sql.AppendLine("     , TVWL101T.KJ_RIKUSIM");
                sql.AppendLine("     , TVWL101T.KB_NOSYASYU");
                sql.AppendLine("     , TVWL101T.CD_NOGYOTAI");
                sql.AppendLine("     , TVWL101T.NO_NOSEIRI");
                sql.AppendLine("     , TVWL101T.MJ_SYAMEI");
                sql.AppendLine("     , TVWL101T.KJ_COLOR");
                sql.AppendLine("     , TVWL101T.CD_MOKUTEKI");
                sql.AppendLine("     , TVWL101T.KJ_MOKUTEKI");
                sql.AppendLine("     , TVWL101T.CD_KATUDO");
                sql.AppendLine("     , TVWL105M.MJ_KATUDO");
                sql.AppendLine("     , TVWL101T.MJ_DAISYAME");
                sql.AppendLine("     , TVWL101T.NO_DNOSEIRI");
                sql.AppendLine("     , TVWL101T.KJ_HANTENPO");
                sql.AppendLine("     , TVWL101T.CD_TNTSC");
                sql.AppendLine("     , TVWL101T.KJ_TANTO");
                sql.AppendLine("     , TVWL101T.KJ_MEKA");
                sql.AppendLine("     , TVWL101T.CD_STATUS");
                sql.AppendLine("  FROM TVWL101T");
                sql.AppendLine("  LEFT JOIN TVWL105M");
                sql.AppendLine("    ON TVWL101T.CD_KAISYA = TVWL105M.CD_KAISYA");
                sql.AppendLine("   AND TVWL101T.CD_TENPO = TVWL105M.CD_TENPO");
                sql.AppendLine("   AND TVWL101T.CD_KATUDO = TVWL105M.CD_KATUDO");
                sql.AppendLine(" WHERE TVWL101T.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND TVWL101T.CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND TVWL101T.DT_YOYAKU = :DT_YOYAKU");
                sql.AppendLine(" ORDER BY CASE TVWL101T.CD_STATUS");
                sql.AppendLine("     WHEN '01' THEN 1");
                sql.AppendLine("     ELSE 2 END");
                sql.AppendLine("        , TVWL101T.TM_YOTEI");
                sql.AppendLine("        , TVWL101T.KN_OKYAKUSE");
                sql.AppendLine("        , TVWL101T.KN_OKYAKUME");
                sql.AppendLine("        , TVWL101T.CD_YOYAKU");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyskuDt);

                // 実行
                this.Fill(dt, command);

            }
            return dt;
        }

        #endregion
    }
}
