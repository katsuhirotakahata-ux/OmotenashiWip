using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// SC9L20124_非通知設定管理画面のデータアクセスクラス
    /// </summary>
    class SC9L20125Repository : BaseRepository, ISC9L20125Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L20125Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// 非通知種別情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>非通知種別情報</returns>
        public DataTable GetNonNotificationTypeInfo(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_KAISYA");
                sql.AppendLine("     , CD_TENPO");
                sql.AppendLine("     , CD_HTSYUBETU");
                sql.AppendLine("     , MJ_HTNM");
                sql.AppendLine("     , DT_SAKUSEI");
                sql.AppendLine("     , DT_KOSIN");
                sql.AppendLine("     , CD_SKSISYA");
                sql.AppendLine("     , CD_KSNSYA");
                sql.AppendLine("     , CD_SKSIKINO");
                sql.AppendLine("     , CD_KSNKINO");
                sql.AppendLine("     , CD_SORT");
                sql.AppendLine("  FROM TVWL202M");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine(" ORDER BY CD_SORT");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 非通知対象車両リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="nonNotifyType">非通知種別</param>
        /// <param name="memo">メモ</param>
        /// <param name="regNumber">車両登録No</param>
        /// <returns>非通知対象車両リスト</returns>
        public DataTable GetNonNotifyVclList(string kaisyaCd, string tenpoCd, string nonNotifyType, string memo, string regNumber)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT T1.CD_HTSYARYO ");
                sql.AppendLine("     , T1.CD_KAISYA ");
                sql.AppendLine("     , T1.CD_TENPO ");
                sql.AppendLine("     , T1.KJ_RIKUSIM ");
                sql.AppendLine("     , T1.KB_NOSYASYU ");
                sql.AppendLine("     , T1.CD_NOGYOTAI ");
                sql.AppendLine("     , T1.NO_NOSEIRI ");
                sql.AppendLine("     , T1.CD_HTSYUBETU ");
                sql.AppendLine("     , CASE");
                sql.AppendLine("        WHEN T1.MJ_HTMEMO IS NULL THEN '-'");
                sql.AppendLine("        ELSE T1.MJ_HTMEMO");
                sql.AppendLine("       END AS MJ_HTMEMO");
                sql.AppendLine("     , DT_HTTR");
                sql.AppendLine("     , CASE");
                sql.AppendLine("        WHEN T1.KJ_HTTRMEI IS NULL THEN '-'");
                sql.AppendLine("        ELSE T1.KJ_HTTRMEI");
                sql.AppendLine("       END AS KJ_HTTRMEI ");
                sql.AppendLine("     , T1.DT_SAKUSEI ");
                sql.AppendLine("     , T1.DT_KOSIN ");
                sql.AppendLine("     , T1.CD_SKSISYA ");
                sql.AppendLine("     , T1.CD_KSNSYA ");
                sql.AppendLine("     , T1.CD_SKSIKINO ");
                sql.AppendLine("     , T1.CD_KSNKINO ");
                sql.AppendLine("     , CASE");
                sql.AppendLine("        WHEN T2.MJ_HTNM IS NULL THEN '-'");
                sql.AppendLine("        ELSE T2.MJ_HTNM");
                sql.AppendLine("       END AS MJ_HTNM");
                sql.AppendLine("  FROM TVWL228T T1 LEFT JOIN TVWL202M T2 ");
                sql.AppendLine("  ON T1.CD_HANBAITEN = T2.CD_HANBAITEN");
                sql.AppendLine(" AND T1.CD_KAISYA = T2.CD_KAISYA");
                sql.AppendLine(" AND T1.CD_TENPO = T2.CD_TENPO");
                sql.AppendLine(" AND T1.CD_HTSYUBETU = T2.CD_HTSYUBETU");
                sql.AppendLine(" WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND T1.CD_TENPO = :CD_TENPO ");

                if (!string.IsNullOrEmpty(nonNotifyType))
                {
                    sql.AppendLine("   AND T1.CD_HTSYUBETU = :CD_HTSYUBETU ");
                    command.Add(":CD_HTSYUBETU", nonNotifyType);
                }

                if (!string.IsNullOrEmpty(memo))
                {
                    sql.AppendLine("   AND T1.MJ_HTMEMO LIKE '%' || :MJ_HTMEMO || '%' ");
                    command.Add(":MJ_HTMEMO", memo);
                }

                if (!string.IsNullOrEmpty(regNumber))
                {
                    sql.AppendLine("   AND T1.NO_NOSEIRI = :REGNUM");
                    command.Add(":REGNUM", regNumber.PadLeft(4, '0'));
                }

                sql.AppendLine(" ORDER BY T1.DT_HTTR DESC");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 非通知対象車両情報を削除
        /// </summary>
        /// <param name="htsyaryoCd">非通知車両ID</param>
        /// <returns>処理結果</returns>
        public int DeleteNonNotifyInfo(decimal htsyaryoCd)
        {
            int ret;

            try
            {
                DbCommand command = this.Connection.CreateCommand();

                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("DELETE ");
                sql.AppendLine("  FROM TVWL228T ");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND CD_HTSYARYO = :CD_HTSYARYO ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_HTSYARYO", htsyaryoCd);

                ret = this.ExecuteNonQuery(command);
            }
            catch (Exception)
            {
                throw;
            }

            return ret;
        }

        /// <summary>
        /// 非通知車両情報から来店通知情報を取得
        /// </summary>
        /// <param name="htsyaryoCd">非通知車両ID</param>
        /// <returns>処理結果</returns>
        public DataTable GetRaitenTuti(decimal htsyaryoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T2.* ");
                sql.AppendLine("   FROM TVWL228T T1 ");
                sql.AppendLine("  INNER JOIN TVWL225T T2 ");
                sql.AppendLine("     ON T2.CD_HANBAITEN = T1.CD_HANBAITEN ");
                sql.AppendLine("    AND NVL(T2.KJ_RIKUSIM, 'N') = NVL(T1.KJ_RIKUSIM, 'N') ");
                sql.AppendLine("    AND NVL(T2.KB_NOSYASYU, 'N') = NVL(T1.KB_NOSYASYU, 'N') ");
                sql.AppendLine("    AND NVL(T2.CD_NOGYOTAI, 'N') = NVL(T1.CD_NOGYOTAI, 'N') ");
                sql.AppendLine("    AND T2.NO_NOSEIRI = T1.NO_NOSEIRI ");
                sql.AppendLine("    AND T2.CD_UKEST = :CD_UKEST ");
                sql.AppendLine("    AND TO_CHAR(T2.DT_KENTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_HTSYARYO = :CD_HTSYARYO ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_UKEST", L2Constant.TVWL225TConst.CD_UKEST.NonNotification);
                command.Add(":CD_HTSYARYO", htsyaryoCd);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店通知情報を更新する
        /// </summary>
        /// <param name="raintenTutiId">来店通知ID</param>
        /// <returns>処理結果</returns>
        public int UpdateRaitenTuti(decimal raintenTutiId, string uketukeStatus)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" UPDATE TVWL225T ");
                sql.AppendLine("    SET CD_UKEST = :CD_UKEST ");
                sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_UKEST", uketukeStatus);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", raintenTutiId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }
        #endregion
    }
}
