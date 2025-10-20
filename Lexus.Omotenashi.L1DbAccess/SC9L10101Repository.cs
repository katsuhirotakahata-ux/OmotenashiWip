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
    class SC9L10101Repository : BaseRepository, ISC9L10101Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L10101Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 非公開定数
        /// <summary>
        /// 時刻の最低時間
        /// </summary>
        private static readonly string MinTime = "00:00";

        /// <summary>
        /// 時刻の最高時間
        /// </summary>
        private static readonly string MaxTime = "23:59";
        #endregion

        #region 公開関数

        /// <summary>
        /// 来店予定リストを取得_グラフ用
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyskuDt">予約年月日</param>
        /// <returns>来店予定リスト</returns>
        public List<SC9L10101DTO> GetReservationListForGraph(string kaisyaCd, string tenpoCd, string yoyskuDt)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT TVWL101T.CD_YOYAKU");
                sql.AppendLine("     , TVWL101T.TM_YOTEI");
                sql.AppendLine("     , TVWL101T.KN_OKYAKUSE AS KN_OKYAKUSE_M");
                sql.AppendLine("     , TVWL101T.KN_OKYAKUME AS KN_OKYAKUME_M");
                sql.AppendLine("     , MEIGI.KJ_OKYAKUM AS KJ_OKYAKUM_M");
                sql.AppendLine("     , SIYOSYA.KN_OKYAKUSE AS KN_OKYAKUSE_S");
                sql.AppendLine("     , SIYOSYA.KN_OKYAKUME AS KN_OKYAKUME_S");
                sql.AppendLine("     , SIYOSYA.KJ_OKYAKUM AS KJ_OKYAKUM_S");
                sql.AppendLine("     , TVWL101T.MJ_SIYOSYA");
                sql.AppendLine("     , TVWL101T.KJ_RIKUSIM");
                sql.AppendLine("     , TVWL101T.KB_NOSYASYU");
                sql.AppendLine("     , TVWL101T.CD_NOGYOTAI");
                sql.AppendLine("     , TVWL101T.CD_NOGYOTAID");
                sql.AppendLine("     , TVWL101T.NO_NOSEIRI");
                sql.AppendLine("     , TVWL101T.MJ_SYAMEI");
                sql.AppendLine("     , TVWL101T.KJ_COLOR");
                sql.AppendLine("     , TVWL101T.CD_MOKUTEKI");
                sql.AppendLine("     , TVWL221M.KB_MOKUTEKI");
                sql.AppendLine("     , TVWL101T.MJ_MOKUP");
                sql.AppendLine("     , TVWL101T.CD_NYUSYUKKO");
                sql.AppendLine("     , TVWL105M.MJ_NYUSYUKKO");
                sql.AppendLine("     , TVWL101T.MJ_DAISYAME");
                sql.AppendLine("     , TVWL011T.CD_HANTENPO");
                sql.AppendLine("     , TVWL101T.KJ_HANTENPO");
                sql.AppendLine("     , TVWL101T.CD_TNTSC");
                sql.AppendLine("     , TVWL101T.KJ_TANTO");
                sql.AppendLine("     , SUBSTR(PAIR.KJ_SYAINMEI,0 ,INSTR(TO_MULTI_BYTE(PAIR.KJ_SYAINMEI), '　')) AS KJ_SYAINMEI");
                sql.AppendLine("     , TVWL101T.KJ_MEKA");

                // 留意事項フラグ
                sql.AppendLine("     , (");
                sql.AppendLine("SELECT COUNT(*)");
                sql.AppendLine("  FROM TVWL012T");
                sql.AppendLine(" WHERE TVWL012T.CD_HANBAITEN = TVWL101T.CD_HANBAITEN");
                sql.AppendLine("   AND TVWL012T.CD_KAISYA = TVWL101T.CD_KAISYA");
                sql.AppendLine("   AND TVWL012T.CD_TENPO = TVWL101T.CD_TENPO");
                sql.AppendLine("   AND TVWL012T.CD_VCL = TVWL101T.CD_VCL");
                sql.AppendLine("   AND TVWL012T.CD_CSTMR = TVWL101T.CD_CSTMR)");
                sql.AppendLine("    AS KB_RYUI");

                // ご用命フラグ
                sql.AppendLine("     , (");
                sql.AppendLine("SELECT COUNT(*)");
                sql.AppendLine("  FROM TVWL021T");
                sql.AppendLine(" WHERE TVWL021T.CD_HANBAITEN = TVWL101T.CD_HANBAITEN");
                sql.AppendLine("   AND TVWL021T.CD_YOYAKU = TVWL101T.CD_YOYAKU)");
                sql.AppendLine("    AS KB_GOYOMEI");

                // 申し送りフラグ
                sql.AppendLine("     , (");
                sql.AppendLine("SELECT COUNT(*)");
                sql.AppendLine("  FROM TVWL022T");
                sql.AppendLine(" WHERE TVWL022T.CD_HANBAITEN = TVWL101T.CD_HANBAITEN");
                sql.AppendLine("   AND TVWL022T.CD_KAISYA = TVWL101T.CD_KAISYA");
                sql.AppendLine("   AND TVWL022T.CD_TENPO = TVWL101T.CD_TENPO");
                sql.AppendLine("   AND TVWL022T.CD_VCL = TVWL101T.CD_VCL");
                sql.AppendLine("   AND TVWL022T.CD_CSTMR = TVWL101T.CD_CSTMR");
                sql.AppendLine("   AND (((TVWL022T.KB_TUTI = '10' OR TVWL022T.KB_TUTI = '30') AND TVWL022T.CD_STATUS = '00')");
                sql.AppendLine("      OR (TVWL022T.KB_TUTI = '20' AND (TVWL022T.DD_TUTIED IS NULL OR TVWL022T.DD_TUTIED >= TVWL101T.DT_YOYAKU))))");
                sql.AppendLine("    AS KB_TRANSFER");

                sql.AppendLine("     , TVWL101T.KB_EXTECARE");
                sql.AppendLine("     , TVWL101T.CD_VCL");
                sql.AppendLine("     , TVWL101T.CD_CSTMR");
                sql.AppendLine("     , TVWL101T.CD_RTT");
                sql.AppendLine("     , TVWL101T.CD_TODOID");
                sql.AppendLine("     , TVWL101T.KB_EXTBIRTH");
                sql.AppendLine("     , TVWL101T.KB_LYOYAKU");
                sql.AppendLine("     , TVWL101T.CD_STATUS");
                sql.AppendLine("     , TVWL101T.DD_SYKNMANR");
                sql.AppendLine("     , TVWL101T.DD_SYODOTOR");
                sql.AppendLine("     , TVWL101T.NO_TEL");
                sql.AppendLine("     , TVWL101T.DD_HKYOTEI");
                sql.AppendLine("     , TVWL101T.TM_HKYOTEI");
                sql.AppendLine("     , MEIGI.KJ_KYAYOBI1");
                sql.AppendLine("     , MEIGI.KJ_KYAYOBI2");
                sql.AppendLine("     , MEIGI.KB_KYAKUZOKUSEI");
                sql.AppendLine("     , MEIGI.CD_STAFFTEN CD_TANTENPO");
                sql.AppendLine("     , BV201.KJ_TENTANMS KJ_TANTENPO");
                sql.AppendLine("     , TVWL101T.DT_KOSIN");
                sql.AppendLine("  FROM TVWL101T");
                sql.AppendLine("  LEFT JOIN TVWL013T");
                sql.AppendLine("    ON TVWL013T.CD_HANBAITEN = TVWL101T.CD_HANBAITEN");
                sql.AppendLine("   AND TVWL013T.CD_VCL = TVWL101T.CD_VCL");
                sql.AppendLine("   AND TVWL013T.CD_CSTMR = TVWL101T.CD_CSTMR");
                sql.AppendLine("   AND TVWL013T.KB_ZOKUGARA = '0'");
                sql.AppendLine("  LEFT JOIN TVWL010T MEIGI");
                sql.AppendLine("    ON MEIGI.CD_HANBAITEN = TVWL013T.CD_HANBAITEN");
                sql.AppendLine("   AND MEIGI.CD_CSTMR = TVWL013T.CD_CSTMR");
                sql.AppendLine("  LEFT JOIN TVWL010T SIYOSYA");
                sql.AppendLine("    ON SIYOSYA.CD_HANBAITEN = TVWL013T.CD_HANBAITEN");
                sql.AppendLine("   AND SIYOSYA.CD_CSTMR = TVWL013T.CD_KANRENCSTMR");
                sql.AppendLine("  LEFT JOIN TVWL011T");
                sql.AppendLine("    ON TVWL011T.CD_HANBAITEN = TVWL101T.CD_HANBAITEN");
                sql.AppendLine("   AND TVWL011T.CD_VCL = TVWL101T.CD_VCL");
                sql.AppendLine("   AND TVWL011T.CD_CSTMR = TVWL101T.CD_CSTMR");
                sql.AppendLine("  LEFT JOIN TVWL221M");
                sql.AppendLine("    ON TVWL101T.CD_HANBAITEN = TVWL221M.CD_HANBAITEN");
                sql.AppendLine("   AND TVWL101T.CD_KAISYA = TVWL221M.CD_KAISYA");
                sql.AppendLine("   AND TVWL101T.CD_TENPO = TVWL221M.CD_TENPO");
                sql.AppendLine("   AND TVWL101T.CD_MOKUTEKI = TVWL221M.CD_MOKUTEKI");
                sql.AppendLine("  LEFT JOIN TVWL105M");
                sql.AppendLine("    ON TVWL101T.CD_HANBAITEN = TVWL105M.CD_HANBAITEN");
                sql.AppendLine("   AND TVWL101T.CD_KAISYA = TVWL105M.CD_KAISYA");
                sql.AppendLine("   AND TVWL101T.CD_TENPO = TVWL105M.CD_TENPO");
                sql.AppendLine("   AND TVWL101T.CD_NYUSYUKKO = TVWL105M.CD_NYUSYUKKO");
                sql.AppendLine("  LEFT JOIN TVWL224V");
                sql.AppendLine("    ON TVWL101T.CD_HANBAITEN = TVWL224V.CD_HANBAITEN");
                sql.AppendLine("   AND TVWL101T.CD_KAISYA = TVWL224V.CD_KAISYA");
                sql.AppendLine("   AND TVWL101T.CD_TENPO = TVWL224V.CD_TENPO");
                sql.AppendLine("   AND TVWL101T.CD_TNTSC = TVWL224V.CD_SYAIN");
                sql.AppendLine("  LEFT JOIN TVWL224V PAIR");
                sql.AppendLine("    ON TVWL224V.CD_HANBAITEN = PAIR.CD_HANBAITEN");
                sql.AppendLine("   AND TVWL224V.CD_KAISYA = PAIR.CD_KAISYA");
                sql.AppendLine("   AND TVWL224V.CD_TENPO = PAIR.CD_TENPO");
                sql.AppendLine("   AND TVWL224V.CD_PEASYAIN = PAIR.CD_SYAIN");
                sql.AppendLine("  LEFT JOIN TBV0201M BV201");
                sql.AppendLine("    ON BV201.CD_HANBAITEN = MEIGI.CD_HANBAITEN");
                sql.AppendLine("   AND BV201.CD_KAISYA = MEIGI.CD_KAISYA");
                sql.AppendLine("   AND BV201.CD_TENPO = MEIGI.CD_STAFFTEN");
                sql.AppendLine(" WHERE TVWL101T.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND TVWL101T.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND TVWL101T.CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND TVWL101T.DT_YOYAKU = :DT_YOYAKU");
                sql.AppendLine("   AND TVWL101T.MJ_MOKUP IS NOT NULL");
                sql.AppendLine("   AND (TVWL101T.CD_NYUSYUKKO IS NULL");
                sql.AppendLine("    OR TVWL101T.CD_NYUSYUKKO = '10'");
                sql.AppendLine("    OR TVWL101T.CD_NYUSYUKKO = '12'");
                sql.AppendLine("    OR TVWL101T.CD_NYUSYUKKO = '14'");
                sql.AppendLine("    OR TVWL101T.CD_NYUSYUKKO = '23'");
                sql.AppendLine("    OR TVWL101T.CD_NYUSYUKKO = '24')");
                sql.AppendLine("   AND ((TVWL101T.KB_DELETE IS NULL");
                sql.AppendLine("    OR TVWL101T.KB_DELETE = '0')");
                sql.AppendLine("    OR (TVWL101T.KB_DELETE = '1'");      // 受付完了後の目的削除に対応
                sql.AppendLine("   AND TVWL101T.CD_RTT IS NOT NULL))");
                sql.AppendLine("   AND (TVWL101T.KB_LYOYAKU <> '2' OR TVWL101T.KB_LYOYAKU IS NULL)");
                sql.AppendLine(" ORDER BY TVWL101T.TM_YOTEI");
                sql.AppendLine("        , TVWL101T.KN_OKYAKUSE");
                sql.AppendLine("        , TVWL101T.KN_OKYAKUME");
                sql.AppendLine("        , TVWL101T.CD_YOYAKU");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyskuDt.Replace("/", ""));

                // 実行
                this.Fill(dt, command);

            }

            var list = new List<SC9L10101DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 来店予定リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDtSt">予約年月日開始</param>
        /// <param name="yoyakuDtEd">予約年月日終了</param>
        /// <param name="displayMode">画面表示モード</param>
        /// <param name="searchFlag">検索用のフラグ 1：名前, 2：車番</param>
        /// <param name="searchText">検索内容</param>
        /// <param name="searchTextKn">検索内容カナ</param>
        /// <param name="csvFlg">CSVフラグ</param>
        /// <returns>来店予定リスト</returns>
        public List<SC9L10101DTO> GetReservationList(string kaisyaCd, string tenpoCd,
            string yoyakuDtSt, string yoyakuDtEd, string displayMode, string searchFlag, string searchText, string searchTextKn, string csvFlg)
        {
            DataTable dt = new DataTable();
            string searchCondtion = string.Empty;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT TVWL101T.CD_YOYAKU ");
                sql.AppendLine("      , TVWL101TG.DT_YOYAKU ");
                sql.AppendLine("      , TVWL101TG.TM_YOTEI ");
                sql.AppendLine("      , MEIGI.KN_OKYAKUSE AS KN_OKYAKUSE_M ");
                sql.AppendLine("      , MEIGI.KN_OKYAKUME AS KN_OKYAKUME_M ");
                sql.AppendLine("      , MEIGI.KJ_OKYAKUM AS KJ_OKYAKUM_M ");
                sql.AppendLine("      , SIYOSYA.KN_OKYAKUSE AS KN_OKYAKUSE_S ");
                sql.AppendLine("      , SIYOSYA.KN_OKYAKUME AS KN_OKYAKUME_S ");
                sql.AppendLine("      , SIYOSYA.KJ_OKYAKUM AS KJ_OKYAKUM_S ");
                sql.AppendLine("      , TVWL101T.MJ_SIYOSYA ");
                sql.AppendLine("      , TVWL011T.KJ_RIKUSIM ");
                sql.AppendLine("      , TVWL011T.KB_NOSYASYU ");
                sql.AppendLine("      , TVWL011T.CD_NOGYOTAI ");
                sql.AppendLine("      , TVWL011T.CD_NOGYOTAID ");
                sql.AppendLine("      , TVWL011T.NO_NOSEIRI ");
                sql.AppendLine("      , TVWL011T.MJ_SYAMEI ");
                sql.AppendLine("      , TVWL011T.MJ_COLOR AS KJ_COLOR");
                sql.AppendLine("      , TVWL101TG.CD_MOKUTEKI ");
                sql.AppendLine("      , TVWL101TG.KB_MOKUTEKI ");
                sql.AppendLine("      , TVWL101TG.MJ_MOKUP ");
                sql.AppendLine("      , TRIM(TVWL101TG.CD_NYUSYUKKO) AS CD_NYUSYUKKO ");
                sql.AppendLine("      , TVWL105M.MJ_NYUSYUKKO ");
                sql.AppendLine("      , TVWL101TG.MJ_DAISYAME ");
                sql.AppendLine("      , TVWL011T.CD_HANTENPO ");
                sql.AppendLine("      , TVWL101TG.KJ_HANTENPO ");
                sql.AppendLine("      , TVWL101TG.CD_TNTSC ");
                // おもてなし-926 対応 役職名をSC固定ではなく役職マスタより取得 ST
                // ペア表示は現状行っていない為取得しないように合わせて修正
                //sql.AppendLine("      , TVWL101TG.KJ_TANTO ");
                //sql.AppendLine("      , SUBSTR(PAIR.KJ_SYAINMEI,0 ,INSTR(TO_MULTI_BYTE(PAIR.KJ_SYAINMEI), '　')) AS KJ_SYAINMEI ");
                sql.AppendLine("      , TVWL224V.SYAINSEIYAKU AS KJ_TANTO ");
                // おもてなし-926 対応 役職名をSC固定ではなく役職マスタより取得 ED
                sql.AppendLine("      , TVWL101T.KJ_MEKA ");
                sql.AppendLine("      , T1.DD_SEINEN  AS DD_SEINEN                                   --誕生日");
                sql.AppendLine("      , ( ");
                sql.AppendLine("        SELECT MJ_ZYUYOMEM");
                sql.AppendLine("        FROM TBTEC00G T2");
                sql.AppendLine("        WHERE T2.CD_HANBAITEN = TVWL101T.CD_HANBAITEN");
                sql.AppendLine("          AND T2.CD_KAISYA = TVWL101T.CD_KAISYA");
                sql.AppendLine("          AND T2.CD_OKYAKU = TVWL101T.CD_OKYAKU");
                sql.AppendLine("        ORDER BY DT_KOSIN DESC");
                sql.AppendLine("        FETCH FIRST 1 ROWS ONLY");
                sql.AppendLine("      ) AS MJ_ZYUYOMEM                                 --重要メモ");

                sql.AppendLine("      , TVWL101T.KJ_SYARYOPOINT                        --車両位置");
                sql.AppendLine("      , TVWL101T.KJ_BUNRUI                             --顧客分類");
                sql.AppendLine("      , TVWL101T.NU_SOUKOUKM                           --走行キロ");
                sql.AppendLine("      , TVWL101T.DD_SGYOST                             --作業開始年月日");
                sql.AppendLine("      , TVWL101T.TM_SGYOST                             --作業開始時間");
                sql.AppendLine("      , TVWL101T.DD_SGYOED                             --作業終了年月日");
                sql.AppendLine("      , TVWL101T.TM_SGYOED                             --作業終了時間");
                sql.AppendLine("      , TVWL101T.CD_DNORIKUSI                          --代車_陸支コード");
                sql.AppendLine("      , TVWL101T.DT_SYUKOYT                            --出庫予定日時");
                sql.AppendLine("      , TVWL101T.CD_DNOGYOTAI                           --代車業態コード");
                sql.AppendLine("      , TVWL101T.KB_SENSHA                             --洗車区分");
                sql.AppendLine("      , MEIGI.KB_SEX                                   --性別");
                sql.AppendLine("      , MEIGI.KB_LTC                                   --LTCフラグ");
                sql.AppendLine("      , TVWL011T.KB_SYRYSKBT                           --車両識別区分");
                // CSV項目追加 END
                sql.AppendLine("      , TVWL101T.CD_OKYAKU                             --お客様コード");

                sql.AppendLine("      , ( ");
                sql.AppendLine(" 		SELECT COUNT(1) ");
                sql.AppendLine(" 		  FROM TVWL012T ");
                sql.AppendLine(" 		 WHERE TVWL012T.CD_HANBAITEN = TVWL101T.CD_HANBAITEN ");
                sql.AppendLine(" 		   AND TVWL012T.CD_KAISYA = TVWL101T.CD_KAISYA ");
                sql.AppendLine(" 		   AND TVWL012T.CD_TENPO = TVWL101T.CD_TENPO ");
                sql.AppendLine(" 		   AND TVWL012T.CD_VCL = TVWL101T.CD_VCL ");
                sql.AppendLine(" 		   AND TVWL012T.CD_CSTMR = TVWL101T.CD_CSTMR ");
                sql.AppendLine(" 		)  AS KB_RYUI ");
                sql.AppendLine("      , NVL2(TVWL242V.MJ_VALUE, '1', '0') KB_GOYOMEI ");
                // メモ件数を取得
                sql.AppendLine(" 	, ( ");
                sql.AppendLine(" 		SELECT	COUNT(1) ");
                sql.AppendLine(" 		FROM	TVWL022T T22 ");
                sql.AppendLine(" 		WHERE	T22.CD_HANBAITEN  = TVWL101T.CD_HANBAITEN  ");
                sql.AppendLine(" 		AND  	T22.CD_YOYAKU	  = TVWL101T.CD_YOYAKU  ");
                sql.AppendLine(" 		AND		( ");
                sql.AppendLine(" 					(	 ");
                sql.AppendLine(" 						TVWL101T.CD_STATUS <> '03'	--退店していない場合 ");
                sql.AppendLine(" 					AND	T22.CD_STATUS = '00'	--未完了※期間指定の場合は、通知期間内 ");
                sql.AppendLine(" 					) ");
                sql.AppendLine(" 					OR ( ");
                sql.AppendLine(" 						TVWL101T.CD_STATUS = '03'			--退店している場合 ");
                sql.AppendLine(" 					AND TVWL101T.CD_RTT = T22.CD_RTUKE	--退店時の来店通知ID ");
                sql.AppendLine(" 						) ");
                sql.AppendLine(" 				) ");
                sql.AppendLine(" 	)  AS KB_TRANSFER ");
                sql.AppendLine("      , TVWL101TG.KB_EXTECARE ");
                sql.AppendLine("      , TVWL101T.CD_VCL ");
                sql.AppendLine("      , TVWL101T.CD_CSTMR ");
                sql.AppendLine("      , TVWL101T.CD_RTT ");
                sql.AppendLine("      , TVWL101T.CD_TODOID ");
                sql.AppendLine("      , TVWL101T.KB_EXTBIRTH ");
                sql.AppendLine("      , TVWL101T.KB_LYOYAKU ");
                sql.AppendLine("      , TVWL101T.CD_STATUS ");
                sql.AppendLine("      , TVWL101T.DD_SYKNMANR ");
                sql.AppendLine("      , TVWL101T.DD_SYODOTOR ");
                sql.AppendLine("      , TVWL101T.NO_TEL ");
                sql.AppendLine("      , TVWL101TG.DD_HKYOTEI ");
                sql.AppendLine("      , TVWL101TG.TM_HKYOTEI ");
                sql.AppendLine("      , MEIGI.KJ_KYAYOBI1 ");
                sql.AppendLine("      , MEIGI.KJ_KYAYOBI2 ");
                sql.AppendLine("      , MEIGI.KB_KYAKUZOKUSEI ");
                sql.AppendLine("      , MEIGI.CD_STAFFTEN CD_TANTENPO ");
                sql.AppendLine("      , TVWL243S.KJ_TENTANMS KJ_TANTENPO ");
                sql.AppendLine("      , TVWL101T.DT_KOSIN ");
                sql.AppendLine("      , TVWL101TG.CD_YOYAKUS ");
                sql.AppendLine("      , TVWL101TG.CD_MOKUTEKIS ");
                sql.AppendLine("      , TVWL101TG.KB_MOKUTEKIS ");
                sql.AppendLine("      , TVWL101TG.KJ_DRIKUSIM --代車_陸支名称 ");
                sql.AppendLine("      , TVWL101TG.KB_DNOSYASYU --代車_車種区分 ");
                sql.AppendLine("      , TVWL101TG.CD_DNOGYOTAID --代車_業態コード ");
                sql.AppendLine("      , TVWL101TG.NO_DNOSEIRI --代車_整理番号 ");
                // ご用命内容を取得
                sql.AppendLine("      , CASE WHEN TVWL101T.CD_STATUS = '01' THEN TVWL242V.MJ_VALUE ");
                sql.AppendLine("             WHEN TVWL101T.CD_STATUS = '04' THEN T021DELRESERVE.MJ_VALUE ");
                sql.AppendLine("             WHEN TVWL101T.CD_STATUS IN('02', '03') THEN V242RTT.MJ_VALUE ");
                sql.AppendLine("        END AS MJ_GYME ");

                //おもてなし-1021 Tsubaki 2018/11/26 START
                //CSV出力の場合のみ、メモ内容、留意事項内容を取得
                if (csvFlg == "1")
                {
                    // メモ内容を取得
                    sql.AppendLine(" 	, ( ");
                    sql.AppendLine(" 		SELECT	LISTAGG ( MJ_VALUE, '/') WITHIN GROUP (ORDER BY CD_MOUSI, CD_MSOKLIST) ");
                    sql.AppendLine(" 		FROM	TVWL022T T22 ");
                    sql.AppendLine(" 		WHERE	T22.CD_HANBAITEN = TVWL101T.CD_HANBAITEN  ");
                    sql.AppendLine(" 		AND 	T22.CD_YOYAKU = TVWL101T.CD_YOYAKU  ");
                    sql.AppendLine(" 		AND		( ");
                    sql.AppendLine(" 					(	 ");
                    sql.AppendLine(" 						TVWL101T.CD_STATUS <> '" + L1Constant.TVWL101TConst.CD_STATUS.Leaving + "'	--退店していない場合 ");
                    sql.AppendLine(" 					AND	T22.CD_STATUS = '" + L0Constant.TVWL022TConst.CD_STATUS.Effectiveness + "'	--未完了※期間指定の場合は、通知期間内 ");
                    sql.AppendLine(" 					) ");
                    sql.AppendLine(" 					OR ( ");
                    sql.AppendLine(" 						TVWL101T.CD_STATUS = '" + L1Constant.TVWL101TConst.CD_STATUS.Leaving + "'			--退店している場合 ");
                    sql.AppendLine(" 					AND TVWL101T.CD_RTT = T22.CD_RTUKE	--退店時の来店通知ID ");
                    sql.AppendLine(" 						) ");
                    sql.AppendLine(" 				) ");
                    sql.AppendLine(" 	)  AS MJ_TRANSFER ");
                    // 留意事項内容を取得
                    sql.AppendLine("      , ( ");
                    sql.AppendLine(" 		SELECT LISTAGG ( MJ_RYUUI, '/') WITHIN GROUP (ORDER BY CD_RYUUI, CD_RYUI) ");
                    sql.AppendLine(" 		  FROM TVWL012T ");
                    sql.AppendLine(" 		 WHERE TVWL012T.CD_HANBAITEN = TVWL101T.CD_HANBAITEN ");
                    sql.AppendLine(" 		   AND TVWL012T.CD_KAISYA = TVWL101T.CD_KAISYA ");
                    sql.AppendLine(" 		   AND TVWL012T.CD_TENPO = TVWL101T.CD_TENPO ");
                    sql.AppendLine(" 		   AND TVWL012T.CD_VCL = TVWL101T.CD_VCL ");
                    sql.AppendLine(" 		   AND TVWL012T.CD_CSTMR = TVWL101T.CD_CSTMR ");
                    sql.AppendLine(" 		)  AS MJ_RYUI ");
                }
                //おもてなし-1021 Tsubaki 2018/11/26 END

                //  今日の未来店の予約の中で時間順にランク付け
                sql.AppendLine("       , RANK() OVER(PARTITION BY TVWL101T.CD_HANBAITEN ");
                sql.AppendLine("                                , TVWL101T.CD_VCL ");
                sql.AppendLine("                                , TVWL101T.CD_CSTMR  ");
                sql.AppendLine("                         ORDER BY CASE WHEN TVWL101T.DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD') THEN 0 ELSE 1 END ASC ");
                sql.AppendLine("                                , CASE WHEN TVWL101T.CD_STATUS = '01' THEN 0 ELSE 1 END ASC ");
                sql.AppendLine("                                , TVWL101T.TM_YOTEI ASC ");
                sql.AppendLine("         ) AS NO_YUSEN ");

                sql.AppendLine("   FROM TVWL101T ");
                sql.AppendLine("   INNER JOIN ( ");

                // 未来店の場合は、来店通知IDを使用せずにグルーピングして取得 (未削除の予約に限る)
                sql.AppendLine(" 		SELECT MIN(TVWL101T.CD_YOYAKU) KEEP (DENSE_RANK FIRST ORDER BY TO_NUMBER(NVL(TVWL101T.CD_MOKUTEKI,'99'))) CD_YOYAKU ");
                sql.AppendLine(" 		      ,LISTAGG(TVWL101T.CD_YOYAKU,',') WITHIN GROUP (ORDER BY TO_NUMBER(NVL(TVWL101T.CD_MOKUTEKI,'99'))) CD_YOYAKUS     --複数予約ID ");
                sql.AppendLine(" 			  ,MIN(TVWL101T.CD_MOKUTEKI) CD_MOKUTEKI ");
                sql.AppendLine(" 			  ,MIN(TVWL221M.KB_MOKUTEKI) KEEP (DENSE_RANK FIRST ORDER BY TO_NUMBER(NVL(TVWL101T.CD_MOKUTEKI,'99'))) KB_MOKUTEKI ");
                sql.AppendLine(" 		      ,LISTAGG(TVWL101T.MJ_MOKUP,'/') WITHIN GROUP (ORDER BY TO_NUMBER(NVL(TVWL101T.CD_MOKUTEKI,'99'))) MJ_MOKUP     --予約目的 ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.CD_NYUSYUKKO) CD_NYUSYUKKO                                            --入出庫区分 ");
                sql.AppendLine(" 		      ,MAX(TVWL101T.DD_HKYOTEI) DD_HKYOTEI                                                --引渡日付 ");
                sql.AppendLine(" 		      ,MAX(TVWL101T.TM_HKYOTEI) KEEP (DENSE_RANK FIRST ORDER BY NVL(TVWL101T.DD_HKYOTEI,0) DESC) TM_HKYOTEI  --引渡時刻 ");
                sql.AppendLine(" 		      ,MAX(TVWL101T.KB_EXTECARE) KB_EXTECARE                                              --ECARE ");
                sql.AppendLine(" 		      ,MAX(TVWL101T.MJ_DAISYAME) MJ_DAISYAME                                              --代車 ");
                sql.AppendLine(" 		      ,LISTAGG(TVWL101T.CD_MOKUTEKI,'/') WITHIN GROUP (ORDER BY TO_NUMBER(NVL(TVWL101T.CD_MOKUTEKI,'99'))) CD_MOKUTEKIS     --予約目的コード ");
                sql.AppendLine(" 		      ,LISTAGG(TVWL221M.KB_MOKUTEKI,'/') WITHIN GROUP (ORDER BY TO_NUMBER(NVL(TVWL101T.CD_MOKUTEKI,'99'))) KB_MOKUTEKIS     --予約目的分類 ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.DT_YOYAKU) DT_YOYAKU --予約日付 ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.TM_YOTEI) TM_YOTEI --予約時間 ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.KJ_DRIKUSIM) KJ_DRIKUSIM --代車_陸支名称 ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.KB_DNOSYASYU) KB_DNOSYASYU --代車_車種区分 ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.CD_DNOGYOTAID) CD_DNOGYOTAID --代車_業態コード ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.NO_DNOSEIRI) NO_DNOSEIRI --代車_整理番号 ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.KJ_HANTENPO ) KJ_HANTENPO ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.CD_TNTSC ) CD_TNTSC ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.KJ_TANTO ) KJ_TANTO ");
                sql.AppendLine(" 		FROM TVWL101T ");
                sql.AppendLine("         LEFT JOIN TVWL221M ");
                sql.AppendLine("             ON TVWL101T.CD_HANBAITEN = TVWL221M.CD_HANBAITEN ");
                sql.AppendLine("           AND TVWL101T.CD_KAISYA = TVWL221M.CD_KAISYA ");
                sql.AppendLine(" 		   AND TVWL101T.CD_TENPO = TVWL221M.CD_TENPO ");
                sql.AppendLine(" 		   AND TVWL101T.CD_MOKUTEKI = TVWL221M.CD_MOKUTEKI ");
                sql.AppendLine(" 		 WHERE TVWL101T.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine(" 		   AND TVWL101T.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine(" 		   AND TVWL101T.CD_TENPO = :CD_TENPO ");
                if (displayMode == "1")
                {
                    if (yoyakuDtSt.Equals(yoyakuDtEd))
                    {
                        // 検索対象の開始と終了の日付が同日
                        sql.AppendLine(" 		   AND TVWL101T.DT_YOYAKU = :DT_YOYAKU ");
                        command.Add(":DT_YOYAKU", yoyakuDtSt.Replace("/", ""));
                    }
                    else
                    {
                        // 検索対象の開始と終了の日付が異なる
                        sql.AppendLine(" 		   AND (TVWL101T.DT_YOYAKU = :DT_YOYAKU_ST ");    // 開始日 以上
                        sql.AppendLine("                OR (TVWL101T.DT_YOYAKU > :DT_YOYAKU_ST AND TVWL101T.DT_YOYAKU < :DT_YOYAKU_ED) ");  // 開始日+1～終了日-1
                        sql.AppendLine("                OR TVWL101T.DT_YOYAKU = :DT_YOYAKU_ED) "); // 終了日 以下
                        command.Add(":DT_YOYAKU_ST", yoyakuDtSt.Replace("/", ""));
                        command.Add(":DT_YOYAKU_ED", yoyakuDtEd.Replace("/", ""));
                    }
                }
                else if (displayMode == "2")
                {
                    sql.AppendLine(" 		   AND TVWL101T.DT_YOYAKU >= :DT_YOYAKU1 ");
                    sql.AppendLine(" 		   AND TVWL101T.DT_YOYAKU <= :DT_YOYAKU2 ");
                    if (searchFlag == "1")
                    {
                        sql.AppendLine(" 		   AND (TVWL101T.KN_OKYAKUSE LIKE  :KN_OKYAKUSEME ||'%' ");
                        sql.AppendLine(" 		   OR TVWL101T.KN_OKYAKUME LIKE :KN_OKYAKUSEME ||'%' ");
                        sql.AppendLine(" 		   OR TVWL101T.KJ_OKYAKUM1 LIKE :KJ_OKYAKUM ||'%' ");
                        sql.AppendLine(" 		   OR TVWL101T.KJ_OKYAKUM2 LIKE :KJ_OKYAKUM ||'%' )");
                    }
                    else if (searchFlag == "2")
                    {
                        sql.AppendLine(" 		   AND TVWL101T.NO_NOSEIRI = :NO_NOSEIRI");
                    }
                }
                sql.AppendLine(" 		   AND TVWL101T.MJ_MOKUP IS NOT NULL ");
                sql.AppendLine(" 		   AND (TVWL101T.CD_NYUSYUKKO IS NULL ");
                sql.AppendLine(" 		    OR TVWL101T.CD_NYUSYUKKO IN ('1','2','10','12','14','23','24')) ");
                sql.AppendLine(" 		   AND TVWL101T.KB_DELETE = '0' ");
                // CSVに限らず、削除は対象外とする 
                //if (csvFlg == "1")
                //{
                // CSVの場合、削除は対象外
                //sql.AppendLine(" 		   AND TVWL101T.CD_STATUS  = '01' ");
                //}
                //else
                //
                // sql.AppendLine(" 		   AND TVWL101T.CD_STATUS  IN ('01', '04') ");
                // }
                sql.AppendLine(" 		   AND TVWL101T.CD_STATUS  = '01' ");
                sql.AppendLine(" 		 GROUP BY TVWL101T.CD_HANBAITEN ");
                sql.AppendLine(" 		        , TVWL101T.CD_KAISYA ");
                sql.AppendLine(" 		        , TVWL101T.CD_TENPO ");
                sql.AppendLine(" 		        , TVWL101T.CD_VCL ");
                sql.AppendLine(" 		        , TVWL101T.CD_CSTMR ");
                sql.AppendLine(" 		        , TVWL101T.DT_YOYAKU ");
                sql.AppendLine(" 		        , TVWL101T.TM_YOTEI ");

                // 来店以降の場合は、来店通知IDを使用してグルーピングして取得
                // その際、L予約フラグが2の場合は、予約時間がないので
                // L予約フラグが 2 しかない = 予約がない = 検索対象外
                // L予約フラグが 2 以外が含まれる = 予約がある = 検索対象
                sql.AppendLine(" 		UNION ALL");
                sql.AppendLine(" 		SELECT MIN(TVWL101T.CD_YOYAKU) KEEP (DENSE_RANK FIRST ORDER BY TO_NUMBER(NVL(TVWL101T.CD_MOKUTEKI,'99'))) CD_YOYAKU ");
                sql.AppendLine(" 		      ,LISTAGG(TVWL101T.CD_YOYAKU,',') WITHIN GROUP (ORDER BY TO_NUMBER(NVL(TVWL101T.CD_MOKUTEKI,'99'))) CD_YOYAKUS     --複数予約ID ");
                sql.AppendLine(" 			  ,MIN(TVWL101T.CD_MOKUTEKI) CD_MOKUTEKI ");
                sql.AppendLine(" 			  ,MIN(TVWL221M.KB_MOKUTEKI) KEEP (DENSE_RANK FIRST ORDER BY TO_NUMBER(NVL(TVWL101T.CD_MOKUTEKI,'99'))) KB_MOKUTEKI ");
                sql.AppendLine(" 		      ,LISTAGG(TVWL101T.MJ_MOKUP,'/') WITHIN GROUP (ORDER BY TO_NUMBER(NVL(TVWL101T.CD_MOKUTEKI,'99'))) MJ_MOKUP     --予約目的 ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.CD_NYUSYUKKO) CD_NYUSYUKKO                                            --入出庫区分 ");
                sql.AppendLine(" 		      ,MAX(TVWL101T.DD_HKYOTEI) DD_HKYOTEI                                                --引渡日付 ");
                sql.AppendLine(" 		      ,MAX(TVWL101T.TM_HKYOTEI) KEEP (DENSE_RANK FIRST ORDER BY NVL(TVWL101T.DD_HKYOTEI,0) DESC) TM_HKYOTEI  --引渡時刻 ");
                sql.AppendLine(" 		      ,MAX(TVWL101T.KB_EXTECARE) KB_EXTECARE                                              --ECARE ");
                sql.AppendLine(" 		      ,MAX(TVWL101T.MJ_DAISYAME) MJ_DAISYAME                                              --代車 ");
                sql.AppendLine(" 		      ,LISTAGG(TVWL101T.CD_MOKUTEKI,'/') WITHIN GROUP (ORDER BY TO_NUMBER(NVL(TVWL101T.CD_MOKUTEKI,'99'))) CD_MOKUTEKIS     --予約目的コード ");
                sql.AppendLine(" 		      ,LISTAGG(TVWL221M.KB_MOKUTEKI,'/') WITHIN GROUP (ORDER BY TO_NUMBER(NVL(TVWL101T.CD_MOKUTEKI,'99'))) KB_MOKUTEKIS     --予約目的分類 ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.DT_YOYAKU) DT_YOYAKU --予約日付 ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.TM_YOTEI) TM_YOTEI --予約時間 ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.KJ_DRIKUSIM) KJ_DRIKUSIM --代車_陸支名称 ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.KB_DNOSYASYU) KB_DNOSYASYU --代車_車種区分 ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.CD_DNOGYOTAID) CD_DNOGYOTAID --代車_業態コード ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.NO_DNOSEIRI) NO_DNOSEIRI --代車_整理番号 ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.KJ_HANTENPO ) KJ_HANTENPO ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.CD_TNTSC ) CD_TNTSC ");
                sql.AppendLine(" 		      ,MIN(TVWL101T.KJ_TANTO ) KJ_TANTO ");
                sql.AppendLine(" 		FROM TVWL101T ");
                sql.AppendLine("         LEFT JOIN TVWL221M ");
                sql.AppendLine("             ON TVWL101T.CD_HANBAITEN = TVWL221M.CD_HANBAITEN ");
                sql.AppendLine("           AND TVWL101T.CD_KAISYA = TVWL221M.CD_KAISYA ");
                sql.AppendLine(" 		   AND TVWL101T.CD_TENPO = TVWL221M.CD_TENPO ");
                sql.AppendLine(" 		   AND TVWL101T.CD_MOKUTEKI = TVWL221M.CD_MOKUTEKI ");
                sql.AppendLine(" 		 WHERE TVWL101T.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine(" 		   AND TVWL101T.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine(" 		   AND TVWL101T.CD_TENPO = :CD_TENPO ");
                if (displayMode == "1")
                {
                    if (yoyakuDtSt.Equals(yoyakuDtEd))
                    {
                        // 検索対象の開始と終了の日付が同日
                        sql.AppendLine(" 		   AND TVWL101T.DT_YOYAKU = :DT_YOYAKU ");
                    }
                    else
                    {
                        // 検索対象の開始と終了の日付が異なる
                        sql.AppendLine(" 		   AND (TVWL101T.DT_YOYAKU = :DT_YOYAKU_ST ");    // 開始日 以上
                        sql.AppendLine("                OR (TVWL101T.DT_YOYAKU > :DT_YOYAKU_ST AND TVWL101T.DT_YOYAKU < :DT_YOYAKU_ED) ");  // 開始日+1～終了日-1
                        sql.AppendLine("                OR TVWL101T.DT_YOYAKU = :DT_YOYAKU_ED) "); // 終了日 以下
                    }
                }
                else if (displayMode == "2")
                {
                    sql.AppendLine(" 		   AND TVWL101T.DT_YOYAKU >= :DT_YOYAKU1 ");
                    sql.AppendLine(" 		   AND TVWL101T.DT_YOYAKU <= :DT_YOYAKU2 ");
                    if (searchFlag == "1")
                    {
                        sql.AppendLine(" 		   AND (TVWL101T.KN_OKYAKUSE LIKE  :KN_OKYAKUSEME ||'%' ");
                        sql.AppendLine(" 		   OR TVWL101T.KN_OKYAKUME LIKE :KN_OKYAKUSEME ||'%' ");
                        sql.AppendLine(" 		   OR TVWL101T.KJ_OKYAKUM1 LIKE :KJ_OKYAKUM ||'%' ");
                        sql.AppendLine(" 		   OR TVWL101T.KJ_OKYAKUM2 LIKE :KJ_OKYAKUM ||'%' )");
                    }
                    else if (searchFlag == "2")
                    {
                        sql.AppendLine(" 		   AND TVWL101T.NO_NOSEIRI = :NO_NOSEIRI");
                    }
                }
                sql.AppendLine(" 		   AND TVWL101T.MJ_MOKUP IS NOT NULL ");
                sql.AppendLine(" 		   AND (TVWL101T.CD_NYUSYUKKO IS NULL ");
                sql.AppendLine(" 		    OR TVWL101T.CD_NYUSYUKKO IN ('1','2','10','12','14','23','24')) ");
                sql.AppendLine(" 		   AND TVWL101T.KB_DELETE = '0' ");
                sql.AppendLine(" 		   AND TVWL101T.CD_STATUS IN ('02', '03') ");
                sql.AppendLine(" 		 GROUP BY TVWL101T.CD_RTT ");
                sql.AppendLine(" 		 HAVING ");
                sql.AppendLine(" 		       0 < SUM(CASE WHEN TVWL101T.KB_LYOYAKU = '2' THEN 0 ELSE 1 END) "); // L予約が2だけのレコードを弾く。NULLも考慮。

                //削除済みの予約の場合は、グルーピング無し
                //CSVの場合は削除済みは取得対象外
                if (csvFlg != "1")
                {
                    sql.AppendLine(" 		UNION ALL");
                    sql.AppendLine(" 		SELECT TVWL101T.CD_YOYAKU CD_YOYAKU ");
                    sql.AppendLine(" 		      ,TO_CHAR(TVWL101T.CD_YOYAKU) CD_YOYAKUS     --複数予約ID ");
                    sql.AppendLine(" 			  ,TVWL101T.CD_MOKUTEKI CD_MOKUTEKI ");
                    sql.AppendLine(" 			  ,TVWL221M.KB_MOKUTEKI KB_MOKUTEKI ");
                    sql.AppendLine(" 		      ,TVWL101T.MJ_MOKUP MJ_MOKUP                 --予約目的 ");
                    sql.AppendLine(" 		      ,TVWL101T.CD_NYUSYUKKO CD_NYUSYUKKO         --入出庫区分 ");
                    sql.AppendLine(" 		      ,TVWL101T.DD_HKYOTEI DD_HKYOTEI             --引渡日付 ");
                    sql.AppendLine(" 		      ,TVWL101T.TM_HKYOTEI TM_HKYOTEI             --引渡時刻 ");
                    sql.AppendLine(" 		      ,TVWL101T.KB_EXTECARE KB_EXTECARE           --ECARE ");
                    sql.AppendLine(" 		      ,TVWL101T.MJ_DAISYAME MJ_DAISYAME           --代車 ");
                    sql.AppendLine(" 		      ,TVWL101T.CD_MOKUTEKI CD_MOKUTEKIS          --予約目的コード ");
                    sql.AppendLine(" 		      ,TVWL221M.KB_MOKUTEKI KB_MOKUTEKIS          --予約目的分類 ");
                    sql.AppendLine(" 		      ,TVWL101T.DT_YOYAKU DT_YOYAKU               --予約日付 ");
                    sql.AppendLine(" 		      ,TVWL101T.TM_YOTEI TM_YOTEI                 --予約時間 ");
                    sql.AppendLine(" 		      ,TVWL101T.KJ_DRIKUSIM KJ_DRIKUSIM           --代車_陸支名称 ");
                    sql.AppendLine(" 		      ,TVWL101T.KB_DNOSYASYU KB_DNOSYASYU         --代車_車種区分 ");
                    sql.AppendLine(" 		      ,TVWL101T.CD_DNOGYOTAID CD_DNOGYOTAID       --代車_業態コード ");
                    sql.AppendLine(" 		      ,TVWL101T.NO_DNOSEIRI NO_DNOSEIRI           --代車_整理番号 ");
                    sql.AppendLine(" 		      ,TVWL101T.KJ_HANTENPO KJ_HANTENPO ");
                    sql.AppendLine(" 		      ,TVWL101T.CD_TNTSC CD_TNTSC ");
                    sql.AppendLine(" 		      ,TVWL101T.KJ_TANTO KJ_TANTO ");
                    sql.AppendLine(" 		FROM TVWL101T ");
                    sql.AppendLine("         LEFT JOIN TVWL221M ");
                    sql.AppendLine("             ON TVWL101T.CD_HANBAITEN = TVWL221M.CD_HANBAITEN ");
                    sql.AppendLine("           AND TVWL101T.CD_KAISYA = TVWL221M.CD_KAISYA ");
                    sql.AppendLine(" 		   AND TVWL101T.CD_TENPO = TVWL221M.CD_TENPO ");
                    sql.AppendLine(" 		   AND TVWL101T.CD_MOKUTEKI = TVWL221M.CD_MOKUTEKI ");
                    sql.AppendLine(" 		 WHERE TVWL101T.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine(" 		   AND TVWL101T.CD_KAISYA = :CD_KAISYA ");
                    sql.AppendLine(" 		   AND TVWL101T.CD_TENPO = :CD_TENPO ");
                    if (displayMode == "1")
                    {
                        if (yoyakuDtSt.Equals(yoyakuDtEd))
                        {
                            // 検索対象の開始と終了の日付が同日
                            sql.AppendLine(" 		   AND TVWL101T.DT_YOYAKU = :DT_YOYAKU ");
                        }
                        else
                        {
                            // 検索対象の開始と終了の日付が異なる
                            sql.AppendLine(" 		   AND (TVWL101T.DT_YOYAKU = :DT_YOYAKU_ST ");    // 開始日＋開始時刻 以上
                            sql.AppendLine("                OR (TVWL101T.DT_YOYAKU > :DT_YOYAKU_ST AND TVWL101T.DT_YOYAKU < :DT_YOYAKU_ED) ");  // 開始日+1～終了日-1
                            sql.AppendLine("                OR TVWL101T.DT_YOYAKU = :DT_YOYAKU_ED) "); // 終了日 以下
                        }
                    }
                    else if (displayMode == "2")
                    {
                        sql.AppendLine(" 		   AND TVWL101T.DT_YOYAKU >= :DT_YOYAKU1 ");
                        sql.AppendLine(" 		   AND TVWL101T.DT_YOYAKU <= :DT_YOYAKU2 ");
                        if (searchFlag == "1")
                        {
                            sql.AppendLine(" 		   AND (TVWL101T.KN_OKYAKUSE LIKE :KN_OKYAKUSEME ||'%' ");
                            sql.AppendLine(" 		   OR TVWL101T.KN_OKYAKUME LIKE :KN_OKYAKUSEME ||'%' ");
                            sql.AppendLine(" 		   OR TVWL101T.KJ_OKYAKUM1 LIKE :KJ_OKYAKUM ||'%' ");
                            sql.AppendLine(" 		   OR TVWL101T.KJ_OKYAKUM2 LIKE :KJ_OKYAKUM ||'%' )");
                        }
                        else if (searchFlag == "2")
                        {
                            sql.AppendLine(" 		   AND TVWL101T.NO_NOSEIRI = :NO_NOSEIRI");
                        }
                    }
                    sql.AppendLine(" 		   AND TVWL101T.MJ_MOKUP IS NOT NULL ");
                    sql.AppendLine(" 		   AND (TVWL101T.CD_NYUSYUKKO IS NULL ");
                    sql.AppendLine(" 		    OR TVWL101T.CD_NYUSYUKKO IN ('1','2','10','12','14','23','24') ");
                    sql.AppendLine(" 		   AND TVWL101T.KB_DELETE = '0') ");
                    sql.AppendLine(" 		   AND TVWL101T.CD_STATUS  = '04' ");
                }
                sql.AppendLine(" 		) TVWL101TG ");
                sql.AppendLine("     ON TVWL101T.CD_YOYAKU = TVWL101TG.CD_YOYAKU ");
                sql.AppendLine("   LEFT JOIN ( ");
                sql.AppendLine("  SELECT  ");
                sql.AppendLine("      T01.CD_HANBAITEN  ");
                sql.AppendLine("    , T01.CD_KAISYA  ");
                sql.AppendLine("    , T01.CD_TENPO  ");
                sql.AppendLine("    , T01.CD_CSTMR  ");
                sql.AppendLine("    , T01.CD_VCL  ");
                sql.AppendLine("    , T01.CD_RTT      CD_RTUKE  ");
                sql.AppendLine("    , T01.DT_YOYAKU  ");
                sql.AppendLine("    , T01.TM_YOTEI  ");
                sql.AppendLine("     --その他ご用命  ");
                sql.AppendLine("    , REGEXP_REPLACE(NVL2(T21Y.GOYOMEI,T21Y.GOYOMEI || ',','') ||  NVL2(T21R.GOYOMEI,T21R.GOYOMEI || ',','') || NVL(T21T.GOYOMEI,''),'(,$|,,$)','') MJ_VALUE  ");
                sql.AppendLine("  FROM  ");
                sql.AppendLine("  (  ");
                sql.AppendLine("      SELECT  ");
                sql.AppendLine("          T101.CD_HANBAITEN,T101.CD_KAISYA,T101.CD_TENPO,T101.CD_CSTMR,T101.CD_VCL,T101.DT_YOYAKU,T101.TM_YOTEI,T101.CD_RTT  ");
                sql.AppendLine("      FROM    TVWL101T T101  ");
                sql.AppendLine("      WHERE  T101.CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("      AND  T101.CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("      AND T101.CD_TENPO = :CD_TENPO  ");
                if (displayMode == "1")
                {
                    if (yoyakuDtSt.Equals(yoyakuDtEd))
                    {
                        // 検索対象の開始と終了の日付が同日
                        sql.AppendLine("    AND T101.DT_YOYAKU = :DT_YOYAKU ");
                    }
                    else
                    {
                        // 検索対象の開始と終了の日付が異なる
                        sql.AppendLine("      AND (T101.DT_YOYAKU = :DT_YOYAKU_ST ");    // 開始日 以上
                        sql.AppendLine("      OR (T101.DT_YOYAKU > :DT_YOYAKU_ST AND T101.DT_YOYAKU < :DT_YOYAKU_ED) ");  // 開始日+1～終了日-1
                        sql.AppendLine("      OR T101.DT_YOYAKU = :DT_YOYAKU_ED) "); // 終了日 以下
                    }
                }
                else if (displayMode == "2")
                {
                    sql.AppendLine("        AND T101.DT_YOYAKU >= :DT_YOYAKU1 ");
                    sql.AppendLine("        AND T101.DT_YOYAKU <= :DT_YOYAKU2 ");
                }
                sql.AppendLine("      AND T101.CD_STATUS <> '04'  ");
                sql.AppendLine("      AND T101.KB_DELETE = '0'  ");
                sql.AppendLine("      GROUP BY  ");
                sql.AppendLine("          T101.CD_HANBAITEN,T101.CD_KAISYA,T101.CD_TENPO,T101.CD_CSTMR,T101.CD_VCL,T101.DT_YOYAKU,T101.TM_YOTEI,T101.CD_RTT  ");
                sql.AppendLine("  ) T01  ");
                sql.AppendLine("  /**** ご用命リスト ******/  ");
                sql.AppendLine("  --予約時のご用命の集計  ");
                sql.AppendLine("  LEFT JOIN  ");
                sql.AppendLine("   ( SELECT  ");
                sql.AppendLine("          T.CD_HANBAITEN , T.CD_KAISYA , T.CD_TENPO , T.CD_VCL,  T.CD_CSTMR , T.DT_YOYAKU , T.TM_YOTEI   ");
                sql.AppendLine("      ,   LISTAGG(REPLACE(T.MJ_VALUE,',','&#44;'),',') WITHIN GROUP (order by NVL(T.KB_GOYOMEI,'9') ,CASE WHEN NVL(T.CD_GOYOMEI,'0  ') = '0  ' THEN '999' ELSE T.CD_GOYOMEI END ,  T.CD_GYMELIST) GOYOMEI   ");
                sql.AppendLine("     FROM TVWL021T T   ");
                sql.AppendLine("     WHERE  ");
                sql.AppendLine("          T.CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("      AND T.CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("      AND T.CD_TENPO = :CD_TENPO  ");
                if (displayMode == "1")
                {
                    if (yoyakuDtSt.Equals(yoyakuDtEd))
                    {
                        // 検索対象の開始と終了の日付が同日
                        sql.AppendLine("    AND T.DT_YOYAKU = :DT_YOYAKU ");
                    }
                    else
                    {
                        // 検索対象の開始と終了の日付が異なる
                        sql.AppendLine("      AND (T.DT_YOYAKU = :DT_YOYAKU_ST ");    // 開始日 以上
                        sql.AppendLine("      OR (T.DT_YOYAKU > :DT_YOYAKU_ST AND T.DT_YOYAKU < :DT_YOYAKU_ED) ");  // 開始日+1～終了日-1
                        sql.AppendLine("      OR T.DT_YOYAKU = :DT_YOYAKU_ED) ");    // 終了日 以下
                    }
                }
                else if (displayMode == "2")
                {
                    sql.AppendLine("        AND T.DT_YOYAKU >= :DT_YOYAKU1 ");
                    sql.AppendLine("        AND T.DT_YOYAKU <= :DT_YOYAKU2 ");
                }
                sql.AppendLine("      AND T.CD_RTUKE  IS NULL --受付完了していない  ");
                sql.AppendLine("      AND T.CD_STATUS = '00'   ");
                sql.AppendLine("      AND T.CD_YOYAKU > 0  ");
                sql.AppendLine("      AND T.KB_DELRESERVE = '0'  ");
                sql.AppendLine("     GROUP BY T.CD_HANBAITEN, T.CD_KAISYA , T.CD_TENPO , T.CD_VCL,  T.CD_CSTMR , T.DT_YOYAKU , T.TM_YOTEI   ");
                sql.AppendLine("   ) T21Y  ");
                sql.AppendLine("  ON  T01.CD_HANBAITEN  = T21Y.CD_HANBAITEN  ");
                sql.AppendLine("  AND T01.CD_KAISYA  = T21Y.CD_KAISYA  ");
                sql.AppendLine("  AND T01.CD_TENPO   = T21Y.CD_TENPO  ");
                sql.AppendLine("  AND T01.CD_VCL     = T21Y.CD_VCL  ");
                sql.AppendLine("  AND T01.CD_CSTMR   = T21Y.CD_CSTMR  ");
                sql.AppendLine("  AND T01.DT_YOYAKU  = T21Y.DT_YOYAKU  ");
                sql.AppendLine("  AND T01.TM_YOTEI   = T21Y.TM_YOTEI  ");
                sql.AppendLine("  --来店通知受付完了前までご用命の集計  ");
                sql.AppendLine("  LEFT JOIN  ");
                sql.AppendLine("   (SELECT  ");
                sql.AppendLine("          T.CD_HANBAITEN , T.CD_KAISYA , T.CD_TENPO , T.CD_VCL,  T.CD_CSTMR   ");
                sql.AppendLine("      ,   TRUNC(T.DT_SAKUSEI) DD_SAKUSEI  ");
                sql.AppendLine("      ,   LISTAGG(REPLACE(T.MJ_VALUE,',','&#44;'),',') WITHIN GROUP (order by NVL(T.KB_GOYOMEI,'9') ,CASE WHEN NVL(T.CD_GOYOMEI,'0  ') = '0  ' THEN '999' ELSE T.CD_GOYOMEI END ,  T.CD_GYMELIST) GOYOMEI   ");
                sql.AppendLine("     FROM TVWL021T T   ");
                sql.AppendLine("     WHERE  ");
                sql.AppendLine("          T.CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("      AND T.CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("      AND T.CD_TENPO = :CD_TENPO  ");
                if (displayMode == "1")
                {
                    if (yoyakuDtSt.Equals(yoyakuDtEd))
                    {
                        // 検索対象の開始と終了の日付が同日
                        sql.AppendLine("    AND T.DT_YOYAKU = :DT_YOYAKU ");
                    }
                    else
                    {
                        // 検索対象の開始と終了の日付が異なる
                        sql.AppendLine("      AND (T.DT_YOYAKU = :DT_YOYAKU_ST ");    // 開始日 以上
                        sql.AppendLine("      OR (T.DT_YOYAKU > :DT_YOYAKU_ST AND T.DT_YOYAKU < :DT_YOYAKU_ED) ");  // 開始日+1～終了日-1
                        sql.AppendLine("      OR T.DT_YOYAKU = :DT_YOYAKU_ED)"); // 終了日 以下
                    }
                }
                else if (displayMode == "2")
                {
                    sql.AppendLine("        AND T.DT_YOYAKU >= :DT_YOYAKU1 ");
                    sql.AppendLine("        AND T.DT_YOYAKU <= :DT_YOYAKU2 ");
                }
                sql.AppendLine("      AND T.CD_STATUS     = '00'   ");
                sql.AppendLine("      AND  T.CD_YOYAKU     IS NULL  ");
                sql.AppendLine("      AND  T.CD_RTUKE      IS NULL --受付完了していない  ");
                sql.AppendLine("     GROUP BY T.CD_HANBAITEN , T.CD_KAISYA , T.CD_TENPO ,T.CD_CSTMR , T.CD_VCL , TRUNC(T.DT_SAKUSEI)  ");
                sql.AppendLine("   ) T21R  ");
                sql.AppendLine("  ON  T21R.CD_HANBAITEN  = T01.CD_HANBAITEN  ");
                sql.AppendLine("  AND T21R.CD_KAISYA  = T01.CD_KAISYA  ");
                sql.AppendLine("  AND T21R.CD_TENPO   = T01.CD_TENPO  ");
                sql.AppendLine("  AND T21R.CD_CSTMR   = T01.CD_CSTMR  ");
                sql.AppendLine("  AND T21R.CD_VCL     = T01.CD_VCL   ");
                sql.AppendLine("  AND TO_CHAR(T21R.DD_SAKUSEI,'YYYYMMDD') = T01.DT_YOYAKU  ");
                sql.AppendLine("  --受付受付後のご用命の集計  ");
                sql.AppendLine("  LEFT JOIN  ");
                sql.AppendLine("   (SELECT T.CD_HANBAITEN , T.CD_RTUKE , LISTAGG(REPLACE(T.MJ_VALUE,',','&#44;'),',') WITHIN GROUP (order by NVL(T.KB_GOYOMEI,'9') ,CASE WHEN NVL(T.CD_GOYOMEI,'0  ') = '0  ' THEN '999' ELSE T.CD_GOYOMEI END ,  T.CD_GYMELIST) GOYOMEI   ");
                sql.AppendLine("     FROM TVWL021T T   ");
                sql.AppendLine("     WHERE   ");
                sql.AppendLine("          T.CD_HANBAITEN = :CD_KAISYA  ");
                sql.AppendLine("      AND T.CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("      AND T.CD_TENPO = :CD_TENPO  ");
                if (displayMode == "1")
                {
                    if (yoyakuDtSt.Equals(yoyakuDtEd))
                    {
                        // 検索対象の開始と終了の日付が同日
                        sql.AppendLine("    AND T.DT_YOYAKU = :DT_YOYAKU ");
                    }
                    else
                    {
                        // 検索対象の開始と終了の日付が異なる
                        sql.AppendLine("      AND (T.DT_YOYAKU = :DT_YOYAKU_ST ");    // 開始日 以上
                        sql.AppendLine("      OR (T.DT_YOYAKU > :DT_YOYAKU_ST AND T.DT_YOYAKU < :DT_YOYAKU_ED) ");  // 開始日+1～終了日-1
                        sql.AppendLine("      OR T.DT_YOYAKU = :DT_YOYAKU_ED) "); // 終了日 以下
                    }
                }
                else if (displayMode == "2")
                {
                    sql.AppendLine("        AND T.DT_YOYAKU >= :DT_YOYAKU1 ");
                    sql.AppendLine("        AND T.DT_YOYAKU <= :DT_YOYAKU2 ");
                }
                sql.AppendLine("      AND T.CD_RTUKE IS NOT NULL  ");
                sql.AppendLine("     GROUP BY T.CD_HANBAITEN, T.CD_RTUKE   ");
                sql.AppendLine("   ) T21T  ");
                sql.AppendLine("  ON T01.CD_HANBAITEN = T21T.CD_HANBAITEN  ");
                sql.AppendLine(" AND T01.CD_RTT = T21T.CD_RTUKE  ");
                sql.AppendLine("  WHERE  ");
                sql.AppendLine("      T21Y.CD_KAISYA  IS NOT NULL  ");
                sql.AppendLine("  OR  T21R.CD_KAISYA  IS NOT NULL  ");
                sql.AppendLine("  OR  T21T.CD_RTUKE   IS NOT NULL  ");
                sql.AppendLine("   )TVWL242V  ");
                sql.AppendLine("     ON TVWL242V.CD_HANBAITEN = TVWL101T.CD_HANBAITEN ");
                sql.AppendLine("    AND TVWL242V.CD_KAISYA = TVWL101T.CD_KAISYA ");
                sql.AppendLine("    AND TVWL242V.CD_TENPO = TVWL101T.CD_TENPO ");
                sql.AppendLine("    AND TVWL242V.CD_CSTMR = TVWL101T.CD_CSTMR ");
                sql.AppendLine("    AND TVWL242V.CD_VCL = TVWL101T.CD_VCL ");
                sql.AppendLine("    AND TVWL242V.DT_YOYAKU = TVWL101T.DT_YOYAKU ");
                sql.AppendLine("    AND TVWL242V.TM_YOTEI = TVWL101T.TM_YOTEI ");

                sql.AppendLine("    LEFT JOIN ( ");
                sql.AppendLine("         SELECT CD_HANBAITEN ");
                sql.AppendLine("              , CD_KAISYA ");
                sql.AppendLine("              , CD_TENPO ");
                sql.AppendLine("              , CD_CSTMR ");
                sql.AppendLine("              , CD_VCL ");
                sql.AppendLine("              , DT_YOYAKU ");
                sql.AppendLine("              , TM_YOTEI ");
                sql.AppendLine("              , LISTAGG ( REPLACE (MJ_VALUE,',','&#44;'),',') WITHIN GROUP (order by NVL(KB_GOYOMEI,'9') , CASE WHEN NVL(CD_GOYOMEI,'0  ') = '0  ' THEN '999' ELSE CD_GOYOMEI END ,  CD_GYMELIST) AS MJ_VALUE ");
                sql.AppendLine("           FROM TVWL021T ");
                sql.AppendLine("          WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("            AND CD_YOYAKU IS NOT NULL ");
                sql.AppendLine("            AND CD_STATUS = '00' ");
                sql.AppendLine("            AND KB_DELRESERVE = '1' ");
                sql.AppendLine("          GROUP BY ");
                sql.AppendLine("                CD_HANBAITEN ");
                sql.AppendLine("              , CD_KAISYA ");
                sql.AppendLine("              , CD_TENPO ");
                sql.AppendLine("              , CD_CSTMR ");
                sql.AppendLine("              , CD_VCL ");
                sql.AppendLine("              , DT_YOYAKU ");
                sql.AppendLine("              , TM_YOTEI) T021DELRESERVE ");
                sql.AppendLine("      ON T021DELRESERVE.CD_HANBAITEN = TVWL101T.CD_HANBAITEN  ");
                sql.AppendLine("     AND T021DELRESERVE.CD_KAISYA = TVWL101T.CD_KAISYA  ");
                sql.AppendLine("     AND T021DELRESERVE.CD_TENPO = TVWL101T.CD_TENPO  ");
                sql.AppendLine("     AND T021DELRESERVE.CD_CSTMR = TVWL101T.CD_CSTMR  ");
                sql.AppendLine("     AND T021DELRESERVE.CD_VCL = TVWL101T.CD_VCL  ");
                sql.AppendLine("     AND T021DELRESERVE.DT_YOYAKU = TVWL101T.DT_YOYAKU  ");
                sql.AppendLine("     AND T021DELRESERVE.TM_YOTEI = TVWL101T.TM_YOTEI  ");

                sql.AppendLine("    LEFT JOIN ( ");
                sql.AppendLine("         SELECT CD_HANBAITEN ");
                sql.AppendLine("              , CD_KAISYA ");
                sql.AppendLine("              , CD_TENPO ");
                sql.AppendLine("              , CD_CSTMR ");
                sql.AppendLine("              , CD_VCL ");
                sql.AppendLine("              , CD_RTUKE ");
                sql.AppendLine("              , MAX(DT_YOYAKU) AS DT_YOYAKU ");
                sql.AppendLine("              , MAX(TM_YOTEI) AS TM_YOTEI ");
                sql.AppendLine("              , MAX(MJ_VALUE) AS MJ_VALUE ");
                sql.AppendLine("           FROM (  ");
                sql.AppendLine("    SELECT    ");
                sql.AppendLine("            T01.CD_HANBAITEN    ");
                sql.AppendLine("        ,   T01.CD_KAISYA    ");
                sql.AppendLine("        ,   T01.CD_TENPO    ");
                sql.AppendLine("        ,   T01.CD_CSTMR    ");
                sql.AppendLine("        ,   T01.CD_VCL    ");
                sql.AppendLine("        ,   T01.CD_RTT      CD_RTUKE    ");
                sql.AppendLine("        ,   T01.DT_YOYAKU    ");
                sql.AppendLine("        ,   T01.TM_YOTEI    ");
                sql.AppendLine("         --その他ご用命    ");
                sql.AppendLine("        , REGEXP_REPLACE(NVL2(T21Y.GOYOMEI,T21Y.GOYOMEI || ',','') ||  NVL2(T21R.GOYOMEI,T21R.GOYOMEI || ',','') || NVL(T21T.GOYOMEI,''),'(,$|,,$)','') MJ_VALUE    ");
                sql.AppendLine("    FROM    ");
                sql.AppendLine("    (    ");
                sql.AppendLine("        SELECT    ");
                sql.AppendLine("                T101.CD_HANBAITEN,T101.CD_KAISYA,T101.CD_TENPO,T101.CD_CSTMR,T101.CD_VCL,T101.DT_YOYAKU,T101.TM_YOTEI,T101.CD_RTT    ");
                sql.AppendLine("        FROM    TVWL101T T101    ");
                sql.AppendLine("        WHERE  T101.CD_HANBAITEN = :CD_HANBAITEN    ");
                sql.AppendLine("        AND  T101.CD_KAISYA = :CD_KAISYA    ");
                sql.AppendLine("        AND T101.CD_TENPO = :CD_TENPO    ");
                if (displayMode == "1")
                {
                    if (yoyakuDtSt.Equals(yoyakuDtEd))
                    {
                        // 検索対象の開始と終了の日付が同日
                        sql.AppendLine("    AND T101.DT_YOYAKU = :DT_YOYAKU ");
                    }
                    else
                    {
                        // 検索対象の開始と終了の日付が異なる
                        sql.AppendLine("      AND (T101.DT_YOYAKU = :DT_YOYAKU_ST ");    // 開始日 以上
                        sql.AppendLine("      OR (T101.DT_YOYAKU > :DT_YOYAKU_ST AND T101.DT_YOYAKU < :DT_YOYAKU_ED) ");  // 開始日+1～終了日-1
                        sql.AppendLine("      OR T101.DT_YOYAKU = :DT_YOYAKU_ED) "); // 終了日 以下
                    }
                }
                else if (displayMode == "2")
                {
                    sql.AppendLine("        AND T101.DT_YOYAKU >= :DT_YOYAKU1 ");
                    sql.AppendLine("        AND T101.DT_YOYAKU <= :DT_YOYAKU2 ");
                }
                sql.AppendLine("        AND T101.KB_DELETE = '0'    ");
                sql.AppendLine("        AND T101.CD_STATUS <> '04'    ");
                sql.AppendLine("        GROUP BY    ");
                sql.AppendLine("                T101.CD_HANBAITEN,T101.CD_KAISYA,T101.CD_TENPO,T101.CD_CSTMR,T101.CD_VCL,T101.DT_YOYAKU,T101.TM_YOTEI,T101.CD_RTT    ");
                sql.AppendLine("    ) T01    ");
                sql.AppendLine("    /**** ご用命リスト ******/    ");
                sql.AppendLine("    --予約時のご用命の集計    ");
                sql.AppendLine("    LEFT JOIN    ");
                sql.AppendLine("     ( SELECT    ");
                sql.AppendLine("                T.CD_HANBAITEN , T.CD_KAISYA , T.CD_TENPO , T.CD_VCL,  T.CD_CSTMR , T.DT_YOYAKU , T.TM_YOTEI     ");
                sql.AppendLine("            ,   LISTAGG(REPLACE(T.MJ_VALUE,',','&#44;'),',') WITHIN GROUP (order by NVL(T.KB_GOYOMEI,'9') ,CASE WHEN NVL(T.CD_GOYOMEI,'0  ') = '0  ' THEN '999' ELSE T.CD_GOYOMEI END ,  T.CD_GYMELIST) GOYOMEI     ");
                sql.AppendLine("       FROM TVWL021T T     ");
                sql.AppendLine("       WHERE    ");
                sql.AppendLine("            T.CD_HANBAITEN = :CD_HANBAITEN    ");
                sql.AppendLine("        AND T.CD_KAISYA = :CD_KAISYA    ");
                sql.AppendLine("        AND T.CD_TENPO = :CD_TENPO    ");
                if (displayMode == "1")
                {
                    if (yoyakuDtSt.Equals(yoyakuDtEd))
                    {
                        // 検索対象の開始と終了の日付が同日
                        sql.AppendLine("    AND T.DT_YOYAKU = :DT_YOYAKU ");
                    }
                    else
                    {
                        // 検索対象の開始と終了の日付が異なる
                        sql.AppendLine("      AND (T.DT_YOYAKU = :DT_YOYAKU_ST");    // 開始日 以上
                        sql.AppendLine("      OR (T.DT_YOYAKU > :DT_YOYAKU_ST AND T.DT_YOYAKU < :DT_YOYAKU_ED) ");  // 開始日+1～終了日-1
                        sql.AppendLine("      OR T.DT_YOYAKU = :DT_YOYAKU_ED) "); // 終了日 以下
                    }
                }
                else if (displayMode == "2")
                {
                    sql.AppendLine("        AND T.DT_YOYAKU >= :DT_YOYAKU1 ");
                    sql.AppendLine("        AND T.DT_YOYAKU <= :DT_YOYAKU2 ");
                }
                sql.AppendLine("        AND T.CD_RTUKE  IS NULL --受付完了していない    ");
                sql.AppendLine("        AND T.CD_STATUS = '00'     ");
                sql.AppendLine("        AND T.CD_YOYAKU > 0    ");
                sql.AppendLine("        AND T.KB_DELRESERVE = '0'    ");
                sql.AppendLine("       GROUP BY T.CD_HANBAITEN , T.CD_KAISYA , T.CD_TENPO , T.CD_VCL,  T.CD_CSTMR , T.DT_YOYAKU , T.TM_YOTEI     ");
                sql.AppendLine("     ) T21Y    ");
                sql.AppendLine("    ON  T01.CD_HANBAITEN  = T21Y.CD_HANBAITEN    ");
                sql.AppendLine("    AND T01.CD_KAISYA  = T21Y.CD_KAISYA    ");
                sql.AppendLine("    AND T01.CD_TENPO   = T21Y.CD_TENPO    ");
                sql.AppendLine("    AND T01.CD_VCL     = T21Y.CD_VCL    ");
                sql.AppendLine("    AND T01.CD_CSTMR   = T21Y.CD_CSTMR    ");
                sql.AppendLine("    AND T01.DT_YOYAKU  = T21Y.DT_YOYAKU    ");
                sql.AppendLine("    AND T01.TM_YOTEI   = T21Y.TM_YOTEI    ");
                sql.AppendLine("  --来店通対?受付完了前までご用命の集計  ");
                sql.AppendLine("  LEFT JOIN  ");
                sql.AppendLine("   (SELECT  ");
                sql.AppendLine("          T.CD_HANBAITEN , T.CD_KAISYA , T.CD_TENPO , T.CD_VCL,  T.CD_CSTMR   ");
                sql.AppendLine("      ,   TRUNC(T.DT_SAKUSEI) DD_SAKUSEI  ");
                sql.AppendLine("      ,   LISTAGG(REPLACE(T.MJ_VALUE,',','&#44;'),',') WITHIN GROUP (order by NVL(T.KB_GOYOMEI,'9') ,CASE WHEN NVL(T.CD_GOYOMEI,'0  ') = '0  ' THEN '999' ELSE T.CD_GOYOMEI END ,  T.CD_GYMELIST) GOYOMEI   ");
                sql.AppendLine("    FROM TVWL021T T   ");
                sql.AppendLine("    WHERE  ");
                sql.AppendLine("          T.CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("      AND T.CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("      AND T.CD_TENPO = :CD_TENPO  ");
                if (displayMode == "1")
                {
                    if (yoyakuDtSt.Equals(yoyakuDtEd))
                    {
                        // 検索対象の開始と終了の日付が同日
                        sql.AppendLine("    AND T.DT_YOYAKU = :DT_YOYAKU ");
                    }
                    else
                    {
                        // 検索対象の開始と終了の日付が異なる
                        sql.AppendLine("      AND (T.DT_YOYAKU = :DT_YOYAKU_ST ");    // 開始日 以上
                        sql.AppendLine("      OR (T.DT_YOYAKU > :DT_YOYAKU_ST AND T.DT_YOYAKU < :DT_YOYAKU_ED) ");  // 開始日+1～終了日-1
                        sql.AppendLine("      OR T.DT_YOYAKU = :DT_YOYAKU_ED) "); // 終了日 以下
                    }
                }
                else if (displayMode == "2")
                {
                    sql.AppendLine("        AND T.DT_YOYAKU >= :DT_YOYAKU1 ");
                    sql.AppendLine("        AND T.DT_YOYAKU <= :DT_YOYAKU2 ");
                }
                sql.AppendLine("     AND T.CD_STATUS     = '00'   ");
                sql.AppendLine("     AND  T.CD_YOYAKU     IS NULL  ");
                sql.AppendLine("     AND  T.CD_RTUKE      IS NULL --受付完了していない  ");
                sql.AppendLine("    GROUP BY T.CD_HANBAITEN , T.CD_KAISYA , T.CD_TENPO ,T.CD_CSTMR , T.CD_VCL , TRUNC(T.DT_SAKUSEI)  ");
                sql.AppendLine("   ) T21R  ");
                sql.AppendLine("  ON  T21R.CD_HANBAITEN  = T01.CD_HANBAITEN  ");
                sql.AppendLine("  AND T21R.CD_KAISYA  = T01.CD_KAISYA  ");
                sql.AppendLine("  AND T21R.CD_TENPO   = T01.CD_TENPO  ");
                sql.AppendLine("  AND T21R.CD_CSTMR   = T01.CD_CSTMR  ");
                sql.AppendLine("  AND T21R.CD_VCL     = T01.CD_VCL   ");
                sql.AppendLine("  AND TO_CHAR(T21R.DD_SAKUSEI,'YYYYMMDD') = T01.DT_YOYAKU  ");
                sql.AppendLine("  --受付受付後のご用命の集計  ");
                sql.AppendLine("  LEFT JOIN  ");
                sql.AppendLine("   (SELECT T.CD_HANBAITEN , T.CD_RTUKE , LISTAGG(REPLACE(T.MJ_VALUE,',','&#44;'),',') WITHIN GROUP (order by NVL(T.KB_GOYOMEI,'9') ,CASE WHEN NVL(T.CD_GOYOMEI,'0  ') = '0  ' THEN '999' ELSE T.CD_GOYOMEI END ,  T.CD_GYMELIST) GOYOMEI   ");
                sql.AppendLine("    FROM TVWL021T T   ");
                sql.AppendLine("    WHERE   ");
                sql.AppendLine("          T.CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("      AND T.CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("      AND T.CD_TENPO = :CD_TENPO  ");
                if (displayMode == "1")
                {
                    if (yoyakuDtSt.Equals(yoyakuDtEd))
                    {
                        // 検索対象の開始と終了の日付が同日
                        sql.AppendLine("    AND T.DT_YOYAKU = :DT_YOYAKU ");
                    }
                    else
                    {
                        // 検索対象の開始と終了の日付が異なる
                        sql.AppendLine("      AND (T.DT_YOYAKU = :DT_YOYAKU_ST");    // 開始日 以上
                        sql.AppendLine("      OR (T.DT_YOYAKU > :DT_YOYAKU_ST AND T.DT_YOYAKU < :DT_YOYAKU_ED) ");  // 開始日+1～終了日-1
                        sql.AppendLine("      OR T.DT_YOYAKU = :DT_YOYAKU_ED) "); // 終了日 以下
                    }
                }
                else if (displayMode == "2")
                {
                    sql.AppendLine("        AND T.DT_YOYAKU >= :DT_YOYAKU1 ");
                    sql.AppendLine("        AND T.DT_YOYAKU <= :DT_YOYAKU2 ");
                }
                sql.AppendLine("      AND T.CD_RTUKE IS NOT NULL  ");
                sql.AppendLine("    GROUP BY T.CD_HANBAITEN, T.CD_RTUKE   ");
                sql.AppendLine("   ) T21T  ");
                sql.AppendLine("  ON T01.CD_HANBAITEN = T21T.CD_HANBAITEN  ");
                sql.AppendLine("  AND T01.CD_RTT = T21T.CD_RTUKE  ");
                sql.AppendLine("    WHERE    ");
                sql.AppendLine("        T21Y.CD_KAISYA  IS NOT NULL    ");
                sql.AppendLine("    OR  T21R.CD_KAISYA  IS NOT NULL    ");
                sql.AppendLine("    OR  T21T.CD_RTUKE   IS NOT NULL    ");
                sql.AppendLine("    )TVWL242V    ");
                sql.AppendLine("          GROUP BY ");
                sql.AppendLine("                CD_HANBAITEN ");
                sql.AppendLine("              , CD_KAISYA ");
                sql.AppendLine("              , CD_TENPO ");
                sql.AppendLine("              , CD_CSTMR ");
                sql.AppendLine("              , CD_VCL ");
                sql.AppendLine("              , CD_RTUKE) V242RTT ");
                sql.AppendLine("      ON V242RTT.CD_HANBAITEN = TVWL101T.CD_HANBAITEN  ");
                sql.AppendLine("     AND V242RTT.CD_KAISYA = TVWL101T.CD_KAISYA  ");
                sql.AppendLine("     AND V242RTT.CD_TENPO = TVWL101T.CD_TENPO  ");
                sql.AppendLine("     AND V242RTT.CD_CSTMR = TVWL101T.CD_CSTMR  ");
                sql.AppendLine("     AND V242RTT.CD_VCL = TVWL101T.CD_VCL  ");
                sql.AppendLine("     AND V242RTT.CD_RTUKE = TVWL101T.CD_RTT  ");

                sql.AppendLine("   LEFT JOIN TVWL013T ");
                sql.AppendLine("     ON TVWL013T.CD_HANBAITEN = TVWL101T.CD_HANBAITEN ");
                sql.AppendLine("    AND TVWL013T.CD_VCL = TVWL101T.CD_VCL ");
                sql.AppendLine("    AND TVWL013T.CD_CSTMR = TVWL101T.CD_CSTMR ");
                sql.AppendLine("    AND TVWL013T.KB_ZOKUGARA = '0' ");
                sql.AppendLine("   LEFT JOIN TVWL010T MEIGI ");
                sql.AppendLine("     ON MEIGI.CD_HANBAITEN = TVWL013T.CD_HANBAITEN ");
                sql.AppendLine("    AND MEIGI.CD_CSTMR = TVWL013T.CD_CSTMR ");
                sql.AppendLine("   LEFT JOIN TVWL010T SIYOSYA ");
                sql.AppendLine("     ON SIYOSYA.CD_HANBAITEN = TVWL013T.CD_HANBAITEN ");
                sql.AppendLine("    AND SIYOSYA.CD_CSTMR = TVWL013T.CD_KANRENCSTMR ");
                sql.AppendLine("   LEFT JOIN TVWL011T ");
                sql.AppendLine("     ON TVWL011T.CD_HANBAITEN = TVWL101T.CD_HANBAITEN ");
                sql.AppendLine("    AND TVWL011T.CD_VCL = TVWL101T.CD_VCL ");
                sql.AppendLine("    AND TVWL011T.CD_CSTMR = TVWL101T.CD_CSTMR ");
                sql.AppendLine("   LEFT JOIN TVWL105M ");
                sql.AppendLine("     ON TVWL101T.CD_HANBAITEN = TVWL105M.CD_HANBAITEN ");
                sql.AppendLine("    AND TVWL101T.CD_KAISYA = TVWL105M.CD_KAISYA ");
                sql.AppendLine("    AND TVWL101T.CD_TENPO = TVWL105M.CD_TENPO ");
                sql.AppendLine("    AND TVWL101TG.CD_NYUSYUKKO = TVWL105M.CD_NYUSYUKKO ");
                sql.AppendLine("   LEFT JOIN ( ");
                sql.AppendLine("  SELECT  ");
                sql.AppendLine("      T.CD_HANBAITEN  ");
                sql.AppendLine("    , T.CD_KAISYA  ");
                sql.AppendLine("    , T.CD_TENPO  ");
                sql.AppendLine("    , T.CD_SYAIN  ");
                sql.AppendLine("    , CASE M003.MJ_SETVALUE  ");
                sql.AppendLine("       WHEN '1' THEN  REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')  ");
                sql.AppendLine("       WHEN '0' THEN REGEXP_REPLACE(T.KJ_SYAINMEI , '　','')  ");
                sql.AppendLine("       ELSE  REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')  ");
                sql.AppendLine("      END SYAINSEIYAKU  ");
                sql.AppendLine("    FROM  ");
                sql.AppendLine("     (  ");
                sql.AppendLine("       SELECT  ");
                sql.AppendLine("         S244.CD_HANBAITEN  ");
                sql.AppendLine("       , S244.CD_KAISYA  ");
                sql.AppendLine("       , S244.CD_SYOZOTEN AS CD_TENPO  ");
                sql.AppendLine("       , S244.CD_SYAIN  ");
                sql.AppendLine("       , S244.KJ_SYAINMEI  ");
                sql.AppendLine("       , S244.DD_TAISYOKU  ");
                sql.AppendLine("       , '0' KB_SAKUSEISYS  ");
                sql.AppendLine("       FROM  ");
                sql.AppendLine("        TBV0214M S244  ");
                sql.AppendLine("        WHERE S244.CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("        AND S244.CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("        AND S244.CD_SYOZOTEN = :CD_TENPO  ");
                sql.AppendLine("       UNION ALL  ");
                sql.AppendLine("       SELECT  ");
                sql.AppendLine("         M222.CD_HANBAITEN  ");
                sql.AppendLine("       , M222.CD_KAISYA  ");
                sql.AppendLine("       , M222.CD_TENPO  ");
                sql.AppendLine("       , M222.CD_SYAIN  ");
                sql.AppendLine("       , M222.KJ_SYAINMEI  ");
                sql.AppendLine("       , M222.DD_TAISYOKU  ");
                sql.AppendLine("       , '1' KB_SAKUSEISYS  ");
                sql.AppendLine("       FROM  ");
                sql.AppendLine("        TVWL222M M222  ");
                sql.AppendLine("        WHERE M222.CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("        AND M222.CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("        AND M222.CD_TENPO = :CD_TENPO  ");
                sql.AppendLine("       AND NOT EXISTS  ");
                sql.AppendLine("        (  ");
                sql.AppendLine("          SELECT *  ");
                sql.AppendLine("          FROM  ");
                sql.AppendLine("            TBV0214M S244  ");
                sql.AppendLine("          WHERE  ");
                sql.AppendLine("          S244.CD_HANBAITEN = M222.CD_HANBAITEN  ");
                sql.AppendLine("          AND S244.CD_KAISYA = M222.CD_KAISYA  ");
                sql.AppendLine("          AND S244.CD_SYAIN = M222.CD_SYAIN  ");
                sql.AppendLine("          AND S244.CD_SYOZOTEN = M222.CD_TENPO -- 店舗違いは重複に含めない  ");
                sql.AppendLine("        )  ");
                sql.AppendLine("     ) T  ");
                sql.AppendLine("    LEFT JOIN  ");
                sql.AppendLine("     TVWL223M M223  ");
                sql.AppendLine("    ON  ");
                sql.AppendLine("        T.CD_HANBAITEN = M223.CD_HANBAITEN  ");
                sql.AppendLine("    AND T.CD_KAISYA = M223.CD_KAISYA  ");
                sql.AppendLine("    AND T.CD_TENPO = M223.CD_TENPO  ");
                sql.AppendLine("    AND T.CD_SYAIN = M223.CD_SYAIN  ");
                sql.AppendLine("    LEFT JOIN  ");
                sql.AppendLine("     TVWL231M M231  ");
                sql.AppendLine("    ON  ");
                sql.AppendLine("        M223.CD_HANBAITEN = M231.CD_HANBAITEN  ");
                sql.AppendLine("    AND M223.CD_KAISYA = M231.CD_KAISYA  ");
                sql.AppendLine("    AND M223.CD_TENPO  = M231.CD_TENPO  ");
                sql.AppendLine("    AND M223.CD_YAKUSYOKU = M231.CD_YAKUSYOKU  ");
                sql.AppendLine("    LEFT JOIN   ");
                sql.AppendLine("     TVWL003M M003  ");
                sql.AppendLine("    ON  ");
                sql.AppendLine("        M231.CD_HANBAITEN = M003.CD_HANBAITEN  ");
                sql.AppendLine("    AND M231.CD_KAISYA = M003.CD_KAISYA  ");
                sql.AppendLine("    AND M231.CD_TENPO  = M003.CD_TENPO  ");
                sql.AppendLine("    AND M003.CD_SETTING='0049'  ");
                sql.AppendLine("  ) TVWL224V  ");
                sql.AppendLine("     ON TVWL101T.CD_HANBAITEN = TVWL224V.CD_HANBAITEN ");
                sql.AppendLine("    AND TVWL101T.CD_KAISYA = TVWL224V.CD_KAISYA ");
                sql.AppendLine("    AND TVWL101T.CD_TENPO = TVWL224V.CD_TENPO ");
                sql.AppendLine("    AND TVWL101T.CD_TNTSC = TVWL224V.CD_SYAIN ");

                // おもてなし-926 対応 役職名をSC固定ではなく役職マスタより取得 ST
                // ペア表示は現状行っていない為取得しないように合わせて修正
                // sql.AppendLine("   LEFT JOIN TVWL224V PAIR ");
                // sql.AppendLine("     ON TVWL224V.CD_KAISYA = PAIR.CD_KAISYA ");
                // sql.AppendLine("    AND TVWL224V.CD_TENPO = PAIR.CD_TENPO ");
                // sql.AppendLine("    AND TVWL224V.CD_PEASYAIN = PAIR.CD_SYAIN ");
                // おもてなし-926 対応 役職名をSC固定ではなく役職マスタより取得 ED

                sql.AppendLine("  LEFT JOIN TBV0201M TVWL243S");
                sql.AppendLine("    ON TVWL243S.CD_HANBAITEN = MEIGI.CD_HANBAITEN");
                sql.AppendLine("   AND TVWL243S.CD_KAISYA = MEIGI.CD_KAISYA");
                sql.AppendLine("   AND TVWL243S.CD_TENPO = MEIGI.CD_STAFFTEN");
                sql.AppendLine("  LEFT JOIN TBAZ001M T1  ");
                sql.AppendLine("    ON  TVWL101T.CD_HANBAITEN =  T1.CD_HANBAITEN  ");
                sql.AppendLine("    AND  TVWL101T.CD_KAISYA =  T1.CD_KAISYA  ");
                sql.AppendLine("    AND  TVWL101T.CD_OKYAKU = T1.CD_OKYAKU  ");
                sql.AppendLine("  ORDER BY CASE WHEN TVWL101T.CD_STATUS = '04' THEN 1 ");
                sql.AppendLine("                ELSE 0 ");
                sql.AppendLine("           END ");
                sql.AppendLine("         , TVWL101TG.DT_YOYAKU ");
                sql.AppendLine("         , TVWL101TG.TM_YOTEI ");
                sql.AppendLine("         , TVWL101T.KN_OKYAKUSE ");
                sql.AppendLine("         , TVWL101T.KN_OKYAKUME ");
                sql.AppendLine("         , TVWL101T.CD_YOYAKU ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                if (displayMode == "1")
                {
                    // SQL作成中にパラメータを設定済
                }
                else if (displayMode == "2")
                {
                    DateTime yoyskuDate = DateTime.Parse(yoyakuDtSt);
                    DateTime startDate = yoyskuDate.AddMonths(-1);
                    DateTime endDate = yoyskuDate.AddMonths(1);
                    command.Add(":DT_YOYAKU1", startDate.ToString("yyyyMMdd"));
                    command.Add(":DT_YOYAKU2", endDate.ToString("yyyyMMdd"));
                    if (searchFlag == "1")
                    {
                        command.Add(":KN_OKYAKUSEME", searchTextKn);
                        command.Add(":KJ_OKYAKUM", searchText);
                    }
                    else if (searchFlag == "2")
                    {
                        command.Add(":NO_NOSEIRI", searchText);
                    }
                }

                // 実行
                this.Fill(dt, command);

            }

            var list = new List<SC9L10101DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }


        /// <summary>
        /// 来店予定リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDtSt">予約年月日開始</param>
        /// <returns>来店予定リスト</returns>
        public List<SC9L10101DTO> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDtSt)
        {
            DataTable dt = new DataTable();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("  SELECT  ");
                sql.AppendLine("  TVWL101T.CD_YOYAKU  ");
                sql.AppendLine("  ,TVWL101TG.DT_YOYAKU  ");
                sql.AppendLine("  ,TVWL101TG.TM_YOTEI  ");
                sql.AppendLine("  ,MEIGI.KN_OKYAKUSE AS KN_OKYAKUSE_M  ");
                sql.AppendLine("  ,MEIGI.KN_OKYAKUME AS KN_OKYAKUME_M  ");
                sql.AppendLine("  ,MEIGI.KJ_OKYAKUM AS KJ_OKYAKUM_M  ");
                sql.AppendLine("  ,SIYOSYA.KN_OKYAKUSE AS KN_OKYAKUSE_S  ");
                sql.AppendLine("  ,SIYOSYA.KN_OKYAKUME AS KN_OKYAKUME_S  ");
                sql.AppendLine("  ,SIYOSYA.KJ_OKYAKUM AS KJ_OKYAKUM_S  ");
                sql.AppendLine("  ,TVWL101T.MJ_SIYOSYA  ");
                sql.AppendLine("  ,TVWL011T.KJ_RIKUSIM  ");
                sql.AppendLine("  ,TVWL011T.KB_NOSYASYU  ");
                sql.AppendLine("  ,TVWL011T.CD_NOGYOTAI  ");
                sql.AppendLine("  ,TVWL011T.CD_NOGYOTAID  ");
                sql.AppendLine("  ,TVWL011T.NO_NOSEIRI  ");
                sql.AppendLine("  ,TVWL011T.MJ_SYAMEI  ");
                sql.AppendLine("  ,TVWL011T.MJ_COLOR AS KJ_COLOR  ");
                sql.AppendLine("  ,TVWL101TG.CD_MOKUTEKI  ");
                sql.AppendLine("  ,TVWL101TG.KB_MOKUTEKI  ");
                sql.AppendLine("  ,TVWL101TG.MJ_MOKUP  ");
                sql.AppendLine("  ,TRIM(TVWL101TG.CD_NYUSYUKKO) AS CD_NYUSYUKKO  ");
                sql.AppendLine("  ,TVWL105M.MJ_NYUSYUKKO  ");
                sql.AppendLine("  ,TVWL101TG.MJ_DAISYAME  ");
                sql.AppendLine("  ,TVWL011T.CD_HANTENPO  ");
                sql.AppendLine("  ,TVWL101TG.KJ_HANTENPO  ");
                sql.AppendLine("  ,TVWL101TG.CD_TNTSC  ");
                sql.AppendLine("  ,TVWL224V.SYAINSEIYAKU AS KJ_TANTO  ");
                sql.AppendLine("  ,TVWL101T.KJ_MEKA  ");
                sql.AppendLine("  ,T1.DD_SEINEN AS DD_SEINEN  ");
                sql.AppendLine("  --誕生日  ");
                sql.AppendLine("  ,(  ");
                sql.AppendLine("      SELECT  ");
                sql.AppendLine("          MJ_ZYUYOMEM  ");
                sql.AppendLine("      FROM  ");
                sql.AppendLine("          TBTEC00G T2  ");
                sql.AppendLine("      WHERE  ");
                sql.AppendLine("          T2.CD_HANBAITEN = TVWL101T.CD_HANBAITEN  ");
                sql.AppendLine("      AND T2.CD_KAISYA = TVWL101T.CD_KAISYA  ");
                sql.AppendLine("      AND T2.CD_OKYAKU = TVWL101T.CD_OKYAKU  ");
                sql.AppendLine("      ORDER BY  ");
                sql.AppendLine("           DT_KOSIN DESC FETCH FIRST 1 ROWS ONLY  ");
                sql.AppendLine("  ) AS MJ_ZYUYOMEM  ");
                sql.AppendLine("  --重要メモ  ");
                sql.AppendLine("  ,TVWL101T.KJ_SYARYOPOINT  ");
                sql.AppendLine("  --車両位置  ");
                sql.AppendLine("  ,TVWL101T.KJ_BUNRUI  ");
                sql.AppendLine("  --顧客分類  ");
                sql.AppendLine("  ,TVWL101T.NU_SOUKOUKM  ");
                sql.AppendLine("  --走行キロ  ");
                sql.AppendLine("  ,TVWL101T.DD_SGYOST  ");
                sql.AppendLine("  --作業開始年月日  ");
                sql.AppendLine("  ,TVWL101T.TM_SGYOST  ");
                sql.AppendLine("  --作業開始時間  ");
                sql.AppendLine("  ,TVWL101T.DD_SGYOED  ");
                sql.AppendLine("  --作業終了年月日  ");
                sql.AppendLine("  ,TVWL101T.TM_SGYOED  ");
                sql.AppendLine("  --作業終了時間  ");
                sql.AppendLine("  ,TVWL101T.CD_DNORIKUSI  ");
                sql.AppendLine("  --代車_陸支コード  ");
                sql.AppendLine("  ,TVWL101T.DT_SYUKOYT  ");
                sql.AppendLine("  --出庫予定日時  ");
                sql.AppendLine("  ,TVWL101T.CD_DNOGYOTAI  ");
                sql.AppendLine("  --代車業態コード  ");
                sql.AppendLine("  ,TVWL101T.KB_SENSHA  ");
                sql.AppendLine("  --洗車区分  ");
                sql.AppendLine("  ,MEIGI.KB_SEX  ");
                sql.AppendLine("  --性別  ");
                sql.AppendLine("  ,MEIGI.KB_LTC  ");
                sql.AppendLine("  --LTCフラグ  ");
                sql.AppendLine("  ,TVWL011T.KB_SYRYSKBT  ");
                sql.AppendLine("  --車両識別区分  ");
                sql.AppendLine("  ,(  ");
                sql.AppendLine("      SELECT  ");
                sql.AppendLine("          COUNT(1)  ");
                sql.AppendLine("      FROM  ");
                sql.AppendLine("          TVWL012T  ");
                sql.AppendLine("      WHERE  ");
                sql.AppendLine("          TVWL012T.CD_HANBAITEN = TVWL101T.CD_HANBAITEN  ");
                sql.AppendLine("      AND TVWL012T.CD_KAISYA = TVWL101T.CD_KAISYA  ");
                sql.AppendLine("      AND TVWL012T.CD_TENPO = TVWL101T.CD_TENPO  ");
                sql.AppendLine("      AND TVWL012T.CD_VCL = TVWL101T.CD_VCL  ");
                sql.AppendLine("      AND TVWL012T.CD_CSTMR = TVWL101T.CD_CSTMR  ");
                sql.AppendLine("  ) AS KB_RYUI  ");
                sql.AppendLine("  ,  ");
                sql.AppendLine("  -- TVWL242V からの情報（修正済み）  ");
                sql.AppendLine("  CASE  ");
                sql.AppendLine("      WHEN LENGTH(REGEXP_REPLACE(NVL2(T42.MJ_SNTAGYME, T42.MJ_SNTAGYME || ',', '') || NVL2(T43.MJ_SNTAGYME, T43.MJ_SNTAGYME || ',', '') || NVL(T44.MJ_SNTAGYME, ''), '(,$|,,$)', '')) > 0 THEN '1'  ");
                sql.AppendLine("      ELSE '0'  ");
                sql.AppendLine("  END AS KB_GOYOMEI  ");
                sql.AppendLine("  ,  ");
                sql.AppendLine("  -- TVWL022T からのKB_TRANSFER  ");
                sql.AppendLine("  (  ");
                sql.AppendLine("      SELECT  ");
                sql.AppendLine("          COUNT(1)  ");
                sql.AppendLine("      FROM  ");
                sql.AppendLine("          TVWL022T T22  ");
                sql.AppendLine("      WHERE  ");
                sql.AppendLine("          T22.CD_YOYAKU = TVWL101T.CD_YOYAKU  ");
                sql.AppendLine("      AND (  ");
                sql.AppendLine("              TVWL101T.CD_STATUS <> '03'  ");
                sql.AppendLine("          -- 退店していない場合  ");
                sql.AppendLine("      AND T22.CD_STATUS = '00'  ");
                sql.AppendLine("          -- 未完了 ※期間指定の場合は、通知期間内  ");
                sql.AppendLine("          )  ");
                sql.AppendLine("  ) AS KB_TRANSFER  ");
                sql.AppendLine("  ,  ");
                sql.AppendLine("  -- TVWL101TG からの追加情報  ");
                sql.AppendLine("  TVWL101TG.KB_EXTECARE  ");
                sql.AppendLine("  ,TVWL101T.CD_VCL  ");
                sql.AppendLine("  ,TVWL101T.CD_CSTMR  ");
                sql.AppendLine("  ,TVWL101T.CD_RTT  ");
                sql.AppendLine("  ,TVWL101T.CD_TODOID  ");
                sql.AppendLine("  ,TVWL101T.KB_EXTBIRTH  ");
                sql.AppendLine("  ,TVWL101T.KB_LYOYAKU  ");
                sql.AppendLine("  ,TVWL101T.CD_STATUS  ");
                sql.AppendLine("  ,TVWL101T.DD_SYKNMANR  ");
                sql.AppendLine("  ,TVWL101T.DD_SYODOTOR  ");
                sql.AppendLine("  ,TVWL101T.NO_TEL  ");
                sql.AppendLine("  ,TVWL101TG.DD_HKYOTEI  ");
                sql.AppendLine("  ,TVWL101TG.TM_HKYOTEI  ");
                sql.AppendLine("  ,MEIGI.KJ_KYAYOBI1  ");
                sql.AppendLine("  ,MEIGI.KJ_KYAYOBI2  ");
                sql.AppendLine("  ,MEIGI.KB_KYAKUZOKUSEI  ");
                sql.AppendLine("  ,MEIGI.CD_STAFFTEN CD_TANTENPO  ");
                sql.AppendLine("  ,TBV0201M.KJ_TENTANMS KJ_TANTENPO  ");
                sql.AppendLine("  ,TVWL101T.DT_KOSIN  ");
                sql.AppendLine("  ,TVWL101TG.CD_YOYAKUS  ");
                sql.AppendLine("  ,TVWL101TG.CD_MOKUTEKIS  ");
                sql.AppendLine("  ,TVWL101TG.KB_MOKUTEKIS  ");
                sql.AppendLine("  ,TVWL101TG.KJ_DRIKUSIM  ");
                sql.AppendLine("  --代車_陸支名称  ");
                sql.AppendLine("  ,TVWL101TG.KB_DNOSYASYU  ");
                sql.AppendLine("  --代車_車種区分  ");
                sql.AppendLine("  ,TVWL101TG.CD_DNOGYOTAID  ");
                sql.AppendLine("  --代車_業態コード  ");
                sql.AppendLine("  ,TVWL101TG.NO_DNOSEIRI  ");
                sql.AppendLine("  --代車_整理番号  ");
                sql.AppendLine("  ,CASE  ");
                sql.AppendLine("  WHEN TVWL101T.CD_STATUS IN ('01', '02', '03') THEN REGEXP_REPLACE(  ");
                sql.AppendLine("  NVL2(T42.MJ_SNTAGYME,  T42.MJ_SNTAGYME|| ',', '') ||  ");
                sql.AppendLine("  NVL2(T43.MJ_SNTAGYME, T43.MJ_SNTAGYME || ',', '') ||  ");
                sql.AppendLine("  NVL(T44.MJ_SNTAGYME, ''),  ");
                sql.AppendLine("  '(,$|,,$)',  ");
                sql.AppendLine("  ''  ");
                sql.AppendLine("  )  ");
                sql.AppendLine("  WHEN TVWL101T.CD_STATUS = '04' THEN TVWL101TG.MJ_GyME  ");
                sql.AppendLine("  END AS MJ_GyME,  ");
                sql.AppendLine("  -- RANK() 関数: 特定のパーティション内での順位を付与  ");
                sql.AppendLine("  RANK() OVER(  ");
                sql.AppendLine("       PARTITION BY  ");
                sql.AppendLine("           TVWL101T.CD_VCL  ");
                sql.AppendLine("          ,TVWL101T.CD_CSTMR  ");
                sql.AppendLine("          ORDER BY  ");
                sql.AppendLine("               CASE  ");
                sql.AppendLine("                  WHEN TVWL101T.DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD') THEN 0  ");
                sql.AppendLine("                  ELSE 1  ");
                sql.AppendLine("              END ASC  ");
                sql.AppendLine("              ,CASE  ");
                sql.AppendLine("                  WHEN TVWL101T.CD_STATUS = '01' THEN 0  ");
                sql.AppendLine("                  ELSE 1  ");
                sql.AppendLine("              END ASC  ");
                sql.AppendLine("              ,TVWL101T.TM_YOTEI ASC  ");
                sql.AppendLine("  ) AS NO_YUSEN  ");
                sql.AppendLine("  -- 特定のパーティション内での順位付け  ");
                sql.AppendLine("  FROM  ");
                sql.AppendLine("  TVWL101T  ");
                sql.AppendLine("  INNER JOIN  ");
                sql.AppendLine("      (  ");
                sql.AppendLine("           SELECT  ");
                sql.AppendLine("               MIN(TVWL101T.CD_YOYAKU) KEEP(DENSE_RANK FIRST ORDER BY NVL(TVWL101T.CD_MOKUTEKI, '99')) CD_YOYAKU  ");
                sql.AppendLine("              ,TVWL101T.DT_YOYAKU  ");
                sql.AppendLine("              ,TVWL101T.TM_YOTEI  ");
                sql.AppendLine("              ,TVWL101T.CD_CSTMR  ");
                sql.AppendLine("              ,TVWL101T.CD_VCL  ");
                sql.AppendLine("              ,TVWL101T.CD_TENPO  ");
                sql.AppendLine("              ,TVWL101T.CD_HANBAITEN  ");
                sql.AppendLine("              ,TVWL101T.CD_KAISYA  ");
                sql.AppendLine("              ,TVWL101T.CD_RTT  ");
                sql.AppendLine("              ,TVWL101T.TM_HKYOTEI  ");
                sql.AppendLine("              ,TVWL101T.DD_HKYOTEI  ");
                sql.AppendLine("              ,TVWL101T.KB_EXTECARE  ");
                sql.AppendLine("              ,TVWL101T.CD_TNTSC  ");
                sql.AppendLine("              ,TVWL101T.KJ_HANTENPO  ");
                sql.AppendLine("              ,TVWL101T.MJ_DAISYAME  ");
                sql.AppendLine("              ,MIN(TVWL101T.CD_MOKUTEKI) AS CD_MOKUTEKI  ");
                sql.AppendLine("              ,MIN(TVWL221M.KB_MOKUTEKI) KEEP(DENSE_RANK FIRST ORDER BY NVL(TVWL101T.CD_MOKUTEKI, '99')) AS KB_MOKUTEKI  ");
                sql.AppendLine("              ,LISTAGG(TVWL101T.MJ_MOKUP, '/') WITHIN GROUP(ORDER BY NVL(TVWL101T.CD_MOKUTEKI, '99')) AS MJ_MOKUP  ");
                sql.AppendLine("              ,TVWL101T.CD_NYUSYUKKO AS CD_NYUSYUKKO  ");
                sql.AppendLine("              ,LISTAGG(TVWL101T.CD_YOYAKU, ',') WITHIN GROUP(ORDER BY NVL(TVWL101T.CD_MOKUTEKI, '99')) AS CD_YOYAKUS  ");
                sql.AppendLine("              ,LISTAGG(TVWL101T.CD_MOKUTEKI, '/') WITHIN GROUP(ORDER BY NVL(TVWL101T.CD_MOKUTEKI, '99')) AS CD_MOKUTEKIS  ");
                sql.AppendLine("              ,LISTAGG(TVWL221M.KB_MOKUTEKI, '/') WITHIN GROUP(ORDER BY NVL(TVWL101T.CD_MOKUTEKI, '99')) AS KB_MOKUTEKIS  ");
                sql.AppendLine("              ,MIN(TVWL101T.KJ_DRIKUSIM) AS KJ_DRIKUSIM  ");
                sql.AppendLine("              ,MIN(TVWL101T.KB_DNOSYASYU) AS KB_DNOSYASYU  ");
                sql.AppendLine("              ,MIN(TVWL101T.CD_DNOGYOTAID) AS CD_DNOGYOTAID  ");
                sql.AppendLine("              ,MIN(TVWL101T.NO_DNOSEIRI) AS NO_DNOSEIRI  ");
                sql.AppendLine("              ,TVWL021T_SUB.MJ_VALUE AS MJ_GyME  ");
                sql.AppendLine("          FROM  ");
                sql.AppendLine("               TVWL101T  ");
                sql.AppendLine("              LEFT JOIN  ");
                sql.AppendLine("                  TVWL221M  ");
                sql.AppendLine("              ON  TVWL101T.CD_HANBAITEN = TVWL221M.CD_HANBAITEN  ");
                sql.AppendLine("              AND TVWL101T.CD_KAISYA = TVWL221M.CD_KAISYA  ");
                sql.AppendLine("              AND TVWL101T.CD_TENPO = TVWL221M.CD_TENPO  ");
                sql.AppendLine("              AND TVWL101T.CD_MOKUTEKI = TVWL221M.CD_MOKUTEKI  ");
                sql.AppendLine("              LEFT JOIN  ");
                sql.AppendLine("                  (  ");
                sql.AppendLine("                       SELECT  ");
                sql.AppendLine("                           CD_HANBAITEN  ");
                sql.AppendLine("                          ,CD_KAISYA  ");
                sql.AppendLine("                          ,CD_TENPO  ");
                sql.AppendLine("                          ,CD_CSTMR  ");
                sql.AppendLine("                          ,CD_VCL  ");
                sql.AppendLine("                          ,DT_YOYAKU  ");
                sql.AppendLine("                          ,TM_YOTEI  ");
                sql.AppendLine("                          ,LISTAGG(REPLACE(MJ_VALUE, ',', '&#44;'), ',') WITHIN GROUP(  ");
                sql.AppendLine("                               ORDER BY  ");
                sql.AppendLine("                                   NVL(KB_GOYOMEI, '9')  ");
                sql.AppendLine("                                  ,CASE  ");
                sql.AppendLine("                                      WHEN NVL(CD_GOYOMEI, '0  ') = '0  ' THEN '999'  ");
                sql.AppendLine("                                      ELSE CD_GOYOMEI  ");
                sql.AppendLine("                                  END  ");
                sql.AppendLine("                                  ,CD_GYMELIST  ");
                sql.AppendLine("                          ) AS MJ_VALUE  ");
                sql.AppendLine("                      FROM  ");
                sql.AppendLine("                          TVWL021T  ");
                sql.AppendLine("                      WHERE  ");
                sql.AppendLine("                          CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("                      AND CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("                      AND CD_TENPO = :CD_TENPO  ");
                sql.AppendLine("                      AND DT_YOYAKU = :DT_YOYAKU  ");
                sql.AppendLine("                      AND CD_YOYAKU IS NOT NULL  ");
                sql.AppendLine("                      AND CD_STATUS = '00'  ");
                sql.AppendLine("                      AND KB_DELRESERVE = '1'  ");
                sql.AppendLine("                      GROUP BY  ");
                sql.AppendLine("                           CD_HANBAITEN  ");
                sql.AppendLine("                          ,CD_KAISYA  ");
                sql.AppendLine("                          ,CD_TENPO  ");
                sql.AppendLine("                          ,CD_CSTMR  ");
                sql.AppendLine("                          ,CD_VCL  ");
                sql.AppendLine("                          ,DT_YOYAKU  ");
                sql.AppendLine("                          ,TM_YOTEI  ");
                sql.AppendLine("                  ) TVWL021T_SUB  ");
                sql.AppendLine("              ON  TVWL101T.CD_HANBAITEN = TVWL021T_SUB.CD_HANBAITEN  ");
                sql.AppendLine("              AND TVWL101T.CD_KAISYA = TVWL021T_SUB.CD_KAISYA  ");
                sql.AppendLine("              AND TVWL101T.CD_TENPO = TVWL021T_SUB.CD_TENPO  ");
                sql.AppendLine("              AND TVWL101T.CD_CSTMR = TVWL021T_SUB.CD_CSTMR  ");
                sql.AppendLine("              AND TVWL101T.CD_VCL = TVWL021T_SUB.CD_VCL  ");
                sql.AppendLine("              AND TVWL101T.DT_YOYAKU = TVWL021T_SUB.DT_YOYAKU  ");
                sql.AppendLine("              AND TVWL101T.TM_YOTEI = TVWL021T_SUB.TM_YOTEI  ");
                sql.AppendLine("          WHERE  ");
                sql.AppendLine("              TVWL101T.CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("          AND TVWL101T.CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("          AND TVWL101T.CD_TENPO = :CD_TENPO  ");
                sql.AppendLine("          AND TVWL101T.DT_YOYAKU = :DT_YOYAKU  ");
                sql.AppendLine("          AND TVWL101T.MJ_MOKUP IS NOT NULL  ");
                sql.AppendLine("          AND TVWL101T.KB_DELETE = '0'  ");
                sql.AppendLine("          AND TVWL101T.CD_STATUS IN('01', '02', '03', '04')  ");
                sql.AppendLine("          AND (  ");
                sql.AppendLine("               TVWL101T.CD_NYUSYUKKO IS NULL  ");
                sql.AppendLine("          OR  TVWL101T.CD_NYUSYUKKO IN('1', '2', '10', '12', '14', '23', '24')  ");
                sql.AppendLine("          )  ");
                sql.AppendLine("          GROUP BY  ");
                sql.AppendLine("               TVWL101T.DT_YOYAKU  ");
                sql.AppendLine("              ,TVWL101T.TM_YOTEI  ");
                sql.AppendLine("              ,TVWL101T.CD_CSTMR  ");
                sql.AppendLine("              ,TVWL101T.CD_VCL  ");
                sql.AppendLine("              ,TVWL101T.CD_TENPO  ");
                sql.AppendLine("              ,TVWL101T.CD_HANBAITEN  ");
                sql.AppendLine("              ,TVWL101T.CD_KAISYA  ");
                sql.AppendLine("              ,TVWL101T.CD_RTT  ");
                sql.AppendLine("              ,TVWL101T.TM_HKYOTEI  ");
                sql.AppendLine("              ,TVWL101T.DD_HKYOTEI  ");
                sql.AppendLine("              ,TVWL101T.KB_EXTECARE  ");
                sql.AppendLine("              ,TVWL101T.CD_TNTSC  ");
                sql.AppendLine("              ,TVWL101T.KJ_HANTENPO  ");
                sql.AppendLine("              ,TVWL101T.MJ_DAISYAME  ");
                sql.AppendLine("              ,TVWL101T.CD_NYUSYUKKO  ");
                sql.AppendLine("              ,TVWL021T_SUB.MJ_VALUE  ");
                sql.AppendLine("          HAVING 0 < SUM(  ");
                sql.AppendLine("              CASE  ");
                sql.AppendLine("                  WHEN TVWL101T.KB_LYOYAKU = '2' THEN 0  ");
                sql.AppendLine("                  ELSE 1  ");
                sql.AppendLine("              END  ");
                sql.AppendLine("          )  ");
                sql.AppendLine("      ) TVWL101TG  ");
                sql.AppendLine("     ON   TVWL101T.CD_HANBAITEN = TVWL101TG.CD_HANBAITEN");
                sql.AppendLine("     AND  TVWL101T.CD_YOYAKU = TVWL101TG.CD_YOYAKU  ");
                sql.AppendLine("         /* ご用命リスト */ ");
                sql.AppendLine("         -- 予約時のご用命の集計 ");
                sql.AppendLine("     LEFT JOIN ");
                sql.AppendLine("         TVWL042T T42 ");
                sql.AppendLine("     ON  TVWL101TG.CD_HANBAITEN = T42.CD_HANBAITEN ");
                sql.AppendLine("     AND TVWL101TG.CD_KAISYA = T42.CD_KAISYA ");
                sql.AppendLine("     AND TVWL101TG.CD_TENPO = T42.CD_TENPO ");
                sql.AppendLine("     AND TVWL101TG.CD_VCL = T42.CD_VCL ");
                sql.AppendLine("     AND TVWL101TG.CD_CSTMR = T42.CD_CSTMR ");
                sql.AppendLine("     AND TVWL101TG.DT_YOYAKU = T42.DT_YOYAKU ");
                sql.AppendLine("     AND TVWL101TG.TM_YOTEI = T42.TM_YOTEI ");
                sql.AppendLine("         -- 来店通知受付完了前までご用命の集計 ");
                sql.AppendLine("     LEFT JOIN ");
                sql.AppendLine("         TVWL043T T43 ");
                sql.AppendLine("     ON  TVWL101TG.CD_HANBAITEN = T43.CD_HANBAITEN ");
                sql.AppendLine("     AND TVWL101TG.CD_KAISYA = T43.CD_KAISYA ");
                sql.AppendLine("     AND TVWL101TG.CD_TENPO = T43.CD_TENPO ");
                sql.AppendLine("     AND TVWL101TG.CD_CSTMR = T43.CD_CSTMR ");
                sql.AppendLine("     AND TVWL101TG.CD_VCL = T43.CD_VCL ");
                sql.AppendLine("     AND TVWL101TG.DT_YOYAKU = TO_CHAR(T43.DD_SAKUSEI, 'YYYYMMDD') ");
                sql.AppendLine("         -- T43のPKを使いたいので、加工済み ");
                sql.AppendLine("         -- 受付後のご用命の集計 ");
                sql.AppendLine("     LEFT JOIN ");
                sql.AppendLine("         TVWL044T T44 ");
                sql.AppendLine("     ON  TVWL101TG.CD_HANBAITEN = T44.CD_HANBAITEN ");
                sql.AppendLine("     AND TVWL101TG.CD_RTT = T44.CD_RTUKE ");
                sql.AppendLine("         -- 関連顧客 ");
                sql.AppendLine("     LEFT JOIN ");
                sql.AppendLine("         TVWL013T ");
                sql.AppendLine("     ON  TVWL013T.CD_HANBAITEN = TVWL101TG.CD_HANBAITEN ");
                sql.AppendLine("     AND TVWL013T.CD_VCL = TVWL101TG.CD_VCL ");
                sql.AppendLine("     AND TVWL013T.CD_CSTMR = TVWL101TG.CD_CSTMR ");
                sql.AppendLine("     AND TVWL013T.KB_ZOKUGARA = '0' ");
                sql.AppendLine("         -- 名義人 ");
                sql.AppendLine("     LEFT JOIN ");
                sql.AppendLine("         TVWL010T MEIGI ");
                sql.AppendLine("     ON  MEIGI.CD_HANBAITEN = TVWL013T.CD_HANBAITEN ");
                sql.AppendLine("     AND MEIGI.CD_CSTMR = TVWL013T.CD_CSTMR ");
                sql.AppendLine("         -- 使用者 ");
                sql.AppendLine("     LEFT JOIN ");
                sql.AppendLine("         TVWL010T SIYOSYA ");
                sql.AppendLine("     ON  SIYOSYA.CD_HANBAITEN = TVWL013T.CD_HANBAITEN ");
                sql.AppendLine("     AND SIYOSYA.CD_CSTMR = TVWL013T.CD_KANRENCSTMR ");
                sql.AppendLine("         -- 基本車両 ");
                sql.AppendLine("     LEFT JOIN ");
                sql.AppendLine("         TVWL011T ");
                sql.AppendLine("     ON  TVWL011T.CD_HANBAITEN = TVWL101TG.CD_HANBAITEN ");
                sql.AppendLine("     AND TVWL011T.CD_VCL = TVWL101TG.CD_VCL ");
                sql.AppendLine("     AND TVWL011T.CD_CSTMR = TVWL101TG.CD_CSTMR ");
                sql.AppendLine("         -- マスター情報のJOIN ");
                sql.AppendLine("     LEFT JOIN ");
                sql.AppendLine("         TVWL105M ");
                sql.AppendLine("     ON  TVWL101TG.CD_HANBAITEN = TVWL105M.CD_HANBAITEN ");
                sql.AppendLine("     AND TVWL101TG.CD_KAISYA = TVWL105M.CD_KAISYA ");
                sql.AppendLine("     AND TVWL101TG.CD_TENPO = TVWL105M.CD_TENPO ");
                sql.AppendLine("     AND TVWL101TG.CD_NYUSYUKKO = TVWL105M.CD_NYUSYUKKO ");
                sql.AppendLine("         -- 名義人関連のJOIN（SYAINSEIYAKUの計算） ");
                sql.AppendLine("     LEFT JOIN ");
                sql.AppendLine("         ( ");
                sql.AppendLine("              SELECT ");
                sql.AppendLine("                  T.CD_HANBAITEN ");
                sql.AppendLine("                 ,T.CD_KAISYA ");
                sql.AppendLine("                 ,T.CD_TENPO ");
                sql.AppendLine("                 ,T.CD_SYAIN ");
                sql.AppendLine("                 ,CASE ");
                sql.AppendLine("                     WHEN M003.MJ_SETVALUE = '1' THEN REGEXP_REPLACE(T.KJ_SYAINMEI, '[ 　].*$', '') || NVL(M231.MJ_YAKUSYOKU, '') ");
                sql.AppendLine("                     WHEN M003.MJ_SETVALUE = '0' THEN REGEXP_REPLACE(T.KJ_SYAINMEI, '　', '') ");
                sql.AppendLine("                     ELSE REGEXP_REPLACE(T.KJ_SYAINMEI, '[ 　].*$', '') || NVL(M231.MJ_YAKUSYOKU, '') ");
                sql.AppendLine("                 END AS SYAINSEIYAKU ");
                sql.AppendLine("             FROM ");
                sql.AppendLine("                 ( ");
                sql.AppendLine("                      SELECT ");
                sql.AppendLine("                          M214.CD_HANBAITEN ");
                sql.AppendLine("                         ,M214.CD_KAISYA ");
                sql.AppendLine("                         ,M214.CD_SYOZOTEN AS CD_TENPO ");
                sql.AppendLine("                         ,M214.CD_SYAIN ");
                sql.AppendLine("                         ,M214.KJ_SYAINMEI ");
                sql.AppendLine("                         ,M214.DD_TAISYOKU ");
                sql.AppendLine("                         ,'0' AS KB_SAKUSEISYS ");
                sql.AppendLine("                     FROM ");
                sql.AppendLine("                         TBV0214M M214 ");
                sql.AppendLine("                     WHERE ");
                sql.AppendLine("                         M214.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("                     AND M214.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("                     AND M214.CD_SYOZOTEN = :CD_TENPO ");
                sql.AppendLine("                     UNION ALL ");
                sql.AppendLine("                     SELECT ");
                sql.AppendLine("                          M222.CD_HANBAITEN ");
                sql.AppendLine("                         ,M222.CD_KAISYA ");
                sql.AppendLine("                         ,M222.CD_TENPO ");
                sql.AppendLine("                         ,M222.CD_SYAIN ");
                sql.AppendLine("                         ,M222.KJ_SYAINMEI ");
                sql.AppendLine("                         ,M222.DD_TAISYOKU ");
                sql.AppendLine("                         ,'1' AS KB_SAKUSEISYS ");
                sql.AppendLine("                     FROM ");
                sql.AppendLine("                         TVWL222M M222 ");
                sql.AppendLine("                     WHERE ");
                sql.AppendLine("                         M222.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("                     AND M222.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("                     AND M222.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("                     AND NOT EXISTS( ");
                sql.AppendLine("                             SELECT ");
                sql.AppendLine("                                 1 ");
                sql.AppendLine("                             FROM ");
                sql.AppendLine("                                 TBV0214M M214 ");
                sql.AppendLine("                             WHERE ");
                sql.AppendLine("                                 M214.CD_HANBAITEN = M222.CD_HANBAITEN ");
                sql.AppendLine("                             AND M214.CD_KAISYA = M222.CD_KAISYA ");
                sql.AppendLine("                             AND M214.CD_SYAIN = M222.CD_SYAIN ");
                sql.AppendLine("                             AND M214.CD_SYOZOTEN = M222.CD_TENPO ");
                sql.AppendLine("                                 -- 店舗違いは重複に含めない ");
                sql.AppendLine("                         ) ");
                sql.AppendLine("                 ) T ");
                sql.AppendLine("                 LEFT JOIN ");
                sql.AppendLine("                     TVWL223M M223 ");
                sql.AppendLine("                 ON  T.CD_HANBAITEN = M223.CD_HANBAITEN ");
                sql.AppendLine("                 AND T.CD_KAISYA = M223.CD_KAISYA ");
                sql.AppendLine("                 AND T.CD_TENPO = M223.CD_TENPO ");
                sql.AppendLine("                 AND T.CD_SYAIN = M223.CD_SYAIN ");
                sql.AppendLine("                 LEFT JOIN  ");
                sql.AppendLine("                     TVWL231M M231  ");
                sql.AppendLine("                 ON  M223.CD_HANBAITEN = M231.CD_HANBAITEN  ");
                sql.AppendLine("                 AND M223.CD_KAISYA = M231.CD_KAISYA  ");
                sql.AppendLine("                 AND M223.CD_TENPO = M231.CD_TENPO  ");
                sql.AppendLine("                 AND M223.CD_YAKUSYOKU = M231.CD_YAKUSYOKU  ");
                sql.AppendLine("                 LEFT JOIN  ");
                sql.AppendLine("                     TVWL003M M003  ");
                sql.AppendLine("                 ON  M231.CD_HANBAITEN = M003.CD_HANBAITEN  ");
                sql.AppendLine("                 AND M231.CD_KAISYA = M003.CD_KAISYA  ");
                sql.AppendLine("                 AND M231.CD_TENPO = M003.CD_TENPO  ");
                sql.AppendLine("                 AND M003.CD_SETTING = '0049'  ");
                sql.AppendLine("         ) TVWL224V  ");
                sql.AppendLine("     ON  TVWL101T.CD_HANBAITEN = TVWL224V.CD_HANBAITEN  ");
                sql.AppendLine("     AND TVWL101T.CD_KAISYA = TVWL224V.CD_KAISYA  ");
                sql.AppendLine("     AND TVWL101T.CD_TENPO = TVWL224V.CD_TENPO  ");
                sql.AppendLine("     AND TVWL101T.CD_TNTSC = TVWL224V.CD_SYAIN  ");
                sql.AppendLine("         -- TBV0201M関連の情報  ");
                sql.AppendLine("     LEFT JOIN  ");
                sql.AppendLine("         TBV0201M  ");
                sql.AppendLine("     ON  TBV0201M.CD_HANBAITEN = MEIGI.CD_HANBAITEN  ");
                sql.AppendLine("     AND TBV0201M.CD_KAISYA = MEIGI.CD_KAISYA  ");
                sql.AppendLine("     AND TBV0201M.CD_TENPO = MEIGI.CD_STAFFTEN  ");
                sql.AppendLine("         -- TBAZ001Mからの情報  ");
                sql.AppendLine("     LEFT JOIN  ");
                sql.AppendLine("         TBAZ001M T1  ");
                sql.AppendLine("     ON  TVWL101T.CD_HANBAITEN = T1.CD_HANBAITEN  ");
                sql.AppendLine("     AND TVWL101T.CD_KAISYA = T1.CD_KAISYA  ");
                sql.AppendLine("     AND TVWL101T.CD_OKYAKU = T1.CD_OKYAKU  ");
                sql.AppendLine(" ORDER BY  ");
                sql.AppendLine("      CASE  ");
                sql.AppendLine("         WHEN TVWL101T.CD_STATUS = '04' THEN 1  ");
                sql.AppendLine("         ELSE 0  ");
                sql.AppendLine("     END  ");
                sql.AppendLine("     ,TVWL101TG.DT_YOYAKU  ");
                sql.AppendLine("     ,TVWL101TG.TM_YOTEI  ");
                sql.AppendLine("     ,TVWL101T.KN_OKYAKUSE  ");
                sql.AppendLine("     ,TVWL101T.KN_OKYAKUME  ");
                sql.AppendLine("     ,TVWL101T.CD_YOYAKU  ");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDtSt.Replace("/", ""));
                this.Fill(dt, command);
            }
            var list = new List<SC9L10101DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }
        /// <summary>
        /// 予約IDで来店予定リストを取得
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>来店予定リスト</returns>
        public SC9L10101DTO GetReservationList(string yoyakuCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT TVWL101T.CD_MOKUTEKI");
                sql.AppendLine("     , TVWL221M.KB_MOKUTEKI");
                sql.AppendLine("     , TVWL101T.CD_VCL");
                sql.AppendLine("  FROM TVWL101T");
                sql.AppendLine("  LEFT JOIN TVWL221M");
                sql.AppendLine("    ON TVWL101T.CD_HANBAITEN = TVWL221M.CD_HANBAITEN");
                sql.AppendLine("   AND TVWL101T.CD_KAISYA = TVWL221M.CD_KAISYA");
                sql.AppendLine("   AND TVWL101T.CD_TENPO = TVWL221M.CD_TENPO");
                sql.AppendLine("   AND TVWL101T.CD_MOKUTEKI = TVWL221M.CD_MOKUTEKI");
                sql.AppendLine(" WHERE TVWL101T.CD_HANBAITEN = :CD_HANBAITEN AND TVWL101T.CD_YOYAKU = :CD_YOYAKU");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", yoyakuCd);

                // 実行
                this.Fill(dt, command);

            }

            SC9L10101DTO dto = new SC9L10101DTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// ステータスフィルター情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>ステータスフィルター情報</returns>
        public List<FilterDTO> GetStatusFilter(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_STATUS");
                sql.AppendLine("     , MJ_STATUS");
                sql.AppendLine("  FROM TVWL104M");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND KB_STATUS = '01'");
                sql.AppendLine(" ORDER BY CD_STATUS");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);

            }

            var list = new List<FilterDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 来店目的フィルター情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>来店目的フィルター情報</returns>
        public List<FilterDTO> GetMokutekiFilter(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_MOKUTEKI");
                sql.AppendLine("     , MJ_MOKUTEKI");
                sql.AppendLine("  FROM TVWL221M");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND MJ_SIYO = '1'");
                sql.AppendLine(" ORDER BY TO_NUMBER(CD_MOKUTEKI)");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);

            }

            var list = new List<FilterDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 入出庫区分フィルター情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>入出庫区分フィルター情報</returns>
        public List<FilterDTO> GetKatudoFilter(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_NYUSYUKKO");
                sql.AppendLine("     , MJ_NYUSYUKKO");
                sql.AppendLine("  FROM TVWL105M");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND (CD_NYUSYUKKO = '10'");
                sql.AppendLine("    OR CD_NYUSYUKKO = '12'");
                sql.AppendLine("    OR CD_NYUSYUKKO = '14'");
                sql.AppendLine("    OR CD_NYUSYUKKO = '23')");
                sql.AppendLine(" ORDER BY CD_NYUSYUKKO");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);

            }

            var list = new List<FilterDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 担当SCフィルター情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="scCode">SC役職コード</param>
        /// <returns>担当SCフィルター情報</returns>
        public List<FilterDTO> GetTantoFilter(string kaisyaCd, string tenpoCd, string scCode)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.CD_SYAIN AS CD_TNTSC ");
                sql.AppendLine("      , T1.SYAINSEIYAKU AS KJ_TANTO ");
                sql.AppendLine("   FROM TVWL224V T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_YAKUSYOKU = :CD_YAKUSYOKU ");
                sql.AppendLine("  ORDER BY ");
                sql.AppendLine("        T1.CD_HANBAITEN ");
                sql.AppendLine("      , T1.CD_SYAIN ");
                sql.AppendLine("      , T1.SYAINSEIYAKU ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_YAKUSYOKU", scCode);

                // 実行
                this.Fill(dt, command);
            }

            var list = new List<FilterDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// サービスフィルター情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>サービスフィルター情報</returns>
        public List<FilterDTO> GetServiceFilter(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT KJ_MEKA");
                sql.AppendLine("  FROM TVWL101T");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND KJ_MEKA IS NOT NULL");
                sql.AppendLine(" GROUP BY KJ_MEKA");
                sql.AppendLine(" ORDER BY KJ_MEKA");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);

            }

            var list = new List<FilterDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 車両情報を削除する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>削除した件数</returns>
        public int DeleteTVWL011T(string kaisyaCd, decimal vclCd, decimal cstmrCd)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("DELETE");
                sql.AppendLine("  FROM TVWL011T");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_VCL = :CD_VCL");
                sql.AppendLine("   AND CD_CSTMR = :CD_CSTMR");
                sql.AppendLine("   AND DT_SAKUSEI = DT_KOSIN");
                sql.AppendLine("   AND NOT EXISTS(");
                sql.AppendLine("       SELECT *");
                sql.AppendLine("         FROM TVWL101T");
                sql.AppendLine("        WHERE CD_HANBAITEN = TVWL011T.CD_HANBAITEN");
                sql.AppendLine("          AND CD_VCL = TVWL011T.CD_VCL");
                sql.AppendLine("          AND CD_CSTMR = TVWL011T.CD_CSTMR)");
                sql.AppendLine("   AND NOT EXISTS(");
                sql.AppendLine("       SELECT *");
                sql.AppendLine("         FROM TVWL225T");
                sql.AppendLine("        WHERE CD_HANBAITEN = TVWL011T.CD_HANBAITEN");
                sql.AppendLine("          AND CD_VCL = TVWL011T.CD_VCL");
                sql.AppendLine("          AND CD_CSTMR = TVWL011T.CD_CSTMR)");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_VCL", vclCd);
                command.Add(":CD_CSTMR", cstmrCd);

                // 実行
                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 顧客関連性情報を削除する
        /// </summary>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>削除した件数</returns>
        public int DeleteTVWL013T(decimal vclCd, decimal cstmrCd)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("DELETE");
                sql.AppendLine("  FROM TVWL013T");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("  AND CD_VCL = :CD_VCL");
                sql.AppendLine("  AND CD_CSTMR = :CD_CSTMR");
                sql.AppendLine("  AND NOT EXISTS(");
                sql.AppendLine("      SELECT *");
                sql.AppendLine("        FROM TVWL011T");
                sql.AppendLine("       WHERE CD_HANBAITEN = TVWL013T.CD_HANBAITEN");
                sql.AppendLine("         AND CD_VCL = TVWL013T.CD_VCL");
                sql.AppendLine("         AND CD_CSTMR = TVWL013T.CD_CSTMR)");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_VCL", vclCd);
                command.Add(":CD_CSTMR", cstmrCd);

                // 実行
                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 顧客情報を削除する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns></returns>
        public int DeleteTVWL010T(string kaisyaCd, decimal cstmrCd)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("DELETE");
                sql.AppendLine("  FROM TVWL010T");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_CSTMR = :CD_CSTMR");
                sql.AppendLine("   AND DT_SAKUSEI = DT_KOSIN");
                sql.AppendLine("   AND NOT EXISTS(");
                sql.AppendLine("       SELECT *");
                sql.AppendLine("         FROM TVWL101T");
                sql.AppendLine("        WHERE CD_HANBAITEN = TVWL010T.CD_HANBAITEN");
                sql.AppendLine("          AND CD_CSTMR = TVWL010T.CD_CSTMR)");
                sql.AppendLine("   AND NOT EXISTS(");
                sql.AppendLine("       SELECT *");
                sql.AppendLine("         FROM TVWL225T");
                sql.AppendLine("        WHERE CD_HANBAITEN = TVWL010T.CD_HANBAITEN");
                sql.AppendLine("          AND CD_CSTMR = TVWL010T.CD_CSTMR)");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_CSTMR", cstmrCd);

                // 実行
                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// ToDoリストを削除する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>削除した件数</returns>
        public int DeleteTVWL014T(string yoyakuCd)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("DELETE");
                sql.AppendLine("  FROM TVWL014T");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_TODOID = (");
                sql.AppendLine("       SELECT CD_TODOID");
                sql.AppendLine("         FROM TVWL101T");
                sql.AppendLine("        WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("          AND CD_YOYAKU = :CD_YOYAKU)");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", yoyakuCd);

                // 実行
                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店予定リストを削除する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>削除した件数</returns>
        public int DeleteTVWL101T(string yoyakuCd)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE TVWL101T T1");
                sql.AppendLine("   SET T1.CD_STATUS = :CD_STATUS");
                sql.AppendLine("     , T1.DT_KOSIN = SYSDATE");
                sql.AppendLine("     , T1.CD_KSNSYA = :CD_KSNSYA");
                sql.AppendLine("     , T1.CD_KSNKINO = :CD_KSNKINO");
                sql.AppendLine(" WHERE T1.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND T1.CD_YOYAKU = :CD_YOYAKU");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_YOYAKU", yoyakuCd);
                command.Add(":CD_STATUS", L1Constant.TVWL101TConst.CD_STATUS.Delete);

                // 実行
                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 最新更新日時を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <returns>最新更新日時</returns>
        public string GetLatestUpdateDate(string kaisyaCd, string tenpoCd, string yoyakuDt)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT MAX(DT_KOSIN)");
                sql.AppendLine("  FROM TVWL101T");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND DT_YOYAKU = :DT_YOYAKU");
                sql.AppendLine("   AND MJ_MOKUP IS NOT NULL");
                sql.AppendLine("   AND (CD_NYUSYUKKO IS NULL");
                sql.AppendLine("    OR CD_NYUSYUKKO = '10'");
                sql.AppendLine("    OR CD_NYUSYUKKO = '12'");
                sql.AppendLine("    OR CD_NYUSYUKKO = '14'");
                sql.AppendLine("    OR CD_NYUSYUKKO = '23'");
                sql.AppendLine("    OR CD_NYUSYUKKO = '24')");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDt.Replace("/", ""));

                // 実行
                this.Fill(dt, command);
            }
            if (dt.Rows.Count > 0 && !dt.Rows[0].IsNull(0))
            {
                return dt.Rows[0].Field<DateTime>(0).ToString("s");
            }

            return string.Empty;
        }

        /// <summary>
        /// サービス表示区分を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>サービス表示区分</returns>
        public string GetServiceKb(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT TRIM(MJ_SETVALUE)");
                sql.AppendLine("  FROM TVWL003M");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND CD_GMBLOCK = 'L01'");
                sql.AppendLine("   AND CD_SETTING = '0001'");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);
            }
            if (dt.Rows.Count > 0 && !dt.Rows[0].IsNull(0))
            {
                return dt.Rows[0].Field<string>(0);
            }

            return string.Empty;
        }

        /// <summary>
        /// 予約の復元
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="befStatusCd">変更前ステータス</param>
        /// <param name="aftStatusCd">変更後ステータス</param>
        /// <returns>処理結果</returns>
        public int UpdateReservStatus(string yoyakuCd, string befStatusCd, string aftStatusCd)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE TVWL101T T1");
                sql.AppendLine("   SET T1.CD_STATUS = :CD_STATUS_AFT");
                sql.AppendLine("     , T1.DT_KOSIN = SYSDATE");
                sql.AppendLine("     , T1.CD_KSNSYA = :CD_KSNSYA");
                sql.AppendLine("     , T1.CD_KSNKINO = :CD_KSNKINO");
                sql.AppendLine(" WHERE T1.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND T1.CD_YOYAKU = :CD_YOYAKU");
                sql.AppendLine("   AND T1.CD_STATUS = :CD_STATUS_BEF");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_YOYAKU", yoyakuCd);
                command.Add(":CD_STATUS_AFT", aftStatusCd);
                command.Add(":CD_STATUS_BEF", befStatusCd);

                // 実行
                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 登録元区分を取得します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>登録元区分</returns>
        public string GetKbTorokmot(string cdYoyaku)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT KB_TOROKMOT");
                sql.AppendLine("  FROM TVWL101T ");
                sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("   AND CD_YOYAKU = :CD_YOYAKU");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", cdYoyaku);

                // 実行
                this.Fill(dt, command);
            }
            if (dt.Rows.Count > 0 && !dt.Rows[0].IsNull(0))
            {
                return dt.Rows[0].Field<string>(0);
            }

            return string.Empty;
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
        public int CreatCsvOutputLog(string cdKaisya, string cdTenpo, string kbBunrui, string ddSyuturyokuSt, string ddSyuturyokuEd)
        {
            int ret = 0;
            try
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

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL046T Insert Error", ex);
            }

            return ret;
        }

        #endregion
    }
}
