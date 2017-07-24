using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L1DbAccess.DTO;
using Lexus.Omotenashi.L1DbAccess.Interface;

namespace Lexus.Omotenashi.L1DbAccess
{
    /// <summary>
    /// SC9L10108 来店グラフ画面のリポジトリクラス
    /// </summary>
    class SC9L10108Repository : BaseRepository, ISC9L10108Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L10108Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// グラフ用来店予定情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="dtStart">取得開始日時</param>
        /// <param name="dtEnd">取得終了日時</param>
        /// <returns>来店実績情報</returns>
        public DataTable GetPlanDataForGraph(string cdKaisya, string cdTenpo, DateTime dtStart, DateTime dtEnd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT *");
                sql.AppendLine("  FROM (");
                sql.AppendLine("    SELECT T1.CD_KAISYA ");
                sql.AppendLine("         , T1.CD_TENPO ");
                sql.AppendLine("         , T1.CD_VCL ");
                sql.AppendLine("         , T1.CD_CSTMR ");
                sql.AppendLine("         , T1.DT_YOYAKU ");
                sql.AppendLine("         , T1.TM_YOTEI ");
                sql.AppendLine("         , MAX(CASE WHEN T2.KB_MOKUTEKI = :KB_MOKUTEKI_1 THEN 1 ELSE 0 END) AS NO_CNTSVC ");
                sql.AppendLine("         , MAX(CASE WHEN T2.KB_MOKUTEKI = :KB_MOKUTEKI_2 THEN 1 ELSE 0 END) AS NO_CNTCW ");
                sql.AppendLine("         , MAX(CASE WHEN T2.KB_MOKUTEKI = :KB_MOKUTEKI_3 THEN 1 ELSE 0 END) AS NO_CNTNEW ");
                sql.AppendLine("         , SUM(CASE WHEN T2.KB_MOKUTEKI = :KB_MOKUTEKI_4 THEN 1 ELSE 0 END) AS NO_CNTOTH ");
                sql.AppendLine("      FROM TVWL101T T1 ");
                sql.AppendLine("      LEFT JOIN TVWL221M T2 ");
                sql.AppendLine("        ON T1.CD_KAISYA = T2.CD_KAISYA ");
                sql.AppendLine("       AND T1.CD_TENPO = T2.CD_TENPO ");
                sql.AppendLine("       AND T1.CD_MOKUTEKI = T2.CD_MOKUTEKI ");
                sql.AppendLine("     WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("       AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("       AND T1.DT_YOYAKU = :DT_YOYAKU ");
                sql.AppendLine("       AND T1.MJ_MOKUP IS NOT NULL ");
                sql.AppendLine("       AND (T1.CD_NYUSYUKKO IS NULL OR T1.CD_NYUSYUKKO IN ('1','2','10','12','14','23','24')) ");
                sql.AppendLine("       AND (T1.KB_DELETE IS NULL OR T1.KB_DELETE = :KB_DELETE) ");
                sql.AppendLine("       AND T1.CD_STATUS  IN (:CD_STATUS_01) ");
                sql.AppendLine("     GROUP BY ");
                sql.AppendLine("           T1.CD_KAISYA ");
                sql.AppendLine("         , T1.CD_TENPO ");
                sql.AppendLine("         , T1.CD_VCL ");
                sql.AppendLine("         , T1.CD_CSTMR ");
                sql.AppendLine("         , T1.DT_YOYAKU ");
                sql.AppendLine("         , T1.TM_YOTEI");
                sql.AppendLine("     UNION ALL");
                sql.AppendLine("    SELECT T1.CD_KAISYA ");
                sql.AppendLine("         , T1.CD_TENPO ");
                sql.AppendLine("         , T1.CD_VCL ");
                sql.AppendLine("         , T1.CD_CSTMR ");
                sql.AppendLine("         , T1.DT_YOYAKU ");
                sql.AppendLine("         , T1.TM_YOTEI ");
                sql.AppendLine("         , MAX(CASE WHEN T2.KB_MOKUTEKI = :KB_MOKUTEKI_1 THEN 1 ELSE 0 END) AS NO_CNTSVC ");
                sql.AppendLine("         , MAX(CASE WHEN T2.KB_MOKUTEKI = :KB_MOKUTEKI_2 THEN 1 ELSE 0 END) AS NO_CNTCW ");
                sql.AppendLine("         , MAX(CASE WHEN T2.KB_MOKUTEKI = :KB_MOKUTEKI_3 THEN 1 ELSE 0 END) AS NO_CNTNEW ");
                sql.AppendLine("         , SUM(CASE WHEN T2.KB_MOKUTEKI = :KB_MOKUTEKI_4 THEN 1 ELSE 0 END) AS NO_CNTOTH  ");
                sql.AppendLine("      FROM TVWL101T T1");
                sql.AppendLine("      LEFT JOIN TVWL221M T2");
                sql.AppendLine("        ON T1.CD_KAISYA = T2.CD_KAISYA ");
                sql.AppendLine("       AND T1.CD_TENPO = T2.CD_TENPO ");
                sql.AppendLine("       AND T1.CD_MOKUTEKI = T2.CD_MOKUTEKI ");
                sql.AppendLine("     WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("       AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("       AND T1.DT_YOYAKU = :DT_YOYAKU ");
                sql.AppendLine("       AND T1.MJ_MOKUP IS NOT NULL ");
                sql.AppendLine("       AND (T1.CD_NYUSYUKKO IS NULL OR T1.CD_NYUSYUKKO IN ('1','2','10','12','14','23','24')) ");
                sql.AppendLine("       AND (T1.KB_DELETE IS NULL OR T1.KB_DELETE = :KB_DELETE) ");
                sql.AppendLine("       AND T1.CD_STATUS IN (:CD_STATUS_02, :CD_STATUS_03) ");
                sql.AppendLine("     GROUP BY ");
                sql.AppendLine("           T1.CD_KAISYA ");
                sql.AppendLine("         , T1.CD_TENPO ");
                sql.AppendLine("         , T1.CD_VCL ");
                sql.AppendLine("         , T1.CD_CSTMR ");
                sql.AppendLine("         , T1.DT_YOYAKU ");
                sql.AppendLine("         , T1.TM_YOTEI ");
                sql.AppendLine("    HAVING ");
                sql.AppendLine("           0 < SUM(CASE WHEN T1.KB_LYOYAKU = :KB_LYOYAKU THEN 0 ELSE 1 END) ");
                sql.AppendLine("  ) T3");
                sql.AppendLine(" WHERE T3.TM_YOTEI <= :TM_YOTEI ");
                sql.AppendLine(" ORDER BY ");
                sql.AppendLine("       T3.DT_YOYAKU ");
                sql.AppendLine("     , T3.TM_YOTEI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));
                command.Add(":KB_MOKUTEKI_1", L2Constant.TVWL221MConst.KB_MOKUTEKI.Service);
                command.Add(":KB_MOKUTEKI_2", L2Constant.TVWL221MConst.KB_MOKUTEKI.CarWash);
                command.Add(":KB_MOKUTEKI_3", L2Constant.TVWL221MConst.KB_MOKUTEKI.Negotiation);
                command.Add(":KB_MOKUTEKI_4", L2Constant.TVWL221MConst.KB_MOKUTEKI.Other);
                command.Add(":CD_STATUS_01", L1Constant.TVWL101TConst.CD_STATUS.NonVisit);
                command.Add(":CD_STATUS_02", L1Constant.TVWL101TConst.CD_STATUS.ComingStore);
                command.Add(":CD_STATUS_03", L1Constant.TVWL101TConst.CD_STATUS.Leaving);
                command.Add(":KB_LYOYAKU", L1Constant.TVWL101TConst.KB_LYOYAKU.OmotenashiResult);
                command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.UnDelete);
                command.Add(":DT_YOYAKU", dtStart.ToString("yyyyMMdd"));
                command.Add(":TM_YOTEI", dtEnd.ToString("HHmm"));
                
                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// グラフ用来店実績情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="dtStart">取得開始日時</param>
        /// <param name="dtEnd">取得終了日時</param>
        /// <returns>アンドン情報</returns>
        public DataTable GetActualDataForGraph(string cdKaisya, string cdTenpo, DateTime dtStart, DateTime dtEnd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT T1.CD_RTT");
                sql.AppendLine("     , T1.DT_UKETSIKE");
                sql.AppendLine("     , MAX(CASE WHEN T3.KB_MOKUTEKI = :KB_MOKUTEKI_1 THEN 1 ELSE 0 END) AS NO_CNTSVC ");
                sql.AppendLine("     , MAX(CASE WHEN T3.KB_MOKUTEKI = :KB_MOKUTEKI_2 THEN 1 ELSE 0 END) AS NO_CNTCW ");
                sql.AppendLine("     , MAX(CASE WHEN T3.KB_MOKUTEKI = :KB_MOKUTEKI_3 THEN 1 ELSE 0 END) AS NO_CNTNEW ");
                sql.AppendLine("     , SUM(CASE WHEN T3.KB_MOKUTEKI = :KB_MOKUTEKI_4 THEN 1 WHEN T2.CD_YOYAKU IS NULL AND T1.CD_UMOKUTEKI = '98' THEN 1 ELSE 0 END) AS NO_CNTOTH ");
                sql.AppendLine("  FROM TVWL225T T1 ");
                sql.AppendLine("  LEFT JOIN TVWL101T T2 ");
                sql.AppendLine("    ON T2.CD_RTT = T1.CD_RTT ");
                sql.AppendLine("   AND (T2.KB_DELETE IS NULL OR T2.KB_DELETE = :KB_DELETE) ");
                sql.AppendLine("  LEFT JOIN TVWL221M T3 ");
                sql.AppendLine("    ON T2.CD_KAISYA = T3.CD_KAISYA ");
                sql.AppendLine("   AND T2.CD_TENPO = T3.CD_TENPO ");
                sql.AppendLine("   AND T2.CD_MOKUTEKI = T3.CD_MOKUTEKI ");
                sql.AppendLine(" WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("   AND T1.KB_RTT = :KB_RTT ");
                sql.AppendLine("   AND T1.DT_UKETSIKE BETWEEN :DT_UKETSIKE_ST AND :DT_UKETSIKE_ED ");
                sql.AppendLine("   AND T1.DT_UKETSIKE IS NOT NULL ");
                sql.AppendLine("   AND T1.CD_UKEST IN (:CD_UKEST_30, :CD_UKEST_60) ");
                sql.AppendLine(" GROUP BY ");
                sql.AppendLine("       T1.CD_RTT ");
                sql.AppendLine("     , T1.DT_UKETSIKE");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));
                command.Add(":KB_RTT", L2Constant.TVWL225TConst.KB_RTT.NotificationTarget);
                command.Add(":DT_UKETSIKE_ST", dtStart);
                command.Add(":DT_UKETSIKE_ED", dtEnd);
                command.Add(":CD_UKEST_30", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);
                command.Add(":CD_UKEST_60", L2Constant.TVWL225TConst.CD_UKEST.Leaving);
                command.Add(":KB_MOKUTEKI_1", L2Constant.TVWL221MConst.KB_MOKUTEKI.Service);
                command.Add(":KB_MOKUTEKI_2", L2Constant.TVWL221MConst.KB_MOKUTEKI.CarWash);
                command.Add(":KB_MOKUTEKI_3", L2Constant.TVWL221MConst.KB_MOKUTEKI.Negotiation);
                command.Add(":KB_MOKUTEKI_4", L2Constant.TVWL221MConst.KB_MOKUTEKI.Other);
                command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.UnDelete);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        #endregion

        #region 非公開関数

        #endregion
    }
}
