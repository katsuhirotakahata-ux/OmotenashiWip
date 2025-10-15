using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// LTCフラグ更新リポジトリ
    /// </summary>
    public class BC9L09913Repository : BaseRepository, IBC9L09913Repository
    {

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId"></param>
        /// <param name="userId"></param>
        /// <param name="connection"></param>
        public BC9L09913Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// LTCフラグを0で更新する
        /// </summary>
        /// <returns>LTCフラグ</returns>
        public int UpdateNoLtcCustomer()
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("UPDATE TVWL010T");
                sql.AppendLine("SET");
                sql.AppendLine("    KB_LTC = '0'");
                sql.AppendLine("    , DT_KOSIN = SYSDATE");
                sql.AppendLine("    , CD_KSNSYA = 'SC9L10101'");
                sql.AppendLine("    , CD_KSNKINO = 'SC9L10101'");
                sql.AppendLine("WHERE");
                sql.AppendLine("    CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("    AND CD_DCSTMR NOT IN (");
                sql.AppendLine("        SELECT");
                sql.AppendLine("            T1.CD_OKYAKU");
                sql.AppendLine("        FROM");
                sql.AppendLine("            (");
                sql.AppendLine("                SELECT");
                sql.AppendLine("                    CD_OKYAKU");
                sql.AppendLine("                    , MJ_ZYUYOMEM");
                sql.AppendLine("                    , CD_KAISYA");
                sql.AppendLine("                FROM");
                sql.AppendLine("                    (");
                sql.AppendLine("                        SELECT");
                sql.AppendLine("                            CD_OKYAKU");
                sql.AppendLine("                            , MJ_ZYUYOMEM");
                sql.AppendLine("                            , CD_KAISYA");
                sql.AppendLine("                            , ROW_NUMBER() OVER (PARTITION BY CD_OKYAKU ORDER BY DT_KOSIN DESC) as rn");
                sql.AppendLine("                        FROM");
                sql.AppendLine("                            TBTEC00G");
                sql.AppendLine("                        WHERE");
                sql.AppendLine("                            CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("                    )");
                sql.AppendLine("                WHERE");
                sql.AppendLine("                    rn = 1");
                sql.AppendLine("            ) T1");
                sql.AppendLine("        WHERE");
                sql.AppendLine("            INSTR((TO_SINGLE_BYTE(UPPER(T1.MJ_ZYUYOMEM))), 'LTC') > 0");
                sql.AppendLine("    )");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// LTCフラグを1で更新する
        /// </summary>
        /// <returns>LTCフラグ</returns>
        public int UpdateLtcCustomer()
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("UPDATE TVWL010T"); 
                sql.AppendLine("SET");
                sql.AppendLine("    KB_LTC = '1'");
                sql.AppendLine("    , DT_KOSIN = SYSDATE");
                sql.AppendLine("    , CD_KSNSYA = 'SC9L10101'");
                sql.AppendLine("    , CD_KSNKINO = 'SC9L10101'"); 
                sql.AppendLine("WHERE");
                sql.AppendLine("    CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("    AND (CD_DCSTMR, CD_KAISYA) IN ("); 
                sql.AppendLine("        SELECT");
                sql.AppendLine("            T1.CD_OKYAKU");
                sql.AppendLine("            , T1.CD_KAISYA"); 
                sql.AppendLine("        FROM");
                sql.AppendLine("            ("); 
                sql.AppendLine("                SELECT");
                sql.AppendLine("                    CD_OKYAKU");
                sql.AppendLine("                    , MJ_ZYUYOMEM");
                sql.AppendLine("                    , CD_KAISYA"); 
                sql.AppendLine("                FROM");
                sql.AppendLine("                    ("); 
                sql.AppendLine("                        SELECT");
                sql.AppendLine("                            CD_OKYAKU");
                sql.AppendLine("                            , MJ_ZYUYOMEM");
                sql.AppendLine("                            , CD_KAISYA");
                sql.AppendLine("                            , ROW_NUMBER() OVER (PARTITION BY CD_OKYAKU ORDER BY DT_KOSIN DESC) as rn"); 
                sql.AppendLine("                        FROM");
                sql.AppendLine("                            TBTEC00G");
                sql.AppendLine("                        WHERE");
                sql.AppendLine("                            CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("                    )"); 
                sql.AppendLine("                WHERE");
                sql.AppendLine("                    rn = 1");
                sql.AppendLine("            ) T1"); 
                sql.AppendLine("        WHERE");
                sql.AppendLine("            INSTR((TO_SINGLE_BYTE(UPPER(T1.MJ_ZYUYOMEM))), 'LTC') > 0");
                sql.AppendLine("    )");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// LTCフラグを取得
        /// </summary>
        /// <returns>LTCフラグ</returns>
        public string GetLtcFlg()
        {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT");
                sql.AppendLine("    CD_LTCFLG");
                sql.AppendLine("FROM");
                sql.AppendLine("    TVWL049M");
                sql.AppendLine("WHERE");
                sql.AppendLine("    CD_HANBAITEN = :CD_HANBAITEN");

                DbCommand command = this.Connection.CreateCommand();
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);

                var dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count == 1)
                {
                    return dt.Rows[0].Field<string>(0);
                }

                return string.Empty;
         }
    }
}
