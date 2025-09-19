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
                sql.AppendLine("        ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("       AND T1.CD_KAISYA = T2.CD_KAISYA ");
                sql.AppendLine("       AND T1.CD_TENPO = T2.CD_TENPO ");
                sql.AppendLine("       AND T1.CD_MOKUTEKI = T2.CD_MOKUTEKI ");
                sql.AppendLine("     WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("       AND T1.CD_KAISYA = :CD_KAISYA ");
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
                sql.AppendLine("        ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("       AND T1.CD_KAISYA = T2.CD_KAISYA ");
                sql.AppendLine("       AND T1.CD_TENPO = T2.CD_TENPO ");
                sql.AppendLine("       AND T1.CD_MOKUTEKI = T2.CD_MOKUTEKI ");
                sql.AppendLine("     WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("       AND T1.CD_KAISYA = :CD_KAISYA ");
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
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                sql.AppendLine("     , T1.DT_KENTI");
                sql.AppendLine("     , MAX(CASE WHEN T3.KB_MOKUTEKI = :KB_MOKUTEKI_1 THEN 1 ELSE 0 END) AS NO_CNTSVC ");
                sql.AppendLine("     , MAX(CASE WHEN T3.KB_MOKUTEKI = :KB_MOKUTEKI_2 THEN 1 ELSE 0 END) AS NO_CNTCW ");
                sql.AppendLine("     , MAX(CASE WHEN T3.KB_MOKUTEKI = :KB_MOKUTEKI_3 THEN 1 ELSE 0 END) AS NO_CNTNEW ");
                sql.AppendLine("     , SUM(CASE WHEN T3.KB_MOKUTEKI = :KB_MOKUTEKI_4 THEN 1 WHEN T2.CD_YOYAKU IS NULL AND T1.CD_UMOKUTEKI = '98' THEN 1 ELSE 0 END) AS NO_CNTOTH ");
                sql.AppendLine("  FROM TVWL225T T1 ");
                sql.AppendLine("  LEFT JOIN TVWL101T T2 ");
                sql.AppendLine("    ON T2.CD_HANBAITEN = T1.CD_HANBAITEN ");
                sql.AppendLine("   AND T2.CD_RTT = T1.CD_RTT ");
                sql.AppendLine("   AND (T2.KB_DELETE IS NULL OR T2.KB_DELETE = :KB_DELETE) ");
                sql.AppendLine("  LEFT JOIN TVWL221M T3 ");
                sql.AppendLine("    ON T2.CD_HANBAITEN = T3.CD_HANBAITEN ");
                sql.AppendLine("   AND T2.CD_KAISYA = T3.CD_KAISYA ");
                sql.AppendLine("   AND T2.CD_TENPO = T3.CD_TENPO ");
                sql.AppendLine("   AND T2.CD_MOKUTEKI = T3.CD_MOKUTEKI ");
                sql.AppendLine(" WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("   AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("   AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("   AND T1.KB_RTT = :KB_RTT ");
                sql.AppendLine("   AND T1.DT_KENTI BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED ");
                sql.AppendLine("   AND T1.DT_UKETSIKE IS NOT NULL ");
                sql.AppendLine("   AND T1.CD_UKEST IN (:CD_UKEST_30, :CD_UKEST_60) ");
                sql.AppendLine(" GROUP BY ");
                sql.AppendLine("       T1.CD_RTT ");
                sql.AppendLine("     , T1.DT_KENTI");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));
                command.Add(":KB_RTT", L2Constant.TVWL225TConst.KB_RTT.NotificationTarget);
                command.Add(":DT_KENTI_ST", dtStart);
                command.Add(":DT_KENTI_ED", dtEnd);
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

        /// <summary>
        /// 来店実績CSV情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="dtStart">取得開始日付</param>
        /// <param name="dtEnd">取得終了日付</param>
        /// <returns>来店実績CSV情報</returns>
        public DataTable GetActualCsvData(string cdKaisya, string cdTenpo, DateTime dtStart, DateTime dtEnd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT ");
                sql.AppendLine("	T225.DT_KENTI ");   // 来店時間
                sql.AppendLine("  , T225.DT_TAITEN ");  // 退店時間
                sql.AppendLine("  , T225.KJ_OKYAKUM "); // 名義人
                sql.AppendLine("  , TRIM(T225.KN_OKYAKUSE || ' ' || T225.KN_OKYAKUME) KN_MEIGI ");         // 名義人カナ姓名
                sql.AppendLine("  , DECODE(T225.KJ_SIYOM, T225.KJ_OKYAKUM, '', T225.KJ_SIYOM) KJ_SIYOM "); // 使用者(名義人と同じならば出さない)
                sql.AppendLine("  , DECODE(T225.KJ_SIYOM, T225.KJ_OKYAKUM, '', TRIM(T225.KN_SIYOSEI || ' ' || T225.KN_SIYOMEI)) KN_SIYO "); // 使用者カナ姓名(名義人と同じならば出さない)
                sql.AppendLine("  , NVL(T227.CNT_CSTMR, 0) AS CNT_CSTMR "); // 来店者数
                sql.AppendLine("  , CASE WHEN T101.CD_MOKUTEKI_ALL LIKE :CD_MOKUTEKI_LIKE  THEN 1 ELSE 0 END AS CNT_NEGOTIATION "); // 新車来店組数(来店目的が「商談」の場合に、「１」(固定)を表示)
                sql.AppendLine("  , NVL2(( "); // 新規来店組数(当月で初めての商談のお客様の場合に「１」(固定))
                sql.AppendLine("		SELECT ");
                sql.AppendLine("			MAX(T1.CD_RTT) ");
                sql.AppendLine("		FROM  ");
                sql.AppendLine("		  TVWL225T T1 ");
                sql.AppendLine("			INNER JOIN TVWL101T T2 ");
                sql.AppendLine("				ON T1.CD_HANBAITEN = T2.CD_HANBAITEN AND T1.CD_KAISYA = T2.CD_KAISYA AND T1.CD_TENPO = T2.CD_TENPO AND T1.CD_RTT = T2.CD_RTT AND T2.CD_MOKUTEKI = :CD_MOKUTEKI ");
                sql.AppendLine("		WHERE ");
                sql.AppendLine("			T1.CD_HANBAITEN = T225.CD_HANBAITEN ");
                sql.AppendLine("		AND T1.CD_KAISYA = T225.CD_KAISYA ");
                sql.AppendLine("		AND T1.CD_TENPO = T225.CD_TENPO ");
                sql.AppendLine("		AND T1.DT_KENTI >= :DT_KENTI_OLD_ST AND T1.DT_KENTI < T225.DT_KENTI ");
                sql.AppendLine("		AND T1.KJ_RIKUSIM = T225.KJ_RIKUSIM ");
                sql.AppendLine("		AND T1.KB_NOSYASYU = T225.KB_NOSYASYU ");
                sql.AppendLine("		AND T1.CD_NOGYOTAI = T225.CD_NOGYOTAI ");
                sql.AppendLine("		AND T1.NO_NOSEIRI = T225.NO_NOSEIRI ");
                sql.AppendLine("		AND T2.CD_STATUS IN (:CD_STATUS_COMINGSTORE, :CD_STATUS_LEAVING) "); // 来店済み・退店
                sql.AppendLine("		AND T2.KB_DELETE <> :KB_DELETE ");
                sql.AppendLine("		GROUP BY ");
                sql.AppendLine("			T1.CD_HANBAITEN ");
                sql.AppendLine("		  , T1.CD_KAISYA ");
                sql.AppendLine("		  , T1.CD_TENPO ");
                sql.AppendLine("		  , T1.KJ_RIKUSIM ");
                sql.AppendLine("		  , T1.KB_NOSYASYU ");
                sql.AppendLine("		  , T1.CD_NOGYOTAI ");
                sql.AppendLine("		  , T1.NO_NOSEIRI ");
                sql.AppendLine("	), 0, 1) CNT_FIRST_COMSTORE ");
                sql.AppendLine("  , T225.MJ_SYASYU ");      // 車種
                sql.AppendLine("  , T225.KJ_RIKUSIM ");     // 陸支
                sql.AppendLine("  , T225.KB_NOSYASYU ");    // 車種
                sql.AppendLine("  , T225.CD_NOGYOTAI ");    // 業態
                sql.AppendLine("  , T225.NO_NOSEIRI ");     // NO
                sql.AppendLine("  , T225.MJ_KONYUTENPO ");  // 購入店鋪
                sql.AppendLine("  , M201_2.KJ_TENTANMS ");  // 担当スタッフ店鋪
                sql.AppendLine("  , M018.CD_IKANMHAN ");    // 移管元販売店コード
                sql.AppendLine("  , M018.CD_IKANSHAN ");    // 移管先販売店コード
                sql.AppendLine("  , M018.CD_IKANSTEN ");    // 移管先店鋪コード
                sql.AppendLine("  , NVL(M017.KB_SINCYU, G05.KB_SINCYU) KB_SINCYU "); // 新中区分
                sql.AppendLine("  , NVL2(M086.CD_KAISYA, '1', '0') AS KB_CPO ");     // CPO区分(紐づくデータがあれば'1')
                sql.AppendLine("  , T101.MJ_MOKUP ");       // 来店目的
                sql.AppendLine("  , V224.SYAINSEIYAKU KJ_TANSCMEI ");  // 担当ＳＣ
                sql.AppendLine("  , T101.KJ_MEKA ");        // 担当ＴＳ
                sql.AppendLine("  , ( "); // ご用命選択
                sql.AppendLine("		SELECT ',' || LISTAGG( TRIM(T.CD_GOYOMEI), ',') WITHIN GROUP( ORDER BY T.CD_GOYOMEI ) || ',' ");
                sql.AppendLine("		FROM TVWL021T T ");
                sql.AppendLine("		WHERE T.CD_HANBAITEN = T225.CD_HANBAITEN ");
                sql.AppendLine("		AND T.CD_KAISYA = T225.CD_KAISYA ");
                sql.AppendLine("		AND T.CD_TENPO = T225.CD_TENPO ");
                sql.AppendLine("		AND T.CD_VCL = T225.CD_VCL ");
                sql.AppendLine("		AND T.CD_CSTMR = T225.CD_CSTMR ");
                sql.AppendLine("		AND T.CD_RTUKE = T225.CD_RTT ");
                sql.AppendLine("		AND T.CD_GOYOMEI IS NOT NULL AND T.CD_GOYOMEI <> '0  ' ");
                sql.AppendLine("	) GOYOMEI_SELECT ");
                sql.AppendLine("  , ( "); // ご用命フリー
                sql.AppendLine("		SELECT LISTAGG( REPLACE(T.MJ_VALUE,',','&#44;'), ',') WITHIN GROUP( ORDER BY T.CD_GYMELIST ) ");
                sql.AppendLine("		FROM TVWL021T T ");
                sql.AppendLine("		WHERE T.CD_HANBAITEN = T225.CD_HANBAITEN ");
                sql.AppendLine("		AND T.CD_KAISYA = T225.CD_KAISYA ");
                sql.AppendLine("		AND T.CD_TENPO = T225.CD_TENPO ");
                sql.AppendLine("		AND T.CD_VCL = T225.CD_VCL ");
                sql.AppendLine("		AND T.CD_CSTMR = T225.CD_CSTMR ");
                sql.AppendLine("		AND T.CD_RTUKE = T225.CD_RTT ");
                sql.AppendLine("		AND (T.CD_GOYOMEI IS NULL OR T.CD_GOYOMEI = '0  ') ");
                sql.AppendLine("	) GOYOMEI_FREE ");
                sql.AppendLine("  , ( "); // メモ選択
                sql.AppendLine("		SELECT ',' || LISTAGG( TRIM(T.CD_MOUSI), ',') WITHIN GROUP( ORDER BY T.CD_MOUSI ) || ',' ");
                sql.AppendLine("		FROM TVWL022T T ");
                sql.AppendLine("        WHERE T.CD_HANBAITEN=T225.CD_HANBAITEN");
                sql.AppendLine("		AND T.CD_KAISYA=T225.CD_KAISYA");
                sql.AppendLine("		AND T.CD_TENPO=T225.CD_TENPO ");
                sql.AppendLine("		AND T.CD_RTT = T225.CD_RTT ");
                sql.AppendLine("		AND T.CD_STATUS IN (:CD_STATUS_EFFECTIVENESS, :CD_STATUS_COMPLETE) ");
                sql.AppendLine("		AND T.CD_MOUSI IS NOT NULL ");
                sql.AppendLine("	) MEMO_SELECT ");
                sql.AppendLine("  , ( "); // メモフリー
                sql.AppendLine("		SELECT LISTAGG( REPLACE(T.MJ_VALUE,',','&#44;'), ',') WITHIN GROUP( ORDER BY T.CD_MSOKLIST ) ");
                sql.AppendLine("		FROM TVWL022T T ");
                sql.AppendLine("		WHERE T.CD_HANBAITEN=T225.CD_HANBAITEN");
                sql.AppendLine("		AND T.CD_KAISYA=T225.CD_KAISYA");
                sql.AppendLine("		AND T.CD_TENPO=T225.CD_TENPO ");
                sql.AppendLine("		AND T.CD_RTT = T225.CD_RTT ");
                sql.AppendLine("		AND T.CD_STATUS IN (:CD_STATUS_EFFECTIVENESS, :CD_STATUS_COMPLETE) ");
                sql.AppendLine("		AND T.CD_MOUSI IS NULL ");
                sql.AppendLine("	) MEMO_FREE ");
                sql.AppendLine("  , ( "); // 留意選択
                sql.AppendLine("		SELECT ',' || LISTAGG( TRIM(T.CD_RYUUI), ',') WITHIN GROUP( ORDER BY T.CD_RYUUI ) || ',' ");
                sql.AppendLine("		FROM TVWL012T T ");
                sql.AppendLine("        WHERE T.CD_HANBAITEN = T225.CD_HANBAITEN ");
                sql.AppendLine("		AND T.CD_KAISYA = T225.CD_KAISYA ");
                sql.AppendLine("		AND T.CD_TENPO = T225.CD_TENPO ");
                sql.AppendLine("		AND T.CD_VCL = T225.CD_VCL ");
                sql.AppendLine("		AND T.CD_CSTMR = T225.CD_CSTMR ");
                sql.AppendLine("		AND T.CD_RYUUI IS NOT NULL ");
                sql.AppendLine("	) RYUI_SELECT ");
                sql.AppendLine("  , ( "); // 留意フリー
                sql.AppendLine("		SELECT LISTAGG( REPLACE(T.MJ_RYUUI,',','&#44;'), ',') WITHIN GROUP( ORDER BY T.CD_RYUI ) ");
                sql.AppendLine("		FROM TVWL012T T ");
                sql.AppendLine("		WHERE T.CD_HANBAITEN = T225.CD_HANBAITEN ");
                sql.AppendLine("		AND T.CD_KAISYA = T225.CD_KAISYA ");
                sql.AppendLine("		AND T.CD_TENPO = T225.CD_TENPO ");
                sql.AppendLine("		AND T.CD_VCL = T225.CD_VCL ");
                sql.AppendLine("		AND T.CD_CSTMR = T225.CD_CSTMR ");
                sql.AppendLine("		AND T.CD_RYUUI IS NULL ");
                sql.AppendLine("	) RYUI_FREE ");
                sql.AppendLine("  , T303.MJ_DRINKACT ");   // 呈茶(時間)
                sql.AppendLine("  , T225.KJ_KYAYOBI1 ");   // 特記事項１
                sql.AppendLine("  , T225.KJ_KYAYOBI2 ");   // 特記事項２
                sql.AppendLine("  , T101.MJ_DAISYAME ");   // 代車 ");
                sql.AppendLine("  , T101.KJ_DRIKUSIM ");   // 代車陸支
                sql.AppendLine("  , T101.KB_DNOSYASYU ");  // 代車車種
                sql.AppendLine("  , T101.CD_DNOGYOTAID "); // 代車業態
                sql.AppendLine("  , T101.NO_DNOSEIRI ");   // 代車NO
                sql.AppendLine("  , T011.CD_NORIKUSI ");   // 陸支コード
                sql.AppendLine("  , T010.CD_DCSTMR ");     // お客様コード
                sql.AppendLine("  , T225.CD_YOYAKU ");     // 予約ID
                sql.AppendLine("  , M001.DD_SEINEN ");     // 誕生日
                sql.AppendLine("  , ( ");
                sql.AppendLine("        SELECT MJ_ZYUYOMEM");
                sql.AppendLine("        FROM TBTEC00G T2");
                sql.AppendLine("        WHERE T2.CD_HANBAITEN = T225.CD_HANBAITEN");
                sql.AppendLine("        AND T2.CD_KAISYA = T225.CD_KAISYA");
                sql.AppendLine("        AND T2.CD_OKYAKU = T101.CD_OKYAKU");
                sql.AppendLine("        ORDER BY DT_KOSIN DESC");
                sql.AppendLine("        FETCH FIRST 1 ROWS ONLY");
                sql.AppendLine("    ) AS MJ_ZYUYOMEM                                 --重要メモ");
                sql.AppendLine("  , T225.CD_UKEST ");      // 受付ステータス
                sql.AppendLine("  , T225.KB_SYASYU ");     // 車種区分
                sql.AppendLine("  , T225.DT_SHODO ");      // 初度登録日
                sql.AppendLine("  , T225.DT_WEL ");        // お出迎え応答日時
                sql.AppendLine("  , T225.CD_WELST ");      // お出迎えスタッフコード
                sql.AppendLine("  , T225.MJ_WELST ");      // お出迎えスタッフ名称
                sql.AppendLine("  , T225.DD_SGYOED ");     // 作業終了年月日
                sql.AppendLine("  , T225.TM_SGYOED ");     // 作業終了時間
                sql.AppendLine("  , T225.DT_ZRAITEN ");    // 前回来店日時
                sql.AppendLine("  , T225.DT_GMODORI ");    // 外出戻り日時
                sql.AppendLine("  , T225.DD_MIRAIYOTEI "); // 未来来店予定日
                sql.AppendLine("  , T225.TM_MIRAIYOTEI "); // 未来来店予定時間
                sql.AppendLine("  , T225.MJ_MIRAIYOTEI "); // 未来来店予定目的
                sql.AppendLine("  , T010.KB_SEX ");        // 性別
                sql.AppendLine("  , T010.KB_LTC ");        // LTCフラグ
                sql.AppendLine("  , T011.KB_SYRYSKBT ");   // 車両識別区分
                sql.AppendLine("FROM ");
                sql.AppendLine("  TVWL225T T225 ");
                sql.AppendLine("	LEFT OUTER JOIN ( "); // 来店者数
                sql.AppendLine("		SELECT ");
                sql.AppendLine("			T.CD_RTT ");
                sql.AppendLine("			, COUNT(T.CD_CSTMR) AS CNT_CSTMR ");
                sql.AppendLine("		FROM ");
                sql.AppendLine("			TVWL227T T ");
                sql.AppendLine("		WHERE ");
                sql.AppendLine("			T.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("		GROUP BY ");
                sql.AppendLine("			T.CD_RTT ");
                sql.AppendLine("	) T227 ON T225.CD_RTT = T227.CD_RTT ");
                sql.AppendLine("	LEFT OUTER JOIN ( ");  // 目的名称、目的コード、担当ＴＳ、代車
                sql.AppendLine("		SELECT ");
                sql.AppendLine("			  T101.CD_RTT ");
                sql.AppendLine("			, LISTAGG(T101.MJ_MOKUP,'/') WITHIN GROUP( ORDER BY M.KB_MOKUTEKI , TO_NUMBER(T101.CD_MOKUTEKI),T101.CD_YOYAKU ) MJ_MOKUP ");
                sql.AppendLine("			, LISTAGG(T101.CD_MOKUTEKI,',') WITHIN GROUP( ORDER BY M.KB_MOKUTEKI, TO_NUMBER(T101.CD_MOKUTEKI) ,T101.CD_YOYAKU)	CD_MOKUTEKI_ALL ");
                sql.AppendLine("			, MIN(T101.KJ_MEKA) KEEP (DENSE_RANK FIRST ORDER BY CASE WHEN T101.KJ_MEKA IS NULL THEN 1 ELSE 0 END , T101.CD_YOYAKU) KJ_MEKA ");
                sql.AppendLine("			, MIN(T101.KJ_DRIKUSIM) KEEP (DENSE_RANK FIRST ORDER BY CASE WHEN T101.CD_DNORIKUSI IS NULL THEN 1 ELSE 0 END , T101.CD_YOYAKU) KJ_DRIKUSIM ");
                sql.AppendLine("			, MIN(T101.KB_DNOSYASYU) KEEP (DENSE_RANK FIRST ORDER BY CASE WHEN T101.CD_DNORIKUSI IS NULL THEN 1 ELSE 0 END , T101.CD_YOYAKU) KB_DNOSYASYU ");
                sql.AppendLine("			, MIN(T101.CD_DNOGYOTAID) KEEP (DENSE_RANK FIRST ORDER BY CASE WHEN T101.CD_DNORIKUSI IS NULL THEN 1 ELSE 0 END , T101.CD_YOYAKU) CD_DNOGYOTAID ");
                sql.AppendLine("			, MIN(T101.NO_DNOSEIRI) KEEP (DENSE_RANK FIRST ORDER BY CASE WHEN T101.CD_DNORIKUSI IS NULL THEN 1 ELSE 0 END , T101.CD_YOYAKU) NO_DNOSEIRI ");
                sql.AppendLine("			, MIN(T101.MJ_DAISYAME) KEEP (DENSE_RANK FIRST ORDER BY CASE WHEN T101.CD_DNORIKUSI IS NULL THEN 1 ELSE 0 END , T101.CD_YOYAKU) MJ_DAISYAME ");
                sql.AppendLine("		    , MIN(T101.CD_OKYAKU) CD_OKYAKU ");
                sql.AppendLine("		FROM ");
                sql.AppendLine("			TVWL101T T101 ");
                sql.AppendLine("				LEFT JOIN TVWL221M M ");
                sql.AppendLine("				ON  T101.CD_HANBAITEN = M.CD_HANBAITEN AND T101.CD_KAISYA = M.CD_KAISYA AND T101.CD_TENPO = M.CD_TENPO AND T101.CD_MOKUTEKI = M.CD_MOKUTEKI ");
                sql.AppendLine("		WHERE ");
                sql.AppendLine("			T101.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("			AND T101.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("			AND T101.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("			AND T101.CD_STATUS IN (:CD_STATUS_COMINGSTORE, :CD_STATUS_LEAVING) "); // 来店済み・退店
                sql.AppendLine("			AND T101.KB_DELETE <> :KB_DELETE ");   // 非削除
                sql.AppendLine("		GROUP BY  ");
                sql.AppendLine("			  T101.CD_RTT ");
                sql.AppendLine("	) T101 ON T225.CD_RTT = T101.CD_RTT ");
                sql.AppendLine("	INNER JOIN TVWL010T T010 ");
                sql.AppendLine("		ON T225.CD_HANBAITEN = T010.CD_HANBAITEN AND T225.CD_KAISYA = T010.CD_KAISYA AND T225.CD_CSTMR = T010.CD_CSTMR ");
                sql.AppendLine("		LEFT OUTER JOIN ( "); // 担当SC
                sql.AppendLine("		SELECT ");
                sql.AppendLine("		T.CD_HANBAITEN ");
                sql.AppendLine("	  , T.CD_KAISYA ");
                sql.AppendLine("	  , T.CD_TENPO ");
                sql.AppendLine("	  , T.CD_SYAIN ");
                sql.AppendLine("	  , T.KJ_SYAINMEI ");
                sql.AppendLine("	  , M231.MJ_YAKUSYOKU");
                sql.AppendLine("	  , CASE M003.MJ_SETVALUE ");
                sql.AppendLine("	   WHEN '1' THEN  REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '') ");
                sql.AppendLine("	   WHEN '0' THEN REGEXP_REPLACE(T.KJ_SYAINMEI , '　','') ");
                sql.AppendLine("	   ELSE  REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '') ");
                sql.AppendLine("	   END SYAINSEIYAKU ");
                sql.AppendLine("	   FROM ");
                sql.AppendLine("	   ( ");
                sql.AppendLine("		SELECT ");
                sql.AppendLine("		S244.CD_HANBAITEN ");
                sql.AppendLine("	  , S244.CD_KAISYA ");
                sql.AppendLine("	  , S244.CD_SYOZOTEN AS CD_TENPO ");
                sql.AppendLine("	  , S244.CD_SYAIN ");
                sql.AppendLine("	  , S244.KJ_SYAINMEI ");
                sql.AppendLine("	  , '0' KB_SAKUSEISYS");
                sql.AppendLine("		 FROM ");
                sql.AppendLine("		TBV0214M S244 ");
                sql.AppendLine("		WHERE S244.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("		UNION ");
                sql.AppendLine("		SELECT ");
                sql.AppendLine("		M222.CD_HANBAITEN ");
                sql.AppendLine("	  , M222.CD_KAISYA ");
                sql.AppendLine("	  , M222.CD_TENPO ");
                sql.AppendLine("	  , M222.CD_SYAIN ");
                sql.AppendLine("	  , M222.KJ_SYAINMEI ");
                sql.AppendLine("	  , '1' KB_SAKUSEISYS ");
                sql.AppendLine("		FROM ");
                sql.AppendLine("		TVWL222M M222 ");
                sql.AppendLine("		WHERE M222.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("		  AND NOT EXISTS");
                sql.AppendLine("		  ( ");
                sql.AppendLine("		SELECT * ");
                sql.AppendLine("		FROM ");
                sql.AppendLine("		TBV0214M S244 ");
                sql.AppendLine("		WHERE ");
                sql.AppendLine("		S244.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("		AND S244.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("		AND S244.CD_SYAIN = M222.CD_SYAIN ");
                sql.AppendLine("		AND S244.CD_SYOZOTEN = :CD_TENPO -- 店舗違いは重複に含めない ");
                sql.AppendLine("		 ) ");
                sql.AppendLine("		) T ");
                sql.AppendLine("		LEFT JOIN ");
                sql.AppendLine("		TVWL223M M223 ");
                sql.AppendLine("		ON ");
                sql.AppendLine("		T.CD_HANBAITEN = M223.CD_HANBAITEN ");
                sql.AppendLine("		AND T.CD_KAISYA = M223.CD_KAISYA ");
                sql.AppendLine("		AND T.CD_TENPO = M223.CD_TENPO ");
                sql.AppendLine("		AND T.CD_SYAIN = M223.CD_SYAIN ");
                sql.AppendLine("		LEFT JOIN ");
                sql.AppendLine("		TVWL231M M231 ");
                sql.AppendLine("		ON ");
                sql.AppendLine("		M223.CD_HANBAITEN = M231.CD_HANBAITEN ");
                sql.AppendLine("		AND M223.CD_KAISYA = M231.CD_KAISYA ");
                sql.AppendLine("		AND M223.CD_TENPO  = M231.CD_TENPO ");
                sql.AppendLine("		AND M223.CD_YAKUSYOKU = M231.CD_YAKUSYOKU ");
                sql.AppendLine("		 LEFT JOIN ");
                sql.AppendLine("		TVWL003M M003 ");
                sql.AppendLine("		ON");
                sql.AppendLine("		M231.CD_HANBAITEN = M003.CD_HANBAITEN ");
                sql.AppendLine("		AND M231.CD_KAISYA = M003.CD_KAISYA ");
                sql.AppendLine("		AND M231.CD_TENPO  = M003.CD_TENPO ");
                sql.AppendLine("		AND M003.CD_SETTING='0049' ");
                sql.AppendLine("		)V224 ");
                sql.AppendLine("			ON T225.CD_HANBAITEN = V224.CD_HANBAITEN AND T225.CD_KAISYA = V224.CD_KAISYA AND T225.CD_TENPO = V224.CD_TENPO AND T010.CD_STAFF = V224.CD_SYAIN");
                sql.AppendLine("	INNER JOIN TVWL011T T011 ");
                sql.AppendLine("		ON T225.CD_HANBAITEN = T011.CD_HANBAITEN AND T225.CD_KAISYA = T011.CD_KAISYA AND T225.CD_VCL = T011.CD_VCL AND T225.CD_CSTMR = T011.CD_CSTMR ");
                sql.AppendLine("	LEFT OUTER JOIN TBAZ017M M017 "); // 新中区分(i)
                sql.AppendLine("		ON T225.CD_HANBAITEN = M017.CD_HANBAITEN AND T225.CD_KAISYA = M017.CD_KAISYA AND T010.CD_DCSTMR = M017.CD_OKYAKU AND T011.CD_NORIKUSI = M017.CD_NORIKUSI ");
                sql.AppendLine("		AND T011.KB_NOSYASYU = M017.KB_NOSYASYU AND T011.CD_NOGYOTAI = M017.CD_NOGYOTAI AND T011.NO_NOSEIRI = M017.NO_NOSEIRI ");
                sql.AppendLine("	LEFT OUTER JOIN TBTEC05G G05 "); // 新中区分(j)
                sql.AppendLine("		ON T225.CD_HANBAITEN = G05.CD_HANBAITEN AND T225.CD_KAISYA = G05.CD_KAISYA AND T010.CD_DCSTMR = G05.CD_OKYAKU AND T011.CD_NORIKUSI = G05.CD_NORIKUSI ");
                sql.AppendLine("		AND T011.KB_NOSYASYU = G05.KB_NOSYASYU AND T011.CD_NOGYOTAI = G05.CD_NOGYOTAI AND T011.NO_NOSEIRI = G05.NO_NOSEIRI ");
                sql.AppendLine("	LEFT OUTER JOIN TBV0201M M201_2 "); // 担当店舗
                sql.AppendLine("		ON T225.CD_HANBAITEN = M201_2.CD_HANBAITEN AND T225.CD_KAISYA = M201_2.CD_KAISYA AND T010.CD_STAFFTEN = M201_2.CD_TENPO ");
                sql.AppendLine("	LEFT OUTER JOIN TBAZ018M M018 ");  // 移管元販売店コード, 移管先販売店コード. 移管先店鋪コード
                sql.AppendLine("		ON T225.CD_HANBAITEN = M018.CD_HANBAITEN AND T225.CD_KAISYA = M018.CD_KAISYA AND T010.CD_DCSTMR = M018.CD_OKYAKU AND T011.CD_NORIKUSI = M018.CD_NORIKUSI ");
                sql.AppendLine("		AND T011.KB_NOSYASYU = M018.KB_NOSYASYU AND T011.CD_NOGYOTAI = M018.CD_NOGYOTAI AND T011.NO_NOSEIRI = M018.NO_NOSEIRI ");
                sql.AppendLine("	LEFT OUTER JOIN TBAZ086M M086 "); // CPO区分
                sql.AppendLine("		ON T225.CD_HANBAITEN = M086.CD_HANBAITEN AND T225.CD_KAISYA = M086.CD_KAISYA AND T010.CD_DCSTMR = M086.CD_OKYAKU AND T011.CD_NORIKUSI = M086.CD_NORIKUSI ");
                sql.AppendLine("		AND T011.KB_NOSYASYU = M086.KB_NOSYASYU AND T011.CD_NOGYOTAI = M086.CD_NOGYOTAI AND T011.NO_NOSEIRI = M086.NO_NOSEIRI ");
                sql.AppendLine("	LEFT OUTER JOIN TVWL227T T227 "); // 呈茶実績
                sql.AppendLine("		ON T225.CD_HANBAITEN = T227.CD_HANBAITEN AND T225.CD_RTT = T227.CD_RTT AND T227.KB_ZOKUGARA = :KB_ZOKUGARA ");
                sql.AppendLine("    LEFT OUTER JOIN (");
                sql.AppendLine("        SELECT");
                sql.AppendLine("            L303T.CD_HANBAITEN");
                sql.AppendLine("            , L303T.CD_KAISYA");
                sql.AppendLine("            , L303T.CD_TENPO");
                sql.AppendLine("            , L303T.CD_RTT");
                sql.AppendLine("            , L303T.CD_CSTMR");
                sql.AppendLine("            , LISTAGG( ");
                sql.AppendLine("                REPLACE ( ");
                sql.AppendLine("                    ( ");
                sql.AppendLine("                        TO_CHAR(L303T.DT_TEICYA, 'YYYY/MM/DD HH24:MI') || ' ' || L303T.MJ_DNAME1 || NVL2(L303T.MJ_DNAME2, ('/' || L303T.MJ_DNAME2), NULL) ");
                sql.AppendLine("                    ) ");
                sql.AppendLine("                    , ',' ");
                sql.AppendLine("                    , '&#44;' ");
                sql.AppendLine("                ) ");
                sql.AppendLine("                , ',' ");
                sql.AppendLine("               ) WITHIN GROUP (ORDER BY L303T.DT_TEICYA) AS MJ_DRINKACT ");
                sql.AppendLine("        FROM ");
                sql.AppendLine("            TVWL303T L303T ");
                sql.AppendLine("        WHERE ");
                sql.AppendLine("            L303T.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("            AND L303T.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("            AND L303T.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("            AND L303T.KB_DELETE = '0' ");
                sql.AppendLine("            AND L303T.DT_TEICYA BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED ");
                sql.AppendLine("        GROUP BY ");
                sql.AppendLine("            L303T.CD_HANBAITEN ");
                sql.AppendLine("            , L303T.CD_KAISYA ");
                sql.AppendLine("            , L303T.CD_TENPO ");
                sql.AppendLine("            , L303T.CD_RTT ");
                sql.AppendLine("            , L303T.CD_CSTMR ");
                sql.AppendLine("    ) T303" );
                sql.AppendLine("			ON T225.CD_HANBAITEN = T303.CD_HANBAITEN AND T225.CD_KAISYA = T303.CD_KAISYA AND T225.CD_TENPO = T303.CD_TENPO AND T225.CD_RTT = T303.CD_RTT AND T227.CD_CSTMR = T303.CD_CSTMR ");
                sql.AppendLine("    LEFT OUTER JOIN TBAZ001M M001 ");
                sql.AppendLine("        ON T225.CD_HANBAITEN = M001.CD_HANBAITEN ");
                sql.AppendLine("        AND T225.CD_KAISYA = M001.CD_KAISYA ");
                sql.AppendLine("        AND T101.CD_OKYAKU = M001.CD_OKYAKU ");
                sql.AppendLine("WHERE ");
                sql.AppendLine("	  T225.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("  AND T225.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("  AND T225.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("  AND T225.DT_KENTI BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED ");
                sql.AppendLine("  AND T225.DT_UKETSIKE IS NOT NULL ");
                sql.AppendLine("  AND T225.CD_UKEST IN (:CD_UKEST_30, :CD_UKEST_60) "); // 受付完了と退店
                sql.AppendLine("ORDER BY T225.DT_KENTI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));
                command.Add(":DT_KENTI_OLD_ST", new DateTime(dtStart.Year, dtStart.Month, 1)); // 対象日の月初
                command.Add(":DT_KENTI_ST", dtStart);
                command.Add(":DT_KENTI_ED", dtEnd);
                command.Add(":CD_STATUS_COMINGSTORE", L1Constant.TVWL101TConst.CD_STATUS.ComingStore);
                command.Add(":CD_STATUS_LEAVING", L1Constant.TVWL101TConst.CD_STATUS.Leaving);
                command.Add(":CD_UKEST_30", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);
                command.Add(":CD_UKEST_60", L2Constant.TVWL225TConst.CD_UKEST.Leaving);
                command.Add(":CD_MOKUTEKI", L2Constant.TVWL221MConst.CD_MOKUTEKI.Opportunity);
                command.Add(":CD_MOKUTEKI_LIKE", "%" + L2Constant.TVWL221MConst.CD_MOKUTEKI.Opportunity + "%");
                command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.Delete);
                command.Add(":CD_STATUS_EFFECTIVENESS", L0Constant.TVWL022TConst.CD_STATUS.Effectiveness);
                command.Add(":CD_STATUS_COMPLETE", L0Constant.TVWL022TConst.CD_STATUS.Complete);
                command.Add(":KB_ZOKUGARA", L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 特記事項名リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>特記事項名リスト</returns>
        public List<string> GetTokkiJikoNameList(string cdKaisya, string cdTenpo)
        {
            List<string> list = new List<string>();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT ");
                sql.AppendLine("	M231.MJ_KUBUNMEI ");
                sql.AppendLine("FROM ");
                sql.AppendLine("	TVWL003M M003 ");
                sql.AppendLine("		INNER JOIN TBV0231M M231 ");
                sql.AppendLine("			ON M003.CD_HANBAITEN = M231.CD_HANBAITEN AND M003.CD_KAISYA = M231.CD_KAISYA AND TRIM(M003.MJ_SETVALUE) = M231.MJ_KUBUNID AND M231.MJ_BLOCKID = '02' ");
                sql.AppendLine("WHERE ");
                sql.AppendLine("	M003.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("	AND M003.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("	AND M003.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("	AND M003.CD_GMBLOCK = 'L00' ");
                sql.AppendLine("	AND M003.CD_SETTING IN ('0002', '0004') ");
                sql.AppendLine("GROUP BY M003.CD_SETTING, M231.MJ_KUBUNMEI ");
                sql.AppendLine("ORDER BY M003.CD_SETTING ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(dr["MJ_KUBUNMEI"].ToString());
                }
            }

            return list;
        }

        /// <summary>
        /// SMBの単位(ストール表示区分)を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>SMBの単位(0:ストール単位 1:エンジニア単位)</returns>
        public string GetSmbUnit(string cdKaisya, string cdTenpo)
        {
            string result = string.Empty;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT ");
                sql.AppendLine("	M016.NO_STALLHYJ ");
                sql.AppendLine("FROM ");
                sql.AppendLine("	TBSA016M M016 ");
                sql.AppendLine("WHERE ");
                sql.AppendLine("	M016.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("	AND M016.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("	AND M016.CD_TENPO = :CD_TENPO ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    result = dt.Rows[0]["NO_STALLHYJ"].ToString();
                }
            }

            return result;
        }

        /// <summary>
        /// CSV出力ログ作成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbBunrui">分類</param>
        /// <param name="ddSyuturyokuSt">出力期間開始</param>
        /// <param name="ddSyuturyokuEd">出力期間終了</param>
        /// <returns>件数</returns>
        public void CreatCsvOutputLog(string cdKaisya, string cdTenpo, string kbBunrui, string ddSyuturyokuSt, string ddSyuturyokuEd)
        {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();

                    sql.AppendLine(" INSERT INTO TVWL046T ( ");
                    sql.AppendLine("   CD_HANBAITEN ");
                    sql.AppendLine("   , CD_KAISYA ");
                    sql.AppendLine("   , CD_TENPO ");
                    sql.AppendLine("   , CD_LOG ");
                    sql.AppendLine("   , DT_SYUTURYOKU ");
                    sql.AppendLine("   , CD_SYUTURYOKU ");
                    sql.AppendLine("   , KB_BUNRUI ");
                    sql.AppendLine("   , DD_SYUTURYOKUST ");
                    sql.AppendLine("   , DD_SYUTURYOKUED ");
                    sql.AppendLine("   , DT_SAKUSEI ");
                    sql.AppendLine("   , DT_KOSIN ");
                    sql.AppendLine("   , CD_SKSISYA ");
                    sql.AppendLine("   , CD_KSNSYA ");
                    sql.AppendLine("   , CD_SKSIKINO ");
                    sql.AppendLine("   , CD_KSNKINO ");
                    sql.AppendLine(" ) ");

                    sql.AppendLine(" VALUES ( ");
                    sql.AppendLine("   :CD_HANBAITEN ");
                    sql.AppendLine("   , :CD_KAISYA ");
                    sql.AppendLine("   , :CD_TENPO ");
                    sql.AppendLine("   , TVWL046S.NEXTVAL ");
                    sql.AppendLine("   , SYSDATE ");
                    sql.AppendLine("   , :CD_SYUTURYOKU ");
                    sql.AppendLine("   , :KB_BUNRUI ");
                    sql.AppendLine("   , :DD_SYUTURYOKUST ");
                    sql.AppendLine("   , :DD_SYUTURYOKUED ");
                    sql.AppendLine("   , SYSDATE ");
                    sql.AppendLine("   , SYSDATE ");
                    sql.AppendLine("   , :CD_SKSISYA ");
                    sql.AppendLine("   , :CD_KSNSYA ");
                    sql.AppendLine("   , :CD_SKSIKINO ");
                    sql.AppendLine("   , :CD_KSNKINO ");
                    sql.AppendLine(" ) ");

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", cdKaisya);
                    command.Add(":CD_TENPO", cdTenpo);
                    command.Add(":CD_SYUTURYOKU", this.UserId);
                    command.Add(":KB_BUNRUI", kbBunrui);
                    command.Add(":DD_SYUTURYOKUST", ddSyuturyokuSt);
                    command.Add(":DD_SYUTURYOKUED", ddSyuturyokuEd);
                    command.Add(":CD_SKSISYA", this.UserId);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    command.CommandText = sql.ToString();

                    this.ExecuteNonQuery(command);
                }
        }

        #endregion

        #region 非公開関数

        #endregion
    }
}
