using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;


namespace Lexus.Omotenashi.L0DbAccess
{
    class TeicyaRepository : BaseRepository, ITeicyaRepository
    {
        #region コンストラクタ
        public TeicyaRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド


        #region 呈茶指示登録　メソッド

        /// <summary>
        /// 呈茶指示登録 (来店者_店内情報テーブル:作成)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsiji"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        public int UpdateTeicyaSiji(string kaisyaCd, string tenpoCd, decimal rttCd, decimal chipNo, string tsiji, DateTime now) 
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 来店者_店内情報テーブル:更新 (AC9L30310) --");
            sb.AppendLine("UPDATE TVWL310T ");
            sb.AppendLine("   SET KB_TSIJI  = :KB_TSIJI, ");
            sb.AppendLine("       DT_KOSIN  = :DT_KOSIN, ");
            sb.AppendLine("       CD_KSNSYA = :CD_KSNSYA,");
            sb.AppendLine("       CD_KSNKINO= :CD_KSNKINO");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("   AND CD_TENPO  = :CD_TENPO  ");
            sb.AppendLine("   AND CD_RTT    = :CD_RTT    ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":KB_TSIJI", tsiji);
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":DT_KOSIN", now);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 呈茶指示登録 (呈茶指示履歴テーブル:登録)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsiji"></param>
        /// <param name="instructKbn"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        public int InsertTeicyaSiji(string kaisyaCd, string tenpoCd, decimal rttCd, decimal chipNo, string instructKbn, DateTime now)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 呈茶指示履歴:登録 (AC9L30310) --");
            sb.AppendLine(" INSERT INTO TVWL302T (");
            sb.AppendLine("   CD_HANBAITEN, ");
            sb.AppendLine("   CD_KAISYA, ");
            sb.AppendLine("   CD_TENPO, ");
            sb.AppendLine("   CD_RTT, ");
            sb.AppendLine("   NO_RCHIP, ");
            sb.AppendLine("   KB_TSIJIOPR, ");
            sb.AppendLine("   DT_TSIJI, ");
            sb.AppendLine("   DT_SAKUSEI, ");
            sb.AppendLine("   DT_KOSIN, ");
            sb.AppendLine("   CD_SKSISYA, ");
            sb.AppendLine("   CD_KSNSYA, ");
            sb.AppendLine("   CD_SKSIKINO, ");
            sb.AppendLine("   CD_KSNKINO, ");
            sb.AppendLine("   NO_SEQ");
            sb.AppendLine("   )  VALUES (");
            sb.AppendLine("   :CD_HANBAITEN, ");
            sb.AppendLine("   :CD_KAISYA, ");
            sb.AppendLine("   :CD_TENPO, ");
            sb.AppendLine("   :CD_RTT, ");
            sb.AppendLine("   :NO_RCHIP, ");
            sb.AppendLine("   :KB_TSIJIOPR, ");
            sb.AppendLine("   :DT_TSIJI, ");
            sb.AppendLine("   :DT_SAKUSEI, ");
            sb.AppendLine("   :DT_KOSIN, ");
            sb.AppendLine("   :CD_SKSISYA, ");
            sb.AppendLine("   :CD_KSNSYA, ");
            sb.AppendLine("   :CD_SKSIKINO, ");
            sb.AppendLine("   :CD_KSNKINO, ");
            sb.AppendLine("   TVWL302S.NEXTVAL)");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":NO_RCHIP", chipNo);
                cmd.Add(":KB_TSIJIOPR", instructKbn);
                cmd.Add(":DT_TSIJI", now);
                cmd.Add(":DT_SAKUSEI", now);
                cmd.Add(":DT_KOSIN", now);
                cmd.Add(":CD_SKSISYA", UserId);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_SKSIKINO", ProgramId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 来店客リストの呈茶不要を取消
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsiji"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        public int UpdateTeicyaHuyoCancel(string kaisyaCd, string tenpoCd, decimal rttCd, DateTime now)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 来店客リストの呈茶不要取消 (AC9L30310) ");
            sb.AppendLine(" UPDATE TVWL301T                           ");
            sb.AppendLine("   SET KB_THUYO   = :KB_THUYO    ");
            sb.AppendLine("     , DT_KOSIN   = :DT_KOSIN    ");
            sb.AppendLine("     , CD_KSNSYA  = :CD_KSNSYA   ");
            sb.AppendLine("     , CD_KSNKINO = :CD_KSNKINO  ");
            sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("    AND DD_RAITEN = :NOW_DATE    ");
            sb.AppendLine("    AND CD_KAISYA = :CD_KAISYA   ");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO    ");
            sb.AppendLine("    AND (CD_HANBAITEN, CD_CSTMR)                      ");
            sb.AppendLine("        IN ( (SELECT CD_HANBAITEN, CD_CSTMR           ");
            sb.AppendLine("                FROM TVWL227T L227T                   ");
            sb.AppendLine("               WHERE L227T.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("                 AND L227T.CD_RTT = :CD_RTT )         ");
            sb.AppendLine("              UNION (                                 ");
            sb.AppendLine("              SELECT CD_HANBAITEN, CD_CSTMR            ");
            sb.AppendLine("                FROM TVWL225T L225T                   ");
            sb.AppendLine("               WHERE L225T.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("                 AND L225T.CD_RTT = :CD_RTT           ");
            sb.AppendLine("                 AND (SELECT COUNT(1) AS CNT          ");
            sb.AppendLine("                        FROM TVWL227T                 ");
            sb.AppendLine("                       WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("                         AND CD_RTT = :CD_RTT ) = 0)) ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":KB_THUYO", L3Constant.DB.KB_THUYO.NECESSARY);
                cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));

                cmd.Add(":DT_KOSIN", now);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        #endregion

        #region 呈茶実績登録　メソッド

        /// <summary>
        /// 来店者_店内情報の更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="tableNo"></param>
        /// <param name="teicyaSijiKb"></param>
        /// <param name="nextTeicyaTime"></param>
        /// <param name="isTeicyaTime"></param>
        /// <returns></returns>
        public int UpdateVisitorTenpoInfo(
            string kaisyaCd, string tenpoCd, decimal rttCd, decimal noChip,
            string teicyaSijiKb, string nextTeicyaTime, string isTeicyaTime)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 呈茶実績登録(AC9L30316)(来店者_店内情報更新) --");
            sb.AppendLine("UPDATE");
            sb.AppendLine("  TVWL310T");
            sb.AppendLine("SET");
            sb.AppendLine("  KB_TSIJI     = :KB_TSIJI,");
            sb.AppendLine("  DT_NTEICYA   =");
            sb.AppendLine("    CASE");
            sb.AppendLine("    WHEN :KB_TEI = :ACT");
            sb.AppendLine("      THEN SYSTIMESTAMP + :DT_NEXT / 1440");
            sb.AppendLine("      ELSE DT_NTEICYA");
            sb.AppendLine("      END,");
            sb.AppendLine("  FL_TSIJI     = :FL_TSIJI,");
            sb.AppendLine("  CD_TSIJISC   = NULL,");
            sb.AppendLine("  FL_FTEICYA   = :FL_FTEICYA,");     //初回呈茶フラグ：呈茶済みとする
            sb.AppendLine("  DT_KOSIN     = SYSTIMESTAMP,");
            sb.AppendLine("  CD_KSNSYA    = :CD_KSNSYA,");
            sb.AppendLine("  CD_KSNKINO   = :CD_KSNKINO");
            sb.AppendLine("WHERE");
            sb.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND CD_TENPO  = :CD_TENPO");
            sb.AppendLine("  AND CD_RTT    = :CD_RTT");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":KB_TSIJI", teicyaSijiKb);
                cmd.Add(":FL_TSIJI", L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                cmd.Add(":KB_TEI", isTeicyaTime);
                cmd.Add(":ACT", L3Constant.MJ_SETVALUE.ID_0002.ACT);
                cmd.Add(":DT_NEXT", nextTeicyaTime);
                cmd.Add(":FL_FTEICYA", "1");

                // コマンド実行
                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 来店者/同伴者ステータスを更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="thuyoKb"></param>
        /// <param name="drinkCd"></param>
        /// <returns></returns>
        public int UpdateVisitorStatus(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, string thuyoKb, string drinkCd, string drinkCd2)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 呈茶実績登録(AC9L30316)(来店者/同伴者ステータス更新) --");
            sb.AppendLine("UPDATE");
            sb.AppendLine("  TVWL301T");
            sb.AppendLine("SET");
            sb.AppendLine("  KB_THUYO    = :KB_THUYO,");
            sb.AppendLine("  DT_TJISSEKI =");
            sb.AppendLine("    CASE");
            sb.AppendLine("    WHEN :KB_THUYO = :THUYO AND :CD_DRINK <> :DRINK_NONE AND :CD_DRINK IS NOT NULL");
            sb.AppendLine("      THEN SYSTIMESTAMP");
            sb.AppendLine("      ELSE DT_TJISSEKI");
            sb.AppendLine("      END,");    // 呈茶不要区分
            sb.AppendLine("  CD_DRINK    =");
            sb.AppendLine("    CASE");
            sb.AppendLine("    WHEN :KB_THUYO = :THUYO AND :CD_DRINK <> :DRINK_NONE AND :CD_DRINK IS NOT NULL");
            sb.AppendLine("      THEN :CD_DRINK");
            sb.AppendLine("      ELSE CD_DRINK");
            sb.AppendLine("      END,");    // 前回呈茶ドリンクID1
            sb.AppendLine("  CD_DRINK2   =");
            sb.AppendLine("    CASE");
            sb.AppendLine("    WHEN :KB_THUYO = :THUYO");
            sb.AppendLine("      THEN :CD_DRINK2");
            sb.AppendLine("      ELSE CD_DRINK2");
            sb.AppendLine("      END,");    // 前回呈茶ドリンクID2
            sb.AppendLine("  DT_KOSIN    = SYSTIMESTAMP,");
            sb.AppendLine("  CD_KSNSYA   = :CD_KSNSYA,");
            sb.AppendLine("  CD_KSNKINO  = :CD_KSNKINO");
            sb.AppendLine("WHERE");
            sb.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND CD_KAISYA  = :CD_KAISYA");
            sb.AppendLine("  AND CD_TENPO   = :CD_TENPO");
            sb.AppendLine("  AND CD_CSTMR   = :CD_CSTMR");
            sb.AppendLine("  AND DD_RAITEN  = :NOW_DATE");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

                // 更新内容
                cmd.Add(":KB_THUYO", thuyoKb);
                cmd.Add(":CD_DRINK", decimal.Parse(drinkCd));

                // CD_DRINK2はVARCHAR判定されるため、明示的にDbType.Decimal型のパラメータを作成
                var param = cmd.CreateParameter();
                param.ParameterName = ":CD_DRINK2";
                param.DbType = DbType.Decimal;
                param.Value = string.IsNullOrEmpty(drinkCd2) ? (object)DBNull.Value : decimal.Parse(drinkCd2);
                cmd.Parameters.Add(param);

                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                // 更新条件
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_CSTMR", cstmrCd);
                cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                cmd.Add(":THUYO", L3Constant.DB.KB_THUYO.NECESSARY);
                cmd.Add(":DRINK_NONE", 0); // 呈茶不要のドリンクCD

                // コマンド実行
                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 来店者/同伴者ステータスを更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="thuyoKb"></param>
        /// <param name="drinkCd"></param>
        /// <returns></returns>
        public int UpdateVisitorStatusDel(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, string thuyoKb, string drinkCd, string drinkCd2, DateTime? dtJisseki)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 呈茶実績登録(AC9L30316)(来店者/同伴者ステータス更新) --");
            sb.AppendLine("UPDATE");
            sb.AppendLine("  TVWL301T");
            sb.AppendLine("SET");
            sb.AppendLine("  KB_THUYO    = :KB_THUYO,");
            sb.AppendLine("  DT_TJISSEKI = :DT_TJISSEKI,");
            sb.AppendLine("  CD_DRINK    = :CD_DRINK,");     // 前回呈茶ドリンクID1
            sb.AppendLine("  CD_DRINK2   = :CD_DRINK2,");    // 前回呈茶ドリンクID2
            sb.AppendLine("  DT_KOSIN    = SYSTIMESTAMP,");
            sb.AppendLine("  CD_KSNSYA   = :CD_KSNSYA,");
            sb.AppendLine("  CD_KSNKINO  = :CD_KSNKINO");
            sb.AppendLine("WHERE");
            sb.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND CD_KAISYA  = :CD_KAISYA");
            sb.AppendLine("  AND CD_TENPO   = :CD_TENPO");
            sb.AppendLine("  AND CD_CSTMR   = :CD_CSTMR");
            sb.AppendLine("  AND DD_RAITEN  = :NOW_DATE");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

                // 更新内容
                cmd.Add(":KB_THUYO", thuyoKb);
                cmd.Add(":DT_TJISSEKI", dtJisseki == null ? DBNull.Value : (object)dtJisseki);
                cmd.Add(":CD_DRINK", drinkCd ?? DBNull.Value.ToString());
                cmd.Add(":CD_DRINK2", drinkCd2 ?? DBNull.Value.ToString());
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                // 更新条件
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_CSTMR", cstmrCd);
                cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));

                // コマンド実行
                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 同伴者テーブルに未登録の顧客情報を追加
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        public int CreateVisitor(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, string thuyoKb, string drinkCd, string drinkCd2)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --来店者_同伴者ステータスに未登録の顧客IDを追加(AC9L30312) ");
            sb.AppendLine(" INSERT INTO TVWL301T ");
            sb.AppendLine("     (CD_HANBAITEN,   ");
            sb.AppendLine("      CD_KAISYA,      ");
            sb.AppendLine("      CD_TENPO,       ");
            sb.AppendLine("      CD_CSTMR,       ");
            sb.AppendLine("      DD_RAITEN,      ");
            sb.AppendLine("      KB_THUYO,       ");
            sb.AppendLine("      DT_TJISSEKI,    ");
            sb.AppendLine("      CD_DRINK,       ");
            sb.AppendLine("      CD_DRINK2,      ");
            sb.AppendLine("      DT_SAKUSEI,     ");
            sb.AppendLine("      DT_KOSIN,       ");
            sb.AppendLine("      CD_SKSISYA,     ");
            sb.AppendLine("      CD_KSNSYA,      ");
            sb.AppendLine("      CD_SKSIKINO,    ");
            sb.AppendLine("      CD_KSNKINO )    ");
            sb.AppendLine(" VALUES               ");
            sb.AppendLine("     (:CD_HANBAITEN,  ");
            sb.AppendLine("      :CD_KAISYA,     ");
            sb.AppendLine("      :CD_TENPO,      ");
            sb.AppendLine("      :CD_CSTMR,      ");
            sb.AppendLine("      TO_CHAR(SYSDATE, :DD_RAITEN),");
            sb.AppendLine("      :KB_THUYO,      ");
            sb.AppendLine("      :DT_TJISSEKI ,  ");
            sb.AppendLine("      :CD_DRINK ,     ");
            sb.AppendLine("      :CD_DRINK2 ,    ");
            sb.AppendLine("      SYSTIMESTAMP,   ");
            sb.AppendLine("      SYSTIMESTAMP,   ");
            sb.AppendLine("      :USER_ID,       ");
            sb.AppendLine("      :USER_ID,       ");
            sb.AppendLine("      :PROGRAM_ID,    ");
            sb.AppendLine("      :PROGRAM_ID )   ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_CSTMR", cstmrCd);
                if (thuyoKb == L3Constant.DB.KB_THUYO.NECESSARY)
                {
                    cmd.Add(":CD_DRINK", drinkCd);
                    cmd.Add(":KB_THUYO", L3Constant.DB.KB_THUYO.NECESSARY);
                    cmd.Add(":DT_TJISSEKI", DateTime.Now);
                }
                else
                {
                    cmd.Add(":CD_DRINK", DBNull.Value);
                    cmd.Add(":KB_THUYO", L3Constant.DB.KB_THUYO.UN_NECESSARY);
                    cmd.Add(":DT_TJISSEKI", DBNull.Value);
                }
                if (drinkCd2 != null && thuyoKb == L3Constant.DB.KB_THUYO.NECESSARY)
                {
                    cmd.Add(":CD_DRINK2", drinkCd2);
                }
                else
                {
                    cmd.Add(":CD_DRINK2", DBNull.Value);
                }

                cmd.Add(":DD_RAITEN", L3Constant.Format.DD_RAITEN_SQL);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 呈茶実績履歴を追加する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="drinkCd"></param>
        /// <param name="tareaCd"></param>
        /// <param name="tableNo"></param>
        /// <param name="seq"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public int InsertTeicyaActualHistory(string kaisyaCd, string tenpoCd, decimal rttCd,
            decimal cstmrCd, string drinkCd, string drinkNamePC, string drinkNameAW, string tareaCd, string tableNo, int seq, decimal chipNo
            , string drinkCd2, string drinkNamePC2, string drinkNameAW2, DateTime? nextTeicya)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 呈茶実績登録(AC9L30316)(呈茶実績履歴追加) --");
            sb.AppendLine("INSERT INTO TVWL303T ( ");
            sb.AppendLine("  CD_HANBAITEN,      ");
            sb.AppendLine("  NO_SEQ,            ");
            sb.AppendLine("  CD_KAISYA,         ");
            sb.AppendLine("  CD_TENPO,          ");
            sb.AppendLine("  CD_RTT,            ");
            sb.AppendLine("  NO_RCHIP,          ");
            sb.AppendLine("  CD_CSTMR,          ");
            sb.AppendLine("  CD_DRINK,          ");
            sb.AppendLine("  CD_DRINK2,         ");
            sb.AppendLine("  CD_TAREA,          ");
            sb.AppendLine("  CD_TABLENO,        ");
            sb.AppendLine("  DT_TEICYA,         ");
            sb.AppendLine("  DT_NTEICYA,        ");
            sb.AppendLine("  KB_DELETE,         ");
            sb.AppendLine("  MJ_DNAME1,         ");
            sb.AppendLine("  MJ_DNAMEA1,        ");
            sb.AppendLine("  MJ_DNAME2,         ");
            sb.AppendLine("  MJ_DNAMEA2,        ");
            sb.AppendLine("  DT_SAKUSEI,        ");
            sb.AppendLine("  DT_KOSIN,          ");
            sb.AppendLine("  CD_SKSISYA,        ");
            sb.AppendLine("  CD_KSNSYA,         ");
            sb.AppendLine("  CD_SKSIKINO,       ");
            sb.AppendLine("  CD_KSNKINO         ");
            sb.AppendLine(") VALUES (           ");
            sb.AppendLine("  :CD_HANBAITEN,     ");
            sb.AppendLine("  :NO_SEQ,           ");
            sb.AppendLine("  :CD_KAISYA,        ");
            sb.AppendLine("  :CD_TENPO,         ");
            sb.AppendLine("  :CD_RTT,           ");
            sb.AppendLine("  :NO_RCHIP,         ");
            sb.AppendLine("  :CD_CSTMR,         ");
            sb.AppendLine("  :CD_DRINK,         ");
            sb.AppendLine("  :CD_DRINK2,        ");
            sb.AppendLine("  :CD_TAREA,         ");
            sb.AppendLine("  :CD_TABLENO,       ");
            sb.AppendLine("  SYSTIMESTAMP,      ");
            sb.AppendLine("  :DT_NTEICYA,       ");
            sb.AppendLine("  :KB_DELETE,        ");
            sb.AppendLine("  :MJ_DNAME1,         ");
            sb.AppendLine("  :MJ_DNAMEA1,        ");
            sb.AppendLine("  :MJ_DNAME2,         ");
            sb.AppendLine("  :MJ_DNAMEA2,        ");
            sb.AppendLine("  SYSTIMESTAMP,      ");
            sb.AppendLine("  SYSTIMESTAMP,      ");
            sb.AppendLine("  :USER_ID,          ");
            sb.AppendLine("  :USER_ID,          ");
            sb.AppendLine("  :APP_ID,           ");
            sb.AppendLine("  :APP_ID)           ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":NO_SEQ", seq);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":NO_RCHIP", chipNo);
                cmd.Add(":CD_CSTMR", cstmrCd);
                cmd.Add(":CD_DRINK", drinkCd);
                cmd.Add(":CD_DRINK2", drinkCd2 ?? DBNull.Value.ToString());
                cmd.Add(":CD_TAREA", tareaCd ?? DBNull.Value.ToString());
                cmd.Add(":CD_TABLENO", tableNo ?? DBNull.Value.ToString());
                cmd.Add(":DT_NTEICYA", nextTeicya == null ? DBNull.Value : (object)nextTeicya);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":MJ_DNAME1", drinkNamePC == null ? DBNull.Value : (object)drinkNamePC);
                cmd.Add(":MJ_DNAMEA1", drinkNameAW == null ? DBNull.Value : (object)drinkNameAW);
                cmd.Add(":MJ_DNAME2", drinkNamePC2 == null ? DBNull.Value : (object)drinkNamePC2);
                cmd.Add(":MJ_DNAMEA2", drinkNameAW2 == null ? DBNull.Value : (object)drinkNameAW2);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":APP_ID", ProgramId);

                // コマンド実行
                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 呈茶実績履歴を論理削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="seq"></param>
        /// <returns></returns>
        public int UpdateTeicyaActualHistoryDel(string kaisyaCd, string tenpoCd, decimal rttId, decimal Seq)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 呈茶実績履歴の論理削除 (AC9L30310) ");
            sb.AppendLine(" UPDATE TVWL303T                           ");
            sb.AppendLine("   SET KB_DELETE  = :KB_DELETE   ");
            sb.AppendLine("     , DT_KOSIN   = SYSTIMESTAMP ");
            sb.AppendLine("     , CD_KSNSYA  = :CD_KSNSYA   ");
            sb.AppendLine("     , CD_KSNKINO = :CD_KSNKINO  ");
            sb.AppendLine("     , CD_KAISYA  = :CD_KAISYA   ");
            sb.AppendLine(" WHERE                           ");
            sb.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("  AND CD_TENPO    = :CD_TENPO    ");
            sb.AppendLine("  AND CD_RTT      = :CD_RTT      ");
            sb.AppendLine("  AND NO_SEQ      = :NO_SEQ      ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.DELETE);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttId);
                cmd.Add(":NO_SEQ", Seq);

                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 来店者_店内情報の更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="nextTeicyaTime"></param>
        /// <returns></returns>
        public int UpdateVisitorTenpoNextTeicya(string kaisyaCd, string tenpoCd, decimal rttCd, DateTime? nextTeicyaTime)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 呈茶実績削除(AC9L30316)(来店者_店内情報更新) --");
            sb.AppendLine("UPDATE");
            sb.AppendLine("  TVWL310T");
            sb.AppendLine("SET");
            sb.AppendLine("  DT_NTEICYA   = :DT_NTEICYA, ");
            sb.AppendLine("  DT_KOSIN     = SYSTIMESTAMP,");
            sb.AppendLine("  CD_KSNSYA    = :CD_KSNSYA,  ");
            sb.AppendLine("  CD_KSNKINO   = :CD_KSNKINO  ");
            sb.AppendLine("WHERE ");
            sb.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND CD_TENPO  = :CD_TENPO");
            sb.AppendLine("  AND CD_RTT    = :CD_RTT");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

                cmd.Add(":DT_NTEICYA", nextTeicyaTime == null ? DBNull.Value : (object)nextTeicyaTime);
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                // コマンド実行
                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// TVWL303Sの次の値を取得
        /// </summary>
        /// <returns></returns>
        public int GetNextSeq()
        {
            var sb = new StringBuilder();
            sb.AppendLine("-- 呈茶実績登録(AC9L30316)(TVWL303Sの次の値を取得)");
            sb.AppendLine("SELECT TVWL303S.NEXTVAL FROM DUAL");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

                var dt = new DataTable();

                Fill(dt, cmd);
                if (dt.Rows.Count > 0)
                {
                    return int.Parse(dt.Rows[0][0].ToString());
                }
                else
                {
                    throw new Exception("TVWL303S.NEXTVALの取得に失敗しました");
                }
            }
        }

        /// <summary>
        /// 店内エリアコード、テーブルNoの取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="noChip"></param>
        /// <returns></returns>
        public TeicyaAreaDTO GetVisitorTenpoAreaInfo(string kaisyaCd, string tenpoCd, decimal rttCd, decimal noChip)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 呈茶実績登録(AC9L30316)(呈茶履歴更新用データ取得)");
            sb.AppendLine(" SELECT                       ");
            sb.AppendLine("   CD_TAREA,                  ");
            sb.AppendLine("   CD_TABLENO                 ");
            sb.AppendLine(" FROM                         ");
            sb.AppendLine("   TVWL310T                   ");
            sb.AppendLine(" WHERE                        ");
            sb.AppendLine("       CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("   AND CD_TENPO  = :CD_TENPO  ");
            sb.AppendLine("   AND CD_RTT    = :CD_RTT    ");
            sb.AppendLine("   AND NO_RCHIP  = :NO_RCHIP  ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":NO_RCHIP", noChip);

                var dt = new DataTable();
                Fill(dt, cmd);
                var dto = new TeicyaAreaDTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
            }
        }

        #endregion

        #region 呈茶実績取得　メソッド

        /// <summary>
        /// 来店通知IDより来店者リストを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public List<TeicyaServiceCustomerDTO> GetTeicyaCustomer(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            using (DataTable dt = new DataTable())
            using (DbCommand command = this.Connection.CreateCommand())
            {
                DbCommand cmd = this.Connection.CreateCommand();
                cmd.CommandText = @"--呈茶実績情報取得(AC9L30338)";
                cmd.CommandText += @"
                    SELECT 				
                       CD_CSTMR 				
                      ,MIN(KB_ZOKUGARA) KB_ZOKUGARA
                    FROM TVWL241V
                    WHERE CD_HANBAITEN = :CD_HANBAITEN
                      AND CD_KAISYA = :CD_KAISYA
                      AND CD_TENPO  = :CD_TENPO
                      AND CD_RTT    = :CD_RTT
                    GROUP BY 
                      CD_CSTMR
                    ORDER BY	
                      KB_ZOKUGARA , CD_CSTMR ASC	
                    ";
                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttId);

                // コマンド実行
                this.Fill(dt, cmd);

                List<TeicyaServiceCustomerDTO> list = new List<TeicyaServiceCustomerDTO>();
                CommonUtil.SetDTOListValueFromDataTable<TeicyaServiceCustomerDTO>(list, dt);

                return list;
            }
        }


        /// <summary>
        /// 来店通知IDより呈茶実績を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public List<TeicyaServiceJissekiDTO> GetTeicyaJisseki(string kaisyaCd, string tenpoCd, List<decimal> cstmr)
        {
            using (DataTable dt = new DataTable())
            using (DbCommand cmd = this.Connection.CreateCommand())
            {

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("--呈茶実績情報取得(AC9L30338)");
                sb.AppendLine(" SELECT                                     ");
                sb.AppendLine("        L303T.NO_SEQ                        ");
                sb.AppendLine("      , L303T.CD_CSTMR                      ");
                sb.AppendLine("      , L303T.CD_DRINK                      ");
                sb.AppendLine("      , L303T.MJ_DNAMEA1 MJ_DNAMEA          ");
                sb.AppendLine("      , L303T.MJ_DNAMEA2 MJ_DNAMEA2         ");
                sb.AppendLine("      , L303T.DT_TEICYA                     ");
                sb.AppendLine("      , L303T.KB_DELETE                     ");
                sb.AppendLine("   FROM TVWL303T L303T                      ");
                sb.AppendLine("  WHERE L303T.CD_HANBAITEN = :CD_HANBAITEN  ");
                sb.AppendLine("    AND L303T.CD_KAISYA = :CD_KAISYA        ");
                sb.AppendLine("    AND L303T.CD_TENPO  = :CD_TENPO         ");
                sb.Append("    AND L303T.CD_CSTMR  IN (");
                for (int i = 0; i < cstmr.Count; i++) 
                {
                    // 先頭以外はカンマをセット
                    if (i != 0) sb.Append(",");
                    sb.Append(":CD_CSTMR" + i.ToString());
                    cmd.Add(":CD_CSTMR" + i.ToString(), cstmr[i]);
                }
                sb.AppendLine(")");
                sb.AppendLine("  ORDER BY L303T.DT_TEICYA DESC");

                // パラメータ設定
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);

                // コマンド実行
                this.Fill(dt, cmd);

                List<TeicyaServiceJissekiDTO> list = new List<TeicyaServiceJissekiDTO>();
                CommonUtil.SetDTOListValueFromDataTable<TeicyaServiceJissekiDTO>(list, dt);

                return list;
            }
        }

        /// <summary>
        /// 来店通知IDより呈茶実績を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public List<TeicyaJissekiDeleteDTO> GetNextTeicya(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            using (DataTable dt = new DataTable())
            using (DbCommand command = this.Connection.CreateCommand())
            {
                DbCommand cmd = this.Connection.CreateCommand();
                cmd.CommandText = @"--呈茶実績情報取得(AC9L30338)";
                cmd.CommandText += @"
                    SELECT 					
                          L310T.DT_NTEICYA					
                        FROM TVWL310T L310T					
                        WHERE L310T.CD_HANBAITEN = :CD_HANBAITEN
                        AND L310T.CD_KAISYA   = :CD_KAISYA
                        AND L310T.CD_TENPO    = :CD_TENPO
                        AND L310T.CD_RTT      = :CD_RTT					
                    ";
                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttId);

                // コマンド実行
                this.Fill(dt, cmd);

                List<TeicyaJissekiDeleteDTO> list = new List<TeicyaJissekiDeleteDTO>();
                CommonUtil.SetDTOListValueFromDataTable<TeicyaJissekiDeleteDTO>(list, dt);

                return list;
            }
        }

        /// <summary>
        /// 来店通知IDより呈茶実績を降順で取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public List<TeicyaJissekiDeleteDTO> GetLatestTeicyaJisseki(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            using (DataTable dt = new DataTable())
            using (DbCommand command = this.Connection.CreateCommand())
            {
                DbCommand cmd = this.Connection.CreateCommand();
                cmd.CommandText = @"--呈茶実績情報削除(AC9L30310)";
                cmd.CommandText += @"
                    SELECT 					
                          L303T.NO_SEQ					
                        , L303T.CD_CSTMR					
                        , L303T.DT_NTEICYA					
                        , L303T.CD_DRINK					
                        , L303T.CD_DRINK2					
                        , L303T.DT_TEICYA
                        , L303T.KB_DELETE
                        FROM TVWL303T L303T					
                        WHERE L303T.CD_HANBAITEN = :CD_HANBAITEN
                        AND L303T.CD_KAISYA   = :CD_KAISYA
                        AND L303T.CD_TENPO    = :CD_TENPO
                        AND L303T.CD_RTT      = :CD_RTT					
                        ORDER BY L303T.NO_SEQ DESC					
                    ";
                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttId);

                // コマンド実行
                this.Fill(dt, cmd);

                List<TeicyaJissekiDeleteDTO> list = new List<TeicyaJissekiDeleteDTO>();
                CommonUtil.SetDTOListValueFromDataTable<TeicyaJissekiDeleteDTO>(list, dt);

                return list;
            }
        }
        
        #endregion

        #region 呈茶アラート設定

        /// <summary>
        /// 呈茶アラート設定の更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="dtNTeicya"></param>
        /// <param name="tsijiKb"></param>
        /// <param name="flFTeicya"></param>
        /// <param name="flNTeicya"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        public int UpdateSetTeicyaAlert(string kaisyaCd, string tenpoCd, decimal rttCd, DateTime? dtNTeicya, string tsijiKb, string flFTeicya, string flNTeicya, DateTime now)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 来店者_店内情報テーブル:更新 (AC9L30310) --");
            sb.AppendLine("UPDATE TVWL310T ");
            if (dtNTeicya != null)
            {
                sb.AppendLine("   SET DT_NTEICYA  = :DT_NTEICYA, ");
            }
            else
            {
                sb.AppendLine("   SET DT_NTEICYA  = NULL, ");
            }
            if (!string.IsNullOrWhiteSpace(tsijiKb))
            {
                sb.AppendLine("       KB_TSIJI  = :KB_TSIJI, ");
            }
            if (!string.IsNullOrWhiteSpace(flFTeicya))
            {
                sb.AppendLine("       FL_FTEICYA= :FL_FTEICYA, ");
            }
            sb.AppendLine("       FL_NTEICYA= :FL_NTEICYA, ");
            sb.AppendLine("       DT_KOSIN  = :DT_KOSIN, ");
            sb.AppendLine("       CD_KSNSYA = :CD_KSNSYA,");
            sb.AppendLine("       CD_KSNKINO= :CD_KSNKINO");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("   AND CD_TENPO  = :CD_TENPO  ");
            sb.AppendLine("   AND CD_RTT    = :CD_RTT    ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                if (dtNTeicya != null)
                {
                    cmd.Add(":DT_NTEICYA", dtNTeicya);
                }
                if (!string.IsNullOrWhiteSpace(tsijiKb))
                {
                    cmd.Add(":KB_TSIJI", tsijiKb);
                }
                if (!string.IsNullOrWhiteSpace(flFTeicya))
                {
                    cmd.Add(":FL_FTEICYA", flFTeicya);
                }
                cmd.Add(":FL_NTEICYA", flNTeicya);
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttCd);
                cmd.Add(":DT_KOSIN", now);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        #endregion
        #endregion

    }
}
