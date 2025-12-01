using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.MC9L30343;
using Lexus.Omotenashi.MC9L30343DbAccess;
using Lexus.Omotenashi.MC9L30343.Repository;
using Lexus.Omotenashi.MC9L30343.Repository.DTO;


namespace Lexus.Omotenashi.MC9L30343DbAccess
{
    public partial class MC9L30343DbAccessContext : BaseDbAccessContext
    {
        private ITenpoOutRegistrationRepository _TenpoOut = null;
        public ITenpoOutRegistrationRepository TenpoOut
        {
            get { return _TenpoOut ?? (_TenpoOut = new TenpoOutRegistrationRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.MC9L30343.Repository
{
    public class TenpoOutRegistrationRepository : MC9L30341BaseRepository, ITenpoOutRegistrationRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public TenpoOutRegistrationRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        
        #region 対象の退店客リスト取得
        /// <summary>
        /// 対象の退店客リスト取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public List<MC9L30343DTO> GetTaitenCstmr(string cdKaisya, string cdTenpo)
        {
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine("--退店対象リスト取得 MC9L30343             ");
            sql.AppendLine("SELECT L310T.CD_RTT                        ");
            sql.AppendLine("     , L310T.NO_RCHIP                      ");
            sql.AppendLine("     , L310T.KB_RCHIP                      ");
            sql.AppendLine("     , L310T.CD_CSTMR                      ");
            sql.AppendLine("  FROM TVWL310T L310T                      ");
            sql.AppendLine(" INNER JOIN TVWL301M L301M                 ");
            sql.AppendLine("    ON L310T.CD_HANBAITEN = L301M.CD_HANBAITEN ");
            sql.AppendLine("   AND L310T.CD_KAISYA  =  L301M.CD_KAISYA ");
            sql.AppendLine("   AND L310T.CD_TENPO   =  L301M.CD_TENPO  ");
            sql.AppendLine("   AND L310T.CD_TAREA   =  L301M.CD_TAREA  ");
            sql.AppendLine(" WHERE L310T.CD_HANBAITEN = :CD_HANBAITEN  ");
            sql.AppendLine("   AND L310T.CD_KAISYA  =  :CD_KAISYA      ");
            sql.AppendLine("   AND L310T.CD_TENPO   =  :CD_TENPO       ");
            sql.AppendLine("   AND L310T.DD_TAITEN  IS NULL            ");
            sql.AppendLine("   AND ((                                  ");
            sql.AppendLine("        L301M.KB_TAREA   <> :TENPO_OUT     ");
            sql.AppendLine("       ) OR (                              ");
            sql.AppendLine("        L301M.KB_TAREA   = :TENPO_OUT AND  ");
            sql.AppendLine("        L310T.KB_RCHIP   = :CHILD          ");
            sql.AppendLine("       ))                                  ");
            sql.AppendLine("   AND L310T.KB_DELETE  =  :KB_DELETE      ");
            sql.AppendLine("   AND L310T.DT_SAKUSEI <  :NOW_DATE       ");
            cmd.CommandText = sql.ToString();

            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);
            cmd.Add(":TENPO_OUT", L3Constant.DB.KB_TAREA.TENPO_OUT);
            cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
            cmd.Add(":CHILD", L3Constant.DB.KB_RCHIP.CHILD);
            cmd.Add(":NOW_DATE", DateTime.Today.AddSeconds(-1));

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<MC9L30343DTO> list = new List<MC9L30343DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// チップ退店
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="strchipKbn">チップ区分</param>
        /// <param name="chipNo">チップNo</param>
        /// <returns></returns>
        public int SetTaiten(string cdKaisya, string cdTenpo, decimal rttId, string kbRChip, decimal chipNo)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--退店登録 MC9L30343
                      UPDATE 
                        TVWL310T
                      SET
                        CD_TABLENO = NULL,
                        DD_TAITEN  = :DD_TAITEN,
                        DT_KOSIN   = SYSTIMESTAMP,
                        CD_KSNSYA  = :CD_KSNSYA,
                        CD_KSNKINO = :CD_KSNKINO
                      WHERE
                            CD_HANBAITEN = :CD_HANBAITEN
                        AND CD_KAISYA   = :CD_KAISYA
                        AND CD_TENPO    = :CD_TENPO
                        AND CD_RTT      = :CD_RTT";

                if (kbRChip.Equals(L3Constant.DB.KB_RCHIP.CHILD))
                {
                    cmd.CommandText += "   AND NO_RCHIP    = :NO_RCHIP";
                    cmd.Add(":NO_RCHIP", chipNo);
                }
                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_RTT", rttId);
                cmd.Add(":DD_TAITEN", DateTime.Today.AddSeconds(-1));
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                // コマンド実行
                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }
        /// <summary>
        /// 退店顧客コードリスト取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="hanbaitenCd"></param>
        /// <returns></returns>
        public List<string> GetCstmrIdList(string cdKaisya, string cdTenpo)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("   SELECT CD_CSTMR   ");
                sql.AppendLine("   FROM TVWL225T   ");
                sql.AppendLine("   WHERE    ");
                sql.AppendLine("   CD_KAISYA = :CD_KAISYA   ");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO   ");
                sql.AppendLine("   AND CD_HANBAITEN = :CD_HANBAITEN   ");
                sql.AppendLine("   AND DT_TAITEN BETWEEN :DT_TAITEN_ST AND :DT_TAITEN_ED   ");
                cmd.CommandText = sql.ToString();

                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":DT_TAITEN_ST", DateTime.Today.AddDays(-1)); 
                cmd.Add(":DT_TAITEN_ED", DateTime.Today.AddSeconds(-1)); 

                DataTable dt = new DataTable();
                this.Fill(dt, cmd);
                if (dt.Rows.Count == 0)
                {
                    return new List<string>();
                }
                List<string> list = dt.AsEnumerable()
                    .Select(r => Convert.ToString(r["CD_CSTMR"]))
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct()
                    .ToList();
                return list;
            }

        }

