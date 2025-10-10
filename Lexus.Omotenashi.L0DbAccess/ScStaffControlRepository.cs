using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class ScStaffControlRepository : CommonRepository, IScStaffControlRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public ScStaffControlRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region SC応対
        /// <summary>
        /// 来店通知IDを元に応対SCのリストを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public List<OUTAI_STAFF_DTO> GetOutaiStaffRtt(string kaisyaCd, string tenpoCd, decimal rttId, bool bolToday = false)
        {
            return GetOutaiStaff(kaisyaCd, tenpoCd, rttId, null, bolToday);
        }

        /// <summary>
        /// スタッフを元に応対SCのリストを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public List<OUTAI_STAFF_DTO> GetOutaiStaff(string kaisyaCd, string tenpoCd, string scCode, bool bolToday = false)
        {
            return GetOutaiStaff(kaisyaCd, tenpoCd, null, scCode, bolToday);
        }


        /// <summary>
        /// 応対スタッフリスト取得
        /// </summary>
        /// <returns></returns>
        private List<OUTAI_STAFF_DTO> GetOutaiStaff(string kaisyaCd, string tenpoCd, decimal? rttId, string scCode, bool bolToday)
        {
            DateTime today = DateTime.Now.Date;

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("");
                sql.AppendLine(" --応対スタッフ情報取得 ");
                sql.AppendLine(" SELECT L318T.CD_RTT        ");
                sql.AppendLine("      , L318T.NO_SEQ        ");
                sql.AppendLine("      , L318T.CD_SYAIN      ");
                sql.AppendLine("      , L318T.MJ_SYAINYAKU  ");
                sql.AppendLine("   FROM TVWL318T L318T      ");
                sql.AppendLine("  INNER JOIN  ");
                sql.AppendLine("( SELECT");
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
                sql.AppendLine("        , CASE  WHEN T25.FG_NEW = '1' THEN ");
                sql.AppendLine("                    CASE WHEN T25.CD_YOYAKU = 0 THEN '新規お客様' ELSE '予約お客様' END ");
                sql.AppendLine("                ELSE T25.KJ_OKYAKUM END KJ_OKYAKUM --お客様名漢字");
                sql.AppendLine("        , CASE  WHEN T25.KB_ONAJI = '1' THEN  T25.KN_OKYAKUSE ELSE T25.KN_SIYOSEI END KN_SIYOSEI");
                sql.AppendLine("        , CASE  WHEN T25.KB_ONAJI = '1' THEN  T25.KN_OKYAKUME ELSE T25.KN_SIYOMEI END KN_SIYOMEI");
                sql.AppendLine("        , REPLACE(CASE  WHEN T25.KB_ONAJI = '1' AND T25.FG_NEW = '1' THEN ");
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
                sql.AppendLine("        , CASE WHEN T25.KN_OKYAKUSE IS NULL AND T25.KN_OKYAKUME IS NULL ");
                sql.AppendLine("                  AND T25.KN_SIYOSEI IS NULL AND T25.KJ_SIYOM IS NULL THEN ");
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
                sql.AppendLine("        , CASE WHEN T25.KB_UMATIGAISYUTU = '2' THEN T25.DD_UMODORI ");
                sql.AppendLine("               WHEN T25.KB_UMATIGAISYUTU = '1' AND T25.FG_KYUKEIGAISYUTU = '1' THEN T25.DD_UMODORI ");
                sql.AppendLine("          ELSE '' END DD_UMODORI   --外出時のみ取得");
                sql.AppendLine("        , CASE WHEN T25.KB_UMATIGAISYUTU = '2' THEN T25.TM_UMODORI ");
                sql.AppendLine("               WHEN T25.KB_UMATIGAISYUTU = '1' AND T25.FG_KYUKEIGAISYUTU = '1' THEN T25.TM_UMODORI ");
                sql.AppendLine("          ELSE '' END TM_UMODORI   --外出時のみ取得");
                sql.AppendLine("        ----------------------------------------------------------------------");
                sql.AppendLine("         --その他ご用命");
                sql.AppendLine("        , REGEXP_REPLACE(NVL2(T21Y.MJ_SNTAGYME,T21Y.MJ_SNTAGYME || ',','') ||  NVL2(T21R.MJ_SNTAGYME,T21R.MJ_SNTAGYME || ',','') || NVL(T21T.MJ_SNTAGYME,''),'(,$|,,$)','') MJ_SNTAGYME");
                sql.AppendLine("        ----------------------------------------------------------------------");
                sql.AppendLine("        , '' MJ_MEM         --★ウォッチ通知用？目的別に取得する必要がある");
                sql.AppendLine("        , T25.DD_SGYOED");
                sql.AppendLine("        , T25.TM_SGYOED");
                sql.AppendLine("        , T10.MJ_RTMEMO             --来店者メモ");
                sql.AppendLine("        , T10.CD_STAFF              --担当スタッフコード");
                sql.AppendLine("        --担当店舗コード");
                sql.AppendLine("        , CASE WHEN T10.KB_KYAKUZOKUSEI IN ('14','17') THEN '' ELSE NVL(T10.CD_STAFFTEN,'')   END  CD_STAFFTEN ");
                sql.AppendLine("        --リスト＆ウォッチ用担当者/社");
                sql.AppendLine("      ,REPLACE(CASE T10.KB_KYAKUZOKUSEI WHEN '14' THEN '他社ｵｰﾅｰ' WHEN '17' THEN '' ELSE");
                sql.AppendLine("                CASE WHEN T10.CD_STAFFTEN=T25.CD_TENPO THEN V224.SYAINSEIYAKU ELSE NVL(M0201.KJ_TENTANMS,'') END");
                sql.AppendLine("          END,'　','') MJ_WTANTO");
                sql.AppendLine("      --代車情報");
                sql.AppendLine("      ,NVL2(T101P.CD_RTT,T101P.MJ_DAISYAME,V107.MJ_DAISYAME) MJ_DAISYAME");
                sql.AppendLine("      --外出戻り日時");
                sql.AppendLine("      ,T25.DT_GMODORI");
                sql.AppendLine("      --通知禁止フラグ");
                sql.AppendLine("      ,NVL(FG_TUTIKINSI,0) FG_TUTIKINSI");
                sql.AppendLine("      FROM --来店通知");
                sql.AppendLine("      TVWL225T T25");
                sql.AppendLine("      LEFT JOIN --顧客基本");
                sql.AppendLine("      TVWL010T T10");
                sql.AppendLine("      ON T25.CD_HANBAITEN = T10.CD_HANBAITEN");
                sql.AppendLine("      AND T25.CD_CSTMR=T10.CD_CSTMR");
                sql.AppendLine("      AND T10.CD_STAFFTEN IS NOT NULL --※NULL値の結合があると速度がでないので重要");
                sql.AppendLine("      LEFT JOIN --共通店舗");
                sql.AppendLine("      TBV0201M M0201");
                sql.AppendLine("      ON M0201.CD_HANBAITEN = T10.CD_HANBAITEN");
                sql.AppendLine("      AND M0201.CD_KAISYA=T10.CD_KAISYA");
                sql.AppendLine("      AND M0201.CD_TENPO=T10.CD_STAFFTEN");
                sql.AppendLine("      LEFT JOIN --社員View");
                sql.AppendLine("      (");
                sql.AppendLine("        SELECT");
                sql.AppendLine("         T.CD_HANBAITEN");
                sql.AppendLine("        ,T.CD_KAISYA");
                sql.AppendLine("        ,T.CD_TENPO");
                sql.AppendLine("        ,T.CD_SYAIN");
                sql.AppendLine("        ,T.KJ_SYAINMEI");
                sql.AppendLine("        ,M223.CD_YAKUSYOKU");
                sql.AppendLine("        ,M231.MJ_YAKUSYOKU");
                sql.AppendLine("        ,T.DD_TAISYOKU");
                sql.AppendLine("        ,M223.MJ_MAIL");
                sql.AppendLine("        ,M223.CD_PEASYAIN");
                sql.AppendLine("        ,M223.KB_KMAILUMU");
                sql.AppendLine("        ,M223.CD_VLAYOUT");
                sql.AppendLine("        ,T.KB_SAKUSEISYS");
                sql.AppendLine("        ,M223.NO_GROUP");
                sql.AppendLine("        ,M223.NO_DISPODR");
                sql.AppendLine("        ,CASE M003.MJ_SETVALUE");
                sql.AppendLine("           WHEN '1' THEN REGEXP_REPLACE(T.KJ_SYAINMEI,'[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU,'')");
                sql.AppendLine("           WHEN '0' THEN REGEXP_REPLACE(T.KJ_SYAINMEI,'　','')");
                sql.AppendLine("           ELSE REGEXP_REPLACE(T.KJ_SYAINMEI,'[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU,'')");
                sql.AppendLine("        END SYAINSEIYAKU");
                sql.AppendLine("        FROM");
                sql.AppendLine("        (");
                sql.AppendLine("          SELECT");
                sql.AppendLine("           S244.CD_HANBAITEN");
                sql.AppendLine("          ,S244.CD_KAISYA");
                sql.AppendLine("          ,S244.CD_SYOZOTEN AS CD_TENPO");
                sql.AppendLine("          ,S244.CD_SYAIN");
                sql.AppendLine("          ,S244.KJ_SYAINMEI");
                sql.AppendLine("          ,S244.DD_TAISYOKU");
                sql.AppendLine("          ,'0' KB_SAKUSEISYS");
                sql.AppendLine("          FROM");
                sql.AppendLine("            TBV0214M S244");
                sql.AppendLine("          UNION");
                sql.AppendLine("          SELECT");
                sql.AppendLine("           M222.CD_HANBAITEN");
                sql.AppendLine("          ,M222.CD_KAISYA");
                sql.AppendLine("          ,M222.CD_TENPO");
                sql.AppendLine("          ,M222.CD_SYAIN");
                sql.AppendLine("          ,M222.KJ_SYAINMEI");
                sql.AppendLine("          ,M222.DD_TAISYOKU");
                sql.AppendLine("          ,'1' KB_SAKUSEISYS");
                sql.AppendLine("          FROM");
                sql.AppendLine("            TVWL222M M222");
                sql.AppendLine("          WHERE NOT EXISTS");
                sql.AppendLine("          (");
                sql.AppendLine("            SELECT *");
                sql.AppendLine("            FROM");
                sql.AppendLine("              TBV0214M S244");
                sql.AppendLine("            WHERE");
                sql.AppendLine("              S244.CD_HANBAITEN = M222.CD_HANBAITEN");
                sql.AppendLine("              AND S244.CD_KAISYA=M222.CD_KAISYA");
                sql.AppendLine("              AND S244.CD_SYAIN=M222.CD_SYAIN");
                sql.AppendLine("              AND S244.CD_SYOZOTEN=M222.CD_TENPO --店舗違いは重複に含めない");
                sql.AppendLine("          )");
                sql.AppendLine("        ) T");
                sql.AppendLine("        LEFT JOIN");
                sql.AppendLine("          TVWL223M M223");
                sql.AppendLine("        ON");
                sql.AppendLine("          T.CD_HANBAITEN = M223.CD_HANBAITEN");
                sql.AppendLine("          AND T.CD_KAISYA=M223.CD_KAISYA");
                sql.AppendLine("          AND T.CD_TENPO=M223.CD_TENPO");
                sql.AppendLine("          AND T.CD_SYAIN=M223.CD_SYAIN");
                sql.AppendLine("        LEFT JOIN");
                sql.AppendLine("          TVWL231M M231");
                sql.AppendLine("        ON");
                sql.AppendLine("          M223.CD_HANBAITEN = M231.CD_HANBAITEN");
                sql.AppendLine("          AND M223.CD_KAISYA=M231.CD_KAISYA");
                sql.AppendLine("          AND M223.CD_TENPO=M231.CD_TENPO");
                sql.AppendLine("          AND M223.CD_YAKUSYOKU=M231.CD_YAKUSYOKU");
                sql.AppendLine("        LEFT JOIN");
                sql.AppendLine("          TVWL003M M003");
                sql.AppendLine("        ON");
                sql.AppendLine("          M231.CD_HANBAITEN = M003.CD_HANBAITEN");
                sql.AppendLine("          AND M231.CD_KAISYA=M003.CD_KAISYA");
                sql.AppendLine("          AND M231.CD_TENPO=M003.CD_TENPO");
                sql.AppendLine("          AND M003.CD_SETTING='0049'");
                sql.AppendLine("      ) V224");
                sql.AppendLine("      ON   V224.CD_HANBAITEN = T25.CD_HANBAITEN");
                sql.AppendLine("      AND  V224.CD_KAISYA=T25.CD_KAISYA");
                sql.AppendLine("      AND  V224.CD_TENPO=T25.CD_TENPO");
                sql.AppendLine("      AND  V224.CD_SYAIN=T10.CD_STAFF");
                sql.AppendLine("      LEFT JOIN");
                sql.AppendLine("      TVWL101T T01 --予約リスト");
                sql.AppendLine("      ON  T25.CD_HANBAITEN = T01.CD_HANBAITEN");
                sql.AppendLine("      AND T25.CD_YOYAKU=T01.CD_YOYAKU");
                sql.AppendLine("      AND T25.CD_KAISYA=T01.CD_KAISYA");
                sql.AppendLine("      AND T25.CD_TENPO=T01.CD_TENPO");
                sql.AppendLine("      /****　ご用命リスト ******/");
                sql.AppendLine("      --予約時のご用命の集計");
                sql.AppendLine("      LEFT JOIN TVWL042T T21Y");
                sql.AppendLine("      ON  T21Y.CD_HANBAITEN = T01.CD_HANBAITEN");
                sql.AppendLine("      AND T21Y.CD_KAISYA=T01.CD_KAISYA");
                sql.AppendLine("      AND T21Y.CD_TENPO=T01.CD_TENPO");
                sql.AppendLine("      AND T21Y.CD_VCL=T01.CD_VCL");
                sql.AppendLine("      AND T21Y.CD_CSTMR=T01.CD_CSTMR");
                sql.AppendLine("      AND T21Y.DT_YOYAKU=T01.DT_YOYAKU");
                sql.AppendLine("      AND T21Y.TM_YOTEI=T01.TM_YOTEI");
                sql.AppendLine("      --来店から受付完了前のご用命の集計");
                sql.AppendLine("      LEFT JOIN TVWL043T T21R");
                sql.AppendLine("      ON  T21R.CD_HANBAITEN = T25.CD_HANBAITEN");
                sql.AppendLine("      AND T21R.CD_KAISYA=T25.CD_KAISYA");
                sql.AppendLine("      AND T21R.CD_TENPO=T25.CD_TENPO");
                sql.AppendLine("      AND T21R.CD_CSTMR=T25.CD_CSTMR");
                sql.AppendLine("      AND T21R.CD_VCL=T25.CD_VCL");
                sql.AppendLine("      AND T25.DT_KENTI BETWEEN T21R.DD_SAKUSEI AND T21R.DD_SAKUSEI+1");
                sql.AppendLine("      --受付完了後のご用命の集計");
                sql.AppendLine("      LEFT JOIN TVWL044T T21T");
                sql.AppendLine("      ON  T25.CD_HANBAITEN = T21T.CD_HANBAITEN");
                sql.AppendLine("      AND T25.CD_RTT=T21T.CD_RTUKE");
                sql.AppendLine("      /****************************************");
                sql.AppendLine("      　来店目的");
                sql.AppendLine("          受付前後の判定：予定リスト(101T)の来店通知IDは受付後に設定される");
                sql.AppendLine("          受付前はViewから取得する");
                sql.AppendLine("      *****************************************/");
                sql.AppendLine("      LEFT JOIN --受付後の来店目的");
                sql.AppendLine("          (");
                sql.AppendLine("              SELECT");
                sql.AppendLine("                   T101.CD_HANBAITEN");
                sql.AppendLine("                  ,T101.CD_RTT");
                sql.AppendLine("                  --最優先目的の決定");
                sql.AppendLine("                  ,MIN(T101.CD_MOKUTEKI) KEEP (DENSE_RANK FIRST ORDER BY M.KB_MOKUTEKI,TO_NUMBER(T101.CD_MOKUTEKI),T101.CD_YOYAKU) CD_MOKUTEKI");
                sql.AppendLine("                  --目的名称の結合");
                sql.AppendLine("                  ,LISTAGG(T101.MJ_MOKUP,'/') WITHIN GROUP(ORDER BY M.KB_MOKUTEKI,TO_NUMBER(T101.CD_MOKUTEKI),T101.CD_YOYAKU) MJ_MOKUP");
                sql.AppendLine("                  --目的コードの結合");
                sql.AppendLine("                  ,LISTAGG(T101.CD_MOKUTEKI,',') WITHIN GROUP(ORDER BY M.KB_MOKUTEKI,TO_NUMBER(T101.CD_MOKUTEKI),T101.CD_YOYAKU) CD_MOKUTEKI_ALL");
                sql.AppendLine("                  --目的件数の集計（98：予約無しは除く・・・予定テーブルには98登録されない前提）");
                sql.AppendLine("                  ,COUNT(CASE WHEN T101.CD_MOKUTEKI<>'98' THEN T101.CD_MOKUTEKI ELSE NULL END) NO_MOKUTEKI");
                sql.AppendLine("                  --引渡し時間");
                sql.AppendLine("                  ,MAX(T101.DD_HKYOTEI) DD_HKYOTEI");
                sql.AppendLine("                  ,MAX(T101.TM_HKYOTEI) TM_HKYOTEI");
                sql.AppendLine("                  ,MIN(T101.MJ_DAISYAME) KEEP (DENSE_RANK FIRST ORDER BY CASE WHEN T101.CD_DNORIKUSI IS NULL THEN 1 ELSE 0 END,T101.CD_YOYAKU) MJ_DAISYAME");
                sql.AppendLine("              FROM TVWL101T T101");
                sql.AppendLine("                  LEFT JOIN");
                sql.AppendLine("                      TVWL221M M");
                sql.AppendLine("                  ON  T101.CD_HANBAITEN = M.CD_HANBAITEN");
                sql.AppendLine("                  AND T101.CD_KAISYA=M.CD_KAISYA");
                sql.AppendLine("                  AND T101.CD_TENPO=M.CD_TENPO");
                sql.AppendLine("                  AND T101.CD_MOKUTEKI=M.CD_MOKUTEKI");
                sql.AppendLine("              WHERE T101.CD_STATUS<>'01' --来店済み・退店");
                sql.AppendLine("              AND T101.KB_DELETE<>'1' --削除されていない");
                sql.AppendLine("              AND T101.CD_RTT>0");
                sql.AppendLine("              GROUP BY");
                sql.AppendLine("                   T101.CD_HANBAITEN");
                sql.AppendLine("                  ,T101.CD_RTT");
                sql.AppendLine("          ) T101P");
                sql.AppendLine("      ON  T25.CD_HANBAITEN = T101P.CD_HANBAITEN");
                sql.AppendLine("      AND T25.CD_RTT=T101P.CD_RTT");
                sql.AppendLine("      LEFT JOIN --今日の受付前目的");
                sql.AppendLine("          (");
                sql.AppendLine("              SELECT");
                sql.AppendLine("                   V107.CD_HANBAITEN");
                sql.AppendLine("                  ,V107.CD_KAISYA");
                sql.AppendLine("                  ,V107.CD_TENPO");
                sql.AppendLine("                  ,V107.CD_VCL");
                sql.AppendLine("                  ,V107.CD_CSTMR");
                sql.AppendLine("                  ,V107.DT_RAITEN");
                sql.AppendLine("                  --最優先目的の決定");
                sql.AppendLine("                  ,MIN(V107.CD_MOKUTEKI) KEEP (DENSE_RANK FIRST ORDER BY M.KB_MOKUTEKI,TO_NUMBER(V107.CD_MOKUTEKI),V107.CD_YOYAKU) CD_MOKUTEKI");
                sql.AppendLine("                  --目的名称の結合");
                sql.AppendLine("                  ,LISTAGG(V107.MJ_MOKUP,'/') WITHIN GROUP(ORDER BY M.KB_MOKUTEKI,TO_NUMBER(V107.CD_MOKUTEKI),V107.CD_YOYAKU) MJ_MOKUP");
                sql.AppendLine("                  --目的コードの结合");
                sql.AppendLine("                  ,LISTAGG(V107.CD_MOKUTEKI,',') WITHIN GROUP(ORDER BY M.KB_MOKUTEKI,TO_NUMBER(V107.CD_MOKUTEKI),V107.CD_YOYAKU) CD_MOKUTEKI_ALL");
                sql.AppendLine("                  --目的件数の集計（98：予約無しは除く・・・予定テーブルには98登録されない前提）");
                sql.AppendLine("                  ,COUNT(V107.CD_MOKUTEKI) NO_MOKUTEKI");
                sql.AppendLine("                  --引渡し时间");
                sql.AppendLine("                  ,MAX(V107.DD_HKYOTEI) DD_HKYOTEI");
                sql.AppendLine("                  ,MAX(V107.TM_HKYOTEI) TM_HKYOTEI");
                sql.AppendLine("                  ,MIN(V107.MJ_DAISYAME) KEEP (DENSE_RANK FIRST ORDER BY CASE WHEN V107.CD_DNORIKUSI IS NULL THEN 1 ELSE 0 END,V107.CD_YOYAKU) MJ_DAISYAME");
                sql.AppendLine("              FROM");
                sql.AppendLine("      (");
                sql.AppendLine("      SELECT");
                sql.AppendLine("            T101.CD_HANBAITEN");
                sql.AppendLine("        ,   T101.CD_KAISYA");
                sql.AppendLine("        ,   T101.CD_TENPO");
                sql.AppendLine("        ,   T101.CD_VCL");
                sql.AppendLine("        ,   T101.CD_CSTMR");
                sql.AppendLine("        ,   T101.DT_YOYAKU  DT_RAITEN");
                sql.AppendLine("        --  ,   T101.TM_YOTEI   TM_RAITEN");
                sql.AppendLine("        ,   T101.CD_YOYAKU");
                sql.AppendLine("        ,   T101.DT_YOYAKU");
                sql.AppendLine("        ,   T101.TM_YOTEI");
                sql.AppendLine("        ,   T101.CD_SMBYOYAKU");
                sql.AppendLine("        ,   T101.CD_MOKUTEKI");
                sql.AppendLine("        ,   T101.MJ_MOKUA");
                sql.AppendLine("        ,   T101.MJ_MOKUP");
                sql.AppendLine("        ,   T101.CD_NYUSYUKKO");
                sql.AppendLine("        ,   T101.MJ_DAISYAME");
                sql.AppendLine("        ,   T101.KJ_MEKA");
                sql.AppendLine("        ,   T101.MJ_SNTAGYME");
                sql.AppendLine("        ,   T101.MJ_MEM");
                sql.AppendLine("        ,   T101.CD_STATUS");
                sql.AppendLine("        ,   T101.CD_RTT");
                sql.AppendLine("        ,   T101.DD_SGYOED");
                sql.AppendLine("        ,   T101.TM_SGYOED");
                sql.AppendLine("        ,   T101.DD_HKYOTEI");
                sql.AppendLine("        ,   T101.TM_HKYOTEI");
                sql.AppendLine("        ,   T101.KB_LYOYAKU");
                sql.AppendLine("        ,   T101.KB_DELETE");
                sql.AppendLine("        ,   T101.CD_DNORIKUSI");
                sql.AppendLine("        ,   T101.KJ_DRIKUSIM");
                sql.AppendLine("        ,   T101.KB_DNOSYASYU");
                sql.AppendLine("        ,   T101.CD_DNOGYOTAI");
                sql.AppendLine("        ,   T101.CD_DNOGYOTAID");
                sql.AppendLine("        ,   T101.NO_DNOSEIRI");
                sql.AppendLine("        ,   T101.DT_SYUKOYT");
                sql.AppendLine("      FROM");
                sql.AppendLine("          TVWL101T T101");
                sql.AppendLine("      INNER JOIN  --当日直近の来店予定に絞り込む");
                sql.AppendLine("      (");
                sql.AppendLine("          SELECT");
                sql.AppendLine("                T101.CD_HANBAITEN");
                sql.AppendLine("            ,   T101.CD_KAISYA");
                sql.AppendLine("            ,   T101.CD_TENPO");
                sql.AppendLine("            ,   T101.CD_VCL");
                sql.AppendLine("            ,   T101.CD_CSTMR");
                sql.AppendLine("            ,   T101.DT_YOYAKU  DT_RAITEN");
                sql.AppendLine("            ,   MIN(T101.TM_YOTEI)  TM_RAITEN");
                sql.AppendLine("            ,   MIN(T101.DT_SAKUSEI ) DT_SAKUSEI");
                sql.AppendLine("          FROM");
                sql.AppendLine("              TVWL101T T101");
                sql.AppendLine("          WHERE");
                sql.AppendLine("              T101.DT_YOYAKU = TO_CHAR(SYSDATE,'YYYYMMDD')");
                sql.AppendLine("          AND T101.CD_STATUS = '01'");
                sql.AppendLine("          AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)");
                sql.AppendLine("          GROUP BY");
                sql.AppendLine("                T101.CD_HANBAITEN");
                sql.AppendLine("            ,   T101.CD_KAISYA");
                sql.AppendLine("            ,   T101.CD_TENPO");
                sql.AppendLine("            ,   T101.CD_VCL");
                sql.AppendLine("            ,   T101.CD_CSTMR");
                sql.AppendLine("            ,   T101.DT_YOYAKU");
                sql.AppendLine("      ) TGT");
                sql.AppendLine("      ON  T101.CD_HANBAITEN   = TGT.CD_HANBAITEN");
                sql.AppendLine("      AND T101.CD_KAISYA      = TGT.CD_KAISYA");
                sql.AppendLine("      AND T101.CD_TENPO       = TGT.CD_TENPO");
                sql.AppendLine("      AND T101.CD_VCL         = TGT.CD_VCL");
                sql.AppendLine("      AND T101.CD_CSTMR       = TGT.CD_CSTMR");
                sql.AppendLine("      AND T101.DT_YOYAKU      = TGT.DT_RAITEN");
                sql.AppendLine("      AND T101.TM_YOTEI       = TGT.TM_RAITEN");
                sql.AppendLine("      WHERE   --ワークに無いものに絞る");
                sql.AppendLine("          NOT EXISTS(");
                sql.AppendLine("              SELECT 1 FROM TVWL106T TW");
                sql.AppendLine("              WHERE   TW.CD_HANBAITEN = T101.CD_HANBAITEN");
                sql.AppendLine("               AND    TW.CD_YOYAKU    = T101.CD_YOYAKU)");
                sql.AppendLine("          AND NOT EXISTS(");
                sql.AppendLine("              SELECT 1 FROM TVWL225T T25");
                sql.AppendLine("              WHERE   T25.CD_HANBAITEN = T101.CD_HANBAITEN");
                sql.AppendLine("               AND    T25.CD_KAISYA   = T101.CD_KAISYA");
                sql.AppendLine("               AND    T25.CD_TENPO    = T101.CD_TENPO");
                sql.AppendLine("               AND    T25.CD_VCL      = T101.CD_VCL");
                sql.AppendLine("               AND    T25.CD_CSTMR    = T101.CD_CSTMR");
                sql.AppendLine("               AND    T25.DT_KENTI    BETWEEN TRUNC(SYSDATE) AND SYSDATE");
                sql.AppendLine("               AND    TGT.DT_SAKUSEI > T25.DT_SAKUSEI");
                sql.AppendLine("               AND    T25.CD_UKEST    IN( '00','10','20' )");
                sql.AppendLine("          )");
                sql.AppendLine("          AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)");
                sql.AppendLine("          AND T101.CD_STATUS <> '04'");
                sql.AppendLine("      UNION ALL");
                sql.AppendLine("      SELECT");
                sql.AppendLine("            T106.CD_HANBAITEN");
                sql.AppendLine("        ,   T106.CD_KAISYA");
                sql.AppendLine("        ,   T106.CD_TENPO");
                sql.AppendLine("        ,   T106.CD_VCL");
                sql.AppendLine("        ,   T106.CD_CSTMR");
                sql.AppendLine("        ,   T106.DT_RAITEN");
                sql.AppendLine("        --  ,   T106.TM_RAITEN");
                sql.AppendLine("        ,   T106.CD_YOYAKU");
                sql.AppendLine("        ,   T106.DT_YOYAKU");
                sql.AppendLine("        ,   T106.TM_YOTEI");
                sql.AppendLine("        ,   T106.CD_SMBYOYAKU");
                sql.AppendLine("        ,   T106.CD_MOKUTEKI");
                sql.AppendLine("        ,   T106.MJ_MOKUA");
                sql.AppendLine("        ,   T106.MJ_MOKUP");
                sql.AppendLine("        ,   T106.CD_NYUSYUKKO");
                sql.AppendLine("        ,   T106.MJ_DAISYAME");
                sql.AppendLine("        ,   T106.KJ_MEKA");
                sql.AppendLine("        ,   T106.MJ_SNTAGYME");
                sql.AppendLine("        ,   T106.MJ_MEM");
                sql.AppendLine("        ,   T106.CD_STATUS");
                sql.AppendLine("        ,   T106.CD_RTT");
                sql.AppendLine("        ,   T106.DD_SGYOED");
                sql.AppendLine("        ,   T106.TM_SGYOED");
                sql.AppendLine("        ,   T106.DD_HKYOTEI");
                sql.AppendLine("        ,   T106.TM_HKYOTEI");
                sql.AppendLine("        ,   T106.KB_LYOYAKU");
                sql.AppendLine("        ,   T106.KB_DELETE");
                sql.AppendLine("        ,   '' CD_DNORIKUSI");
                sql.AppendLine("        ,   '' KJ_DRIKUSIM");
                sql.AppendLine("        ,   '' KB_DNOSYASYU");
                sql.AppendLine("        ,   '' CD_DNOGYOTAI");
                sql.AppendLine("        ,   '' CD_DNOGYOTAID");
                sql.AppendLine("        ,   '' NO_DNOSEIRI");
                sql.AppendLine("        ,   NULL DT_SYUKOYT");
                sql.AppendLine("      FROM");
                sql.AppendLine("          TVWL106T T106");
                sql.AppendLine("      WHERE");
                sql.AppendLine("          T106.DT_RAITEN = TO_CHAR(SYSDATE,'YYYYMMDD')");
                sql.AppendLine("      AND (T106.KB_DELETE = '0' OR T106.KB_DELETE IS NULL)");
                sql.AppendLine("      ) V107");
                sql.AppendLine("      LEFT JOIN");
                sql.AppendLine("          TVWL221M M");
                sql.AppendLine("      ON      V107.CD_HANBAITEN   = M.CD_HANBAITEN");
                sql.AppendLine("      AND     V107.CD_KAISYA      = M.CD_KAISYA");
                sql.AppendLine("      AND     V107.CD_TENPO       = M.CD_TENPO");
                sql.AppendLine("      AND     V107.CD_MOKUTEKI    = M.CD_MOKUTEKI");
                sql.AppendLine("      GROUP BY");
                sql.AppendLine("          V107.CD_HANBAITEN");
                sql.AppendLine("      ,   V107.CD_KAISYA");
                sql.AppendLine("      ,   V107.CD_TENPO");
                sql.AppendLine("      ,   V107.CD_VCL");
                sql.AppendLine("      ,   V107.CD_CSTMR");
                sql.AppendLine("      ,   V107.DT_RAITEN");
                sql.AppendLine("  )  V107");
                sql.AppendLine("  ON  T25.CD_HANBAITEN = V107.CD_HANBAITEN");
                sql.AppendLine("  AND T25.CD_KAISYA   = V107.CD_KAISYA");
                sql.AppendLine("  AND T25.CD_TENPO    = V107.CD_TENPO");
                sql.AppendLine("  AND T25.CD_VCL      = V107.CD_VCL");
                sql.AppendLine("  AND T25.CD_CSTMR    = V107.CD_CSTMR");
                sql.AppendLine("  AND T25.DT_KENTI    BETWEEN TO_DATE(V107.DT_RAITEN,'YYYYMMDD') AND TO_DATE(V107.DT_RAITEN || '235959','YYYYMMDDHH24MISS')");
                sql.AppendLine("  /**** 申し送り *****/");
                sql.AppendLine("      LEFT JOIN");
                sql.AppendLine("          (");
                sql.AppendLine("              SELECT  T25.CD_HANBAITEN");
                sql.AppendLine("                  ,   CASE WHEN COUNT(T22.CD_MSOKLIST) > 0 THEN 1 ELSE 0 END CNT --申し送り有無（※旧TODOリストID）");
                sql.AppendLine("                  ,   LISTAGG( REPLACE(T22.MJ_VALUE,',','&#44;') , ',' ) WITHIN GROUP( ORDER BY T22.CD_MOUSI , T22.CD_MSOKLIST )  MJ_MOUSI --申し送り事項（カンマ区切り）");
                sql.AppendLine("                  , NVL(MAX(CASE WHEN T22.CD_MOUSI = '90' THEN 1 ELSE 0 END), 0) AS FG_TUTIKINSI -- 通知禁止フラグ ");
                sql.AppendLine("              ,     T25.CD_RTT");
                sql.AppendLine("              FROM    TVWL022T T22");
                sql.AppendLine("              INNER JOIN ");
                sql.AppendLine("                      TVWL225T T25");
                sql.AppendLine("              ON      T22.CD_HANBAITEN = T25.CD_HANBAITEN ");
                sql.AppendLine("              AND     T22.CD_RTT = T25.CD_RTT ");
                sql.AppendLine("              AND     T25.DT_KENTI >=  TRUNC(SYSDATE-90)");
                sql.AppendLine("              AND     (");
                sql.AppendLine("                          ( ");
                sql.AppendLine("                              T25.CD_UKEST IN ('00','10','20')    --来店通知?受付完了していない場合");
                sql.AppendLine("                          AND T22.CD_STATUS = '00'    --有効※期間指定の場合は、通知期間内");
                sql.AppendLine("                          AND (");
                sql.AppendLine("                                  T22.KB_TUTI <> '20' ");
                sql.AppendLine("                              OR (T22.KB_TUTI = '20'  AND TO_CHAR(T25.DT_KENTI ,'YYYYMMDD') BETWEEN TO_CHAR(T22.DT_SAKUSEI,'YYYYMMDD') AND T22.DD_TUTIED)");
                sql.AppendLine("                              )");
                sql.AppendLine("                          )");
                sql.AppendLine("                          OR (");
                sql.AppendLine("                              T25.CD_UKEST = '30'         --受付完了の場合");
                sql.AppendLine("                          AND T25.CD_RTT = T22.CD_RTUKE   --退店時の来店通知ID");
                sql.AppendLine("                          AND T22.CD_STATUS = '00'    --有効※店内管理で剥がしたものは対象外");
                sql.AppendLine("                              )");
                sql.AppendLine("                          OR (");
                sql.AppendLine("                              T25.CD_UKEST = '60'         --退店している場合");
                sql.AppendLine("                          AND T25.CD_RTT = T22.CD_RTUKE   --退店時の来店通知ID");
                sql.AppendLine("                          AND T22.CD_STATUS IN ('00', '90')    --有効、完了※店内管理で剥がしたものは対象外");
                sql.AppendLine("                              )");
                sql.AppendLine("                          )");
                sql.AppendLine("              GROUP BY");
                sql.AppendLine("                      T25.CD_HANBAITEN");
                sql.AppendLine("                  ,   T25.CD_RTT");
                sql.AppendLine("          ) T22");
                sql.AppendLine("              ON      T22.CD_HANBAITEN = T25.CD_HANBAITEN ");
                sql.AppendLine("              AND     T22.CD_RTT    = T25.CD_RTT ");
                sql.AppendLine("      /**** 留意事項 ******/");
                sql.AppendLine("      LEFT JOIN");
                sql.AppendLine("      (");
                sql.AppendLine("              SELECT ");
                sql.AppendLine("                      T12.CD_HANBAITEN ");
                sql.AppendLine("                    , CASE WHEN COUNT(T12.CD_RYUI) > 0 THEN '1' ELSE '0' END CNT                                                --留意事項有無");
                sql.AppendLine("                    , LISTAGG(REPLACE(T12.MJ_RYUUI,',','&#44;'),',') WITHIN GROUP(ORDER BY T12.CD_RYUUI , T12.CD_RYUI) MJ_RYUUI --留意事項（カンマ区切り）");
                sql.AppendLine("              ,       T12.CD_KAISYA");
                sql.AppendLine("              ,     T12.CD_TENPO ");
                sql.AppendLine("              ,     T12.CD_CSTMR ");
                sql.AppendLine("              ,     T12.CD_VCL    ");
                sql.AppendLine("              FROM TVWL012T T12 ");
                sql.AppendLine("              GROUP BY");
                sql.AppendLine("                    T12.CD_HANBAITEN");
                sql.AppendLine("              ,     T12.CD_KAISYA");
                sql.AppendLine("              ,     T12.CD_TENPO ");
                sql.AppendLine("              ,     T12.CD_CSTMR ");
                sql.AppendLine("              ,     T12.CD_VCL    ");
                sql.AppendLine("      ) T12");
                sql.AppendLine("      ON");
                sql.AppendLine("                      T12.CD_HANBAITEN = T25.CD_HANBAITEN");
                sql.AppendLine("              AND     T12.CD_KAISYA   = T25.CD_KAISYA");
                sql.AppendLine("              AND     T12.CD_TENPO    = T25.CD_TENPO");
                sql.AppendLine("              AND     T12.CD_CSTMR    = T25.CD_CSTMR");
                sql.AppendLine("              AND     T12.CD_VCL      = T25.CD_VCL");
                sql.AppendLine("      WHERE");
                sql.AppendLine("          --当日の来店通知");
                sql.AppendLine("          --又は、過去受付完了または退店している来店通知");
                sql.AppendLine("          T25.DT_KENTI >=  TRUNC(SYSDATE-90)");
                sql.AppendLine("    )L240V ");
                sql.AppendLine("      ON  L318T.CD_HANBAITEN = L240V.CD_HANBAITEN ");
                sql.AppendLine("      AND L318T.CD_RTT   = L240V.CD_RTT ");
                sql.AppendLine("      AND L240V.DT_KENTI >= TRUNC(SYSDATE) ");
                sql.AppendLine("  WHERE L318T.CD_HANBAITEN     = :CD_HANBAITEN ");
                sql.AppendLine("      AND L318T.CD_KAISYA      = :CD_KAISYA ");
                sql.AppendLine("      AND L318T.CD_TENPO       = :CD_TENPO ");

                if (rttId != null)
                {
                    sql.AppendLine(" AND L318T.CD_RTT   = :CD_RTT    ");
                    cmd.Add(":CD_RTT", rttId);
                }
                if (scCode != null)
                {
                    sql.AppendLine(" AND L318T.CD_SYAIN = :CD_SYAIN  ");
                    cmd.Add(":CD_SYAIN", scCode);
                }
                if (bolToday)
                {
                    sql.AppendLine(" AND L318T.DT_KOSIN >= :SYSTIMEDATE  ");
                    cmd.Add(":SYSTIMEDATE", today);
                }
                sql.AppendLine(" ORDER BY L318T.CD_RTT, L318T.NO_SEQ       ");

                cmd.CommandText = sql.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);

                Fill(dt, cmd);
                var dto = new List<OUTAI_STAFF_DTO>();
                CommonUtil.SetDTOListValueFromDataTable(dto, dt);

                return dto;
            }
        }

        /// <summary>
        /// 応対スタッフの紐づけ解除
        /// </summary>
        /// <returns></returns>
        public int SetOutaiStaffCancel(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --来店者_同伴者ステータスに未登録の顧客IDを追加(AC9L30312) ");
            sb.AppendLine(" DELETE FROM TVWL318T ");
            sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("    AND CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO  ");
            sb.AppendLine("    AND CD_RTT    = :CD_RTT    ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttId);
                return this.ExecuteNonQuery(cmd);
            }
        }
        #endregion

        #region スタッフスケジュール

        /// <summary>
        /// スタッフのスケジュールを取得する
        /// </summary>
        /// <returns></returns>
        public STAFF_SCHEDULE_DTO GetStaffSchedule(string kaisyaCd, string tenpoCd, string scCode)
        {
            DateTime today = DateTime.Now.Date;

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("");
                sql.AppendLine(" --スタッフスケジュール情報取得 (AC9L30339) ");
                sql.AppendLine(" SELECT CD_KAISYA     ");
                sql.AppendLine("      , CD_TENPO      ");
                sql.AppendLine("      , CD_SYAIN      ");
                sql.AppendLine("      , KB_ACTION     ");
                sql.AppendLine("      , KB_SCMODORI   ");
                sql.AppendLine("   FROM TVWL317T      ");
                sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND CD_TENPO  = :CD_TENPO  ");
                sql.AppendLine("    AND CD_SYAIN  = :CD_SYAIN  ");

                cmd.CommandText = sql.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", scCode);

                Fill(dt, cmd);
                var dto = new STAFF_SCHEDULE_DTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
                dto.count = dt.Rows.Count;

                return dto;
            }
        }

        /// <summary>
        /// スタッフの行動登録
        /// </summary>
        /// <returns></returns>
        public int SetStaffSchedule(string kaisyaCd, string tenpoCd, STAFF_SCHEDULE2T_DTO dto)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" --スタッフスケジュール情報を更新 (AC9L30339) ");
            sql.AppendLine("UPDATE TVWL317T                   ");
            sql.AppendLine("   SET KB_ACTION   = :KB_ACTION   ");
            sql.AppendLine("     , KB_SCMODORI = :KB_SCMODORI ");
            sql.AppendLine("     , DT_SCMODORI = :DT_SCMODORI ");
            sql.AppendLine("     , DT_KOSIN    = SYSTIMESTAMP ");
            sql.AppendLine("     , CD_KSNSYA   = :CD_KSNSYA   ");
            sql.AppendLine("     , CD_KSNKINO  = :CD_KSNKINO  ");
            sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND CD_KAISYA  = :CD_KAISYA   ");
            sql.AppendLine("    AND CD_TENPO   = :CD_TENPO    ");
            sql.AppendLine("    AND CD_SYAIN   = :CD_SYAIN    ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sql.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", dto.cdSyain);
                cmd.Add(":KB_ACTION", dto.kbAction);
                if (dto.kbScModori != null && dto.dtScModori != null)
                {
                    cmd.Add(":KB_SCMODORI", dto.kbScModori);
                    cmd.Add(":DT_SCMODORI", dto.dtScModori);
                }
                else
                {
                    cmd.Add(":KB_SCMODORI", DBNull.Value);
                    cmd.Add(":DT_SCMODORI", DBNull.Value);
                }
                cmd.Add(":CD_KSNSYA", dto.CdKsnsya);
                cmd.Add(":CD_KSNKINO", dto.CdKsnkino);

                return this.ExecuteNonQuery(cmd);
            }
        }
        #endregion
    }
}
