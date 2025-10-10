using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 詳細画面共通ヘッダ情報リポジトリクラス
    /// </summary>
    class DetailCommonHeaderRepository : BaseRepository, IDetailCommonHeaderRepository
    {
        #region 定数
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context">DBAccessContext</param>
        public DetailCommonHeaderRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// おもてなし_顧客基本、おもてなし_車両基本を元にしたヘッダー情報を取得する
        /// </summary>
        /// <param name="vclCd">車両コード</param>
        /// <param name="cstmrCd">顧客コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>ヘッダー情報（おもてなし）</returns>
        public DetailCommonHeaderDTO GetOmotenashiInfo(decimal vclCd, decimal cstmrCd, string tenpoCd)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            DetailCommonHeaderDTO dto = new DetailCommonHeaderDTO();

            sb.AppendLine("SELECT");
            sb.AppendLine("  0 CD_RTT,");                  // 来店通知ID
            sb.AppendLine("  0 CD_YOYAKU,");               // 予約ID　※名前未入力時の予約有無確認用
            sb.AppendLine("  '' CD_SKSIKINO,");            // データ作成アプリID
            sb.AppendLine("  LOCALTIMESTAMP DT_KENTI,");   // 今回来店日時　※前回来店日時取得用
            sb.AppendLine("  T11.CD_KAISYA,");             // 会社コード
            sb.AppendLine("  T11.CD_VCL,");                // 車両ID　※前回来店日時取得用
            sb.AppendLine("  T11.CD_CSTMR,");              // 顧客ID　※前回来店日時取得用
            sb.AppendLine("  T11.KJ_RIKUSIM,");            // 登録ＮＯ陸支名称
            sb.AppendLine("  T11.KB_NOSYASYU,");           // 登録ＮＯ車種区分
            sb.AppendLine("  T11.CD_NOGYOTAID,");          // 登録ＮＯ業態コード(表示)
            sb.AppendLine("  T11.NO_NOSEIRI,");            // 登録ＮＯ整理番号
            sb.AppendLine("  T11.MJ_SYAMEI,");             // 車名
            sb.AppendLine("  T11.MJ_COLOR,");              // カラー名称
            sb.AppendLine("  T10.CD_DCSTMR,");             // 基幹顧客ID　※誕生日フラグ取得用
            sb.AppendLine("  DECODE(T13.CD_CSTMR, T13.CD_KANRENCSTMR, NULL, T10_2.KN_OKYAKUSE) AS KN_OKYAKUSE_SIYO,");      // お客様カナ姓（使用者）
            sb.AppendLine("  DECODE(T13.CD_CSTMR, T13.CD_KANRENCSTMR, NULL, T10_2.KN_OKYAKUME) AS KN_OKYAKUME_SIYO,");      // お客様カナ名（使用者）
            sb.AppendLine("  DECODE(T13.CD_CSTMR, T13.CD_KANRENCSTMR, NULL, T10_2.KJ_OKYAKUM) AS KJ_OKYAKUM_SIYO,");        // お客さま名漢字（使用者）
            sb.AppendLine("  T10.KN_OKYAKUSE AS KN_OKYAKUSE_MEIGI,");      // お客様カナ姓（名義人）
            sb.AppendLine("  T10.KN_OKYAKUME AS KN_OKYAKUME_MEIGI,");      // お客様カナ名（名義人）
            sb.AppendLine("  T10.KJ_OKYAKUM AS KJ_OKYAKUM_MEIGI,");         // お客さま名漢字（名義人）
            sb.AppendLine("  T10.KJ_KYAYOBI1,");           // 顧客予備区分値1
            sb.AppendLine("  T10.KJ_KYAYOBI2,");           // 顧客予備区分値2
            sb.AppendLine("  V224.SYAINSEIYAKU,");         // 担当SC
            sb.AppendLine("  M201.KJ_TENTANMS,");          // 担当店舗
            sb.AppendLine("  M023.MJ_KYAKUZOKUSEI,");      // 属性名
            sb.AppendLine("  0 AS CD_TODOID");  // 申し送りフラグ
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL011T T11 /* おもてなし_車両基本 */");
            sb.AppendLine("    INNER JOIN TVWL013T T13 /* 顧客関連性 */");
            sb.AppendLine("      ON  T11.CD_HANBAITEN = T13.CD_HANBAITEN");
            sb.AppendLine("      AND T11.CD_VCL = T13.CD_VCL AND T11.CD_CSTMR = T13.CD_CSTMR");
            sb.AppendLine("      INNER JOIN TVWL010T T10 /* おもてなし_顧客基本 */");
            sb.AppendLine("        ON  T13.CD_HANBAITEN = T10.CD_HANBAITEN");
            sb.AppendLine("        AND T13.CD_CSTMR = T10.CD_CSTMR");
            sb.AppendLine("        LEFT JOIN TVWL010T T10_2 /* おもてなし_顧客基本 */");
            sb.AppendLine("          ON  T13.CD_HANBAITEN = T10_2.CD_HANBAITEN");
            sb.AppendLine("          AND T13.CD_KANRENCSTMR = T10_2.CD_CSTMR");
            sb.AppendLine("        LEFT OUTER JOIN  /* スタッフマスタView */");
            sb.AppendLine("     ( ");
            sb.AppendLine("    SELECT ");
            sb.AppendLine("      T.CD_HANBAITEN ");
            sb.AppendLine("    , T.CD_KAISYA ");
            sb.AppendLine("    , T.CD_SYAIN ");
            sb.AppendLine("    , CASE M003.MJ_SETVALUE ");
            sb.AppendLine("       WHEN '1' THEN  REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '') ");
            sb.AppendLine("       WHEN '0' THEN REGEXP_REPLACE(T.KJ_SYAINMEI , '　','') ");
            sb.AppendLine("       ELSE  REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '') ");
            sb.AppendLine("      END SYAINSEIYAKU ");
            sb.AppendLine("    FROM ");
            sb.AppendLine("     ( ");
            sb.AppendLine("       SELECT ");
            sb.AppendLine("         S244.CD_HANBAITEN ");
            sb.AppendLine("       , S244.CD_KAISYA ");
            sb.AppendLine("       , S244.CD_SYOZOTEN AS CD_TENPO ");
            sb.AppendLine("       , S244.CD_SYAIN ");
            sb.AppendLine("       , S244.KJ_SYAINMEI ");
            sb.AppendLine("       FROM ");
            sb.AppendLine("        TBV0214M S244 ");
            sb.AppendLine("       UNION ");
            sb.AppendLine("       SELECT ");
            sb.AppendLine("         M222.CD_HANBAITEN ");
            sb.AppendLine("       , M222.CD_KAISYA ");
            sb.AppendLine("       , M222.CD_TENPO ");
            sb.AppendLine("       , M222.CD_SYAIN ");
            sb.AppendLine("       , M222.KJ_SYAINMEI ");
            sb.AppendLine("       FROM ");
            sb.AppendLine("        TVWL222M M222 ");
            sb.AppendLine("       WHERE NOT EXISTS ");
            sb.AppendLine("        ( ");
            sb.AppendLine("          SELECT * ");
            sb.AppendLine("          FROM ");
            sb.AppendLine("            TBV0214M S244 ");
            sb.AppendLine("          WHERE ");
            sb.AppendLine("          S244.CD_HANBAITEN = M222.CD_HANBAITEN ");
            sb.AppendLine("          AND S244.CD_KAISYA = M222.CD_KAISYA ");
            sb.AppendLine("          AND S244.CD_SYAIN = M222.CD_SYAIN ");
            sb.AppendLine("          AND S244.CD_SYOZOTEN = M222.CD_TENPO -- 店舗違いは重複に含めない ");
            sb.AppendLine("        ) ");
            sb.AppendLine("     ) T ");
            sb.AppendLine("    LEFT JOIN ");
            sb.AppendLine("     TVWL223M M223 ");
            sb.AppendLine("    ON ");
            sb.AppendLine("        T.CD_HANBAITEN = M223.CD_HANBAITEN ");
            sb.AppendLine("    AND T.CD_KAISYA = M223.CD_KAISYA ");
            sb.AppendLine("    AND T.CD_TENPO = M223.CD_TENPO ");
            sb.AppendLine("    AND T.CD_SYAIN = M223.CD_SYAIN ");
            sb.AppendLine("    LEFT JOIN ");
            sb.AppendLine("     TVWL231M M231 ");
            sb.AppendLine("    ON ");
            sb.AppendLine("        M223.CD_HANBAITEN = M231.CD_HANBAITEN ");
            sb.AppendLine("    AND M223.CD_KAISYA = M231.CD_KAISYA ");
            sb.AppendLine("    AND M223.CD_TENPO  = M231.CD_TENPO ");
            sb.AppendLine("    AND M223.CD_YAKUSYOKU = M231.CD_YAKUSYOKU ");
            sb.AppendLine("    LEFT JOIN  ");
            sb.AppendLine("     TVWL003M M003 ");
            sb.AppendLine("    ON ");
            sb.AppendLine("        M231.CD_HANBAITEN = M003.CD_HANBAITEN ");
            sb.AppendLine("    AND M231.CD_KAISYA = M003.CD_KAISYA ");
            sb.AppendLine("    AND M231.CD_TENPO  = M003.CD_TENPO ");
            sb.AppendLine("    AND M003.CD_SETTING='0049' ");
            sb.AppendLine("  )V224");
            sb.AppendLine("          ON T10.CD_HANBAITEN = V224.CD_HANBAITEN");
            sb.AppendLine("         AND T10.CD_KAISYA = V224.CD_KAISYA");
            sb.AppendLine("         AND T10.CD_STAFF = V224.CD_SYAIN");
            sb.AppendLine("        LEFT JOIN TBV0201M M201 /* 共通店舗DB */");
            sb.AppendLine("          ON T10.CD_HANBAITEN = M201.CD_HANBAITEN");
            sb.AppendLine("         AND T10.CD_KAISYA = M201.CD_KAISYA AND T10.CD_STAFFTEN = M201.CD_TENPO");
            sb.AppendLine("    LEFT JOIN TVWL023M M023 /* 客属性マスタ */");
            sb.AppendLine("      ON T11.CD_HANBAITEN = M023.CD_HANBAITEN");
            sb.AppendLine("     AND T11.CD_KAISYA = M023.CD_KAISYA AND M023.CD_TENPO = :CD_TENPO AND T10.KB_KYAKUZOKUSEI = M023.KB_KYAKUZOKUSEI");
            sb.AppendLine("WHERE");
            sb.AppendLine("      T11.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND T11.CD_VCL = :CD_VCL");
            sb.AppendLine("  AND T11.CD_CSTMR = :CD_CSTMR");
            sb.AppendLine("  AND T13.KB_ZOKUGARA = :KB_ZOKUGARA");

            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_VCL", vclCd);
            command.Add(":CD_CSTMR", cstmrCd);
            command.Add(":KB_ZOKUGARA", "0"); // ご本人
            command.Add(":CD_TENPO", tenpoCd.PadRight(3));

            this.Fill(dt, command);

            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            // 店舗コードを格納
            dto.CdTenpo = tenpoCd;

            // 前回来店情報を取得
            dto = GetLastRaitenInfo(dto);

            return dto;
        }

        /// <summary>
        /// 来店通知を元にしたヘッダー情報を取得する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>ヘッダー情報（来店通知）</returns>
        public DetailCommonHeaderDTO GetRaitenInfo(decimal rttCd, decimal cstmrCd)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            DetailCommonHeaderDTO dto = new DetailCommonHeaderDTO();

            sb.AppendLine("SELECT");
            sb.AppendLine("  V225.CD_RTT,");            // 来店通知ID
            sb.AppendLine("  V225.CD_YOYAKU,");         // 予約ID　※名前未入力時の予約有無確認用
            sb.AppendLine("  V225.CD_KAISYA,");         // 会社コード
            sb.AppendLine("  V225.CD_TENPO,");          // 店舗コード
            sb.AppendLine("  V225.DT_KENTI,");          // 今回来店日時　※前回来店日時取得用
            sb.AppendLine("  V225.CD_CSTMR,");          // 顧客ID　※前回来店日時取得用
            sb.AppendLine("  V225.CD_VCL,");            // 車両ID　※前回来店日時取得用
            sb.AppendLine("  V225.CD_TODOID,");         // ToDoリストID（申し送りフラグ）
            sb.AppendLine("  V225.FG_TANJYOBI,");       // 誕生日フラグ
            sb.AppendLine("  V225.FG_EKEA,");           // eケア有無フラグ
            sb.AppendLine("  V225.MJ_SNTAGYME,");       // 受付時その他ご用命
            sb.AppendLine("  V225.MJ_KYAKUZOKUSEI,");   // 属性名
            sb.AppendLine("  V225.NO_DNOSEIRI MJ_DAISYAME,"); // 代車名(代車整理番号)
            sb.AppendLine("  V225.CD_SKSIKINO,");       // データ作成アプリID
            sb.AppendLine("  V225.MJ_VCLPICNM,");       // 車両画像ファイル名
            sb.AppendLine("  T10.CD_DCSTMR,");          // 基幹顧客ID　※誕生日フラグ取得用
            sb.AppendLine("  DECODE(T13.CD_CSTMR, T13.CD_KANRENCSTMR, NULL, T10_2.KN_OKYAKUSE) AS KN_OKYAKUSE_SIYO,");      // お客様カナ姓（使用者）
            sb.AppendLine("  DECODE(T13.CD_CSTMR, T13.CD_KANRENCSTMR, NULL, T10_2.KN_OKYAKUME) AS KN_OKYAKUME_SIYO,");      // お客様カナ名（使用者）
            sb.AppendLine("  DECODE(T13.CD_CSTMR, T13.CD_KANRENCSTMR, NULL, T10_2.KJ_OKYAKUM) AS KJ_OKYAKUM_SIYO,");        // お客さま名漢字（使用者）
            sb.AppendLine("  T10.KN_OKYAKUSE AS KN_OKYAKUSE_MEIGI,");      // お客様カナ姓（名義人）
            sb.AppendLine("  T10.KN_OKYAKUME AS KN_OKYAKUME_MEIGI,");      // お客様カナ名（名義人）
            sb.AppendLine("  T10.KJ_OKYAKUM AS KJ_OKYAKUM_MEIGI,");         // お客さま名漢字（名義人）
            sb.AppendLine("  T10.KJ_KYAYOBI1,");        // 顧客予備区分値1
            sb.AppendLine("  T10.KJ_KYAYOBI2,");        // 顧客予備区分値2
            sb.AppendLine("  V224.SYAINSEIYAKU,");      // 担当SC
            sb.AppendLine("  M201.KJ_TENTANMS,");       // 担当店舗
            sb.AppendLine("  T11.KJ_RIKUSIM,");         // 登録ＮＯ陸支名称
            sb.AppendLine("  T11.KB_NOSYASYU,");        // 登録ＮＯ車種区分
            sb.AppendLine("  T11.CD_NOGYOTAID,");       // 登録ＮＯ業態コード(表示)
            sb.AppendLine("  T11.NO_NOSEIRI,");         // 登録ＮＯ整理番号
            sb.AppendLine("  T11.MJ_SYAMEI,");          // 車名
            sb.AppendLine("  T11.MJ_COLOR");            // カラー名称
            sb.AppendLine("FROM (");
            sb.AppendLine(" SELECT ");
            sb.AppendLine(" T25.CD_HANBAITEN ");
            sb.AppendLine(" , T25.CD_RTT ");
            sb.AppendLine(" , T25.CD_KAISYA ");
            sb.AppendLine(" , T25.CD_TENPO ");
            sb.AppendLine(" , T25.CD_VCL ");
            sb.AppendLine(" , T25.CD_CSTMR ");
            sb.AppendLine(" , T25.DT_KENTI ");
            sb.AppendLine(" , T25.KJ_RIKUSIM ");
            sb.AppendLine(" , T25.KB_ONAJI ");
            sb.AppendLine(" , T25.MJ_VCLPICNM ");
            sb.AppendLine(" , NVL(T25.CD_YOYAKU,0) CD_YOYAKU ");
            sb.AppendLine(" --申し送り有無（※旧TODOリストID） ");
            sb.AppendLine(" , ( ");
            sb.AppendLine(" SELECT CASE WHEN COUNT(T22.CD_MSOKLIST) > 0 THEN 1 ELSE 0 END ");
            sb.AppendLine(" FROM TVWL022T T22 ");
            sb.AppendLine(" WHERE T22.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine(" AND T22.CD_RTT = :CD_RTT ");
            sb.AppendLine(" AND T22.CD_STATUS IN ('00' , '90') ");
            sb.AppendLine(" ) CD_TODOID ");
            sb.AppendLine(" , T25.FG_TANJYOBI ");
            sb.AppendLine(" , T25.FG_EKEA ");
            sb.AppendLine(" , T25.CD_UKEST ");
            sb.AppendLine(" ---------------------------------------------------------------------- ");
            sb.AppendLine(" --その他ご用命 ");
            sb.AppendLine(" , (SELECT COUNT(1) FROM TVWL021T T ");
            sb.AppendLine(" WHERE (T.CD_HANBAITEN = T25.CD_HANBAITEN ");
            sb.AppendLine(" AND T.CD_KAISYA = T25.CD_KAISYA ");
            sb.AppendLine(" AND T.CD_TENPO = T25.CD_TENPO ");
            sb.AppendLine(" AND T.CD_CSTMR = T25.CD_CSTMR ");
            sb.AppendLine(" AND T.CD_VCL = T25.CD_VCL ");
            sb.AppendLine(" AND T25.DT_KENTI BETWEEN TRUNC(T.DT_SAKUSEI) AND TRUNC(T.DT_SAKUSEI + 1)) ");
            sb.AppendLine(" OR ");
            sb.AppendLine(" (T.CD_HANBAITEN = T01.CD_HANBAITEN ");
            sb.AppendLine(" AND T.CD_KAISYA = T01.CD_KAISYA ");
            sb.AppendLine(" AND T.CD_TENPO = T01.CD_TENPO ");
            sb.AppendLine(" AND T.CD_CSTMR = T01.CD_CSTMR ");
            sb.AppendLine(" AND T.CD_VCL = T01.CD_VCL ");
            sb.AppendLine(" AND T.DT_YOYAKU = T01.DT_YOYAKU ");
            sb.AppendLine(" AND T.TM_YOTEI = T01.TM_YOTEI) ");
            sb.AppendLine(" ) AS MJ_SNTAGYME ");
            sb.AppendLine(" ---------------------------------------------------------------------- ");
            sb.AppendLine(" , T25.CD_SKSIKINO ");
            sb.AppendLine(" , T10.KB_KYAKUZOKUSEI --客属性 ");
            sb.AppendLine(" , M23.MJ_KYAKUZOKUSEI --属性名 ");
            sb.AppendLine(" --店内行先エリアコード（客属性から初期値を設定。行先登録画面で使用する） ");
            sb.AppendLine(" , ");
            sb.AppendLine(" (SELECT COUNT(1) AS NO_DNOSEIRI ");
            sb.AppendLine(" FROM TVWL101T ");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine(" AND KB_DELETE <> '1' ");
            sb.AppendLine(" AND NO_DNOSEIRI IS NOT NULL ");
            sb.AppendLine(" AND CD_RTT = :CD_RTT ");
            sb.AppendLine(" ) AS NO_DNOSEIRI ");
            sb.AppendLine(" FROM TVWL225T T25 --来店通知 ");
            sb.AppendLine(" LEFT JOIN TVWL010T T10 --顧客基本 ");
            sb.AppendLine(" ON T25.CD_HANBAITEN = T10.CD_HANBAITEN ");
            sb.AppendLine(" AND T25.CD_CSTMR = T10.CD_CSTMR ");
            sb.AppendLine(" LEFT JOIN TVWL101T T01 --予約リスト ");
            sb.AppendLine(" ON T25.CD_HANBAITEN = T01.CD_HANBAITEN ");
            sb.AppendLine(" AND T25.CD_YOYAKU = T01.CD_YOYAKU ");
            sb.AppendLine(" AND T25.CD_KAISYA = T01.CD_KAISYA ");
            sb.AppendLine(" AND T25.CD_TENPO = T01.CD_TENPO ");
            sb.AppendLine(" /**** ご本人情報 ****/ ");
            sb.AppendLine(" LEFT JOIN TVWL227T T227 ");
            sb.AppendLine(" ON T25.CD_HANBAITEN = T227.CD_HANBAITEN ");
            sb.AppendLine(" AND T25.CD_RTT = T227.CD_RTT ");
            sb.AppendLine(" AND T227.KB_ZOKUGARA = '0' --ご本人 ");
            sb.AppendLine(" LEFT JOIN TVWL023M M23 --客属性名 ");
            sb.AppendLine(" ON M23.CD_HANBAITEN = T25.CD_HANBAITEN ");
            sb.AppendLine(" AND M23.CD_KAISYA = T25.CD_KAISYA ");
            sb.AppendLine(" AND M23.CD_TENPO = T25.CD_TENPO ");
            sb.AppendLine(" AND T10.KB_KYAKUZOKUSEI = M23.KB_KYAKUZOKUSEI ");
            sb.AppendLine(" WHERE T25.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine(" AND T25.CD_RTT = :CD_RTT ");
            sb.AppendLine(" ) V225 /* 来店リストView */ ");
            sb.AppendLine("    INNER JOIN TVWL013T T13 /* 顧客関連性 */");
            sb.AppendLine("      ON V225.CD_HANBAITEN = T13.CD_HANBAITEN");
            sb.AppendLine("      AND V225.CD_VCL = T13.CD_VCL AND V225.CD_CSTMR = T13.CD_CSTMR");
            sb.AppendLine("      INNER JOIN TVWL010T T10 /* おもてなし_顧客基本 */");
            sb.AppendLine("        ON T13.CD_HANBAITEN = T10.CD_HANBAITEN");
            sb.AppendLine("       AND T13.CD_CSTMR = T10.CD_CSTMR");
            sb.AppendLine("      LEFT JOIN TVWL010T T10_2 /* おもてなし_顧客基本 */");
            sb.AppendLine("        ON T13.CD_HANBAITEN = T10_2.CD_HANBAITEN");
            sb.AppendLine("       AND T13.CD_KANRENCSTMR = T10_2.CD_CSTMR");
            sb.AppendLine("        LEFT OUTER JOIN ");
            sb.AppendLine(" ( SELECT ");
            sb.AppendLine("    T.CD_HANBAITEN");
            sb.AppendLine("  , T.CD_KAISYA");
            sb.AppendLine("  , T.CD_SYAIN");
            sb.AppendLine("  , CASE M003.MJ_SETVALUE");
            sb.AppendLine("      WHEN '1' THEN REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')");
            sb.AppendLine("      WHEN '0' THEN REGEXP_REPLACE(T.KJ_SYAINMEI , '　','')");
            sb.AppendLine("      ELSE REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')");
            sb.AppendLine("    END SYAINSEIYAKU");
            sb.AppendLine(" FROM ");
            sb.AppendLine("   (");
            sb.AppendLine("    SELECT");
            sb.AppendLine("       S244.CD_HANBAITEN");
            sb.AppendLine("     , S244.CD_KAISYA");
            sb.AppendLine("     , S244.CD_SYOZOTEN AS CD_TENPO");
            sb.AppendLine("     , S244.CD_SYAIN");
            sb.AppendLine("     , S244.KJ_SYAINMEI");
            sb.AppendLine("     , S244.DD_TAISYOKU");
            sb.AppendLine("     , '0' KB_SAKUSEISYS");
            sb.AppendLine("    FROM");
            sb.AppendLine("      TVWL010T T10");
            sb.AppendLine("    INNER JOIN TBV0214M S244");
            sb.AppendLine("      ON T10.CD_HANBAITEN = S244.CD_HANBAITEN");
            sb.AppendLine("      AND T10.CD_STAFF = S244.CD_SYAIN");
            sb.AppendLine("    WHERE T10.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("      AND T10.CD_CSTMR = :CD_CSTMR");
            sb.AppendLine("    UNION ALL");
            sb.AppendLine("    SELECT");
            sb.AppendLine("       M222.CD_HANBAITEN");
            sb.AppendLine("     , M222.CD_KAISYA");
            sb.AppendLine("     , M222.CD_TENPO");
            sb.AppendLine("     , M222.CD_SYAIN");
            sb.AppendLine("     , M222.KJ_SYAINMEI");
            sb.AppendLine("     , M222.DD_TAISYOKU");
            sb.AppendLine("     , '1' KB_SAKUSEISYS");
            sb.AppendLine("    FROM");
            sb.AppendLine("      TVWL010T T10");
            sb.AppendLine("    INNER JOIN TVWL222M M222");
            sb.AppendLine("      ON T10.CD_HANBAITEN = M222.CD_HANBAITEN");
            sb.AppendLine("      AND T10.CD_STAFF = M222.CD_SYAIN");
            sb.AppendLine("    WHERE T10.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("      AND T10.CD_CSTMR = :CD_CSTMR");
            sb.AppendLine("    AND NOT EXISTS");
            sb.AppendLine("      (");
            sb.AppendLine("        SELECT");
            sb.AppendLine("          1");
            sb.AppendLine("        FROM");
            sb.AppendLine("          TVWL010T T10");
            sb.AppendLine("        INNER JOIN TBV0214M S244");
            sb.AppendLine("          ON T10.CD_HANBAITEN = S244.CD_HANBAITEN");
            sb.AppendLine("          AND T10.CD_STAFF = S244.CD_SYAIN");
            sb.AppendLine("        WHERE S244.CD_HANBAITEN = M222.CD_HANBAITEN");
            sb.AppendLine("        AND T10.CD_CSTMR = :CD_CSTMR");
            sb.AppendLine("        AND S244.CD_KAISYA = M222.CD_KAISYA");
            sb.AppendLine("        AND S244.CD_SYAIN = M222.CD_SYAIN");
            sb.AppendLine("      )");
            sb.AppendLine(" ) T");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("   TVWL223M M223");
            sb.AppendLine(" ON");
            sb.AppendLine("   T.CD_HANBAITEN = M223.CD_HANBAITEN");
            sb.AppendLine(" AND T.CD_KAISYA = M223.CD_KAISYA");
            sb.AppendLine(" AND T.CD_TENPO = M223.CD_TENPO");
            sb.AppendLine(" AND T.CD_SYAIN = M223.CD_SYAIN");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("   TVWL231M M231");
            sb.AppendLine(" ON");
            sb.AppendLine("   M223.CD_HANBAITEN = M231.CD_HANBAITEN");
            sb.AppendLine("AND M223.CD_KAISYA = M231.CD_KAISYA");
            sb.AppendLine("AND M223.CD_TENPO = M231.CD_TENPO");
            sb.AppendLine("AND M223.CD_YAKUSYOKU = M231.CD_YAKUSYOKU");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("   TVWL003M M003");
            sb.AppendLine(" ON");
            sb.AppendLine("   M231.CD_HANBAITEN = M003.CD_HANBAITEN");
            sb.AppendLine(" AND M231.CD_KAISYA = M003.CD_KAISYA");
            sb.AppendLine(" AND M231.CD_TENPO = M003.CD_TENPO");
            sb.AppendLine(" AND M003.CD_SETTING='0049'");
            sb.AppendLine(" ) V224 /* スタッフマスタView */");
            sb.AppendLine("          ON T10.CD_HANBAITEN = V224.CD_HANBAITEN");
            sb.AppendLine("         AND T10.CD_STAFF = V224.CD_SYAIN");
            sb.AppendLine("         AND T10.CD_KAISYA = V224.CD_KAISYA");
            sb.AppendLine("        LEFT OUTER JOIN TBV0201M M201 /* 共通店舗DB */");
            sb.AppendLine("          ON T10.CD_HANBAITEN = M201.CD_HANBAITEN");
            sb.AppendLine("         AND T10.CD_KAISYA = M201.CD_KAISYA AND T10.CD_STAFFTEN = M201.CD_TENPO");
            sb.AppendLine("    INNER JOIN TVWL011T T11 /* おもてなし_車両基本 */");
            sb.AppendLine("      ON V225.CD_HANBAITEN = T11.CD_HANBAITEN");
            sb.AppendLine("     AND V225.CD_VCL = T11.CD_VCL AND V225.CD_CSTMR = T11.CD_CSTMR");
            sb.AppendLine("WHERE");
            sb.AppendLine("      V225.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND V225.CD_RTT = :CD_RTT");
            sb.AppendLine("  AND T13.KB_ZOKUGARA = :KB_ZOKUGARA");

            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", rttCd);
            command.Add(":KB_ZOKUGARA", "0"); // ご本人
            command.Add(":CD_CSTMR", cstmrCd);
            this.Fill(dt, command);

            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            // 前回来店情報を取得
            dto = GetLastRaitenInfo(dto);

            return dto;
        }

        /// <summary>
        /// 来店予定リストを元にしたヘッダー情報を取得する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>ヘッダー情報（来店予定リスト）</returns>
        public DetailCommonHeaderDTO GetRaitenYoteiInfo(decimal yoyakuCd)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            DetailCommonHeaderDTO dto = new DetailCommonHeaderDTO();

            // 別名は来店通知の項目名に合わせている
            sb.AppendLine("SELECT");
            sb.AppendLine("  0 CD_RTT,");                      // 来店通知ID
            sb.AppendLine("  :CD_YOYAKU CD_YOYAKU,");          // 予約ID　※名前未入力時の予約有無確認用
            sb.AppendLine("  '' CD_SKSIKINO,");                // データ作成アプリID
            sb.AppendLine("  T101.CD_KAISYA,");                // 会社コード
            sb.AppendLine("  T101.CD_TENPO,");                 // 店舗コード
            sb.AppendLine("  TO_TIMESTAMP(T101.DT_YOYAKU || T101.TM_YOTEI, 'YYYYMMDDHH24MISS') DT_KENTI,");  // 今回来店日時　※前回来店日時取得用
            sb.AppendLine("  T101.MJ_DAISYAME,");              // 代車名
            sb.AppendLine("  T101.CD_VCL,");                   // 顧客ID　※前回来店日時取得用
            sb.AppendLine("  T101.CD_CSTMR,");                 // 車両ID　※前回来店日時取得用
            sb.AppendLine("  T101.KB_EXTBIRTH FG_TANJYOBI,");  // 誕生日フラグ
            sb.AppendLine("  T101.KB_EXTECARE FG_EKEA,");      // eケア有無フラグ
            sb.AppendLine("  (SELECT CASE WHEN COUNT(T22.CD_MSOKLIST) > 0 THEN 1 ELSE 0 END FROM TVWL022T T22");
            sb.AppendLine("    WHERE T22.CD_HANBAITEN = T101.CD_HANBAITEN AND T22.CD_YOYAKU = T101.CD_YOYAKU) CD_TODOID,"); // ToDoリストID（申し送りフラグ）
            sb.AppendLine("  T11.KJ_RIKUSIM,");                // 登録ＮＯ陸支名称
            sb.AppendLine("  T11.KB_NOSYASYU,");               // 登録ＮＯ車種区分
            sb.AppendLine("  T11.CD_NOGYOTAID,");              // 登録ＮＯ業態コード(表示)
            sb.AppendLine("  T11.NO_NOSEIRI,");                // 登録ＮＯ整理番号
            sb.AppendLine("  T11.MJ_SYAMEI,");                 // 車名
            sb.AppendLine("  T11.MJ_COLOR,");                  // カラー名称
            sb.AppendLine("  T10.CD_DCSTMR,");                 // 基幹顧客ID　※誕生日フラグ取得用
            sb.AppendLine("  DECODE(T13.CD_CSTMR, T13.CD_KANRENCSTMR, NULL, T10_2.KN_OKYAKUSE) AS KN_OKYAKUSE_SIYO,");      // お客様カナ姓（使用者）
            sb.AppendLine("  DECODE(T13.CD_CSTMR, T13.CD_KANRENCSTMR, NULL, T10_2.KN_OKYAKUME) AS KN_OKYAKUME_SIYO,");      // お客様カナ名（使用者）
            sb.AppendLine("  DECODE(T13.CD_CSTMR, T13.CD_KANRENCSTMR, NULL, T10_2.KJ_OKYAKUM) AS KJ_OKYAKUM_SIYO,");        // お客さま名漢字（使用者）
            sb.AppendLine("  T10.KN_OKYAKUSE AS KN_OKYAKUSE_MEIGI,");      // お客様カナ姓（名義人）
            sb.AppendLine("  T10.KN_OKYAKUME AS KN_OKYAKUME_MEIGI,");      // お客様カナ名（名義人）
            sb.AppendLine("  T10.KJ_OKYAKUM AS KJ_OKYAKUM_MEIGI,");         // お客さま名漢字（名義人）
            sb.AppendLine("  T10.KJ_KYAYOBI1,");               // 顧客予備区分値1
            sb.AppendLine("  T10.KJ_KYAYOBI2,");               // 顧客予備区分値2
            sb.AppendLine("  V224.SYAINSEIYAKU,");             // 担当SC
            sb.AppendLine("  M201.KJ_TENTANMS,");              // 担当店舗
            sb.AppendLine("  M023.MJ_KYAKUZOKUSEI,");          // 属性名
            sb.AppendLine("  V242.MJ_VALUE MJ_SNTAGYME ");    // 受付時その他ご用命
            sb.AppendLine("  FROM");
            sb.AppendLine("  (");
            sb.AppendLine("    SELECT");
            sb.AppendLine("      T101.CD_HANBAITEN,");
            sb.AppendLine("      MIN(T101.CD_YOYAKU) KEEP (DENSE_RANK FIRST ORDER BY TO_NUMBER(NVL(T101.CD_MOKUTEKI,'99'))) CD_YOYAKU, ");
            sb.AppendLine("      T101.CD_KAISYA,");
            sb.AppendLine("      T101.CD_TENPO,");
            sb.AppendLine("      T101.DT_YOYAKU,");
            sb.AppendLine("      T101.TM_YOTEI,");
            sb.AppendLine("      MIN(T101.NO_DNOSEIRI) MJ_DAISYAME,");
            sb.AppendLine("      T101.CD_VCL,");
            sb.AppendLine("      T101.CD_CSTMR, ");
            sb.AppendLine("      T101.CD_RTT, ");
            sb.AppendLine("      T101.CD_STATUS, ");
            sb.AppendLine("      MAX(T101.KB_EXTBIRTH) KB_EXTBIRTH,");
            sb.AppendLine("      MAX(T101.KB_EXTECARE) KB_EXTECARE");
            sb.AppendLine("    FROM");
            sb.AppendLine("      (");
            sb.AppendLine("        SELECT CD_HANBAITEN,");
            sb.AppendLine("               CD_YOYAKU, CD_KAISYA, CD_TENPO, DT_YOYAKU, TM_YOTEI, CD_VCL, CD_CSTMR");
            sb.AppendLine("        FROM TVWL101T");
            sb.AppendLine("        WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("          AND CD_YOYAKU = :CD_YOYAKU");
            sb.AppendLine("      ) T101P");
            sb.AppendLine("      INNER JOIN TVWL101T T101");
            sb.AppendLine("        ON T101P.CD_HANBAITEN = T101.CD_HANBAITEN");
            sb.AppendLine("           AND T101P.CD_KAISYA = T101.CD_KAISYA AND T101P.CD_TENPO = T101.CD_TENPO AND T101P.DT_YOYAKU = T101.DT_YOYAKU AND T101P.TM_YOTEI = T101.TM_YOTEI");
            sb.AppendLine("           AND T101P.CD_VCL = T101.CD_VCL AND T101P.CD_CSTMR = T101.CD_CSTMR");
            sb.AppendLine("    GROUP BY");
            sb.AppendLine("      T101.CD_HANBAITEN,");
            sb.AppendLine("      T101.CD_KAISYA,");
            sb.AppendLine("      T101.CD_TENPO,");
            sb.AppendLine("      T101.DT_YOYAKU,");
            sb.AppendLine("      T101.TM_YOTEI,");
            sb.AppendLine("      T101.CD_VCL,");
            sb.AppendLine("      T101.CD_CSTMR,");
            sb.AppendLine("      T101.CD_RTT, ");
            sb.AppendLine("      T101.CD_STATUS ");
            sb.AppendLine("  ) T101 /* 来店予定リスト */");
            sb.AppendLine("    INNER JOIN TVWL011T T11 /* おもてなし_車両基本 */");
            sb.AppendLine("      ON  T101.CD_HANBAITEN = T11.CD_HANBAITEN");
            sb.AppendLine("      AND T101.CD_VCL = T11.CD_VCL AND T101.CD_CSTMR = T11.CD_CSTMR");
            sb.AppendLine("    INNER JOIN TVWL013T T13 /* 顧客関連性 */");
            sb.AppendLine("      ON  T101.CD_HANBAITEN = T13.CD_HANBAITEN");
            sb.AppendLine("      AND T101.CD_VCL = T13.CD_VCL AND T101.CD_CSTMR = T13.CD_CSTMR");
            sb.AppendLine("      INNER JOIN TVWL010T T10 /* おもてなし_顧客基本 */");
            sb.AppendLine("        ON  T13.CD_HANBAITEN = T10.CD_HANBAITEN");
            sb.AppendLine("        AND T13.CD_CSTMR = T10.CD_CSTMR");
            sb.AppendLine("        LEFT JOIN TVWL010T T10_2 /* おもてなし_顧客基本 */");
            sb.AppendLine("          ON  T13.CD_HANBAITEN = T10_2.CD_HANBAITEN");
            sb.AppendLine("          AND T13.CD_KANRENCSTMR = T10_2.CD_CSTMR");
            sb.AppendLine("        LEFT OUTER JOIN  /* スタッフマスタView */");
            sb.AppendLine("  (    SELECT");
            sb.AppendLine("      T.CD_HANBAITEN");
            sb.AppendLine("    , T.CD_KAISYA");
            sb.AppendLine("    , T.CD_TENPO");
            sb.AppendLine("    , T.CD_SYAIN");
            sb.AppendLine("    , T.KJ_SYAINMEI");
            sb.AppendLine("    , M223.CD_YAKUSYOKU");
            sb.AppendLine("    , M231.MJ_YAKUSYOKU");
            sb.AppendLine("    , T.DD_TAISYOKU");
            sb.AppendLine("    , M223.MJ_MAIL");
            sb.AppendLine("    , M223.CD_PEASYAIN");
            sb.AppendLine("    , M223.KB_KMAILUMU");
            sb.AppendLine("    , M223.CD_VLAYOUT");
            sb.AppendLine("    , T.KB_SAKUSEISYS");
            sb.AppendLine("    , M223.NO_GROUP");
            sb.AppendLine("    , M223.NO_DISPODR");
            sb.AppendLine("    , CASE M003.MJ_SETVALUE");
            sb.AppendLine("       WHEN '1' THEN  REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')");
            sb.AppendLine("       WHEN '0' THEN REGEXP_REPLACE(T.KJ_SYAINMEI , '　','')");
            sb.AppendLine("       ELSE  REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')");
            sb.AppendLine("      END SYAINSEIYAKU");
            sb.AppendLine("    FROM");
            sb.AppendLine("     (");
            sb.AppendLine("       SELECT");
            sb.AppendLine("         S244.CD_HANBAITEN");
            sb.AppendLine("       , S244.CD_KAISYA");
            sb.AppendLine("       , S244.CD_SYOZOTEN AS CD_TENPO");
            sb.AppendLine("       , S244.CD_SYAIN");
            sb.AppendLine("       , S244.KJ_SYAINMEI");
            sb.AppendLine("       , S244.DD_TAISYOKU");
            sb.AppendLine("       , '0' KB_SAKUSEISYS");
            sb.AppendLine("       FROM");
            sb.AppendLine("        TBV0214M S244");
            sb.AppendLine("       UNION");
            sb.AppendLine("       SELECT");
            sb.AppendLine("         M222.CD_HANBAITEN");
            sb.AppendLine("       , M222.CD_KAISYA");
            sb.AppendLine("       , M222.CD_TENPO");
            sb.AppendLine("       , M222.CD_SYAIN");
            sb.AppendLine("       , M222.KJ_SYAINMEI");
            sb.AppendLine("       , M222.DD_TAISYOKU");
            sb.AppendLine("       , '1' KB_SAKUSEISYS");
            sb.AppendLine("       FROM");
            sb.AppendLine("        TVWL222M M222");
            sb.AppendLine("       WHERE NOT EXISTS");
            sb.AppendLine("        (");
            sb.AppendLine("          SELECT *");
            sb.AppendLine("          FROM");
            sb.AppendLine("            TBV0214M S244");
            sb.AppendLine("          WHERE");
            sb.AppendLine("          S244.CD_HANBAITEN = M222.CD_HANBAITEN");
            sb.AppendLine("          AND S244.CD_KAISYA = M222.CD_KAISYA");
            sb.AppendLine("          AND S244.CD_SYAIN = M222.CD_SYAIN");
            sb.AppendLine("          AND S244.CD_SYOZOTEN = M222.CD_TENPO -- 店舗違いは重複に含めない");
            sb.AppendLine("        )");
            sb.AppendLine("     ) T");
            sb.AppendLine("    LEFT JOIN");
            sb.AppendLine("     TVWL223M M223");
            sb.AppendLine("    ON");
            sb.AppendLine("        T.CD_HANBAITEN = M223.CD_HANBAITEN");
            sb.AppendLine("    AND T.CD_KAISYA = M223.CD_KAISYA");
            sb.AppendLine("    AND T.CD_TENPO = M223.CD_TENPO");
            sb.AppendLine("    AND T.CD_SYAIN = M223.CD_SYAIN");
            sb.AppendLine("    LEFT JOIN");
            sb.AppendLine("     TVWL231M M231");
            sb.AppendLine("    ON");
            sb.AppendLine("        M223.CD_HANBAITEN = M231.CD_HANBAITEN");
            sb.AppendLine("    AND M223.CD_KAISYA = M231.CD_KAISYA");
            sb.AppendLine("    AND M223.CD_TENPO  = M231.CD_TENPO");
            sb.AppendLine("    AND M223.CD_YAKUSYOKU = M231.CD_YAKUSYOKU");
            sb.AppendLine("    LEFT JOIN ");
            sb.AppendLine("     TVWL003M M003");
            sb.AppendLine("    ON");
            sb.AppendLine("        M231.CD_HANBAITEN = M003.CD_HANBAITEN");
            sb.AppendLine("    AND M231.CD_KAISYA = M003.CD_KAISYA");
            sb.AppendLine("    AND M231.CD_TENPO  = M003.CD_TENPO");
            sb.AppendLine("    AND M003.CD_SETTING='0049'");
            sb.AppendLine("  )V224");
            sb.AppendLine("          ON T10.CD_HANBAITEN = V224.CD_HANBAITEN");
            sb.AppendLine("         AND T10.CD_STAFF = V224.CD_SYAIN");
            sb.AppendLine("         AND T10.CD_KAISYA = V224.CD_KAISYA");
            sb.AppendLine("        LEFT OUTER JOIN TBV0201M M201 /* 共通店舗DB */");
            sb.AppendLine("          ON T10.CD_HANBAITEN = M201.CD_HANBAITEN");
            sb.AppendLine("         AND T10.CD_KAISYA = M201.CD_KAISYA AND T10.CD_STAFFTEN = M201.CD_TENPO");
            sb.AppendLine("    LEFT JOIN TVWL023M M023 /* 客属性マスタ */");
            sb.AppendLine("      ON T101.CD_HANBAITEN = M023.CD_HANBAITEN");
            sb.AppendLine("     AND T101.CD_KAISYA = M023.CD_KAISYA AND T101.CD_TENPO = M023.CD_TENPO AND T10.KB_KYAKUZOKUSEI = M023.KB_KYAKUZOKUSEI");
            sb.AppendLine("    LEFT JOIN ");
            sb.AppendLine("    (  SELECT ");
            sb.AppendLine("            T01.CD_HANBAITEN");
            sb.AppendLine("        ,   T01.CD_KAISYA");
            sb.AppendLine("        ,   T01.CD_TENPO ");
            sb.AppendLine("        ,   T01.CD_CSTMR");
            sb.AppendLine("        ,   T01.CD_VCL");
            sb.AppendLine("        ,   T01.CD_RTT      CD_RTUKE");
            sb.AppendLine("        ,   T01.DT_YOYAKU");
            sb.AppendLine("        ,   T01.TM_YOTEI");
            sb.AppendLine("        , REGEXP_REPLACE(NVL2(T21Y.GOYOMEI,T21Y.GOYOMEI || ',','') || NVL(T21T.GOYOMEI,''),'(,$|,,$)','') MJ_VALUE");
            sb.AppendLine("    FROM");
            sb.AppendLine("    (  SELECT ");
            sb.AppendLine("                T101.CD_HANBAITEN,");
            sb.AppendLine("                T101.CD_KAISYA,T101.CD_TENPO,T101.CD_CSTMR,T101.CD_VCL,T101.DT_YOYAKU,T101.TM_YOTEI,T101.CD_RTT");
            sb.AppendLine("        FROM    TVWL101T T101");
            sb.AppendLine("        WHERE   T101.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("        AND T101.CD_YOYAKU = :CD_YOYAKU");
            sb.AppendLine("        AND T101.KB_DELETE = '0'");
            sb.AppendLine("        AND T101.CD_STATUS <> '04'");
            sb.AppendLine("        GROUP BY");
            sb.AppendLine("                T101.CD_HANBAITEN,");
            sb.AppendLine("                T101.CD_KAISYA,T101.CD_TENPO,T101.CD_CSTMR,T101.CD_VCL,T101.DT_YOYAKU,T101.TM_YOTEI,T101.CD_RTT");
            sb.AppendLine("    ) T01");
            sb.AppendLine("    /****　ご用命リスト ******/");
            sb.AppendLine("    LEFT JOIN ");
            sb.AppendLine("    (  SELECT ");
            sb.AppendLine("                T.CD_HANBAITEN  ");
            sb.AppendLine("             ,  T.CD_KAISYA , T.CD_TENPO , T.CD_VCL,  T.CD_CSTMR , T.DT_YOYAKU , T.TM_YOTEI ");
            sb.AppendLine("             ,  LISTAGG(REPLACE(T.MJ_VALUE,',','&#44;'),',') WITHIN GROUP (order by NVL(T.KB_GOYOMEI,'9') ,CASE WHEN NVL(T.CD_GOYOMEI,'0  ') = '0  ' THEN '999' ELSE T.CD_GOYOMEI END ,  T.CD_GYMELIST) GOYOMEI ");
            sb.AppendLine("       FROM TVWL021T T ");
            sb.AppendLine("       WHERE");
            sb.AppendLine("            T.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("        AND T.CD_YOYAKU = :CD_YOYAKU");
            sb.AppendLine("        AND T.CD_RTUKE  IS NULL --受付完了していない");
            sb.AppendLine("        AND T.CD_STATUS = '00' ");
            sb.AppendLine("        AND T.KB_DELRESERVE = '0'");
            sb.AppendLine("       GROUP BY T.CD_HANBAITEN ");
            sb.AppendLine("             ,  T.CD_KAISYA , T.CD_TENPO , T.CD_VCL,  T.CD_CSTMR , T.DT_YOYAKU , T.TM_YOTEI ");
            sb.AppendLine("     ) T21Y");
            sb.AppendLine("    ON  T21Y.CD_HANBAITEN = T01.CD_HANBAITEN");
            sb.AppendLine("    AND T21Y.CD_KAISYA  = T01.CD_KAISYA");
            sb.AppendLine("    AND T21Y.CD_TENPO   = T01.CD_TENPO");
            sb.AppendLine("    AND T21Y.CD_VCL     = T01.CD_VCL");
            sb.AppendLine("    AND T21Y.CD_CSTMR   = T01.CD_CSTMR");
            sb.AppendLine("    AND T21Y.DT_YOYAKU  = T01.DT_YOYAKU");
            sb.AppendLine("    AND T21Y.TM_YOTEI   = T01.TM_YOTEI");
            sb.AppendLine("    LEFT JOIN");
            sb.AppendLine("      (SELECT T.CD_HANBAITEN , ");
            sb.AppendLine("              T.CD_RTUKE , LISTAGG(REPLACE(T.MJ_VALUE,',','&#44;'),',') WITHIN GROUP (order by NVL(T.KB_GOYOMEI,'9') ,CASE WHEN NVL(T.CD_GOYOMEI,'0  ') = '0  ' THEN '999' ELSE T.CD_GOYOMEI END ,  T.CD_GYMELIST) GOYOMEI ");
            sb.AppendLine("      FROM TVWL021T T ");
            sb.AppendLine("      WHERE ");
            sb.AppendLine("           T.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("       AND T.CD_RTUKE IS NOT NULL");
            sb.AppendLine("      GROUP BY T.CD_HANBAITEN , "); ;
            sb.AppendLine("               T.CD_RTUKE ");
            sb.AppendLine("     ) T21T");
            sb.AppendLine("    ON  T01.CD_HANBAITEN = T21T.CD_HANBAITEN");
            sb.AppendLine("    AND T01.CD_RTT = T21T.CD_RTUKE");
            sb.AppendLine("    WHERE");
            sb.AppendLine("        T21Y.CD_KAISYA  IS NOT NULL");
            sb.AppendLine("    OR  T21T.CD_RTUKE   IS NOT NULL");
            sb.AppendLine("      )");
            sb.AppendLine("       V242  ");
            sb.AppendLine("      ON V242.CD_HANBAITEN = T101.CD_HANBAITEN ");
            sb.AppendLine("     AND V242.CD_KAISYA = T101.CD_KAISYA ");
            sb.AppendLine("     AND V242.CD_TENPO = T101.CD_TENPO ");
            sb.AppendLine("     AND V242.CD_CSTMR = T101.CD_CSTMR ");
            sb.AppendLine("     AND V242.CD_VCL = T101.CD_VCL ");
            sb.AppendLine("     AND V242.DT_YOYAKU = T101.DT_YOYAKU ");
            sb.AppendLine("     AND V242.TM_YOTEI = T101.TM_YOTEI ");
            sb.AppendLine("WHERE");
            sb.AppendLine("  T13.KB_ZOKUGARA = :KB_ZOKUGARA");

            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", yoyakuCd);
            command.Add(":KB_ZOKUGARA", "0"); // ご本人
            this.Fill(dt, command);

            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            // 前回来店情報を取得
            dto = GetLastRaitenInfo(dto);

            return dto;
        }

        /// <summary>
        /// 前回来店情報を取得する
        /// </summary>
        /// <param name="dto">結果を格納するヘッダー情報DTO</param>
        /// <returns>前回来店情報を付与したヘッダー情報</returns>
        private DetailCommonHeaderDTO GetLastRaitenInfo(DetailCommonHeaderDTO dto)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            sb.AppendLine("SELECT");
            sb.AppendLine("  TO_CHAR(T225.DT_UKETSIKE, 'YYYY/MM/DD') DT_UKETSIKE,");
            sb.AppendLine("  NVL((");
            sb.AppendLine("    SELECT");
            sb.AppendLine("      LISTAGG(T101.MJ_MOKUP,'/') WITHIN GROUP( order by M221.KB_MOKUTEKI, TO_NUMBER(T101.CD_MOKUTEKI), T101.CD_YOYAKU)");
            sb.AppendLine("    FROM");
            sb.AppendLine("      TVWL101T T101");
            sb.AppendLine("        LEFT JOIN TVWL221M M221 /* 来店目的マスタ */");
            sb.AppendLine("           ON T101.CD_HANBAITEN = M221.CD_HANBAITEN");
            sb.AppendLine("          AND T101.CD_KAISYA = M221.CD_KAISYA AND T101.CD_TENPO = M221.CD_TENPO AND T101.CD_MOKUTEKI = M221.CD_MOKUTEKI");
            sb.AppendLine("    WHERE");
            sb.AppendLine("          T101.CD_HANBAITEN = T225.CD_HANBAITEN");
            sb.AppendLine("      AND T101.CD_RTT = T225.CD_RTT AND T101.CD_STATUS = :CD_STATUS AND T101.KB_DELETE <> :KB_DELETE");
            sb.AppendLine("  ) , T225.MJ_UMOKUTEKI) MJ_UMOKUTEKI");
            sb.AppendLine("FROM");
            sb.AppendLine("  (");
            sb.AppendLine("    SELECT");
            sb.AppendLine("        CD_HANBAITEN");
            sb.AppendLine("      , MAX(CD_RTT) AS CD_RTT");
            sb.AppendLine("    FROM");
            sb.AppendLine("      TVWL225T /* 来店通知 */");
            sb.AppendLine("    WHERE");
            sb.AppendLine("          CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("      AND DT_UKETSIKE < :DT_UKETSIKE");
            sb.AppendLine("      AND CD_CSTMR = :CD_CSTMR");
            sb.AppendLine("      AND CD_VCL = :CD_VCL");
            sb.AppendLine("      AND CD_UKEST = :CD_UKEST");
            sb.AppendLine("    GROUP BY");
            sb.AppendLine("        CD_HANBAITEN");
            sb.AppendLine("  ) A");
            sb.AppendLine("    INNER JOIN TVWL225T T225 /* 来店通知 */");
            sb.AppendLine("       ON A.CD_HANBAITEN = T225.CD_HANBAITEN");
            sb.AppendLine("      AND A.CD_RTT = T225.CD_RTT");

            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":DT_UKETSIKE", dto.DtKenti);
            command.Add(":CD_CSTMR", dto.CdCstmr);
            command.Add(":CD_VCL", dto.CdVcl);
            command.Add(":CD_UKEST", L2Constant.TVWL225TConst.CD_UKEST.Leaving); // 退店
            command.Add(":CD_STATUS", L1Constant.TVWL101TConst.CD_STATUS.Leaving); // 退店済
            command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.Delete); // 削除済
            this.Fill(dt, command);

            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }

        /// <summary>
        /// おもてなし_顧客基本のお客さま名漢字を更新します
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="kjOkyakum">お客さま名漢字</param>
        /// <param name="knOkyakuse">お客さま名カナ姓</param>
        /// <param name="knOkyakume">お客さま名カナ名</param>
        /// <returns>詳細画面共通ヘッダ情報</returns>
        public int UpdateKjOkyakum(decimal cstmrCd, string kjOkyakum, string knOkyakuse, string knOkyakume)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL010T T1 ");
                    sql.AppendLine("    SET KN_OKYAKUSE = :KN_OKYAKUSE ");
                    sql.AppendLine("      , KN_OKYAKUME = :KN_OKYAKUME ");
                    sql.AppendLine("      , KJ_OKYAKUM = :KJ_OKYAKUM ");
                    sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":KN_OKYAKUSE", knOkyakuse ?? string.Empty);
                    command.Add(":KN_OKYAKUME", knOkyakume ?? string.Empty);
                    command.Add(":KJ_OKYAKUM", kjOkyakum ?? string.Empty);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
        /// 来店通知のお客さま名漢字、使用者名漢字、新規フラグを更新します
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kjOkyakum">お客さま名漢字</param>
        /// <param name="newFlg">新規フラグ</param>
        /// <returns>更新件数</returns>
        public int UpdateKjSiyom(decimal rttCd, string kjOkyakum, string knOkyakuse, string knOkyakume, string newFlg)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL225T T1 ");
                    sql.AppendLine("    SET KN_OKYAKUSE = :KN_OKYAKUSE ");
                    sql.AppendLine("      , KN_OKYAKUME = :KN_OKYAKUME ");
                    sql.AppendLine("      , KJ_OKYAKUM = :KJ_OKYAKUM ");
                    sql.AppendLine("      , KN_SIYOSEI = :KN_SIYOSEI ");
                    sql.AppendLine("      , KN_SIYOMEI = :KN_SIYOMEI ");
                    sql.AppendLine("      , KJ_SIYOM = :KJ_SIYOM ");
                    sql.AppendLine("      , FG_NEW = :FG_NEW ");
                    sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_RTT = :CD_RTT ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":KN_OKYAKUSE", knOkyakuse ?? string.Empty);
                    command.Add(":KN_OKYAKUME", knOkyakume ?? string.Empty);
                    command.Add(":KJ_OKYAKUM", kjOkyakum ?? string.Empty);
                    command.Add(":KN_SIYOSEI", knOkyakuse ?? string.Empty);
                    command.Add(":KN_SIYOMEI", knOkyakume ?? string.Empty);
                    command.Add(":KJ_SIYOM", kjOkyakum ?? string.Empty);
                    command.Add(":FG_NEW", newFlg);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_RTT", rttCd);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL225T Update Error", ex);
            }

            return ret;
        }

        /// <summary>
        /// 来店予定リストのお客さま名漢字、使用者名漢字を更新します
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="kjOkyakum">お客さま名漢字</param>
        /// <param name="knOkyakuse">お客さま名カナ姓</param>
        /// <param name="knOkyakume">お客さま名カナ名</param>
        /// <returns>更新件数</returns>
        public int UpdateKjSiyomToReservation(decimal cdCstmr, string kjOkyakum, string knOkyakuse, string knOkyakume)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL101T T1 ");
                    sql.AppendLine("    SET T1.KN_OKYAKUSE = :KN_OKYAKUSE ");
                    sql.AppendLine("      , T1.KN_OKYAKUME = :KN_OKYAKUME ");
                    sql.AppendLine("      , T1.KJ_OKYAKUM1 = :KJ_OKYAKUM1 ");
                    sql.AppendLine("      , T1.DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , T1.CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , T1.CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":KN_OKYAKUSE", knOkyakuse ?? string.Empty);
                    command.Add(":KN_OKYAKUME", knOkyakume ?? string.Empty);
                    command.Add(":KJ_OKYAKUM1", kjOkyakum ?? string.Empty);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_CSTMR", cdCstmr);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL101T Update Error", ex);
            }

            return ret;
        }

        #endregion
    }
}