        /// <summary>
        /// 最終来店日更新
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="hanbaitenCd"></param>
        /// <returns></returns>
        public int UpdateLraiten(string cdKaisya, List<string> cdCstmr)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("   UPDATE TVWL010T   ");
                sql.AppendLine("   SET DT_LRAITEN = :DT_TAITEN,  ");
                sql.AppendLine("   DT_KOSIN   = SYSTIMESTAMP    ");
                sql.AppendLine("     WHERE CD_CSTMR IN (");
                for (int i = 0; i < cdCstmr.Count; i++)
                {
                    sql.Append(cdCstmr[i].ToString());
                    if (i < cdCstmr.Count - 1)
                    {
                        sql.Append(", ");
                    }
                }
                sql.AppendLine("  )    AND CD_KAISYA   = :CD_KAISYA");
                sql.AppendLine("   AND CD_HANBAITEN = :CD_HANBAITEN   ");
                cmd.CommandText = sql.ToString();
                cmd.Add(":DT_TAITEN", DateTime.Today.AddSeconds(-1));
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);

                DataTable dt = new DataTable();
                this.Fill(dt, cmd);

                List<decimal> list = new List<decimal>();
                CommonUtil.SetDTOListValueFromDataTable(list, dt);

                // コマンド実行
                int count = this.ExecuteNonQuery(cmd);
                return count; ;
            }

        }

        /// <summary>
        /// TVWL307Tのデータを削除
        /// </summary>
        public void DeleteTVWL307T()
        {
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine(" DELETE FROM TVWL307T ");
            sql.AppendLine(" WHERE ");
            sql.AppendLine("    CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND CD_RTT IN (  ");
            sql.AppendLine("        SELECT ");
            sql.AppendLine("            T310.CD_RTT ");
            sql.AppendLine("        FROM ");
            sql.AppendLine("            TVWL310T T310 ");
            sql.AppendLine("        WHERE ");
            sql.AppendLine("            T310.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("            AND NOT EXISTS ( ");
            sql.AppendLine("                SELECT ");
            sql.AppendLine("                    * ");
            sql.AppendLine("                FROM ");
            sql.AppendLine("                    TVWL225T T225 ");
            sql.AppendLine("                WHERE ");
            sql.AppendLine("                    T310.CD_HANBAITEN = T225.CD_HANBAITEN ");
            sql.AppendLine("                    AND T310.CD_RTT = T225.CD_RTT ");
            sql.AppendLine("            ) ");
            sql.AppendLine("    ) ");
            cmd.CommandText = sql.ToString();

            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);

            this.ExecuteNonQuery(cmd);
        }

        /// <summary>
        /// TVWL313Tのデータを削除
        /// </summary>
        public void DeleteTVWL313T()
        {
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine(" DELETE FROM TVWL313T ");
            sql.AppendLine(" WHERE ");
            sql.AppendLine("    CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND CD_RTT IN (  ");
            sql.AppendLine("        SELECT ");
            sql.AppendLine("            T310.CD_RTT ");
            sql.AppendLine("        FROM ");
            sql.AppendLine("            TVWL310T T310 ");
            sql.AppendLine("        WHERE ");
            sql.AppendLine("            T310.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("            AND NOT EXISTS ( ");
            sql.AppendLine("                SELECT ");
            sql.AppendLine("                    * ");
            sql.AppendLine("                FROM ");
            sql.AppendLine("                    TVWL225T T225 ");
            sql.AppendLine("                WHERE ");
            sql.AppendLine("                    T310.CD_HANBAITEN = T225.CD_HANBAITEN ");
            sql.AppendLine("                    AND T310.CD_RTT = T225.CD_RTT ");
            sql.AppendLine("            ) ");
            sql.AppendLine("    ) ");
            cmd.CommandText = sql.ToString();

            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);

            this.ExecuteNonQuery(cmd);
        }

        /// <summary>
        /// TVWL318Tのデータを削除
        /// </summary>
        public void DeleteTVWL318T()
        {
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine(" DELETE FROM TVWL318T ");
            sql.AppendLine(" WHERE ");
            sql.AppendLine("    CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND CD_RTT IN (  ");
            sql.AppendLine("        SELECT ");
            sql.AppendLine("            T310.CD_RTT ");
            sql.AppendLine("        FROM ");
            sql.AppendLine("            TVWL310T T310 ");
            sql.AppendLine("        WHERE ");
            sql.AppendLine("            T310.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("            AND NOT EXISTS ( ");
            sql.AppendLine("                SELECT ");
            sql.AppendLine("                    * ");
            sql.AppendLine("                FROM ");
            sql.AppendLine("                    TVWL225T T225 ");
            sql.AppendLine("                WHERE ");
            sql.AppendLine("                    T310.CD_HANBAITEN = T225.CD_HANBAITEN ");
            sql.AppendLine("                    AND T310.CD_RTT = T225.CD_RTT ");
            sql.AppendLine("            ) ");
            sql.AppendLine("    ) ");
            cmd.CommandText = sql.ToString();

            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);

            this.ExecuteNonQuery(cmd);
        }

        /// <summary>
        /// TVWL021Tのデータを削除
        /// </summary>
        public void DeleteTVWL021T()
        {
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine(" DELETE FROM TVWL021T ");
            sql.AppendLine(" WHERE ");
            sql.AppendLine("    CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND ( ");
            sql.AppendLine("        CD_RTUKE IN ( ");
            sql.AppendLine("            SELECT ");
            sql.AppendLine("                T310.CD_RTT ");
            sql.AppendLine("            FROM ");
            sql.AppendLine("                TVWL310T T310 ");
            sql.AppendLine("            WHERE ");
            sql.AppendLine("                T310.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("                AND NOT EXISTS ( ");
            sql.AppendLine("                    SELECT ");
            sql.AppendLine("                        * ");
            sql.AppendLine("                    FROM ");
            sql.AppendLine("                        TVWL225T T225 ");
            sql.AppendLine("                    WHERE ");
            sql.AppendLine("                        T310.CD_HANBAITEN = T225.CD_HANBAITEN ");
            sql.AppendLine("                        AND T310.CD_RTT = T225.CD_RTT ");
            sql.AppendLine("                ) ");
            sql.AppendLine("        ) ");
            sql.AppendLine("    ) ");
            sql.AppendLine("    AND CD_YOYAKU IS NULL ");
            cmd.CommandText = sql.ToString();

            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);

            this.ExecuteNonQuery(cmd);
        }

        /// <summary>
        /// TVWL022Tのデータを削除
        /// </summary>
        public void DeleteTVWL022T()
        {
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine(" DELETE FROM TVWL022T ");
            sql.AppendLine(" WHERE ");
            sql.AppendLine("    CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND ( ");
            sql.AppendLine("        CD_RTUKE IN ( ");
            sql.AppendLine("            SELECT ");
            sql.AppendLine("                T310.CD_RTT ");
            sql.AppendLine("            FROM ");
            sql.AppendLine("                TVWL310T T310 ");
            sql.AppendLine("            WHERE ");
            sql.AppendLine("                T310.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("                AND NOT EXISTS ( ");
            sql.AppendLine("                    SELECT ");
            sql.AppendLine("                        * ");
            sql.AppendLine("                    FROM ");
            sql.AppendLine("                        TVWL225T T225 ");
            sql.AppendLine("                    WHERE ");
            sql.AppendLine("                        T310.CD_HANBAITEN = T225.CD_HANBAITEN ");
            sql.AppendLine("                        AND T310.CD_RTT = T225.CD_RTT ");
            sql.AppendLine("                ) ");
            sql.AppendLine("        ) ");
            sql.AppendLine("    ) ");
            sql.AppendLine("    AND CD_YOYAKU IS NULL ");
            cmd.CommandText = sql.ToString();

            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);

            this.ExecuteNonQuery(cmd);
        }

        /// <summary>
        /// TVWL310Tのデータを削除
        /// </summary>
        public void DeleteTVWL310T()
        {
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine(" DELETE FROM TVWL310T T310 ");
            sql.AppendLine(" WHERE ");
            sql.AppendLine("    CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND NOT EXISTS ( ");
            sql.AppendLine("        SELECT ");
            sql.AppendLine("            * ");
            sql.AppendLine("        FROM ");
            sql.AppendLine("           TVWL225T T225  ");
            sql.AppendLine("        WHERE ");
            sql.AppendLine("           T310.CD_HANBAITEN = T225.CD_HANBAITEN ");
            sql.AppendLine("           AND T310.CD_RTT = T225.CD_RTT  ");
            sql.AppendLine("    ) ");
            cmd.CommandText = sql.ToString();

            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);

            this.ExecuteNonQuery(cmd);
        }

        #endregion

    }
}
