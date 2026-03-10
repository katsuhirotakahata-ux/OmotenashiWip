using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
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
    /// SC9L00401_画面遷移メニューデータアクセス
    /// </summary>
    class SC9L00401Repository : BaseRepository, ISC9L00401Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L00401Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// メニューマスタよりメニュー情報リストを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>メニュー情報リスト</returns>
        public DataTable GetMenuInfoList(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.CD_KAISYA ");
                sql.AppendLine("      , T1.CD_TENPO ");
                sql.AppendLine("      , T1.CD_MNITEM ");
                sql.AppendLine("      , T1.KJ_MNITEM ");
                sql.AppendLine("      , T1.MJ_URL ");
                sql.AppendLine("   FROM TVWL035M T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.MJ_SIYO = :MJ_SIYO ");
                sql.AppendLine("  ORDER BY ");
                sql.AppendLine("        T1.NO_DISPODR ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":MJ_SIYO", L0Constant.TVWL035MConst.MJ_SIYO.Use);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// メニューマスタとシステムマスタよサイトURLを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>外部サイトメニュー情報リスト</returns>
        public DataTable GetExternalMenuInformationList(string cdKaisya, string cdTenpo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.CD_KAISYA ");
                sql.AppendLine("      , T1.CD_TENPO ");
                sql.AppendLine("      , T1.CD_MNITEM ");
                sql.AppendLine("      , T1.KJ_MNITEM ");
                sql.AppendLine("      , T1.MJ_URL ");
                sql.AppendLine("      , T2.KB_URL ");
                sql.AppendLine("      , T2.MJ_URL POTAL_URL ");
                sql.AppendLine("   FROM TVWL035M T1 ");
                sql.AppendLine("   INNER JOIN TVWL037M T2 ");
                sql.AppendLine("   ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("   AND T1.CD_MNITEM = T2.KB_URL ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.MJ_URL is null ");
                sql.AppendLine("    AND T1.MJ_SIYO = :MJ_SIYO ");
                sql.AppendLine("  ORDER BY ");
                sql.AppendLine("        T1.NO_DISPODR ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":MJ_SIYO", L0Constant.TVWL035MConst.MJ_SIYO.Use);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 未読のお知らせ件数を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員コード</param>
        public int GetNoticeCount(string cdKaisya, string cdSyain)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" WITH WITH701T AS (  ");
                sql.AppendLine("     SELECT ");
                sql.AppendLine("         CD_TUTI ");
                sql.AppendLine("         , TAISHOHANBAITEN  ");
                sql.AppendLine("     FROM ");
                sql.AppendLine("         (  ");
                sql.AppendLine("             SELECT ");
                sql.AppendLine("                 T.CD_TUTI ");
                sql.AppendLine("                 , TRIM(  ");
                sql.AppendLine("                     REGEXP_SUBSTR(T.MJ_TAISHOHANBAITEN, '[^,]+', 1, LEVEL) ");
                sql.AppendLine("                 ) AS TAISHOHANBAITEN  ");
                sql.AppendLine("             FROM ");
                sql.AppendLine("                 TVWL701T T  ");
                sql.AppendLine("             WHERE ");
                sql.AppendLine("                 T.DD_TUTIFROM <= SYSDATE  ");
                sql.AppendLine("                 AND T.DD_TUTITO >= SYSDATE  ");
                sql.AppendLine("                 AND T.MJ_DELFLG = '0'  ");
                sql.AppendLine("             CONNECT BY ");
                sql.AppendLine("                 REGEXP_SUBSTR(T.MJ_TAISHOHANBAITEN, '[^,]+', 1, LEVEL) IS NOT NULL  ");
                sql.AppendLine("                 AND PRIOR T.CD_TUTI = T.CD_TUTI  ");
                sql.AppendLine("                 AND PRIOR SYS_GUID() IS NOT NULL ");
                sql.AppendLine("         )  ");
                sql.AppendLine("     WHERE ");
                sql.AppendLine("         TAISHOHANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine(" )  ");
                sql.AppendLine(" , MIDOKU AS (  ");
                sql.AppendLine("     SELECT ");
                sql.AppendLine("         T1.CD_TUTI  ");
                sql.AppendLine("     FROM ");
                sql.AppendLine("         TVWL704T T1  ");
                sql.AppendLine("         INNER JOIN WITH701T T2  ");
                sql.AppendLine("             ON T2.CD_TUTI = T1.CD_TUTI  ");
                sql.AppendLine("             AND T2.TAISHOHANBAITEN = T1.CD_HANBAITEN  ");
                sql.AppendLine("     WHERE ");
                sql.AppendLine("         CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("         AND CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("         AND CD_SYAIN = :CD_SYAIN  ");
                sql.AppendLine("         AND FL_KIDOKU = '0' ");
                sql.AppendLine(" )  ");
                sql.AppendLine(" , SHINKI AS (  ");
                sql.AppendLine("     SELECT ");
                sql.AppendLine("         T1.CD_TUTI  ");
                sql.AppendLine("     FROM ");
                sql.AppendLine("         WITH701T T1  ");
                sql.AppendLine("     WHERE ");
                sql.AppendLine("         NOT EXISTS (  ");
                sql.AppendLine("             SELECT ");
                sql.AppendLine("                 1  ");
                sql.AppendLine("             FROM ");
                sql.AppendLine("                 TVWL704T T2  ");
                sql.AppendLine("             WHERE ");
                sql.AppendLine("                 CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("                 AND CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("                 AND CD_SYAIN = :CD_SYAIN  ");
                sql.AppendLine("                 AND T2.CD_TUTI = T1.CD_TUTI ");
                sql.AppendLine("         ) ");
                sql.AppendLine(" )  ");
                sql.AppendLine(" SELECT ");
                sql.AppendLine("     (SELECT COUNT(CD_TUTI) FROM MIDOKU) + (SELECT COUNT(CD_TUTI) FROM SHINKI) AS CNT  ");
                sql.AppendLine(" FROM ");
                sql.AppendLine("     DUAL");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_SYAIN", cdSyain);

                return Convert.ToInt32(this.ExecuteScalar(command));
            }
        }

        #endregion

    }
}
