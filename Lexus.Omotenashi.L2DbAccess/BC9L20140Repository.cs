using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2DbAccess
{
    class BC9L20140Repository : BaseRepository, IBC9L20140Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public BC9L20140Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// 削除対象データの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public DataTable GetDelFaceImgs(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine(" SELECT ");
                    sql.AppendLine("     T226.CD_KAOTUTI ");
                    sql.AppendLine("   , T226.MJ_SKAOIMG ");
                    sql.AppendLine("   , T226.MJ_LKAOIMG ");
                    sql.AppendLine("   , T226.MJ_SSKAOIMG ");
                    sql.AppendLine("  FROM TVWL226T T226 ");
                    sql.AppendLine("  WHERE (T226.CD_HANBAITEN, T226.CD_KAOTUTI) IN ( ");
                    sql.AppendLine("    SELECT ");
                    sql.AppendLine("        T2.CD_HANBAITEN ");
                    sql.AppendLine("      , T2.CD_KAOTUTI ");
                    sql.AppendLine("	FROM TVWL226T T2 ");
                    sql.AppendLine("	INNER JOIN TVWL003M T3 ");
                    sql.AppendLine("	ON T2.CD_HANBAITEN = T3.CD_HANBAITEN ");
                    sql.AppendLine("	AND T2.CD_KAISYA = T3.CD_KAISYA ");
                    sql.AppendLine("	AND T2.CD_TENPO = T3.CD_TENPO ");
                    sql.AppendLine("	AND T3.CD_GMBLOCK = 'L00' ");
                    sql.AppendLine("	AND T3.CD_SETTING = '0033' ");
                    sql.AppendLine("	INNER JOIN TVWL003M T4 ON T2.CD_HANBAITEN = T4.CD_HANBAITEN ");
                    sql.AppendLine("	AND T2.CD_KAISYA = T4.CD_KAISYA ");
                    sql.AppendLine("	AND T2.CD_TENPO = T4.CD_TENPO ");
                    sql.AppendLine("	AND T4.CD_GMBLOCK = 'L00' ");
                    sql.AppendLine("	AND T4.CD_SETTING = '0034' ");
                    sql.AppendLine("	WHERE T2.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("	AND T2.CD_KAISYA = :CD_KAISYA ");
                    sql.AppendLine("	AND T2.CD_TENPO = :CD_TENPO ");
                    sql.AppendLine("	AND ((T2.KB_ZYOUTAI = '8' AND TO_CHAR(T2.DT_KAOTUTI,'YYYYMMDD') < TO_CHAR((SYSDATE - T3.MJ_SETVALUE),'YYYYMMDD')) ");
                    sql.AppendLine("	OR (T2.KB_ZYOUTAI <> '8' AND TO_CHAR(T2.DT_KAOTUTI,'YYYYMMDD') < TO_CHAR((SYSDATE - T4.MJ_SETVALUE),'YYYYMMDD')))) ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", kaisyaCd);
                    command.Add(":CD_TENPO", tenpoCd);

                    // 実行
                    this.Fill(dt, command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL226T Select error", ex);
            }

            return dt;
        }

        /// <summary>
        /// 顔認証非通知設定を削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public int DeleteFaceRecognitionNonNotify(string kaisyaCd, string tenpoCd)
        {
            int ret = 0;

            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine(" DELETE FROM TVWL229T ");
                    sql.AppendLine(" WHERE (CD_HANBAITEN, CD_KAOTUTI) IN ( ");
                    sql.AppendLine("      SELECT ");
                    sql.AppendLine("          T2.CD_HANBAITEN ");
                    sql.AppendLine("        , T2.CD_KAOTUTI ");
                    sql.AppendLine("      FROM TVWL226T T2 ");
                    sql.AppendLine("      INNER JOIN TVWL003M T3 ");
                    sql.AppendLine("      ON T2.CD_HANBAITEN = T3.CD_HANBAITEN ");
                    sql.AppendLine("      AND T2.CD_KAISYA = T3.CD_KAISYA ");
                    sql.AppendLine("      AND T2.CD_TENPO = T3.CD_TENPO ");
                    sql.AppendLine("      AND T3.CD_GMBLOCK = 'L00' ");
                    sql.AppendLine("      AND T3.CD_SETTING = '0030' ");
                    sql.AppendLine("      WHERE T2.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("      AND T2.CD_KAISYA = :CD_KAISYA ");
                    sql.AppendLine("      AND T2.CD_TENPO = :CD_TENPO ");
                    sql.AppendLine("      AND TO_CHAR(T2.DT_KAOTUTI,'YYYYMMDD') < TO_CHAR((SYSDATE - T3.MJ_SETVALUE),'YYYYMMDD')) ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_KAISYA", kaisyaCd);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_TENPO", tenpoCd);

                    // 実行
                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL229T Delete error", ex);
            }

            return ret;

        }

        /// <summary>
        /// 来店_客リストを削除する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public int DeleteVisitList(string kaisyaCd, string tenpoCd)
        {
            int ret = 0;

            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine("DELETE FROM TVWL227T ");
                    sql.AppendLine("WHERE (CD_HANBAITEN, CD_KAOTUTI) IN ( ");
                    sql.AppendLine("    SELECT ");
                    sql.AppendLine("        T2.CD_HANBAITEN ");
                    sql.AppendLine("      , T2.CD_KAOTUTI ");
                    sql.AppendLine("	FROM TVWL226T T2 ");
                    sql.AppendLine("	INNER JOIN TVWL003M T3 ");
                    sql.AppendLine("	ON T2.CD_HANBAITEN = T3.CD_HANBAITEN ");
                    sql.AppendLine("	AND T2.CD_KAISYA = T3.CD_KAISYA ");
                    sql.AppendLine("	AND T2.CD_TENPO = T3.CD_TENPO ");
                    sql.AppendLine("	AND T3.CD_GMBLOCK = 'L00' ");
                    sql.AppendLine("	AND T3.CD_SETTING = '0031' ");
                    sql.AppendLine("	INNER JOIN TVWL003M T4 ON T2.CD_HANBAITEN = T4.CD_HANBAITEN ");
                    sql.AppendLine("	AND T2.CD_KAISYA = T4.CD_KAISYA ");
                    sql.AppendLine("	AND T2.CD_TENPO = T4.CD_TENPO ");
                    sql.AppendLine("	AND T4.CD_GMBLOCK = 'L00' ");
                    sql.AppendLine("	AND T4.CD_SETTING = '0032' ");
                    sql.AppendLine("	WHERE T2.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("	AND T2.CD_KAISYA = :CD_KAISYA ");
                    sql.AppendLine("	AND T2.CD_TENPO = :CD_TENPO ");
                    sql.AppendLine("	AND ((T2.KB_ZYOUTAI = '8' AND TO_CHAR(T2.DT_KAOTUTI,'YYYYMMDD') < TO_CHAR((SYSDATE - T3.MJ_SETVALUE),'YYYYMMDD')) ");
                    sql.AppendLine("	OR (T2.KB_ZYOUTAI <> '8' AND TO_CHAR(T2.DT_KAOTUTI,'YYYYMMDD') < TO_CHAR((SYSDATE - T4.MJ_SETVALUE),'YYYYMMDD')))) ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", kaisyaCd);
                    command.Add(":CD_TENPO", tenpoCd);

                    // 実行
                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL227T Delete error", ex);
            }

            return ret;
        }

        /// <summary>
        /// 顔通知履歴のデータを削除する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public int DeleteFaceNotifyHistory(string kaisyaCd, string tenpoCd)
        {
            int ret = 0;

            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine("DELETE FROM TVWL226T ");
                    sql.AppendLine("    WHERE (CD_HANBAITEN, CD_KAOTUTI) IN ( ");
                    sql.AppendLine("        SELECT ");
                    sql.AppendLine("            T2.CD_HANBAITEN ");
                    sql.AppendLine("          , T2.CD_KAOTUTI ");
                    sql.AppendLine("		FROM TVWL226T T2 ");
                    sql.AppendLine("	    INNER JOIN TVWL003M T3 ");
                    sql.AppendLine("		ON T2.CD_HANBAITEN = T3.CD_HANBAITEN ");
                    sql.AppendLine("		AND T2.CD_KAISYA = T3.CD_KAISYA ");
                    sql.AppendLine("		AND T2.CD_TENPO = T3.CD_TENPO ");
                    sql.AppendLine("	    AND T3.CD_GMBLOCK = 'L00' ");
                    sql.AppendLine("	    AND T3.CD_SETTING = '0033' ");
                    sql.AppendLine("		INNER JOIN TVWL003M T4 ON T2.CD_HANBAITEN = T4.CD_HANBAITEN ");
                    sql.AppendLine("		AND T2.CD_KAISYA = T4.CD_KAISYA ");
                    sql.AppendLine("		AND T2.CD_TENPO = T4.CD_TENPO ");
                    sql.AppendLine("		AND T4.CD_GMBLOCK = 'L00' ");
                    sql.AppendLine("		AND T4.CD_SETTING = '0034' ");
                    sql.AppendLine("		WHERE T2.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("		AND T2.CD_KAISYA = :CD_KAISYA ");
                    sql.AppendLine("	    AND T2.CD_TENPO = :CD_TENPO ");
                    sql.AppendLine("		AND ((T2.KB_ZYOUTAI = '8' AND TO_CHAR(T2.DT_KAOTUTI,'YYYYMMDD') < TO_CHAR((SYSDATE - T3.MJ_SETVALUE),'YYYYMMDD')) ");
                    sql.AppendLine("		OR (T2.KB_ZYOUTAI <> '8' AND TO_CHAR(T2.DT_KAOTUTI,'YYYYMMDD') < TO_CHAR((SYSDATE - T4.MJ_SETVALUE),'YYYYMMDD')))) ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", kaisyaCd);
                    command.Add(":CD_TENPO", tenpoCd);

                    // 実行
                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL226T Delete error", ex);
            }

            return ret;
        }

        #endregion
    }
}
