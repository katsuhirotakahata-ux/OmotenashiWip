using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// IC9L20134_お出迎え回答受信IFのデータアクセスクラス
    /// </summary>
    class IC9L20136Repository : BaseRepository, IIC9L20136Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L20136Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 顔認証紐付結果取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>顔認証紐付情報</returns>
        public DataTable GetFaceLinkingInfo(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT T226.CD_KAOTOROKU ");
                sql.AppendLine("     , T227.CD_CSTMR ");
                sql.AppendLine("     , T226.CD_KAOTUTI ");
                sql.AppendLine("     , T226.MJ_SKAOIMG ");
                sql.AppendLine("  FROM TVWL226T T226, ");
                sql.AppendLine("       TVWL227T T227 ");
                sql.AppendLine(" WHERE T226.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND T226.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND TRIM(T226.CD_TENPO) = TRIM(:CD_TENPO) ");
                sql.AppendLine("   AND TO_CHAR(T226.DT_KAOTUTI,'YYYYMMDD') = TO_CHAR(SYSDATE,'YYYYMMDD') ");
                sql.AppendLine("   AND T226.KB_ZYOUTAI = :KB_ZYOUTAI ");
                sql.AppendLine("   AND T226.CD_HANBAITEN = T227.CD_HANBAITEN ");
                sql.AppendLine("   AND T226.CD_KAOTUTI = T227.CD_KAOTUTI ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":KB_ZYOUTAI", L2Constant.TVWL226TConst.KB_ZYOUTAI.LinkBefore);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 非通知情報取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>非通知情報</returns>
        public DataTable GetNonNotifFaceInfo(string kaisyaCd, string tenpoCd, bool kbn)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT");
                sql.AppendLine("  T1.CD_KAOTUTI ");
                sql.AppendLine("  , T2.CD_KAOHTT ");
                sql.AppendLine("  , T1.CD_KAOTOROKU ");
                sql.AppendLine("  , T1.MJ_SKAOIMG ");
                sql.AppendLine("FROM");
                sql.AppendLine("  TVWL226T T1");
                sql.AppendLine("  INNER JOIN TVWL229T T2");
                sql.AppendLine("    ON T1.CD_KAOTUTI = T2.CD_KAOTUTI");
                sql.AppendLine("    AND T1.CD_HANBAITEN = T2.CD_HANBAITEN");
                sql.AppendLine("    AND T1.CD_KAISYA = T2.CD_KAISYA");
                sql.AppendLine("    AND T1.CD_TENPO = T2.CD_TENPO");
                sql.AppendLine("WHERE");
                if (kbn)
                {
                    sql.AppendLine("  TO_CHAR(T1.DT_KAOTUTI, 'YYYYMMDD') = TO_CHAR(SYSDATE, 'YYYYMMDD')");
                    sql.AppendLine("  AND T1.CD_KAOTOROKU = '0'");
                    sql.AppendLine("  AND T1.KB_ZYOUTAI = :KB_ZYOUTAI");
                }
                else
                {
                    sql.AppendLine("  T1.CD_KAOTOROKU <> '0'");
                    sql.AppendLine("  AND T1.KB_ZYOUTAI = :KB_ZYOUTAI");
                }
                sql.AppendLine("  AND T1.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND T1.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("  AND T1.CD_TENPO = :CD_TENPO");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":KB_ZYOUTAI", L2Constant.TVWL226TConst.KB_ZYOUTAI.NonNotify);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 顔認証紐付情報を更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public int UpdateFaceLinkingInfo(string kaisyaCd, string tenpoCd)
        {
            int ret;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE TVWL226T T226 ");
                sql.AppendLine("   SET T226.KB_ZYOUTAI = :KB_ZYOUTAI1 ");
                sql.AppendLine("     , DT_KOSIN = SYSDATE ");
                sql.AppendLine("     , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("     , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine(" WHERE T226.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND T226.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND TRIM(T226.CD_TENPO) = TRIM(:CD_TENPO) ");
                sql.AppendLine("   AND TO_CHAR(T226.DT_KAOTUTI,'YYYYMMDD') = TO_CHAR(SYSDATE,'YYYYMMDD') ");
                sql.AppendLine("   AND T226.KB_ZYOUTAI = :KB_ZYOUTAI2 ");
                sql.AppendLine("   AND EXISTS (SELECT 1 FROM TVWL227T T227 ");
                sql.AppendLine("               WHERE T226.CD_HANBAITEN = T227.CD_HANBAITEN ");
                sql.AppendLine("               AND T226.CD_KAOTUTI = T227.CD_KAOTUTI) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":KB_ZYOUTAI1", L2Constant.TVWL226TConst.KB_ZYOUTAI.Sent);
                command.Add(":KB_ZYOUTAI2", L2Constant.TVWL226TConst.KB_ZYOUTAI.LinkBefore);

                ret = this.ExecuteNonQuery(command);
            }

            return ret;
        }
        #endregion
    }
}
