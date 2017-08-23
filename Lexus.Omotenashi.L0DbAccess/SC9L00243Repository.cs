using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// SC9L00243_来店詳細画面のデータアクセスクラス
    /// </summary>
    public class SC9L00243Repository : BaseRepository, ISC9L00243Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L00243Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数


        /// <summary>
        /// 来店通知情報取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        public DataTable GetNotifyVisit(decimal rttCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("SELECT");
                sb.AppendLine("  T1.CD_KAISYA,");
                sb.AppendLine("  T1.CD_TENPO,");
                sb.AppendLine("  T1.CD_VCL,");
                sb.AppendLine("  T1.CD_CSTMR,");
                sb.AppendLine("  TO_CHAR(T1.DT_KENTI, 'HH24:MI') DT_KENTI,");
                sb.AppendLine("  T1.CD_YOYAKU,");
                sb.AppendLine("  T1.CD_UKEST,");
                sb.AppendLine("  T1.KB_UMATIGAISYUTU,");
                sb.AppendLine("  T1.DD_UMODORI,");
                sb.AppendLine("  T1.TM_UMODORI,");
                sb.AppendLine("  T1.MJ_UMOKUTEKI,");
                sb.AppendLine("  NVL(T2.DT_YOYAKU,TO_CHAR(SYSDATE, 'YYYYMMDD')) DT_YOYAKU,");
                sb.AppendLine("  NVL(T2.TM_YOTEI, TO_CHAR(T1.DT_KENTI, 'HH24MI')) TM_YOTEI,");
                sb.AppendLine("  T1.DD_SGYOED,");
                sb.AppendLine("  T1.TM_SGYOED ");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL225T T1 ");
                sb.AppendLine("    LEFT OUTER JOIN TVWL101T T2");
                sb.AppendLine("      ON T1.CD_YOYAKU = T2.CD_YOYAKU AND T1.CD_KAISYA = T2.CD_KAISYA AND T1.CD_TENPO = T2.CD_TENPO");
                sb.AppendLine("WHERE");
                sb.AppendLine("  T1.CD_RTT = :CD_RTT");

                // パラメータ構築
                command.Add(":CD_RTT", rttCd);

                command.CommandText = sb.ToString();

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 予約情報取得（受付完了前）
        /// </summary>
        /// <param name="kaisyaCd">会社ID</param>
        /// <param name="tenpoCd">店舗ID</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="targetDate">対象日付(YYYYMMDD)</param>
        /// <param name="dtKenti">検知日時（予約がない場合用）(HH24MI)</param>
        /// <returns>予約情報</returns>
        public DataTable GetReservation(string kaisyaCd, string tenpoCd, string vclCd, string cstmrCd, string targetDate, string dtKenti)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("SELECT ");
                sb.AppendLine("  TVWL107V.CD_KAISYA, ");
                sb.AppendLine("  TVWL107V.CD_TENPO, ");
                sb.AppendLine("  TVWL107V.CD_YOYAKU, ");
                sb.AppendLine("  TVWL107V.CD_MOKUTEKI CD_UMOKUTEKI, ");
                sb.AppendLine("  TVWL107V.MJ_MOKUP MJ_UMOKUTEKI, ");
                sb.AppendLine("  TVWL107V.MJ_MEM, ");
                sb.AppendLine("  NVL(TVWL107V.DT_YOYAKU,TO_CHAR(SYSDATE, 'YYYYMMDD')) DT_YOYAKU, ");
                sb.AppendLine("  NVL(TVWL107V.TM_YOTEI, :DT_KENTI) TM_YOTEI, ");
                sb.AppendLine("  TVWL107V.DD_SGYOED, ");
                sb.AppendLine("  TVWL107V.TM_SGYOED, ");
                sb.AppendLine("  TVWL107V.KJ_MEKA, ");
                sb.AppendLine("  TVWL107V.MJ_DAISYAME, ");
                sb.AppendLine("  TVWL107V.DD_HKYOTEI, ");
                sb.AppendLine("  TVWL107V.TM_HKYOTEI, ");
                sb.AppendLine("  TVWL107V.DT_SYUKOYT");
                sb.AppendLine("FROM ");
                sb.AppendLine("  TVWL107V ");
                sb.AppendLine("    INNER JOIN ");
                sb.AppendLine("      TVWL221M  ");
                sb.AppendLine("    ON TVWL107V.CD_MOKUTEKI = TVWL221M.CD_MOKUTEKI AND ");
                sb.AppendLine("       TVWL107V.CD_KAISYA = TVWL221M.CD_KAISYA AND ");
                sb.AppendLine("       TVWL107V.CD_TENPO = TVWL221M.CD_TENPO ");
                sb.AppendLine("WHERE ");
                sb.AppendLine("      TVWL107V.CD_KAISYA = :CD_KAISYA ");
                sb.AppendLine("  AND TVWL107V.CD_TENPO = :CD_TENPO ");
                sb.AppendLine("  AND TVWL107V.CD_VCL = :CD_VCL ");
                sb.AppendLine("  AND TVWL107V.CD_CSTMR = :CD_CSTMR ");
                sb.AppendLine("  AND TVWL107V.DT_RAITEN = :DT_RAITEN ");
                sb.AppendLine("ORDER BY ");
                sb.AppendLine("  TVWL221M.KB_MOKUTEKI, ");
                sb.AppendLine("  TVWL221M.CD_MOKUTEKI ");

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_VCL", vclCd);
                command.Add(":CD_CSTMR", cstmrCd);
                command.Add(":DT_RAITEN", targetDate);
                command.Add(":DT_KENTI", dtKenti);

                command.CommandText = sb.ToString();

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 予約情報取得（受付完了後）
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>予約情報</returns>
        public DataTable GetReservation(decimal rttCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("SELECT");
                sb.AppendLine("  T101.CD_KAISYA,");
                sb.AppendLine("  T101.CD_TENPO,");
                sb.AppendLine("  T101.CD_YOYAKU,");
                sb.AppendLine("  T101.CD_MOKUTEKI CD_UMOKUTEKI,");
                sb.AppendLine("  T101.MJ_MOKUP MJ_UMOKUTEKI,");
                sb.AppendLine("  T101.MJ_MEM,");
                sb.AppendLine("  NVL(T101.DT_YOYAKU,TO_CHAR(SYSDATE, 'YYYYMMDD')) DT_YOYAKU,");
                sb.AppendLine("  NVL(T101.TM_YOTEI, TO_CHAR(T225.DT_KENTI, 'HH24MI')) TM_YOTEI,");
                sb.AppendLine("  T101.DD_SGYOED,");
                sb.AppendLine("  T101.TM_SGYOED,");
                sb.AppendLine("  T101.KJ_MEKA,");
                sb.AppendLine("  T101.MJ_DAISYAME,");
                sb.AppendLine("  T101.DD_HKYOTEI,");
                sb.AppendLine("  T101.TM_HKYOTEI,");
                sb.AppendLine("  T101.DT_SYUKOYT");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL225T T225");
                sb.AppendLine("    INNER JOIN TVWL101T T101");
                sb.AppendLine("      ON T225.CD_RTT = T101.CD_RTT");
                sb.AppendLine("      AND (T101.KB_DELETE = :KB_DELETE OR T101.KB_DELETE IS NULL) ");
                sb.AppendLine("    INNER JOIN ");
                sb.AppendLine("      TVWL221M  ");
                sb.AppendLine("      ON T101.CD_MOKUTEKI = TVWL221M.CD_MOKUTEKI ");
                sb.AppendLine("      AND T101.CD_KAISYA = TVWL221M.CD_KAISYA ");
                sb.AppendLine("      AND T101.CD_TENPO = TVWL221M.CD_TENPO ");
                sb.AppendLine("WHERE");
                sb.AppendLine("  T225.CD_RTT = :CD_RTT");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  TVWL221M.KB_MOKUTEKI, ");
                sb.AppendLine("  TVWL221M.CD_MOKUTEKI ");

                // パラメータ構築
                command.Add(":CD_RTT", rttCd);
                command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.UnDelete);

                command.CommandText = sb.ToString();

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店者メモ取得
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>お好み情報（来店者メモ）</returns>
        public string GetMjRtMemo(decimal cstmrCd)
        {
            DataTable dt = new DataTable();

            string result = string.Empty;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("SELECT");
                sb.AppendLine("  MJ_RTMEMO");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL010T");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_CSTMR = :CD_CSTMR");

                // パラメータ構築
                command.Add(":CD_CSTMR", cstmrCd);

                command.CommandText = sb.ToString();

                // 実行
                this.Fill(dt, command);
            }
            if (dt.Rows.Count > 0)
            {
                result = dt.Rows[0][0].ToString();
            }

            return result;
        }

        /// <summary>
        /// 来店者メモ更新
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="mjRtmemo">来店者メモ</param>
        public int UpdateMjRtMemo(decimal cstmrCd, string mjRtmemo)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL010T T1 ");
                    sql.AppendLine("    SET MJ_RTMEMO = :MJ_RTMEMO ");
                    sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE T1.CD_CSTMR = :CD_CSTMR ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":MJ_RTMEMO", mjRtmemo ?? string.Empty);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_CSTMR", cstmrCd);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL010T Update Error", ex);
            }

            return ret;

        }

        /// <summary>
        /// 顧客IDを取得する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kaotutiCd">顔通知ID</param>
        /// <returns>顧客ID</returns>
        public decimal GetCstmrCd(decimal rttCd, decimal kaotutiCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_CSTMR");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL227T");
                sb.AppendLine("WHERE");
                sb.AppendLine("      CD_RTT = :CD_RTT");
                sb.AppendLine("  AND CD_KAOTUTI = :CD_KAOTUTI");

                // パラメータ構築
                command.Add(":CD_RTT", rttCd);
                command.Add(":CD_KAOTUTI", kaotutiCd);

                command.CommandText = sb.ToString();

                // 実行
                this.Fill(dt, command);
            }

            return (decimal)dt.Rows[0][0];
        }

        #endregion
    }
}
