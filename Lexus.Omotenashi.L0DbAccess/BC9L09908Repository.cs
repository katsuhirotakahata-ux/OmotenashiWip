using Lexus.Omotenashi.Common.DbUtil;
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
    /// <summary>
    /// スタッフデータ削除リポジトリ
    /// </summary>
    public class BC9L09908Repository : BaseRepository, IBC9L09908Repository
    {

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId"></param>
        /// <param name="userId"></param>
        /// <param name="connection"></param>
        public BC9L09908Repository(BaseDbAccessContext context)
            : base(context)
        {
        }


        /// <summary>
        /// 重複したスタッフを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>重複したスタッフのリスト</returns>
        public List<DeleteStaffDTO> GetDuplicatedStaff(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT");
                sql.AppendLine("    M222.CD_KAISYA");
                sql.AppendLine("    , M222.CD_TENPO");
                sql.AppendLine("    , M222.CD_SYAIN");
                sql.AppendLine("FROM");
                sql.AppendLine("    TVWL222M M222");
                sql.AppendLine("    INNER JOIN (");
                sql.AppendLine("        SELECT");
                sql.AppendLine("            AJ214.CD_KAISYA");
                sql.AppendLine("            , AJ214.CD_SYOZOTEN");
                sql.AppendLine("            , AJ214.CD_SYAIN");
                sql.AppendLine("            , M200.CD_HANBAITEN");
                sql.AppendLine("        FROM");
                sql.AppendLine("            TBV0214M AJ214");
                sql.AppendLine("            INNER JOIN TBV0200M M200");
                sql.AppendLine("                ON M200.CD_KAISYA = AJ214.CD_KAISYA");
                sql.AppendLine("    ) AJ214");
                sql.AppendLine("        ON M222.CD_HANBAITEN = AJ214.CD_HANBAITEN");
                sql.AppendLine("        AND M222.CD_KAISYA = AJ214.CD_KAISYA");
                sql.AppendLine("        AND M222.CD_TENPO = AJ214.CD_SYOZOTEN");
                sql.AppendLine("        AND M222.CD_SYAIN = AJ214.CD_SYAIN");
                sql.AppendLine("        AND M222.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("        AND M222.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("        AND M222.CD_TENPO = :CD_TENPO");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);

                // 実行
                this.Fill(dt, command);
            }

            var dtoList = new List<DeleteStaffDTO>();

            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(dtoList, dt);
            }

            return dtoList;

        }



        /// <summary>
        /// スタッフを削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>削除件数</returns>
        public int DeleteStaff(string cdKaisya, string cdSyain)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL222M ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_SYAIN = :CD_SYAIN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_SYAIN", cdSyain);

                ret = this.ExecuteNonQuery(command);
            }

            return ret;

        }


        /// <summary>
        /// ai21の社員DBとおもてなしのスタッフマスタDBの両方に存在せず、ダミーログインマスタDBに存在するスタッフを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>取得スタッフのリスト</returns>
        public List<BC9L09908DTO> GetDeleteDummyLogin(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT *");
                sql.AppendLine("FROM");
                sql.AppendLine("(");
                sql.AppendLine("    SELECT CD_HANBAITEN");
                sql.AppendLine("        ,  CD_KAISYA");
                sql.AppendLine("        ,  CD_SYOZOTEN AS CD_TENPO");
                sql.AppendLine("        ,  CD_SYAIN");
                sql.AppendLine("    FROM TVWL001M M001");
                sql.AppendLine("    WHERE");
                sql.AppendLine("         M001.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("         AND M001.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("         AND M001.CD_SYOZOTEN = :CD_TENPO");
                sql.AppendLine("         AND M001.KB_LEAVE = '0'");
                sql.AppendLine(") T1");
                sql.AppendLine("WHERE");
                sql.AppendLine("    NOT EXISTS");
                sql.AppendLine("    (");
                sql.AppendLine("        (");
                sql.AppendLine("         SELECT CD_KAISYA");
                sql.AppendLine("                , CD_TENPO");
                sql.AppendLine("                , CD_SYAIN");
                sql.AppendLine("         FROM TVWL222M M222");
                sql.AppendLine("         WHERE");
                sql.AppendLine("            M222.CD_HANBAITEN = T1.CD_HANBAITEN");
                sql.AppendLine("            AND M222.CD_KAISYA = T1.CD_KAISYA");
                sql.AppendLine("            AND M222.CD_TENPO = T1.CD_TENPO");
                sql.AppendLine("            AND M222.CD_SYAIN = T1.CD_SYAIN");
                sql.AppendLine("        )");
                sql.AppendLine("    UNION");
                sql.AppendLine("        (");
                sql.AppendLine("          SELECT CD_KAISYA");
                sql.AppendLine("                , CD_SYOZOTEN");
                sql.AppendLine("                , CD_SYAIN");
                sql.AppendLine("           FROM (");
                sql.AppendLine("        SELECT");
                sql.AppendLine("            AJ214.CD_KAISYA");
                sql.AppendLine("            , AJ214.CD_SYOZOTEN");
                sql.AppendLine("            , AJ214.CD_SYAIN");
                sql.AppendLine("            , M200.CD_HANBAITEN");
                sql.AppendLine("        FROM");
                sql.AppendLine("            TBV0214M AJ214");
                sql.AppendLine("            INNER JOIN TBV0200M M200");
                sql.AppendLine("                ON M200.CD_KAISYA = AJ214.CD_KAISYA");
                sql.AppendLine("    ) AJ214");
                sql.AppendLine("           WHERE");
                sql.AppendLine("              AJ214.CD_HANBAITEN = T1.CD_HANBAITEN");
                sql.AppendLine("              AND AJ214.CD_KAISYA = T1.CD_KAISYA");
                sql.AppendLine("              AND AJ214.CD_SYOZOTEN = T1.CD_TENPO");
                sql.AppendLine("              AND AJ214.CD_SYAIN = T1.CD_SYAIN");
                sql.AppendLine("        )");
                sql.AppendLine(")");


                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);

                // 実行
                this.Fill(dt, command);
            }

            var dtoList = new List<BC9L09908DTO>();

            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(dtoList, dt);
            }

            return dtoList;

        }


        /// <summary>
        /// ai21の社員DBとおもてなしのスタッフマスタDBの両方に存在せず、スタッフ付加DBに存在するスタッフを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>取得スタッフのリスト</returns>
        public List<BC9L09908DTO> GetDeleteStaffAdd(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT");
                sql.AppendLine("    *");
                sql.AppendLine("FROM");
                sql.AppendLine("    (");
                sql.AppendLine("        SELECT");
                sql.AppendLine("            CD_HANBAITEN");
                sql.AppendLine("            , CD_KAISYA");
                sql.AppendLine("            , CD_TENPO");
                sql.AppendLine("            , CD_SYAIN");
                sql.AppendLine("        FROM");
                sql.AppendLine("            TVWL223M M223");
                sql.AppendLine("        WHERE");
                sql.AppendLine("            M223.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("            AND M223.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("            AND M223.CD_TENPO = :CD_TENPO");
                sql.AppendLine("            AND NOT EXISTS (");
                sql.AppendLine("                SELECT");
                sql.AppendLine("                    CD_KAISYA");
                sql.AppendLine("                    , CD_SYOZOTEN AS CD_TENPO");
                sql.AppendLine("                    , CD_SYAIN");
                sql.AppendLine("                FROM");
                sql.AppendLine("                    TVWL001M M001");
                sql.AppendLine("                WHERE");
                sql.AppendLine("                    M001.CD_HANBAITEN = M223.CD_HANBAITEN");
                sql.AppendLine("                    AND M001.CD_KAISYA = M223.CD_KAISYA");
                sql.AppendLine("                    AND M001.CD_SYOZOTEN = M223.CD_TENPO");
                sql.AppendLine("                    AND M001.CD_SYAIN = M223.CD_SYAIN");
                sql.AppendLine("                    AND M001.KB_LEAVE = '1'");
                sql.AppendLine("            )");
                sql.AppendLine("    ) T1");
                sql.AppendLine("WHERE");
                sql.AppendLine("    NOT EXISTS (");
                sql.AppendLine("        (");
                sql.AppendLine("            SELECT");
                sql.AppendLine("                CD_KAISYA");
                sql.AppendLine("                , CD_TENPO");
                sql.AppendLine("                , CD_SYAIN");
                sql.AppendLine("            FROM");
                sql.AppendLine("                TVWL222M M222");
                sql.AppendLine("            WHERE");
                sql.AppendLine("                M222.CD_HANBAITEN = T1.CD_HANBAITEN");
                sql.AppendLine("                AND M222.CD_KAISYA = T1.CD_KAISYA");
                sql.AppendLine("                AND M222.CD_TENPO = T1.CD_TENPO");
                sql.AppendLine("                AND M222.CD_SYAIN = T1.CD_SYAIN");
                sql.AppendLine("        )");
                sql.AppendLine("        UNION (");
                sql.AppendLine("            SELECT");
                sql.AppendLine("                CD_KAISYA");
                sql.AppendLine("                , CD_SYOZOTEN");
                sql.AppendLine("                , CD_SYAIN");
                sql.AppendLine("            FROM");
                sql.AppendLine("                (");
                sql.AppendLine("                    SELECT");
                sql.AppendLine("                        AJ214.CD_KAISYA");
                sql.AppendLine("                        , AJ214.CD_SYOZOTEN");
                sql.AppendLine("                        , AJ214.CD_SYAIN");
                sql.AppendLine("                        , M200.CD_HANBAITEN");
                sql.AppendLine("                    FROM");
                sql.AppendLine("                        TBV0214M AJ214");
                sql.AppendLine("                        INNER JOIN TBV0200M M200");
                sql.AppendLine("                            ON M200.CD_KAISYA = AJ214.CD_KAISYA");
                sql.AppendLine("                ) AJ214");
                sql.AppendLine("            WHERE");
                sql.AppendLine("                AJ214.CD_HANBAITEN = T1.CD_HANBAITEN");
                sql.AppendLine("                AND AJ214.CD_KAISYA = T1.CD_KAISYA");
                sql.AppendLine("                AND AJ214.CD_SYOZOTEN = T1.CD_TENPO");
                sql.AppendLine("                AND AJ214.CD_SYAIN = T1.CD_SYAIN");
                sql.AppendLine("        )");
                sql.AppendLine("    )");


                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);

                // 実行
                this.Fill(dt, command);
            }

            var dtoList = new List<BC9L09908DTO>();

            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(dtoList, dt);
            }

            return dtoList;

        }


        /// <summary>
        /// ダミーログインマスタスタッフ削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>削除件数</returns>
        public int DeleteDummyLogin(string cdKaisya, string cdSyain, string cdTenpo)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL001M ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_SYOZOTEN = :CD_TENPO ");
                sql.AppendLine("    AND CD_SYAIN = :CD_SYAIN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_SYAIN", cdSyain);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// スタッフ付加情報削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>削除件数</returns>
        public int DeleteStaffAdd(string cdKaisya, string cdSyain, string cdTenpo)
        {
            int ret = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL223M ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND CD_SYAIN = :CD_SYAIN ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_SYAIN", cdSyain);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }
    }
}
