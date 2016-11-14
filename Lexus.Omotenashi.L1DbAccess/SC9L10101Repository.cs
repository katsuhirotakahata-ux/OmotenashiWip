using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L1DbAccess.DTO;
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
                sql.AppendLine("     , TVWL101T.KJ_DRIKUSIM");
                sql.AppendLine("     , TVWL101T.KB_DNOSYASYU");
                sql.AppendLine("     , TVWL101T.CD_DNOGYOTAI");
                sql.AppendLine("     , TVWL101T.NO_DNOSEIRI");
                sql.AppendLine("     , TVWL101T.KJ_HANTENPO");
                sql.AppendLine("     , TVWL101T.CD_TNTSC");
                sql.AppendLine("     , TVWL101T.KJ_TANTO");
                sql.AppendLine("     , TVWL101T.KJ_MEKA");
                sql.AppendLine("     , TVWL101T.CD_STATUS");
                sql.AppendLine("     , TVWL101T.DD_SYKNMANR");
                sql.AppendLine("     , TVWL101T.DD_SYODOTOR");
                sql.AppendLine("     , TVWL101T.NO_TEL");
                sql.AppendLine("     , TVWL101T.DD_HKYOTEI");
                sql.AppendLine("     , TVWL101T.TM_HKYOTEI");
                sql.AppendLine("  FROM TVWL101T");
                sql.AppendLine("  LEFT JOIN TVWL105M");
                sql.AppendLine("    ON TVWL101T.CD_KAISYA = TVWL105M.CD_KAISYA");
                sql.AppendLine("   AND TVWL101T.CD_TENPO = TVWL105M.CD_TENPO");
                sql.AppendLine("   AND TVWL101T.CD_KATUDO = TVWL105M.CD_KATUDO");
                sql.AppendLine(" WHERE TVWL101T.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND TVWL101T.CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND TVWL101T.DT_YOYAKU = :DT_YOYAKU");
                sql.AppendLine("   AND (TVWL101T.CD_KATUDO = '10'");
                sql.AppendLine("    OR TVWL101T.CD_KATUDO = '12'");
                sql.AppendLine("    OR TVWL101T.CD_KATUDO = '14'");
                sql.AppendLine("    OR TVWL101T.CD_KATUDO = '23'");
                sql.AppendLine("    OR TVWL101T.CD_KATUDO = '24')");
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

        /// <summary>
        /// ステータスフィルター情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>ステータスフィルター情報</returns>
        public DataTable GetStatusFilter(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_STATUS");
                sql.AppendLine("     , MJ_STATUS");
                sql.AppendLine("  FROM TVWL104M");
                sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine(" ORDER BY CD_STATUS");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);

            }
            return dt;
        }

        /// <summary>
        /// 来店目的フィルター情報取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>来店目的フィルター情報</returns>
        public DataTable GetMokutekiFilter(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT MJ_MOKUTEKI");
                sql.AppendLine("  FROM TVWL103M");
                sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine(" ORDER BY CD_SVKATEGR");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);

            }
            return dt;
        }

        /// <summary>
        /// 活動フィルター情報取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>活動フィルター情報</returns>
        public DataTable GetKatudoFilter(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_KATUDO");
                sql.AppendLine("     , MJ_KATUDO");
                sql.AppendLine("  FROM TVWL105M");
                sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND (CD_KATUDO = '10'");
                sql.AppendLine("    OR CD_KATUDO = '12'");
                sql.AppendLine("    OR CD_KATUDO = '14'");
                sql.AppendLine("    OR CD_KATUDO = '23'");
                sql.AppendLine("    OR CD_KATUDO = '24')");
                sql.AppendLine(" ORDER BY CD_KATUDO");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);

            }
            return dt;
        }

        /// <summary>
        /// 担当SCフィルター情報取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>担当SCフィルター情報</returns>
        public DataTable GetTantoFilter(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_TNTSC");
                sql.AppendLine("     , KJ_TANTO");
                sql.AppendLine("  FROM TVWL101T");
                sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND KJ_TANTO IS NOT NULL");
                sql.AppendLine(" GROUP BY CD_TNTSC");
                sql.AppendLine("     , KJ_TANTO");
                sql.AppendLine(" ORDER BY KJ_TANTO");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);

            }
            return dt;
        }

        /// <summary>
        /// サービスフィルター情報取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>サービスフィルター情報</returns>
        public DataTable GetServiceFilter(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT KJ_MEKA");
                sql.AppendLine("  FROM TVWL101T");
                sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND KJ_MEKA IS NOT NULL");
                sql.AppendLine(" GROUP BY KJ_MEKA");
                sql.AppendLine(" ORDER BY KJ_MEKA");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);

            }
            return dt;
        }

        #endregion
    }
}
