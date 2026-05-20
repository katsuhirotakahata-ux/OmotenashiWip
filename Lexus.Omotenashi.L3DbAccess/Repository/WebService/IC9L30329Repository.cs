using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.WebService;
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30329;

namespace Lexus.Omotenashi.L3DbAccess.Repository.WebService
{
    /// <summary>
    /// IC9L30329_エリア情報一覧取得IFのデータアクセスクラス
    /// </summary>
    public class IC9L30329Repository : BaseRepository, IIC9L30329Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L30329Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// 顧客情報を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>顧客情報</returns>
        public IC9L30329CustomerInfoDataDTO GetCustomerInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- 顧客情報取得(IC9L30329-1)");
                sql.AppendLine("SELECT");
                // ----------------  CustomerInfo ----------------
                sql.AppendLine("    L310T.CD_CSTMR,");                      // 顧客ID
                sql.AppendLine("    L240V.KN_OKYAKUSE,");                   // 顧客表示名称（姓ｶﾅ）
                sql.AppendLine("    L240V.KN_OKYAKUME,");                   // 顧客表示名称（名ｶﾅ）
                sql.AppendLine("    L240V.KJ_OKYAKUM,");                    // 顧客表示名称（漢字）
                sql.AppendLine("    L240V.FG_NEW,");                        // 様不要フラグ
                sql.AppendLine("    L240V.MJ_WTANTO KJ_TANSCMEI,");         // 担当SC
                sql.AppendLine("    L240V.KJ_MEKA   KJ_MEKA,");             // 担当TS名
                sql.AppendLine("    L240V.CD_STAFF CD_STAFF,");             // 担当SCコード
                sql.AppendLine("    L240V.KJ_TANSCPMEI KJ_TANSCPMEI,");     // 担当ペアSC
                sql.AppendLine("    L241V.MJ_SSKAOIMG MJ_SKAOIMG,");        // 顔画像
                sql.AppendLine("    L225T.MJ_VCLPICNM,");                   // 車両画像
                sql.AppendLine("    CASE WHEN L240V.KJ_KYAYOBI1 IS NULL THEN TRIM (L240V.KJ_KYAYOBI2)");
                sql.AppendLine("         WHEN L240V.KJ_KYAYOBI2 IS NULL THEN TRIM (L240V.KJ_KYAYOBI1)");
                sql.AppendLine("         WHEN L240V.KJ_KYAYOBI1 IS NOT NULL AND L240V.KJ_KYAYOBI2 IS NOT NULL THEN TRIM (L240V.KJ_KYAYOBI1) || ',' || TRIM (L240V.KJ_KYAYOBI2)");
                sql.AppendLine("    ELSE NULL END TOKKIJIKO,");             // 特記事項
                sql.AppendLine("    L240V.MJ_RYUUI,");                      // 留意事項
                sql.AppendLine("    L240V.MJ_MOUSI,");                      // 申し送り事項
                sql.AppendLine("    L240V.MJ_SNTAGYME,");                   // ご用命
                sql.AppendLine("    L240V.MJ_MOUSI,");                      // メモ
                sql.AppendLine("    L240V.MJ_UMOKUTEKI,");                  // 来店目的
                sql.AppendLine("    L240V.MJ_DAISYAME,");                   // 代車名
                sql.AppendLine("    L240V.CD_CSTMR AS VCL_CUSTOMR,");       // 名義人
                // ----------------  DrinkInfo ----------------
                sql.AppendLine("    L301T.DT_TJISSEKI DT_TJISSEKI,");       // 呈茶日時（最新）
                sql.AppendLine("    L010T.MJ_RTMEMO MJ_RTMEMO,");           // 呈茶メモ
                // ----------------  CarInfo ----------------
                sql.AppendLine("    L240V.CD_VCL   AS CD_VCL,");            // 車両ID
                sql.AppendLine("    L240V.MJ_SYASYU,");                     // 車両名
                sql.AppendLine("    L240V.MJ_COLOR,");                      // 車両カラー名称
                sql.AppendLine("    L240V.NO_NOSEIRI,");                    // 整理番号
                sql.AppendLine("    L101T.DT_YOYAKU,");                     // 予約年月日
                sql.AppendLine("    L101T.TM_YOTEI,");                      // 予約時間
                sql.AppendLine("    L313T.CD_MAINTSTAT CD_MAINTSTAT,");     // 整備ステータス
                sql.AppendLine("    L313T.CD_WASHSTAT CD_WASHSTAT,");       // 洗車ステータス
                sql.AppendLine("    L313T.CD_WIPESTAT CD_WIPESTAT,");       // 拭上ステータス
                sql.AppendLine("    L240V.CD_UMOKUTEKI CD_UMOKUTEKI,");     // 来店目的コード
                sql.AppendLine("    L101T.DD_SGYOST,");                     // 作業開始年月日
                sql.AppendLine("    L101T.TM_SGYOST,");                     // 作業開始時間
                sql.AppendLine("    L240V.DD_SGYOED,");                     // 作業完了年月日
                sql.AppendLine("    L240V.TM_SGYOED,");                     // 作業完了時間
                sql.AppendLine("    L240V.KB_UMATIGAISYUTU,");              // 待ち外出区分
                sql.AppendLine("    L240V.DD_UMODORI,");                    // 戻日時（受付）
                sql.AppendLine("    L240V.TM_UMODORI,");                    // 戻時間（受付）
                sql.AppendLine("    L240V.DD_HKYOTEI DD_UHKYOTEI,");        // 引渡時間（受付）
                sql.AppendLine("    L240V.TM_HKYOTEI TM_UHKYOTEI,");        // 引渡時間（受付）
                // おもてなし-1278 add start
                sql.AppendLine("    L240V.FG_KYUKEIGAISYUTU,");             // 休憩外出区分
                // おもてなし-1278 add end
                sql.AppendLine("    L101T.DD_HKYOTEI DD_YHKYOTEI,");        // 引渡時間（予約）
                sql.AppendLine("    L101T.TM_HKYOTEI TM_YHKYOTEI,");        // 引渡時間（予約）
                sql.AppendLine("    L306T.CD_PAREA, ");                     // 駐車エリア
                sql.AppendLine("    L101T.CD_NYUSYUKKO, ");                 // 入出庫区分
                sql.AppendLine("    L101T.CD_SMBYOYAKU, ");                 // SMB予約ID
                // ----------------  BusinessInfo ----------------
                sql.AppendLine("    L240V.MJ_SNTAGYME, ");                  // その他ご用命
                // ----------------       END       ----------------
                sql.AppendLine("    L315T.DT_DISABLED ");                   // 洗車リスト削除指定日時
                sql.AppendLine("FROM TVWL310T L310T");
                sql.AppendLine("INNER JOIN TVWL301T L301T -- 来店者/同伴者ステータス");
                sql.AppendLine("        ON L310T.CD_HANBAITEN  = L301T.CD_HANBAITEN");
                sql.AppendLine("       AND L310T.CD_KAISYA  = L301T.CD_KAISYA");
                sql.AppendLine("       AND L310T.CD_TENPO   = L301T.CD_TENPO");
                sql.AppendLine("       AND L310T.CD_CSTMR   = L301T.CD_CSTMR");
                sql.AppendLine(" INNER JOIN ");
                sql.AppendLine("  (  SELECT");
                sql.AppendLine("          T25.CD_HANBAITEN");
                sql.AppendLine("        , T25.CD_RTT");
                sql.AppendLine("        , T25.CD_KAISYA");
                sql.AppendLine("        , T25.CD_TENPO");
                sql.AppendLine("        , T25.CD_VCL");
                sql.AppendLine("        , T25.CD_CSTMR");
                sql.AppendLine("        , T25.DT_KENTI");
                sql.AppendLine("        , T25.DT_UKETSIKE");
                sql.AppendLine("        , T25.KJ_RIKUSIM");
                sql.AppendLine("        , T25.KB_NOSYASYU");
                sql.AppendLine("        , T25.CD_NOGYOTAI");
                sql.AppendLine("        , T25.NO_NOSEIRI");
                sql.AppendLine("        , T25.CD_GCAMERA");
                sql.AppendLine("        , T25.KB_RTT");
                sql.AppendLine("        , T25.KN_OKYAKUSE       --お客様名カナ姓");
                sql.AppendLine("        , T25.KN_OKYAKUME       --お客様名カナ名");
                sql.AppendLine("        , CASE  WHEN T25.FG_NEW = '1' THEN");
                sql.AppendLine("                    CASE WHEN T25.CD_YOYAKU = 0 THEN '新規お客様' ELSE '予約お客様' END");
                sql.AppendLine("                ELSE T25.KJ_OKYAKUM END KJ_OKYAKUM --お客様名漢字");
                sql.AppendLine("        , CASE  WHEN T25.KB_ONAJI = '1' THEN  T25.KN_OKYAKUSE ELSE T25.KN_SIYOSEI END KN_SIYOSEI");
                sql.AppendLine("        , CASE  WHEN T25.KB_ONAJI = '1' THEN  T25.KN_OKYAKUME ELSE T25.KN_SIYOMEI END KN_SIYOMEI");
                sql.AppendLine("        , REPLACE(CASE  WHEN T25.KB_ONAJI = '1' AND T25.FG_NEW = '1' THEN");
                sql.AppendLine("                    CASE WHEN T25.CD_YOYAKU = 0 THEN '新規お客様' ELSE '予約お客様' END");
                sql.AppendLine("                WHEN T25.KB_ONAJI = '1' AND T25.FG_NEW = '0' THEN");
                sql.AppendLine("                    T25.KJ_OKYAKUM");
                sql.AppendLine("                ELSE");
                sql.AppendLine("                    T25.KJ_SIYOM");
                sql.AppendLine("          END ,'　','') KJ_SIYOM");
                sql.AppendLine("        , T25.KJ_TANSCPMEI");
                sql.AppendLine("        , T25.KJ_KYAYOBI1");
                sql.AppendLine("        , T25.KJ_KYAYOBI2");
                sql.AppendLine("        , T25.MJ_SYASYU");
                sql.AppendLine("        , T25.MJ_COLOR");
                sql.AppendLine("        , CASE WHEN T25.KN_OKYAKUSE IS NULL AND T25.KN_OKYAKUME IS NULL");
                sql.AppendLine("                  AND T25.KN_SIYOSEI IS NULL AND T25.KJ_SIYOM IS NULL THEN");
                sql.AppendLine("               '1' ELSE '0' END FG_NEW --新規フラグ");
                sql.AppendLine("        , NVL(T25.CD_YOYAKU,0) CD_YOYAKU");
                sql.AppendLine("        , T01.DT_YOYAKU    --予約日");
                sql.AppendLine("        , T01.TM_YOTEI     --予約時間");
                sql.AppendLine("        , CASE WHEN T01.KJ_MEKA IS NULL THEN NULL");
                sql.AppendLine("               ELSE T01.KJ_MEKA || 'TS'");
                sql.AppendLine("          END AS KJ_MEKA       --当日メカ");
                sql.AppendLine("        , NVL(NVL(T101P.DD_HKYOTEI,V107.DD_HKYOTEI),T25.DD_SGYOED)    DD_HKYOTEI --引渡し予定日　予定無ければ作業完了日時");
                sql.AppendLine("        , NVL(NVL(T101P.TM_HKYOTEI,V107.TM_HKYOTEI),T25.TM_SGYOED)    TM_HKYOTEI --引渡し予定時　予定無ければ作業完了日時");
                sql.AppendLine("        , T01.CD_NYUSYUKKO  --入出庫区分");
                sql.AppendLine("        , NVL(T101P.MJ_MOKUP,V107.MJ_MOKUP)     MJ_MOKUP        --PC用目的名称　★複数来店対応");
                sql.AppendLine("        , NVL(T101P.MJ_MOKUP,V107.MJ_MOKUP) MJ_RTMOKUTEKI");
                sql.AppendLine("        , NVL(T22.CNT,0) CD_TODOID --申し送り有無（※旧TODOリストID）");
                sql.AppendLine("        , T22.MJ_MOUSI --申し送り事項（カンマ区切り）");
                sql.AppendLine("        , NVL(T12.CNT,0) FG_RYUUI --留意事項有無");
                sql.AppendLine("        , T12.MJ_RYUUI            --留意事項（カンマ区切り）");
                sql.AppendLine("        , T25.FG_TANJYOBI");
                sql.AppendLine("        , T25.FG_EKEA");
                sql.AppendLine("        , T25.CD_UKEST");
                sql.AppendLine("        ----------------------------------------------------------------------");
                sql.AppendLine("        --来店目的");
                sql.AppendLine("        -- 予定情報を優先、なければ来店通知(この場合はコード98が取れる想定)");
                sql.AppendLine("        , NVL(NVL(T101P.CD_MOKUTEKI ,V107.CD_MOKUTEKI),T25.CD_UMOKUTEKI) CD_UMOKUTEKI       --受付時目的コード");
                sql.AppendLine("        , NVL(NVL(T101P.MJ_MOKUP,V107.MJ_MOKUP),T25.MJ_UMOKUTEKI) MJ_UMOKUTEKI              --PC用目的名称★複数来店対応");
                sql.AppendLine("        , NVL(NVL(T101P.CD_MOKUTEKI_ALL,V107.CD_MOKUTEKI_ALL),T25.CD_UMOKUTEKI) CD_UMOKUTEKI_ALL    --受付時目的コード全部");
                sql.AppendLine("        ----------------------------------------------------------------------");
                sql.AppendLine("        , T25.KB_UMATIGAISYUTU KB_UMATIGAISYUTU  --待ち外出区分（デフォルトなし）");
                sql.AppendLine("        , T25.FG_KYUKEIGAISYUTU FG_KYUKEIGAISYUTU  --休憩外出フラグ");
                sql.AppendLine("        , CASE WHEN T25.KB_UMATIGAISYUTU = '2' THEN T25.DD_UMODORI");
                sql.AppendLine("               WHEN T25.KB_UMATIGAISYUTU = '1' AND T25.FG_KYUKEIGAISYUTU = '1' THEN T25.DD_UMODORI");
                sql.AppendLine("          ELSE '' END DD_UMODORI   --外出時のみ取得");
                sql.AppendLine("        , CASE WHEN T25.KB_UMATIGAISYUTU = '2' THEN T25.TM_UMODORI");
                sql.AppendLine("               WHEN T25.KB_UMATIGAISYUTU = '1' AND T25.FG_KYUKEIGAISYUTU = '1' THEN T25.TM_UMODORI");
                sql.AppendLine("          ELSE '' END TM_UMODORI   --外出時のみ取得");
                sql.AppendLine("    --その他ご用命");
                sql.AppendLine("    , (");
                sql.AppendLine("      SELECT");
                sql.AppendLine("        T21R.MJ_SNTAGYME");
                sql.AppendLine("        FROM TVWL043T T21R");
                sql.AppendLine("        WHERE T21R.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("        AND T21R.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("        AND T21R.CD_TENPO = :CD_TENPO");
                sql.AppendLine("        AND T21R.CD_CSTMR = :CD_CSTMR");
                sql.AppendLine("        AND T21R.CD_VCL = T25.CD_VCL");
                sql.AppendLine("        AND T25.DT_KENTI BETWEEN T21R.DD_SAKUSEI AND T21R.DD_SAKUSEI + 1");
                sql.AppendLine("    UNION ALL ");
                sql.AppendLine("      SELECT");
                sql.AppendLine("        T21T.MJ_SNTAGYME");
                sql.AppendLine("        FROM TVWL044T T21T");
                sql.AppendLine("        WHERE T21T.CD_RTUKE= :CD_RTT");
                sql.AppendLine("        AND T21T.CD_HANBAITEN= :CD_HANBAITEN");
                sql.AppendLine("    ) MJ_SNTAGYME");
                sql.AppendLine("    ----------------------------------------------------------------------");
                sql.AppendLine("    , '' MJ_MEM         --★ウォッチ通知用？目的別に取得する必要がある");
                sql.AppendLine("    , T25.DD_SGYOED");
                sql.AppendLine("    , T25.TM_SGYOED");
                sql.AppendLine("    , T10.MJ_RTMEMO             --来店者メモ");
                sql.AppendLine("    , T10.CD_STAFF              --担当スタッフコード");
                sql.AppendLine("    --担当店舗コード");
                sql.AppendLine("    , CASE WHEN T10.KB_KYAKUZOKUSEI IN ('14','17') THEN '' ELSE NVL(T10.CD_STAFFTEN,'')   END  CD_STAFFTEN");
                sql.AppendLine("    --リスト＆ウォッチ用担当者/社");
                sql.AppendLine("    , REPLACE(CASE T10.KB_KYAKUZOKUSEI WHEN '14' THEN '他社ｵｰﾅｰ' WHEN '17' THEN '' ELSE");
                sql.AppendLine("            CASE WHEN T10.CD_STAFFTEN = T25.CD_TENPO THEN V224.SYAINSEIYAKU ELSE NVL(M0201.KJ_TENTANMS,'') END");
                sql.AppendLine("      END ,'　','') MJ_WTANTO");
                sql.AppendLine("    --代車情報");
                sql.AppendLine("    ,   NVL2(T101P.CD_RTT, T101P.MJ_DAISYAME     ,V107.MJ_DAISYAME   ) MJ_DAISYAME");
                sql.AppendLine("    --外出戻り日時");
                sql.AppendLine("    , T25.DT_GMODORI");
                sql.AppendLine("    -- 通知禁止フラグ");
                sql.AppendLine("    , NVL(FG_TUTIKINSI,0) FG_TUTIKINSI");
                sql.AppendLine(" FROM        --来店通知");
                sql.AppendLine(" TVWL225T T25");
                sql.AppendLine(" LEFT JOIN   --顧客基本");
                sql.AppendLine(" TVWL010T T10");
                sql.AppendLine(" ON T25.CD_HANBAITEN = T10.CD_HANBAITEN");
                sql.AppendLine(" AND T25.CD_CSTMR = T10.CD_CSTMR");
                sql.AppendLine(" LEFT JOIN   --共通店舗");
                sql.AppendLine("  TBV0201M M0201");
                sql.AppendLine(" ON   M0201.CD_HANBAITEN = T10.CD_HANBAITEN");
                sql.AppendLine(" AND  M0201.CD_KAISYA = T10.CD_KAISYA");
                sql.AppendLine(" AND  M0201.CD_TENPO  = T10.CD_STAFFTEN");
                sql.AppendLine(" AND  T10.CD_STAFFTEN IS NOT NULL");
                sql.AppendLine(" LEFT JOIN   --社員View");
                sql.AppendLine(" (");
                sql.AppendLine(" SELECT T.CD_HANBAITEN");
                sql.AppendLine("     , T.CD_KAISYA");
                sql.AppendLine("     , T.CD_TENPO");
                sql.AppendLine("     , T.CD_SYAIN");
                sql.AppendLine("     , CASE M003.MJ_SETVALUE");
                sql.AppendLine("         WHEN '1' THEN REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')");
                sql.AppendLine("         WHEN '0' THEN REGEXP_REPLACE(T.KJ_SYAINMEI , '　','')");
                sql.AppendLine("         ELSE REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')");
                sql.AppendLine("       END SYAINSEIYAKU");
                sql.AppendLine("  FROM");
                sql.AppendLine("   (");
                sql.AppendLine("    SELECT S244.CD_HANBAITEN");
                sql.AppendLine("         , S244.CD_KAISYA");
                sql.AppendLine("         , S244.CD_SYOZOTEN AS CD_TENPO");
                sql.AppendLine("         , S244.CD_SYAIN");
                sql.AppendLine("         , S244.KJ_SYAINMEI");
                sql.AppendLine("         , S244.DD_TAISYOKU");
                sql.AppendLine("         , '0' KB_SAKUSEISYS");
                sql.AppendLine("      FROM TVWL010T T10");
                sql.AppendLine("     INNER JOIN TBV0214M S244");
                sql.AppendLine("             ON T10.CD_HANBAITEN = S244.CD_HANBAITEN");
                sql.AppendLine("             AND T10.CD_STAFF = S244.CD_SYAIN");
                sql.AppendLine("     WHERE T10.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("     AND T10.CD_CSTMR = :CD_CSTMR");
                sql.AppendLine("    UNION ALL");
                sql.AppendLine("    SELECT M222.CD_HANBAITEN");
                sql.AppendLine("         , M222.CD_KAISYA");
                sql.AppendLine("         , M222.CD_TENPO");
                sql.AppendLine("         , M222.CD_SYAIN");
                sql.AppendLine("         , M222.KJ_SYAINMEI");
                sql.AppendLine("         , M222.DD_TAISYOKU");
                sql.AppendLine("         , '1' KB_SAKUSEISYS");
                sql.AppendLine("      FROM TVWL010T T10");
                sql.AppendLine("     INNER JOIN TVWL222M M222");
                sql.AppendLine("             ON T10.CD_HANBAITEN = M222.CD_HANBAITEN");
                sql.AppendLine("             AND T10.CD_STAFF = M222.CD_SYAIN");
                sql.AppendLine("     WHERE T10.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("       AND T10.CD_CSTMR = :CD_CSTMR");
                sql.AppendLine("       AND NOT EXISTS (");
                sql.AppendLine("           SELECT 1");
                sql.AppendLine("             FROM TVWL010T T10");
                sql.AppendLine("            INNER JOIN TBV0214M S244");
                sql.AppendLine("                    ON T10.CD_HANBAITEN = S244.CD_HANBAITEN");
                sql.AppendLine("                    AND T10.CD_STAFF = S244.CD_SYAIN");
                sql.AppendLine("            WHERE T10.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("              AND T10.CD_CSTMR = :CD_CSTMR");
                sql.AppendLine("              AND S244.CD_KAISYA = M222.CD_KAISYA");
                sql.AppendLine("              AND S244.CD_SYAIN = M222.CD_SYAIN");
                sql.AppendLine("       )");
                sql.AppendLine("   ) T");
                sql.AppendLine("    LEFT JOIN TVWL223M M223");
                sql.AppendLine("           ON T.CD_HANBAITEN = M223.CD_HANBAITEN");
                sql.AppendLine("          AND T.CD_KAISYA = M223.CD_KAISYA");
                sql.AppendLine("          AND T.CD_TENPO = M223.CD_TENPO");
                sql.AppendLine("          AND T.CD_SYAIN = M223.CD_SYAIN");
                sql.AppendLine("    LEFT JOIN TVWL231M M231");
                sql.AppendLine("           ON M223.CD_HANBAITEN = M231.CD_HANBAITEN");
                sql.AppendLine("          AND M223.CD_KAISYA = M231.CD_KAISYA");
                sql.AppendLine("          AND M223.CD_TENPO = M231.CD_TENPO");
                sql.AppendLine("          AND M223.CD_YAKUSYOKU = M231.CD_YAKUSYOKU");
                sql.AppendLine("    LEFT JOIN TVWL003M M003");
                sql.AppendLine("           ON M231.CD_HANBAITEN = M003.CD_HANBAITEN");
                sql.AppendLine("          AND M231.CD_KAISYA = M003.CD_KAISYA");
                sql.AppendLine("          AND M231.CD_TENPO = M003.CD_TENPO");
                sql.AppendLine("          AND M003.CD_SETTING='0049'");
                sql.AppendLine(" ) V224");
                sql.AppendLine("    ON V224.CD_HANBAITEN = T25.CD_HANBAITEN");
                sql.AppendLine("   AND V224.CD_KAISYA = T25.CD_KAISYA");
                sql.AppendLine("   AND V224.CD_TENPO = T25.CD_TENPO");
                sql.AppendLine("   AND V224.CD_SYAIN = T10.CD_STAFF");
                sql.AppendLine(" LEFT JOIN TVWL101T T01 --予約リスト");
                sql.AppendLine("       ON T25.CD_HANBAITEN = T01.CD_HANBAITEN");
                sql.AppendLine("      AND T25.CD_YOYAKU = T01.CD_YOYAKU");
                sql.AppendLine("      AND T25.CD_KAISYA = T01.CD_KAISYA");
                sql.AppendLine("      AND T25.CD_TENPO = T01.CD_TENPO");
                sql.AppendLine("    LEFT JOIN --受付後の来店目的");
                sql.AppendLine("        (");
                sql.AppendLine("            SELECT");
                sql.AppendLine("                  T101.CD_HANBAITEN");
                sql.AppendLine("                , T101.CD_RTT");
                sql.AppendLine("                --最優先目的の決定");
                sql.AppendLine("                , MIN( T101.CD_MOKUTEKI ) KEEP ( DENSE_RANK FIRST ORDER BY M.KB_MOKUTEKI , T101.CD_MOKUTEKI,T101.CD_YOYAKU )    CD_MOKUTEKI");
                sql.AppendLine("                --目的名称の結合");
                sql.AppendLine("                , LISTAGG(T101.MJ_MOKUP,'/') WITHIN GROUP( order by M.KB_MOKUTEKI , T101.CD_MOKUTEKI,T101.CD_YOYAKU )           MJ_MOKUP");
                sql.AppendLine("                --目的コードの結合");
                sql.AppendLine("                , LISTAGG(T101.CD_MOKUTEKI,',') WITHIN GROUP( order by M.KB_MOKUTEKI, T101.CD_MOKUTEKI ,T101.CD_YOYAKU)         CD_MOKUTEKI_ALL");
                sql.AppendLine("                --引渡し時間");
                sql.AppendLine("                , MAX( T101.DD_HKYOTEI ) DD_HKYOTEI");
                sql.AppendLine("                , MAX( T101.TM_HKYOTEI ) TM_HKYOTEI");
                sql.AppendLine("                , MIN( T101.MJ_DAISYAME ) KEEP ( DENSE_RANK FIRST ORDER BY CASE WHEN T101.CD_DNORIKUSI IS NULL THEN 1 ELSE 0 END , T101.CD_YOYAKU ) MJ_DAISYAME");
                sql.AppendLine("            FROM    TVWL101T T101");
                sql.AppendLine("                LEFT JOIN");
                sql.AppendLine("                        TVWL221M M");
                sql.AppendLine("                ON      T101.CD_HANBAITEN      = M.CD_HANBAITEN");
                sql.AppendLine("                AND     T101.CD_KAISYA      = M.CD_KAISYA");
                sql.AppendLine("                AND     T101.CD_TENPO       = M.CD_TENPO");
                sql.AppendLine("                AND     T101.CD_MOKUTEKI    = M.CD_MOKUTEKI");
                sql.AppendLine("            WHERE");
                sql.AppendLine("                     T101.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("            AND      T101.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("            AND   T101.CD_TENPO = :CD_TENPO");
                sql.AppendLine("            AND   T101.CD_RTT= :CD_RTT");
                sql.AppendLine("            AND   T101.CD_STATUS      <> '01' --来店済み・退店");
                sql.AppendLine("            AND     T101.KB_DELETE      <> '1'  --削除されていない");
                sql.AppendLine("            GROUP BY");
                sql.AppendLine("                  T101.CD_HANBAITEN");
                sql.AppendLine("                  ,T101.CD_RTT");
                sql.AppendLine("        ) T101P");
                sql.AppendLine("    ON T25.CD_HANBAITEN = T101P.CD_HANBAITEN");
                sql.AppendLine("    AND T25.CD_RTT = T101P.CD_RTT");
                sql.AppendLine("    LEFT JOIN --受付後の来店目的");
                sql.AppendLine("        (");
                sql.AppendLine("            SELECT");
                sql.AppendLine("                  T101.CD_HANBAITEN");
                sql.AppendLine("                , T101.CD_RTT");
                sql.AppendLine("                --最優先目的の決定");
                sql.AppendLine("                , MIN( T101.CD_MOKUTEKI ) KEEP ( DENSE_RANK FIRST ORDER BY M.KB_MOKUTEKI , T101.CD_MOKUTEKI,T101.CD_YOYAKU )    CD_MOKUTEKI");
                sql.AppendLine("                --目的名称の結合");
                sql.AppendLine("                , LISTAGG(T101.MJ_MOKUP,'/') WITHIN GROUP( order by M.KB_MOKUTEKI , T101.CD_MOKUTEKI,T101.CD_YOYAKU )           MJ_MOKUP");
                sql.AppendLine("                --目的コードの結合");
                sql.AppendLine("                , LISTAGG(T101.CD_MOKUTEKI,',') WITHIN GROUP( order by M.KB_MOKUTEKI, T101.CD_MOKUTEKI ,T101.CD_YOYAKU)         CD_MOKUTEKI_ALL");
                sql.AppendLine("                --引渡し時間");
                sql.AppendLine("                , MAX( T101.DD_HKYOTEI ) DD_HKYOTEI");
                sql.AppendLine("                , MAX( T101.TM_HKYOTEI ) TM_HKYOTEI");
                sql.AppendLine("                , MIN( T101.MJ_DAISYAME ) KEEP ( DENSE_RANK FIRST ORDER BY CASE WHEN T101.CD_DNORIKUSI IS NULL THEN 1 ELSE 0 END , T101.CD_YOYAKU ) MJ_DAISYAME");
                sql.AppendLine("            FROM    TVWL101T T101");
                sql.AppendLine("                LEFT JOIN");
                sql.AppendLine("                        TVWL221M M");
                sql.AppendLine("                ON      T101.CD_HANBAITEN      = M.CD_HANBAITEN");
                sql.AppendLine("                AND     T101.CD_KAISYA      = M.CD_KAISYA");
                sql.AppendLine("                AND     T101.CD_TENPO       = M.CD_TENPO");
                sql.AppendLine("                AND     T101.CD_MOKUTEKI    = M.CD_MOKUTEKI");
                sql.AppendLine("            WHERE");
                sql.AppendLine("                     T101.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("            AND   T101.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("            AND   T101.CD_TENPO = :CD_TENPO");
                sql.AppendLine("            AND   T101.CD_RTT= :CD_RTT");
                sql.AppendLine("            AND   T101.CD_STATUS      <> '01' --来店済み・退店");
                sql.AppendLine("            AND     T101.KB_DELETE      <> '1'  --削除されていない");
                sql.AppendLine("            GROUP BY");
                sql.AppendLine("                  T101.CD_HANBAITEN");
                sql.AppendLine("                  , T101.CD_RTT");
                sql.AppendLine("        ) T101P");
                sql.AppendLine("    ON T25.CD_HANBAITEN = T101P.CD_HANBAITEN");
                sql.AppendLine("    AND T25.CD_RTT = T101P.CD_RTT");
                sql.AppendLine("    LEFT JOIN --今日の受付前目的");
                sql.AppendLine("        (");
                sql.AppendLine("            SELECT");
                sql.AppendLine("                    V107.CD_HANBAITEN");
                sql.AppendLine("                ,   V107.CD_KAISYA");
                sql.AppendLine("                ,   V107.CD_TENPO");
                sql.AppendLine("                ,   V107.CD_VCL");
                sql.AppendLine("                ,   V107.CD_CSTMR");
                sql.AppendLine("                ,   V107.DT_RAITEN");
                sql.AppendLine("                --最優先目的の決定");
                sql.AppendLine("                , MIN( V107.CD_MOKUTEKI ) KEEP ( DENSE_RANK FIRST ORDER BY M.KB_MOKUTEKI, V107.CD_MOKUTEKI ,V107.CD_YOYAKU) CD_MOKUTEKI");
                sql.AppendLine("                --目的名称の結合");
                sql.AppendLine("                ,   LISTAGG(V107.MJ_MOKUP,'/') WITHIN GROUP( order by M.KB_MOKUTEKI, V107.CD_MOKUTEKI ,V107.CD_YOYAKU) MJ_MOKUP");
                sql.AppendLine("                --目的コードの結合");
                sql.AppendLine("                ,   LISTAGG(V107.CD_MOKUTEKI,',') WITHIN GROUP( order by M.KB_MOKUTEKI, V107.CD_MOKUTEKI ,V107.CD_YOYAKU) CD_MOKUTEKI_ALL");
                sql.AppendLine("                --引渡し時間");
                sql.AppendLine("                , MAX( V107.DD_HKYOTEI ) DD_HKYOTEI");
                sql.AppendLine("                , MAX( V107.TM_HKYOTEI ) TM_HKYOTEI");
                sql.AppendLine("                , MIN( V107.MJ_DAISYAME ) KEEP ( DENSE_RANK FIRST ORDER BY CASE WHEN V107.CD_DNORIKUSI IS NULL THEN 1 ELSE 0 END , V107.CD_YOYAKU ) MJ_DAISYAME");
                sql.AppendLine("            FROM");
                sql.AppendLine(" (");
                sql.AppendLine(" SELECT");
                sql.AppendLine("        T101.CD_HANBAITEN");
                sql.AppendLine("    ,   T101.CD_KAISYA");
                sql.AppendLine("    ,   T101.CD_TENPO");
                sql.AppendLine("    ,   T101.CD_VCL");
                sql.AppendLine("    ,   T101.CD_CSTMR");
                sql.AppendLine("    ,   T101.DT_YOYAKU  DT_RAITEN");
                sql.AppendLine("    ,   T101.CD_YOYAKU");
                sql.AppendLine("    ,   T101.DT_YOYAKU");
                sql.AppendLine("    ,   T101.TM_YOTEI");
                sql.AppendLine("    ,   T101.CD_SMBYOYAKU");
                sql.AppendLine("    ,   T101.CD_MOKUTEKI");
                sql.AppendLine("    ,   T101.MJ_MOKUA");
                sql.AppendLine("    ,   T101.MJ_MOKUP");
                sql.AppendLine("    ,   T101.CD_NYUSYUKKO");
                sql.AppendLine("    ,   T101.MJ_DAISYAME");
                sql.AppendLine("    ,   T101.KJ_MEKA");
                sql.AppendLine("    ,   T101.MJ_SNTAGYME");
                sql.AppendLine("    ,   T101.MJ_MEM");
                sql.AppendLine("    ,   T101.CD_STATUS");
                sql.AppendLine("    ,   T101.CD_RTT");
                sql.AppendLine("    ,   T101.DD_SGYOED");
                sql.AppendLine("    ,   T101.TM_SGYOED");
                sql.AppendLine("    ,   T101.DD_HKYOTEI");
                sql.AppendLine("    ,   T101.TM_HKYOTEI");
                sql.AppendLine("    ,   T101.KB_LYOYAKU");
                sql.AppendLine("    ,   T101.KB_DELETE");
                sql.AppendLine("    ,   T101.CD_DNORIKUSI");
                sql.AppendLine("    ,   T101.KJ_DRIKUSIM");
                sql.AppendLine("    ,   T101.KB_DNOSYASYU");
                sql.AppendLine("    ,   T101.CD_DNOGYOTAI");
                sql.AppendLine("    ,   T101.CD_DNOGYOTAID");
                sql.AppendLine("    ,   T101.NO_DNOSEIRI");
                sql.AppendLine("    ,   T101.DT_SYUKOYT");
                sql.AppendLine(" FROM");
                sql.AppendLine("    TVWL101T T101");
                sql.AppendLine(" INNER JOIN  --当日直近の来店予定に絞り込む");
                sql.AppendLine(" (");
                sql.AppendLine("    SELECT");
                sql.AppendLine("            T101.CD_HANBAITEN");
                sql.AppendLine("        ,   T101.CD_KAISYA");
                sql.AppendLine("        ,   T101.CD_TENPO");
                sql.AppendLine("        ,   T101.CD_VCL");
                sql.AppendLine("        ,   T101.CD_CSTMR");
                sql.AppendLine("        ,   T101.DT_YOYAKU  DT_RAITEN");
                sql.AppendLine("        ,   MIN(T101.TM_YOTEI)  TM_RAITEN");
                sql.AppendLine("        ,   MIN(T101.DT_SAKUSEI ) DT_SAKUSEI");
                sql.AppendLine("    FROM");
                sql.AppendLine("        TVWL101T T101");
                sql.AppendLine("            WHERE");
                sql.AppendLine("             T101.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("    AND      T101.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("    AND   T101.CD_TENPO = :CD_TENPO");
                sql.AppendLine("    AND   T101.CD_CSTMR= :CD_CSTMR");
                sql.AppendLine("    AND T101.DT_YOYAKU = TO_CHAR(SYSDATE,'YYYYMMDD')");
                sql.AppendLine("    AND T101.CD_STATUS = '01'");
                sql.AppendLine("    AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)");
                sql.AppendLine("    GROUP BY");
                sql.AppendLine("            T101.CD_HANBAITEN");
                sql.AppendLine("        ,   T101.CD_KAISYA");
                sql.AppendLine("        ,   T101.CD_TENPO");
                sql.AppendLine("        ,   T101.CD_VCL");
                sql.AppendLine("        ,   T101.CD_CSTMR");
                sql.AppendLine("        ,   T101.DT_YOYAKU");
                sql.AppendLine(" ) TGT");
                sql.AppendLine("    ON  T101.CD_HANBAITEN      = TGT.CD_HANBAITEN");
                sql.AppendLine("    AND T101.CD_KAISYA      = TGT.CD_KAISYA");
                sql.AppendLine("    AND T101.CD_TENPO       = TGT.CD_TENPO");
                sql.AppendLine("    AND T101.CD_VCL         = TGT.CD_VCL");
                sql.AppendLine("    AND T101.CD_CSTMR       = TGT.CD_CSTMR");
                sql.AppendLine("    AND T101.DT_YOYAKU      = TGT.DT_RAITEN");
                sql.AppendLine("    AND T101.TM_YOTEI       = TGT.TM_RAITEN");
                sql.AppendLine("    WHERE   --ワークに無いものに絞る");
                sql.AppendLine("    NOT EXISTS(");
                sql.AppendLine("        SELECT 1 FROM TVWL106T TW WHERE TW.CD_HANBAITEN = T101.CD_HANBAITEN AND TW.CD_YOYAKU = T101.CD_YOYAKU)");
                sql.AppendLine("    AND NOT EXISTS(");
                sql.AppendLine("            SELECT 1 FROM TVWL225T T25");
                sql.AppendLine("            WHERE   T25.CD_HANBAITEN   = T101.CD_HANBAITEN");
                sql.AppendLine("             AND    T25.CD_KAISYA   = T101.CD_KAISYA");
                sql.AppendLine("             AND    T25.CD_TENPO    = T101.CD_TENPO");
                sql.AppendLine("             AND    T25.CD_VCL      = T101.CD_VCL");
                sql.AppendLine("             AND    T25.CD_CSTMR    = T101.CD_CSTMR");
                sql.AppendLine("             AND    T25.DT_KENTI    BETWEEN TRUNC(SYSDATE) AND SYSDATE");
                sql.AppendLine("             AND    TGT.DT_SAKUSEI > T25.DT_SAKUSEI");
                sql.AppendLine("             AND    T25.CD_UKEST    IN( '00','10','20' )");
                sql.AppendLine("        )");
                sql.AppendLine("    AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)");
                sql.AppendLine("    AND T101.CD_STATUS <> '04'");
                sql.AppendLine("    UNION ALL");
                sql.AppendLine("    SELECT");
                sql.AppendLine("        T106.CD_HANBAITEN");
                sql.AppendLine("    ,   T106.CD_KAISYA");
                sql.AppendLine("    ,   T106.CD_TENPO");
                sql.AppendLine("    ,   T106.CD_VCL");
                sql.AppendLine("    ,   T106.CD_CSTMR");
                sql.AppendLine("    ,   T106.DT_RAITEN");
                sql.AppendLine("    ,   T106.CD_YOYAKU");
                sql.AppendLine("    ,   T106.DT_YOYAKU");
                sql.AppendLine("    ,   T106.TM_YOTEI");
                sql.AppendLine("    ,   T106.CD_SMBYOYAKU");
                sql.AppendLine("    ,   T106.CD_MOKUTEKI");
                sql.AppendLine("    ,   T106.MJ_MOKUA");
                sql.AppendLine("    ,   T106.MJ_MOKUP");
                sql.AppendLine("    ,   T106.CD_NYUSYUKKO");
                sql.AppendLine("    ,   T106.MJ_DAISYAME");
                sql.AppendLine("    ,   T106.KJ_MEKA");
                sql.AppendLine("    ,   T106.MJ_SNTAGYME");
                sql.AppendLine("    ,   T106.MJ_MEM");
                sql.AppendLine("    ,   T106.CD_STATUS");
                sql.AppendLine("    ,   T106.CD_RTT");
                sql.AppendLine("    ,   T106.DD_SGYOED");
                sql.AppendLine("    ,   T106.TM_SGYOED");
                sql.AppendLine("    ,   T106.DD_HKYOTEI");
                sql.AppendLine("    ,   T106.TM_HKYOTEI");
                sql.AppendLine("    ,   T106.KB_LYOYAKU");
                sql.AppendLine("    ,   T106.KB_DELETE");
                sql.AppendLine("    ,   '' CD_DNORIKUSI");
                sql.AppendLine("    ,   '' KJ_DRIKUSIM");
                sql.AppendLine("    ,   '' KB_DNOSYASYU");
                sql.AppendLine("    ,   '' CD_DNOGYOTAI");
                sql.AppendLine("    ,   '' CD_DNOGYOTAID");
                sql.AppendLine("    ,   '' NO_DNOSEIRI");
                sql.AppendLine("    ,   NULL DT_SYUKOYT");
                sql.AppendLine(" FROM");
                sql.AppendLine("    TVWL106T T106");
                sql.AppendLine(" WHERE");
                sql.AppendLine("    T106.DT_RAITEN = TO_CHAR(SYSDATE,'YYYYMMDD')");
                sql.AppendLine(" AND (T106.KB_DELETE = '0' OR T106.KB_DELETE IS NULL)");
                sql.AppendLine(" AND T106.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine(" AND T106.CD_CSTMR = :CD_CSTMR");
                sql.AppendLine(" )V107");
                sql.AppendLine("            LEFT JOIN");
                sql.AppendLine("                    TVWL221M M");
                sql.AppendLine("            ON      V107.CD_HANBAITEN      = M.CD_HANBAITEN ");
                sql.AppendLine("            AND     V107.CD_KAISYA      = M.CD_KAISYA ");
                sql.AppendLine("            AND     V107.CD_TENPO       = M.CD_TENPO");
                sql.AppendLine("            AND     V107.CD_MOKUTEKI    = M.CD_MOKUTEKI");
                sql.AppendLine("            GROUP BY");
                sql.AppendLine("                    V107.CD_HANBAITEN");
                sql.AppendLine("                ,   V107.CD_KAISYA");
                sql.AppendLine("                ,   V107.CD_TENPO");
                sql.AppendLine("                ,   V107.CD_VCL");
                sql.AppendLine("                ,   V107.CD_CSTMR");
                sql.AppendLine("                ,   V107.DT_RAITEN");
                sql.AppendLine("        )  V107");
                sql.AppendLine("    ON  T25.CD_HANBAITEN   = V107.CD_HANBAITEN");
                sql.AppendLine("    AND T25.CD_KAISYA   = V107.CD_KAISYA");
                sql.AppendLine("    AND T25.CD_TENPO    = V107.CD_TENPO");
                sql.AppendLine("    AND T25.CD_VCL      = V107.CD_VCL");
                sql.AppendLine("    AND T25.CD_CSTMR    = V107.CD_CSTMR");
                sql.AppendLine("    AND T25.DT_KENTI    BETWEEN TO_DATE(V107.DT_RAITEN,'YYYYMMDD') AND TO_DATE(V107.DT_RAITEN || '235959','YYYYMMDDHH24MISS')");
                sql.AppendLine("    /**** 申し送り ******/");
                sql.AppendLine(" LEFT JOIN");
                sql.AppendLine("         (");
                sql.AppendLine("            SELECT  CASE WHEN COUNT(T22.CD_MSOKLIST) > 0 THEN 1 ELSE 0 END CNT --申し送り有無（※旧TODOリストID）");
                sql.AppendLine("                ,   LISTAGG( REPLACE(T22.MJ_VALUE,',','&#44;') , ',' ) WITHIN GROUP( ORDER BY T22.CD_MOUSI , T22.CD_MSOKLIST )  MJ_MOUSI --申し送り事項（カンマ区切り）");
                sql.AppendLine("                , NVL(MAX(CASE WHEN T22.CD_MOUSI = '90' THEN 1 ELSE 0 END), 0) AS FG_TUTIKINSI -- 通知禁止フラグ ");
                sql.AppendLine("            ,     T25.CD_HANBAITEN");
                sql.AppendLine("            ,     T25.CD_RTT");
                sql.AppendLine("            FROM    TVWL022T T22");
                sql.AppendLine("            INNER JOIN ");
                sql.AppendLine("                    TVWL225T T25");
                sql.AppendLine("            ON      T22.CD_HANBAITEN = T25.CD_HANBAITEN ");
                sql.AppendLine("            AND     T22.CD_RTT = T25.CD_RTT ");
                sql.AppendLine("            AND     (");
                sql.AppendLine("                        (");
                sql.AppendLine("                            T25.CD_UKEST IN ('00','10','20')    --来店通知?受付完了していない場合");
                sql.AppendLine("                        AND T22.CD_STATUS = '00'    --有効※期間指定の場合は、通知期間内");
                sql.AppendLine("                        AND (");
                sql.AppendLine("                                T22.KB_TUTI <> '20' ");
                sql.AppendLine("                            OR (T22.KB_TUTI = '20'  AND TO_CHAR(T25.DT_KENTI ,'YYYYMMDD') BETWEEN TO_CHAR(T22.DT_SAKUSEI,'YYYYMMDD') AND T22.DD_TUTIED)");
                sql.AppendLine("                            )");
                sql.AppendLine("                        )");
                sql.AppendLine("                        OR (");
                sql.AppendLine("                            T25.CD_UKEST = '30'         --受付完了の場合");
                sql.AppendLine("                        AND T25.CD_RTT = T22.CD_RTUKE   --退店時の来店通知ID");
                sql.AppendLine("                        AND T22.CD_STATUS = '00'    --有効※店内管理で剥がしたものは対象外");
                sql.AppendLine("                            )");
                sql.AppendLine("                        OR (");
                sql.AppendLine("                            T25.CD_UKEST = '60'         --退店している場合");
                sql.AppendLine("                        AND T25.CD_RTT = T22.CD_RTUKE   --退店時の来店通知ID");
                sql.AppendLine("                        AND T22.CD_STATUS IN ('00', '90')    --有効、完了※店内管理で剥がしたものは対象外");
                sql.AppendLine("                            )");
                sql.AppendLine("                        )");
                sql.AppendLine("            WHERE T25.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("            AND T25.CD_RTT = :CD_RTT");
                sql.AppendLine("            GROUP BY");
                sql.AppendLine("                    T25.CD_HANBAITEN");
                sql.AppendLine("                    ,T25.CD_RTT");
                sql.AppendLine("         ) T22");
                sql.AppendLine("            ON      T22.CD_HANBAITEN    = T25.CD_HANBAITEN");
                sql.AppendLine("            AND      T22.CD_RTT    = T25.CD_RTT");
                sql.AppendLine("    /**** 留意事項 ******/");
                sql.AppendLine(" LEFT JOIN");
                sql.AppendLine(" (");
                sql.AppendLine("            SELECT");
                sql.AppendLine("                    CASE WHEN COUNT(T12.CD_RYUI) > 0 THEN '1' ELSE '0' END  CNT                                                --留意事項有無");
                sql.AppendLine("                    , LISTAGG(REPLACE(T12.MJ_RYUUI, ',', '&#44;'), ',') WITHIN GROUP( ");
                sql.AppendLine("                        ORDER BY ");
                sql.AppendLine("                            CASE ");
                sql.AppendLine("                                WHEN T12.NO_PRIORITY IS NOT NULL ");
                sql.AppendLine("                                   THEN 0 ");
                sql.AppendLine("                               WHEN T12.CD_RYUUI IS NOT NULL ");
                sql.AppendLine("                                  THEN 1 ");
                sql.AppendLine("                                    ELSE 2 ");
                sql.AppendLine("                                END ");
                sql.AppendLine("                            , CASE ");
                sql.AppendLine("                                WHEN T12.NO_PRIORITY IS NOT NULL ");
                sql.AppendLine("                                    THEN T12.NO_PRIORITY ");
                sql.AppendLine("                               ELSE NULL ");
                sql.AppendLine("                               END ASC ");
                sql.AppendLine("                           , CASE ");
                sql.AppendLine("                                WHEN T12.NO_PRIORITY IS NULL ");
                sql.AppendLine("                                AND T12.CD_RYUUI IS NOT NULL ");
                sql.AppendLine("                                THEN T12.DT_KOSIN ");
                sql.AppendLine("                               ELSE NULL ");
                sql.AppendLine("                               END DESC ");
                sql.AppendLine("                            , CASE ");
                sql.AppendLine("                                WHEN T12.NO_PRIORITY IS NULL ");
                sql.AppendLine("                                 AND T12.CD_RYUUI IS NULL ");
                sql.AppendLine("                                     THEN T12.DT_KOSIN ");
                sql.AppendLine("                                 ELSE NULL ");
                sql.AppendLine("                                 END DESC ");
                sql.AppendLine("                            , T12.CD_RYUI ");
                sql.AppendLine("                      ) MJ_RYUUI--留意事項（カンマ区切り） ");
                sql.AppendLine("            ,       T12.CD_HANBAITEN");
                sql.AppendLine("            ,       T12.CD_KAISYA");
                sql.AppendLine("            ,     T12.CD_TENPO");
                sql.AppendLine("            ,     T12.CD_CSTMR");
                sql.AppendLine("            ,     T12.CD_VCL");
                sql.AppendLine("            FROM TVWL012T T12");
                sql.AppendLine("            GROUP BY");
                sql.AppendLine("                    T12.CD_HANBAITEN");
                sql.AppendLine("            ,       T12.CD_KAISYA");
                sql.AppendLine("            ,     T12.CD_TENPO");
                sql.AppendLine("            ,     T12.CD_CSTMR");
                sql.AppendLine("            ,     T12.CD_VCL");
                sql.AppendLine(" ) T12");
                sql.AppendLine(" ON");
                sql.AppendLine("                    T12.CD_HANBAITEN   = T25.CD_HANBAITEN");
                sql.AppendLine("            AND     T12.CD_KAISYA   = T25.CD_KAISYA");
                sql.AppendLine("            AND     T12.CD_TENPO    = T25.CD_TENPO");
                sql.AppendLine("            AND     T12.CD_CSTMR    = T25.CD_CSTMR");
                sql.AppendLine("            AND     T12.CD_VCL      = T25.CD_VCL");
                sql.AppendLine("   WHERE");
                sql.AppendLine("        --当日の来店通知");
                sql.AppendLine("        --又は、過去受付完了または退店している来店通知");
                sql.AppendLine("        T25.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("        AND T25.CD_RTT = :CD_RTT");
                sql.AppendLine(" ) L240V -- 来店通知");
                sql.AppendLine("        ON L240V.CD_HANBAITEN     = L310T.CD_HANBAITEN");
                sql.AppendLine("        AND L240V.CD_RTT     = L310T.CD_RTT");
                sql.AppendLine(" INNER JOIN ");
                sql.AppendLine(" (");
                sql.AppendLine("    SELECT");
                sql.AppendLine("      T27.CD_HANBAITEN");
                sql.AppendLine("     ,T27.CD_RTT");
                sql.AppendLine("     ,T27.CD_CSTMR");
                sql.AppendLine("     ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.MJ_SSKAOIMG  ELSE M23.MJ_SSKAOIMG END AS MJ_SSKAOIMG");
                sql.AppendLine("    FROM");
                sql.AppendLine("     TVWL227T T27");
                sql.AppendLine("    LEFT JOIN");
                sql.AppendLine("     TVWL225T T25");
                sql.AppendLine("    ON T27.CD_HANBAITEN = T25.CD_HANBAITEN");
                sql.AppendLine("    AND T27.CD_RTT = T25.CD_RTT");
                sql.AppendLine("    LEFT JOIN");
                sql.AppendLine("     TVWL226T T26");
                sql.AppendLine("    ON T27.CD_HANBAITEN = T26.CD_HANBAITEN");
                sql.AppendLine("    AND T27.CD_KAOTUTI = T26.CD_KAOTUTI");
                sql.AppendLine("    LEFT JOIN");
                sql.AppendLine("     TVWL233M M23");
                sql.AppendLine("     ON T25.CD_HANBAITEN = M23.CD_HANBAITEN");
                sql.AppendLine("    AND T25.CD_KAISYA = M23.CD_KAISYA");
                sql.AppendLine("    AND T25.CD_TENPO = M23.CD_TENPO");
                sql.AppendLine("    AND T27.CD_KAOTUTI = M23.CD_KAOTUTI");
                sql.AppendLine(" ) L241V  -- 来店_客リスト");
                sql.AppendLine("        ON L240V.CD_HANBAITEN     = L241V.CD_HANBAITEN");
                sql.AppendLine("       AND L240V.CD_RTT     = L241V.CD_RTT");
                sql.AppendLine("       AND L310T.CD_CSTMR   = L241V.CD_CSTMR");
                sql.AppendLine("INNER JOIN TVWL225T L225T -- 来店通知");
                sql.AppendLine("        ON L225T.CD_HANBAITEN     = L310T.CD_HANBAITEN");
                sql.AppendLine("       AND L225T.CD_RTT     = L310T.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL010T L010T -- 顧客詳細");
                sql.AppendLine("       ON L240V.CD_HANBAITEN    = L010T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_CSTMR    = L010T.CD_CSTMR");
                sql.AppendLine("LEFT JOIN TVWL306T L306T -- 車両ステータス");
                sql.AppendLine("       ON L240V.CD_HANBAITEN   = L306T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_KAISYA   = L306T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_VCL      = L306T.CD_VCL");
                sql.AppendLine("LEFT JOIN TVWL101T L101T -- 来店予定リストDB");
                sql.AppendLine("       ON L240V.CD_HANBAITEN   = L101T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_YOYAKU   = L101T.CD_YOYAKU");
                sql.AppendLine("LEFT JOIN TVWL313T L313T -- 車両作業実績テーブル");
                sql.AppendLine("       ON L240V.CD_HANBAITEN   = L313T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_KAISYA   = L313T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_TENPO    = L313T.CD_TENPO");
                sql.AppendLine("      AND L240V.CD_RTT      = L313T.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL315T L315T -- 洗車リスト");
                sql.AppendLine("       ON L315T.CD_HANBAITEN   = L313T.CD_HANBAITEN");
                sql.AppendLine("      AND L315T.CD_KAISYA   = L313T.CD_KAISYA");
                sql.AppendLine("      AND L315T.CD_TENPO    = L313T.CD_TENPO");
                sql.AppendLine("      AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN");
                sql.AppendLine("      AND L315T.NO_WASH     = L313T.NO_WASH");
                sql.AppendLine("      AND L315T.KB_DELETE   = :KB_DELETE");
                sql.AppendLine("WHERE L310T.CD_HANBAITEN   = :CD_HANBAITEN");
                sql.AppendLine("  AND L310T.CD_KAISYA   = :CD_KAISYA");
                sql.AppendLine("  AND L310T.CD_TENPO    = :CD_TENPO");
                sql.AppendLine("  AND L310T.CD_RTT      = :CD_RTT");
                sql.AppendLine("  AND L310T.CD_CSTMR    = :CD_CSTMR");
                sql.AppendLine("  AND L301T.DD_RAITEN  = :NOW_DATE");
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdNotifyVisit);
                command.Add(":CD_CSTMR", customerId);
                command.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                command.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                // 実行
                this.Fill(dt, command);
            }

            // データの領域確保
            IC9L30329CustomerInfoDataDTO custmerInfo = new IC9L30329CustomerInfoDataDTO();
            CommonUtil.SetDTOValueFromDataTable(custmerInfo, dt);

            return custmerInfo;
        }


        /// <summary>
        /// 顧客情報を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>顧客情報</returns>
        public IC9L30329CustomerInfoDataDTO GetCustomerInfoMeigi(string kaisyaCd, string tenpoCd, string cdNotifyVisit, string customerId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- 顧客情報取得(IC9L30329-2)");
                sql.AppendLine("SELECT");
                // ----------------  CustomerInfo ----------------
                sql.AppendLine("    L310T.CD_CSTMR,");                      // 顧客ID
                sql.AppendLine("    L240V.KN_OKYAKUSE,");                   // 顧客表示名称（姓ｶﾅ）
                sql.AppendLine("    L240V.KN_OKYAKUME,");                   // 顧客表示名称（名ｶﾅ）
                sql.AppendLine("    L240V.KJ_OKYAKUM,");                    // 顧客表示名称（漢字）
                sql.AppendLine("    L240V.FG_NEW,");                        // 様不要フラグ
                sql.AppendLine("    L240V.MJ_WTANTO KJ_TANSCMEI,");         // 担当SC
                sql.AppendLine("    L240V.KJ_MEKA   KJ_MEKA,");             // 担当TS名
                sql.AppendLine("    L240V.CD_STAFF CD_STAFF,");             // 担当SCコード
                sql.AppendLine("    L240V.KJ_TANSCPMEI KJ_TANSCPMEI,");     // 担当ペアSC
                sql.AppendLine("    NULL MJ_SKAOIMG,");                     // 顔画像
                sql.AppendLine("    L225T.MJ_VCLPICNM,");                   // 車両画像
                sql.AppendLine("    CASE WHEN L240V.KJ_KYAYOBI1 IS NULL THEN TRIM (L240V.KJ_KYAYOBI2)");
                sql.AppendLine("         WHEN L240V.KJ_KYAYOBI2 IS NULL THEN TRIM (L240V.KJ_KYAYOBI1)");
                sql.AppendLine("         WHEN L240V.KJ_KYAYOBI1 IS NOT NULL AND L240V.KJ_KYAYOBI2 IS NOT NULL THEN TRIM (L240V.KJ_KYAYOBI1) || ',' || TRIM (L240V.KJ_KYAYOBI2)");
                sql.AppendLine("    ELSE NULL END TOKKIJIKO,");             // 特記事項
                sql.AppendLine("    L240V.MJ_RYUUI,");                      // 留意事項
                sql.AppendLine("    L240V.MJ_MOUSI,");                      // 申し送り事項
                sql.AppendLine("    L240V.MJ_UMOKUTEKI,");                  // 来店目的
                sql.AppendLine("    L240V.MJ_MEM,");                        // メモ
                sql.AppendLine("    L240V.CD_CSTMR AS VCL_CUSTOMR,");       // 名義人
                // ----------------  DrinkInfo ----------------
                sql.AppendLine("    L301T.DT_TJISSEKI DT_TJISSEKI,");       // 呈茶日時（最新）
                sql.AppendLine("    L010T.MJ_RTMEMO MJ_RTMEMO,");           // 呈茶メモ
                // ----------------  CarInfo ----------------
                sql.AppendLine("    L240V.CD_VCL   AS CD_VCL,");            // 車両ID
                sql.AppendLine("    L240V.MJ_SYASYU,");                     // 車両名
                sql.AppendLine("    L240V.MJ_COLOR,");                      // 車両カラー名称
                sql.AppendLine("    L240V.NO_NOSEIRI,");                    // 整理番号
                sql.AppendLine("    L101T.DT_YOYAKU,");                     // 予約年月日
                sql.AppendLine("    L101T.TM_YOTEI,");                      // 予約時間
                sql.AppendLine("    L313T.CD_MAINTSTAT CD_MAINTSTAT,");     // 整備ステータス
                sql.AppendLine("    L313T.CD_WASHSTAT CD_WASHSTAT,");       // 洗車ステータス
                sql.AppendLine("    L313T.CD_WIPESTAT CD_WIPESTAT,");       // 拭上ステータス
                sql.AppendLine("    L240V.CD_UMOKUTEKI CD_UMOKUTEKI,");     // 来店目的コード
                sql.AppendLine("    L101T.DD_SGYOST,");                     // 作業開始年月日
                sql.AppendLine("    L101T.TM_SGYOST,");                     // 作業開始時間
                sql.AppendLine("    L240V.DD_SGYOED,");                     // 作業完了年月日
                sql.AppendLine("    L240V.TM_SGYOED,");                     // 作業完了時間
                sql.AppendLine("    L240V.KB_UMATIGAISYUTU,");              // 待ち外出区分
                sql.AppendLine("    L240V.DD_UMODORI,");                    // 戻日時（受付）
                sql.AppendLine("    L240V.TM_UMODORI,");                    // 戻時間（受付）
                sql.AppendLine("    L240V.DD_HKYOTEI DD_UHKYOTEI,");        // 引渡時間（受付）
                sql.AppendLine("    L240V.TM_HKYOTEI TM_UHKYOTEI,");        // 引渡時間（受付）
                // おもてなし-1278 add start
                sql.AppendLine("    L240V.FG_KYUKEIGAISYUTU,");             // 休憩外出区分
                // おもてなし-1278 add end
                sql.AppendLine("    L101T.DD_HKYOTEI DD_YHKYOTEI,");        // 引渡時間（予約）
                sql.AppendLine("    L101T.TM_HKYOTEI TM_YHKYOTEI,");        // 引渡時間（予約）
                sql.AppendLine("    L306T.CD_PAREA, ");                     // 駐車エリア
                sql.AppendLine("    L101T.CD_NYUSYUKKO, ");                 // 入出庫区分
                sql.AppendLine("    L101T.CD_SMBYOYAKU, ");                 // SMB予約ID
                // ----------------  BusinessInfo ----------------
                sql.AppendLine("    L240V.MJ_SNTAGYME, ");                  // その他ご用命
                // ----------------       END       ----------------
                sql.AppendLine("    L315T.DT_DISABLED ");                   // 洗車リスト削除指定日時
                sql.AppendLine("FROM TVWL310T L310T");
                sql.AppendLine("INNER JOIN TVWL301T L301T -- 来店者/同伴者ステータス");
                sql.AppendLine("        ON L310T.CD_HANBAITEN  = L301T.CD_HANBAITEN");
                sql.AppendLine("       AND L310T.CD_KAISYA  = L301T.CD_KAISYA");
                sql.AppendLine("       AND L310T.CD_TENPO   = L301T.CD_TENPO");
                sql.AppendLine("       AND L310T.CD_CSTMR   = L301T.CD_CSTMR");
                sql.AppendLine("       AND L301T.DD_RAITEN  = :NOW_DATE");
                sql.AppendLine("LEFT JOIN TVWL240V L240V -- 来店通知");
                sql.AppendLine("       ON L310T.CD_HANBAITEN = L240V.CD_HANBAITEN");
                sql.AppendLine("      AND L310T.CD_RTT = L240V.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL225T L225T -- 来店通知");
                sql.AppendLine("       ON L310T.CD_HANBAITEN = L225T.CD_HANBAITEN");
                sql.AppendLine("      AND L310T.CD_RTT = L225T.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL010T L010T -- 顧客詳細");
                sql.AppendLine("       ON L240V.CD_HANBAITEN    = L010T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_CSTMR    = L010T.CD_CSTMR");
                sql.AppendLine("LEFT JOIN TVWL306T L306T -- 車両ステータス");
                sql.AppendLine("       ON L240V.CD_HANBAITEN   = L306T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_KAISYA   = L306T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_VCL      = L306T.CD_VCL");
                sql.AppendLine("LEFT JOIN TVWL101T L101T -- 来店予定リストDB");
                sql.AppendLine("       ON L240V.CD_HANBAITEN   = L101T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_YOYAKU   = L101T.CD_YOYAKU");
                sql.AppendLine("LEFT JOIN TVWL313T L313T -- 車両作業実績テーブル");
                sql.AppendLine("       ON L240V.CD_HANBAITEN   = L313T.CD_HANBAITEN");
                sql.AppendLine("      AND L240V.CD_KAISYA   = L313T.CD_KAISYA");
                sql.AppendLine("      AND L240V.CD_TENPO    = L313T.CD_TENPO");
                sql.AppendLine("      AND L240V.CD_RTT      = L313T.CD_RTT");
                sql.AppendLine("LEFT JOIN TVWL315T L315T -- 洗車リスト");
                sql.AppendLine("       ON L315T.CD_HANBAITEN   = L313T.CD_HANBAITEN");
                sql.AppendLine("      AND L315T.CD_KAISYA   = L313T.CD_KAISYA");
                sql.AppendLine("      AND L315T.CD_TENPO    = L313T.CD_TENPO");
                sql.AppendLine("      AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN");
                sql.AppendLine("      AND L315T.NO_WASH     = L313T.NO_WASH");
                sql.AppendLine("      AND L315T.KB_DELETE   = :KB_DELETE");
                sql.AppendLine("WHERE L310T.CD_HANBAITEN   = :CD_HANBAITEN");
                sql.AppendLine("  AND L310T.CD_KAISYA   = :CD_KAISYA");
                sql.AppendLine("  AND L310T.CD_TENPO    = :CD_TENPO");
                sql.AppendLine("  AND L310T.CD_RTT      = :CD_RTT");
                sql.AppendLine("  AND L310T.CD_CSTMR    = :CD_CSTMR");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdNotifyVisit);
                command.Add(":CD_CSTMR", customerId);
                command.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                command.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                // 実行
                this.Fill(dt, command);
            }   

            // データの領域確保
            IC9L30329CustomerInfoDataDTO custmerInfo = new IC9L30329CustomerInfoDataDTO();
            CommonUtil.SetDTOValueFromDataTable(custmerInfo, dt);

            return custmerInfo;
        }
        
        /// <summary>
        /// 呈茶実績情報を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>呈茶実績情報</returns>
        public List<IC9L30329DrinkInfoDataDTO> GetDrinkInfo(string kaisyaCd, string tenpoCd, string cdNotifyVisit, decimal customerId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- 呈茶実績情報取得(IC9L30329-3)");
                sql.AppendLine("SELECT L303T.DT_TEICYA, ");
                sql.AppendLine("       L303M.MJ_DNAMEA, ");
                sql.AppendLine("       L303M2.MJ_DNAMEA MJ_DNAMEA2 ");
                sql.AppendLine("  FROM TVWL303T L303T ");
                sql.AppendLine("  LEFT JOIN TVWL303M L303M                -- 呈茶ドリンクマスタ ");
                sql.AppendLine("    ON L303T.CD_HANBAITEN = L303M.CD_HANBAITEN ");
                sql.AppendLine("   AND L303T.CD_KAISYA = L303M.CD_KAISYA ");
                sql.AppendLine("   AND L303T.CD_TENPO  = L303M.CD_TENPO ");
                sql.AppendLine("   AND L303T.CD_DRINK  = L303M.CD_DRINK ");
                sql.AppendLine("  LEFT JOIN TVWL303M L303M2               -- 呈茶ドリンクマスタ2 ");
                sql.AppendLine("    ON L303T.CD_HANBAITEN = L303M2.CD_HANBAITEN ");
                sql.AppendLine("   AND L303T.CD_KAISYA = L303M2.CD_KAISYA ");
                sql.AppendLine("   AND L303T.CD_TENPO  = L303M2.CD_TENPO ");
                sql.AppendLine("   AND L303T.CD_DRINK2 = L303M2.CD_DRINK ");
                sql.AppendLine(" WHERE L303T.CD_HANBAITEN = :CD_HANBAITEN  ");
                sql.AppendLine("   AND L303T.CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("   AND L303T.CD_TENPO  = :CD_TENPO  ");
                sql.AppendLine("   AND L303T.CD_RTT    = :CD_RTT  ");
                sql.AppendLine("   AND L303T.CD_CSTMR  = :CD_CSTMR ");
                sql.AppendLine("   AND L303T.KB_DELETE = :KB_DELETE ");
                sql.AppendLine(" ORDER BY L303T.DT_TEICYA DESC ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", cdNotifyVisit);
                command.Add(":CD_CSTMR", customerId);
                command.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                // 実行
                this.Fill(dt, command);
            }


            // データの領域確保
            List<IC9L30329DrinkInfoDataDTO> drinkInfoDataList = new List<IC9L30329DrinkInfoDataDTO>();
            CommonUtil.SetDTOListValueFromDataTable(drinkInfoDataList, dt);

            return drinkInfoDataList;
        }

        /// <summary>
        /// 来店通知IDより来店者リストを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public List<IC9L30329_CustomerDTO> GetTeicyaCustomer(string kaisyaCd, string tenpoCd, string rttId)
        {
            DataTable dt = new DataTable();

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                var sb = new StringBuilder();
                sb.AppendLine("--顧客詳細情報取得IF(IC9L30329-5)");
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_CSTMR,");
                sb.AppendLine("  MJ_SSKAOIMG,");
                sb.AppendLine("  MIN(KB_ZOKUGARA) KB_ZOKUGARA");
                sb.AppendLine("FROM TVWL241V");
                sb.AppendLine("WHERE CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  AND CD_TENPO  = :CD_TENPO");
                sb.AppendLine("  AND CD_RTT    = :CD_RTT");
                sb.AppendLine("GROUP BY");
                sb.AppendLine("  CD_CSTMR, MJ_SSKAOIMG");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  KB_ZOKUGARA , CD_CSTMR  ASC");

                cmd.CommandText = sb.ToString();

                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttId);

                // コマンド実行
                this.Fill(dt, cmd);

                List<IC9L30329_CustomerDTO> list = new List<IC9L30329_CustomerDTO>();
                CommonUtil.SetDTOListValueFromDataTable<IC9L30329_CustomerDTO>(list, dt);

                return list;
            }
        }


        #endregion
    }
}
