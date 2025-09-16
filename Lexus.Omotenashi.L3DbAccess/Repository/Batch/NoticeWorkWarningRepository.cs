using System;
using System.Data;
using System.Data.Common;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;
using System.Text;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private INoticeWorkWarningRepository _NoticeWorkWarning = null;
        public INoticeWorkWarningRepository NoticeWorkWarning
        {
            get { return _NoticeWorkWarning ?? (_NoticeWorkWarning = new NoticeWorkWarningRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    /// <summary>
    /// 来店者ステータステーブルリポジトリ
    /// </summary>
    public class NoticeWorkWarningRepository : L3BaseRepository, INoticeWorkWarningRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public NoticeWorkWarningRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region 作業警告通知

        /// <summary>
        /// 警告通知取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<MC9L30340DTO> SelectWarning(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 作業警告通知取得
                     SELECT L240V.CD_KAISYA,
                            L240V.CD_TENPO,
                            L240V.CD_RTT,
                            L310T.CD_CSTMR,
                            L310T.NO_RCHIP,
                            L240V.KN_SIYOSEI,
                            L240V.KN_SIYOMEI,
                            L240V.KJ_SIYOM,
                            L240V.FG_NEW,
                            L240V.MJ_SYASYU,
                            L240V.MJ_COLOR,
                            L240V.NO_NOSEIRI,
                            L240V.MJ_WTANTO,
                            L240V.KJ_MEKA,
                            L240V.CD_STAFF,
                            L240V.CD_STAFFTEN,
                            L240V.CD_UMOKUTEKI,
                            L240V.MJ_UMOKUTEKI,
                            L240V.DD_SGYOED,
                            L240V.TM_SGYOED,
                            L310T.CD_TAREA,
                            L310T.DT_NTEICYA,
                            L310T.FL_TSIJI,
                            L301M.KB_TAREA,
                            L301M.MJ_TANAMEA,
                            L310T.CD_TABLENO,
                            L302M.MJ_TABLENO,
                            L313T.CD_MAINTSTAT,
                            L313T.CD_WASHSTAT,
                            L313T.CD_WIPESTAT,
                            CASE WHEN COMPANION.HISSU_SUM IS NULL OR COMPANION.HISSU_SUM > 0 THEN 1          
                                 ELSE 0 END TEICYA_HUYO,
                            NVL(L307T.KB_YOTEI,    '0') TIEN_HOKOKU,
                            NVL(L307T.FL_WDELAYPH, '0') FL_WDELAYPH,
                            NVL(L307T.KB_KANRYO,   '0') KANRYO_HOKOKU,
                            NVL(L307T.FL_WCOMPPH,  '0') FL_WCOMPPH，
                            NVL(L307T.FL_WCOMPBFRPH, '0') FL_WCOMPBFRPH，
                            L301T.DT_TJISSEKI,
                            L301T.CD_DRINK,
                            L303M.MJ_DNAMEA,
                            L301T.CD_DRINK2,
                            L303M2.MJ_DNAMEA MJ_DNAMEA2,
                            L241V.MJ_SSKAOIMG AS MJ_SKAOIMG,
                            L240V.MJ_RTMEMO   AS MJ_RTMEMO,
                            L240V.CD_UMOKUTEKI_ALL AS CD_UMOKUTEKI_ALL,
                            L240V.FG_TUTIKINSI AS FG_TUTIKINSI,
                            L315V.DT_DISABLED,
                            L310T.FL_NTEICYA,
                            L310T.FL_FTEICYA,
                            L101T.DD_SGYOST,
                            L101T.TM_SGYOST,
                            L101T.CD_NYUSYUKKO,
                            L101T.CD_SMBYOYAKU,
                            L240V.DD_HKYOTEI,
                            L240V.TM_HKYOTEI
                       FROM TVWL310T L310T
                 INNER JOIN ( -- 来店通知View
                    SELECT
                              T25.CD_HANBAITEN
                            , T25.CD_RTT
                            , T25.CD_KAISYA
                            , T25.CD_TENPO
                            , T25.CD_VCL
                            , T25.NO_NOSEIRI
                            , CASE  WHEN T25.FG_NEW = '1' THEN 
                                        CASE WHEN T25.CD_YOYAKU = 0 THEN '新規お客様' ELSE '予約お客様' END 
                                    ELSE T25.KJ_OKYAKUM END KJ_OKYAKUM --お客様名漢字
                            , CASE  WHEN T25.KB_ONAJI = '1' THEN  T25.KN_OKYAKUSE ELSE T25.KN_SIYOSEI END KN_SIYOSEI
                            , CASE  WHEN T25.KB_ONAJI = '1' THEN  T25.KN_OKYAKUME ELSE T25.KN_SIYOMEI END KN_SIYOMEI
                            , REPLACE(CASE  WHEN T25.KB_ONAJI = '1' AND T25.FG_NEW = '1' THEN 
                                        CASE WHEN T25.CD_YOYAKU = 0 THEN '新規お客様' ELSE '予約お客様' END
                                    WHEN T25.KB_ONAJI = '1' AND T25.FG_NEW = '0' THEN
                                        T25.KJ_OKYAKUM
                                    ELSE
                                        T25.KJ_SIYOM
                              END ,'　','') KJ_SIYOM
                            , T25.MJ_SYASYU
                            , T25.MJ_COLOR
                            , CASE WHEN T25.KN_OKYAKUSE IS NULL AND T25.KN_OKYAKUME IS NULL 
                                      AND T25.KN_SIYOSEI IS NULL AND T25.KJ_SIYOM IS NULL THEN 
                                   '1' ELSE '0' END FG_NEW --新規フラグ
                            , NVL(T25.CD_YOYAKU,0) CD_YOYAKU
                            , CASE WHEN T01.KJ_MEKA IS NULL THEN NULL
                                   ELSE T01.KJ_MEKA || 'TS'
                              END AS KJ_MEKA       --当日メカ
                            , NVL(NVL(T101P.DD_HKYOTEI,V107.DD_HKYOTEI),T25.DD_SGYOED)    DD_HKYOTEI --引渡し予定日　予定無ければ作業完了日時
                            , NVL(NVL(T101P.TM_HKYOTEI,V107.TM_HKYOTEI),T25.TM_SGYOED)    TM_HKYOTEI --引渡し予定時　予定無ければ作業完了日時
                            ----------------------------------------------------------------------
                            --来店目的
                            -- 予定情報を優先、なければ来店通知(この場合はコード98が取れる想定)
                            , NVL(NVL(T101P.CD_MOKUTEKI ,V107.CD_MOKUTEKI),T25.CD_UMOKUTEKI) CD_UMOKUTEKI       --受付時目的コード
                            , NVL(NVL(T101P.MJ_MOKUP,V107.MJ_MOKUP),T25.MJ_UMOKUTEKI) MJ_UMOKUTEKI              --PC用目的名称★複数来店対応
                            , NVL(NVL(T101P.CD_MOKUTEKI_ALL,V107.CD_MOKUTEKI_ALL),T25.CD_UMOKUTEKI) CD_UMOKUTEKI_ALL    --受付時目的コード全部
                            ----------------------------------------------------------------------
                            , '' MJ_MEM         --★ウォッチ通知用？目的別に取得する必要がある
                            , T25.DD_SGYOED
                            , T25.TM_SGYOED
                            , T10.MJ_RTMEMO             --来店者メモ
                            , T10.CD_STAFF              --担当スタッフコード
                            --担当店舗コード
                            , CASE WHEN T10.KB_KYAKUZOKUSEI IN ('14','17') THEN '' ELSE NVL(T10.CD_STAFFTEN,'')   END  CD_STAFFTEN 
                            --リスト＆ウォッチ用担当者/社
                            , REPLACE(CASE T10.KB_KYAKUZOKUSEI WHEN '14' THEN '他社ｵｰﾅｰ' WHEN '17' THEN '' ELSE
                                    CASE WHEN T10.CD_STAFFTEN = T25.CD_TENPO THEN V224.SYAINSEIYAKU ELSE NVL(M0201.KJ_TENTANMS,'') END
                              END ,'　','') MJ_WTANTO
                            -- 通知禁止フラグ
                            , NVL(FG_TUTIKINSI,0) FG_TUTIKINSI 
                        FROM        --来店通知
                         TVWL225T T25
                        LEFT JOIN   --顧客基本
                         TVWL010T T10
                        ON T25.CD_HANBAITEN = T10.CD_HANBAITEN
                        AND T25.CD_CSTMR = T10.CD_CSTMR
                        AND  T10.CD_STAFFTEN IS NOT NULL            --※NULL値の結合があると速度がでないので重要
                        LEFT JOIN   --共通店舗
                          TVWL243S M0201
                        ON   M0201.CD_HANBAITEN = T10.CD_HANBAITEN
                        AND  M0201.CD_KAISYA = T10.CD_KAISYA
                        AND  M0201.CD_TENPO  = T10.CD_STAFFTEN
                            
                        LEFT JOIN   --社員View
                            
                    (
                      SELECT
                          T.CD_HANBAITEN
                        , T.CD_KAISYA
                        , T.CD_TENPO
                        , T.CD_SYAIN
                        , T.KJ_SYAINMEI
                        , M231.MJ_YAKUSYOKU
                        , CASE M003.MJ_SETVALUE
                           WHEN '1' THEN  REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')
                           WHEN '0' THEN REGEXP_REPLACE(T.KJ_SYAINMEI , '　','')
                           ELSE  REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')
                          END SYAINSEIYAKU
                        FROM
                         (
                           SELECT
                             S244.CD_HANBAITEN
                           , S244.CD_KAISYA
                           , S244.CD_SYOZOTEN AS CD_TENPO
                           , S244.CD_SYAIN
                           , S244.KJ_SYAINMEI
                           , '0' KB_SAKUSEISYS
                           FROM
                            TVWL244S S244
                           UNION
                           SELECT
                             M222.CD_HANBAITEN
                           , M222.CD_KAISYA
                           , M222.CD_TENPO
                           , M222.CD_SYAIN
                           , M222.KJ_SYAINMEI
                           , '1' KB_SAKUSEISYS
                           FROM
                            TVWL222M M222
                           WHERE NOT EXISTS
                            (
                              SELECT *
                              FROM
                                TVWL244S S244
                              WHERE
                              S244.CD_HANBAITEN = M222.CD_HANBAITEN
                              AND S244.CD_KAISYA = M222.CD_KAISYA
                              AND S244.CD_SYAIN = M222.CD_SYAIN
                              AND S244.CD_SYOZOTEN = M222.CD_TENPO -- 店舗違いは重複に含めない
                            )
                         ) T
                        LEFT JOIN
                         TVWL223M M223
                        ON
                            T.CD_HANBAITEN = M223.CD_HANBAITEN
                        AND T.CD_KAISYA = M223.CD_KAISYA
                        AND T.CD_TENPO = M223.CD_TENPO
                        AND T.CD_SYAIN = M223.CD_SYAIN
                        LEFT JOIN
                         TVWL231M M231
                        ON
                            M223.CD_HANBAITEN = M231.CD_HANBAITEN
                        AND  M223.CD_KAISYA = M231.CD_KAISYA
                        AND M223.CD_TENPO  = M231.CD_TENPO
                        AND M223.CD_YAKUSYOKU = M231.CD_YAKUSYOKU
                        LEFT JOIN 
                         TVWL003M M003
                        ON
                            M231.CD_HANBAITEN = M003.CD_HANBAITEN
                        AND M231.CD_KAISYA = M003.CD_KAISYA
                        AND M231.CD_TENPO  = M003.CD_TENPO
                        AND M003.CD_SETTING='0049'
                    ) V224
                            
                        ON   V224.CD_HANBAITEN = T25.CD_HANBAITEN
                        AND  V224.CD_KAISYA = T25.CD_KAISYA
                        AND  V224.CD_TENPO  = T25.CD_TENPO
                        AND  V224.CD_SYAIN  = T10.CD_STAFF
                        LEFT JOIN
                         TVWL101T T01 --予約リスト
                        ON T25.CD_HANBAITEN = T01.CD_HANBAITEN
                        AND T25.CD_YOYAKU = T01.CD_YOYAKU
                        AND T25.CD_KAISYA = T01.CD_KAISYA
                        AND T25.CD_TENPO = T01.CD_TENPO
                            
                        /****　ご用命リスト ******/
                        --予約時のご用命の集計
                        LEFT JOIN TVWL042T T21Y
                        ON  T21Y.CD_HANBAITEN  = T01.CD_HANBAITEN
                        AND T21Y.CD_KAISYA  = T01.CD_KAISYA
                        AND T21Y.CD_TENPO   = T01.CD_TENPO
                        AND T21Y.CD_VCL     = T01.CD_VCL
                        AND T21Y.CD_CSTMR   = T01.CD_CSTMR
                        AND T21Y.DT_YOYAKU  = T01.DT_YOYAKU
                        AND T21Y.TM_YOTEI   = T01.TM_YOTEI
                        --来店から受付完了前のご用命の集計
                        LEFT JOIN TVWL043T T21R
                        ON  T21R.CD_HANBAITEN  = T25.CD_HANBAITEN
                        AND T21R.CD_KAISYA  = T25.CD_KAISYA
                        AND T21R.CD_TENPO   = T25.CD_TENPO
                        AND T21R.CD_CSTMR   = T25.CD_CSTMR
                        AND T21R.CD_VCL     = T25.CD_VCL 
                        AND T25.DT_KENTI BETWEEN T21R.DD_SAKUSEI AND T21R.DD_SAKUSEI + 1
                        --受付完了後のご用命の集計
                        LEFT JOIN TVWL044T T21T
                        ON T25.CD_HANBAITEN = T21T.CD_HANBAITEN
                        AND T25.CD_RTT = T21T.CD_RTUKE
                            
                        /****************************************
                         来店目的 
                            受付前後の判定：予定リスト(101T)の来店通知IDは受付後に設定される
                            受付前はViewから取得する
                        *****************************************/
                        LEFT JOIN --受付後の来店目的
                            (
                                SELECT
                                      T101.CD_HANBAITEN
                                    , T101.CD_RTT
                                    --最優先目的の決定
                                    , MIN( T101.CD_MOKUTEKI ) KEEP ( DENSE_RANK FIRST ORDER BY M.KB_MOKUTEKI , T101.CD_MOKUTEKI,T101.CD_YOYAKU )    CD_MOKUTEKI
                                    --目的名称の結合
                                    , LISTAGG(T101.MJ_MOKUP,'/') WITHIN GROUP( order by M.KB_MOKUTEKI , T101.CD_MOKUTEKI,T101.CD_YOYAKU )           MJ_MOKUP
                                    --目的コードの結合
                                    , LISTAGG(T101.CD_MOKUTEKI,',') WITHIN GROUP( order by M.KB_MOKUTEKI, T101.CD_MOKUTEKI ,T101.CD_YOYAKU)         CD_MOKUTEKI_ALL
                                    --目的件数の集計（98：予約無しは除く・・・予定テーブルには98登録されない前提）
                                    , COUNT( CASE WHEN T101.CD_MOKUTEKI <> '98' THEN T101.CD_MOKUTEKI ELSE NULL END ) NO_MOKUTEKI
                                    --引渡し時間
                                    , MAX( T101.DD_HKYOTEI ) DD_HKYOTEI
                                    , MAX( T101.TM_HKYOTEI ) TM_HKYOTEI
                                    , MIN( T101.MJ_DAISYAME ) KEEP ( DENSE_RANK FIRST ORDER BY CASE WHEN T101.CD_DNORIKUSI IS NULL THEN 1 ELSE 0 END , T101.CD_YOYAKU ) MJ_DAISYAME
                                FROM    TVWL101T T101
                                    LEFT JOIN
                                            TVWL221M M
                                    ON      T101.CD_HANBAITEN      = M.CD_HANBAITEN
                                    AND     T101.CD_KAISYA      = M.CD_KAISYA 
                                    AND     T101.CD_TENPO       = M.CD_TENPO
                                    AND     T101.CD_MOKUTEKI    = M.CD_MOKUTEKI
                                WHERE T101.CD_HANBAITEN = :CD_HANBAITEN
                                AND   T101.CD_STATUS      <> '01' --来店済み・退店
                                AND     T101.KB_DELETE      <> '1'  --削除されていない
                                AND     T101.CD_RTT         > 0
                                GROUP BY 
                                      T101.CD_HANBAITEN
                                      , T101.CD_RTT
                            ) T101P
                        ON T25.CD_HANBAITEN = T101P.CD_HANBAITEN
                        AND T25.CD_RTT = T101P.CD_RTT
                        LEFT JOIN --今日の受付前目的
                            (
                                SELECT
                                        V107.CD_HANBAITEN
                                    ,   V107.CD_KAISYA
                                    ,   V107.CD_TENPO
                                    ,   V107.CD_VCL
                                    ,   V107.CD_CSTMR
                                    ,   V107.DT_RAITEN
                                    --最優先目的の決定
                                    , MIN( V107.CD_MOKUTEKI ) KEEP ( DENSE_RANK FIRST ORDER BY M.KB_MOKUTEKI, V107.CD_MOKUTEKI ,V107.CD_YOYAKU) CD_MOKUTEKI
                                    --目的名称の結合
                                    ,   LISTAGG(V107.MJ_MOKUP,'/') WITHIN GROUP( order by M.KB_MOKUTEKI, V107.CD_MOKUTEKI ,V107.CD_YOYAKU) MJ_MOKUP
                                    --目的コードの結合
                                    ,   LISTAGG(V107.CD_MOKUTEKI,',') WITHIN GROUP( order by M.KB_MOKUTEKI, V107.CD_MOKUTEKI ,V107.CD_YOYAKU) CD_MOKUTEKI_ALL
                                    --目的件数の集計（98：予約無しは除く・・・予定テーブルには98登録されない前提）
                                    ,   COUNT(V107.CD_MOKUTEKI) NO_MOKUTEKI
                                    --引渡し時間
                                    , MAX( V107.DD_HKYOTEI ) DD_HKYOTEI
                                    , MAX( V107.TM_HKYOTEI ) TM_HKYOTEI
                                    , MIN( V107.MJ_DAISYAME ) KEEP ( DENSE_RANK FIRST ORDER BY CASE WHEN V107.CD_DNORIKUSI IS NULL THEN 1 ELSE 0 END , V107.CD_YOYAKU ) MJ_DAISYAME
                                FROM
                          (
                    SELECT
                            T101.CD_HANBAITEN
                        ,   T101.CD_KAISYA
                        ,   T101.CD_TENPO
                        ,   T101.CD_VCL
                        ,   T101.CD_CSTMR
                        ,   T101.DT_YOYAKU  DT_RAITEN
                        ,   T101.CD_YOYAKU
                        ,   T101.DT_YOYAKU
                        ,   T101.TM_YOTEI
                        ,   T101.CD_SMBYOYAKU
                        ,   T101.CD_MOKUTEKI
                        ,   T101.MJ_MOKUA
                        ,   T101.MJ_MOKUP
                        ,   T101.CD_NYUSYUKKO
                        ,   T101.MJ_DAISYAME
                        ,   T101.KJ_MEKA
                        ,   T101.MJ_SNTAGYME
                        ,   T101.MJ_MEM
                        ,   T101.CD_STATUS
                        ,   T101.CD_RTT
                        ,   T101.DD_SGYOED
                        ,   T101.TM_SGYOED
                        ,   T101.DD_HKYOTEI
                        ,   T101.TM_HKYOTEI
                        ,   T101.KB_LYOYAKU
                        ,   T101.KB_DELETE
                        ,   T101.CD_DNORIKUSI
                        ,   T101.KJ_DRIKUSIM
                        ,   T101.KB_DNOSYASYU
                        ,   T101.CD_DNOGYOTAI
                        ,   T101.CD_DNOGYOTAID
                        ,   T101.NO_DNOSEIRI
                        ,   T101.DT_SYUKOYT
                    FROM
                        TVWL101T T101
                    INNER JOIN  --当日直近の来店予定に絞り込む
                    (
                        SELECT
                                T101.CD_HANBAITEN
                            ,   T101.CD_KAISYA
                            ,   T101.CD_TENPO
                            ,   T101.CD_VCL
                            ,   T101.CD_CSTMR
                            ,   T101.DT_YOYAKU  DT_RAITEN
                            ,   MIN(T101.TM_YOTEI)  TM_RAITEN
                            ,   MIN(T101.DT_SAKUSEI ) DT_SAKUSEI
                        FROM
                            TVWL101T T101
                        WHERE
                        T101.CD_HANBAITEN = :CD_HANBAITEN
                        AND T101.DT_YOYAKU = TO_CHAR(SYSDATE,'YYYYMMDD')
                        AND T101.CD_STATUS = '01'
                        AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)
                        GROUP BY
                                T101.CD_HANBAITEN
                            ,   T101.CD_KAISYA
                            ,   T101.CD_TENPO
                            ,   T101.CD_VCL
                            ,   T101.CD_CSTMR
                            ,   T101.DT_YOYAKU
                    ) TGT
                    ON  T101.CD_HANBAITEN      = TGT.CD_HANBAITEN
                    AND T101.CD_KAISYA      = TGT.CD_KAISYA
                    AND T101.CD_TENPO       = TGT.CD_TENPO
                    AND T101.CD_VCL         = TGT.CD_VCL
                    AND T101.CD_CSTMR       = TGT.CD_CSTMR
                    AND T101.DT_YOYAKU      = TGT.DT_RAITEN
                    AND T101.TM_YOTEI       = TGT.TM_RAITEN
                    WHERE   --ワークに無いものに絞る
                        NOT EXISTS(
                            SELECT 1 FROM TVWL106T TW WHERE TW.CD_HANBAITEN = T101.CD_HANBAITEN AND TW.CD_YOYAKU = T101.CD_YOYAKU)
                        AND NOT EXISTS(
                                SELECT 1 FROM TVWL225T T25
                                WHERE   T25.CD_HANBAITEN   = T101.CD_HANBAITEN
                                 AND    T25.CD_KAISYA   = T101.CD_KAISYA
                                 AND    T25.CD_TENPO    = T101.CD_TENPO
                                 AND    T25.CD_VCL      = T101.CD_VCL
                                 AND    T25.CD_CSTMR    = T101.CD_CSTMR
                                 AND    T25.DT_KENTI    BETWEEN TRUNC(SYSDATE) AND SYSDATE
                                 AND    TGT.DT_SAKUSEI > T25.DT_SAKUSEI
                                 AND    T25.CD_UKEST    IN( '00','10','20' )
                            )
                        AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)
                        AND T101.CD_STATUS <> '04'
                    UNION ALL
                    SELECT
                            T106.CD_HANBAITEN
                        ,   T106.CD_KAISYA
                        ,   T106.CD_TENPO
                        ,   T106.CD_VCL
                        ,   T106.CD_CSTMR
                        ,   T106.DT_RAITEN
                        ,   T106.CD_YOYAKU
                        ,   T106.DT_YOYAKU
                        ,   T106.TM_YOTEI
                        ,   T106.CD_SMBYOYAKU
                        ,   T106.CD_MOKUTEKI
                        ,   T106.MJ_MOKUA
                        ,   T106.MJ_MOKUP
                        ,   T106.CD_NYUSYUKKO
                        ,   T106.MJ_DAISYAME
                        ,   T106.KJ_MEKA
                        ,   T106.MJ_SNTAGYME
                        ,   T106.MJ_MEM
                        ,   T106.CD_STATUS
                        ,   T106.CD_RTT
                        ,   T106.DD_SGYOED
                        ,   T106.TM_SGYOED
                        ,   T106.DD_HKYOTEI
                        ,   T106.TM_HKYOTEI
                        ,   T106.KB_LYOYAKU
                        ,   T106.KB_DELETE
                        ,   '' CD_DNORIKUSI
                        ,   '' KJ_DRIKUSIM
                        ,   '' KB_DNOSYASYU
                        ,   '' CD_DNOGYOTAI
                        ,   '' CD_DNOGYOTAID
                        ,   '' NO_DNOSEIRI
                        ,   NULL DT_SYUKOYT
                    FROM
                        TVWL106T T106
                    WHERE
                        T106.CD_HANBAITEN = :CD_HANBAITEN
                    AND T106.DT_RAITEN = TO_CHAR(SYSDATE,'YYYYMMDD')
                    AND (T106.KB_DELETE = '0' OR T106.KB_DELETE IS NULL)
                            
                    ) V107
                                LEFT JOIN
                                        TVWL221M M
                                ON      V107.CD_HANBAITEN      = M.CD_HANBAITEN
                                AND      V107.CD_KAISYA      = M.CD_KAISYA 
                                AND     V107.CD_TENPO       = M.CD_TENPO
                                AND     V107.CD_MOKUTEKI    = M.CD_MOKUTEKI
                                GROUP BY
                                        V107.CD_HANBAITEN
                                    ,   V107.CD_KAISYA
                                    ,   V107.CD_TENPO
                                    ,   V107.CD_VCL
                                    ,   V107.CD_CSTMR
                                    ,   V107.DT_RAITEN
                            )  V107
                        ON  T25.CD_HANBAITEN   = V107.CD_HANBAITEN
                        AND T25.CD_KAISYA   = V107.CD_KAISYA
                        AND T25.CD_TENPO    = V107.CD_TENPO
                        AND T25.CD_VCL      = V107.CD_VCL
                        AND T25.CD_CSTMR    = V107.CD_CSTMR
                        AND T25.DT_KENTI    BETWEEN TO_DATE(V107.DT_RAITEN,'YYYYMMDD') AND TO_DATE(V107.DT_RAITEN || '235959','YYYYMMDDHH24MISS') 
                    
                        /**** 申し送り ******/
                    LEFT JOIN
                             (
                                SELECT  CASE WHEN COUNT(T22.CD_MSOKLIST) > 0 THEN 1 ELSE 0 END CNT --申し送り有無（※旧TODOリストID）
                                    ,   LISTAGG( REPLACE(T22.MJ_VALUE,',','&#44;') , ',' ) WITHIN GROUP( ORDER BY T22.CD_MOUSI , T22.CD_MSOKLIST )  MJ_MOUSI --申し送り事項（カンマ区切り）
                                    , NVL(MAX(CASE WHEN T22.CD_MOUSI = '90' THEN 1 ELSE 0 END), 0) AS FG_TUTIKINSI -- 通知禁止フラグ 
                                ,     T25.CD_HANBAITEN
                                ,     T25.CD_RTT
                                FROM    TVWL225T T25
                                INNER JOIN  TVWL022T T22
                                ON      T25.CD_HANBAITEN = T22.CD_HANBAITEN 
                                AND      T25.CD_RTT = T22.CD_RTT 
                                WHERE   T25.CD_HANBAITEN=  :CD_HANBAITEN
                                AND   T25.CD_KAISYA=  :CD_KAISYA
                                AND     T25.CD_TENPO=  :CD_TENPO
                                AND     T25.CD_UKEST IN ('00','10','20','30') 
                                AND     T25.DT_KENTI >= TO_DATE(TO_CHAR(SYSDATE,   :FORMAT), :FORMAT)
                    
                                AND     T22.CD_STATUS = '00'
                                GROUP BY
                                        T25.CD_HANBAITEN
                                        ,T25.CD_RTT
                             ) T22
                                ON      T22.CD_HANBAITEN    = T25.CD_HANBAITEN
                                AND      T22.CD_RTT    = T25.CD_RTT 

                        /**** 留意事項 ******/
                    LEFT JOIN
                    (
                                SELECT 
                                        CASE WHEN COUNT(T12.CD_RYUI) > 0 THEN '1' ELSE '0' END CNT                                                --留意事項有無
                                      , LISTAGG(REPLACE(T12.MJ_RYUUI,',','&#44;'),',') WITHIN GROUP(ORDER BY T12.CD_RYUUI , T12.CD_RYUI) MJ_RYUUI --留意事項（カンマ区切り）
                                ,       T12.CD_HANBAITEN
                                ,       T12.CD_KAISYA
                                ,     T12.CD_TENPO 
                                ,     T12.CD_CSTMR 
                                ,     T12.CD_VCL   
                                FROM TVWL225T T25
                                INNER JOIN TVWL012T T12
                    ON    T25.CD_HANBAITEN   = T12.CD_HANBAITEN
                                AND     T25.CD_KAISYA   = T12.CD_KAISYA
                                AND     T25.CD_TENPO    = T12.CD_TENPO
                                AND     T25.CD_VCL      = T12.CD_VCL
                                AND     T25.CD_CSTMR    = T12.CD_CSTMR
                                WHERE T12.CD_HANBAITEN = :CD_HANBAITEN
                                  AND T12.CD_KAISYA = :CD_KAISYA
                                  AND T12.CD_TENPO = :CD_TENPO
                                  AND T25.CD_UKEST IN ('00','10','20','30') 
                                  AND T25.DT_KENTI >= TO_DATE(TO_CHAR(SYSDATE,   :FORMAT), :FORMAT)
                                GROUP BY
                                      T12.CD_HANBAITEN
                                ,     T12.CD_KAISYA
                                ,     T12.CD_TENPO 
                                ,     T12.CD_CSTMR 
                                ,     T12.CD_VCL   
                    ) T12
                    ON       T25.CD_HANBAITEN   = T12.CD_HANBAITEN
                    AND     T25.CD_KAISYA   = T12.CD_KAISYA
                    AND     T25.CD_TENPO    = T12.CD_TENPO
                    AND     T25.CD_CSTMR    = T12.CD_CSTMR
                    AND     T25.CD_VCL      = T12.CD_VCL
                        --当日の来店通知 
                       WHERE    T25.DT_KENTI >= TO_DATE(TO_CHAR(SYSDATE,   :FORMAT), :FORMAT)
                    )L240V
                         ON L240V.CD_HANBAITEN     = L310T.CD_HANBAITEN
                        AND L240V.CD_RTT     = L310T.CD_RTT
                        AND L240V.CD_KAISYA  = L310T.CD_KAISYA
                        AND L240V.CD_TENPO   = L310T.CD_TENPO
                 INNER JOIN TVWL301T L301T   -- 来店者/同伴者ステータス
                         ON L310T.CD_HANBAITEN  = L301T.CD_HANBAITEN
                        AND L310T.CD_KAISYA  = L301T.CD_KAISYA
                        AND L310T.CD_TENPO   = L301T.CD_TENPO
                        AND L310T.CD_CSTMR   = L301T.CD_CSTMR
                        AND L301T.DD_RAITEN  = :NOW_DATE
                  LEFT JOIN TVWL303M L303M   -- 呈茶マスタ
                         ON L301T.CD_HANBAITEN  = L303M.CD_HANBAITEN
                        AND L301T.CD_KAISYA  = L303M.CD_KAISYA
                        AND L301T.CD_TENPO   = L303M.CD_TENPO
                        AND L301T.CD_DRINK   = L303M.CD_DRINK
                  LEFT JOIN TVWL303M L303M2  -- 呈茶マスタ
                         ON L301T.CD_HANBAITEN  = L303M2.CD_HANBAITEN
                        AND L301T.CD_KAISYA  = L303M2.CD_KAISYA
                        AND L301T.CD_TENPO   = L303M2.CD_TENPO
                        AND L301T.CD_DRINK2  = L303M2.CD_DRINK
                  LEFT JOIN TVWL313T L313T   -- 作業実績
                         ON  L240V.CD_HANBAITEN  = L313T.CD_HANBAITEN
                        AND  L240V.CD_KAISYA  = L313T.CD_KAISYA
                        AND L240V.CD_VCL = L313T.CD_VCL
                        AND L240V.CD_TENPO   = L313T.CD_TENPO
                        AND L240V.CD_RTT     = L313T.CD_RTT
                  LEFT JOIN  (   -- 顔リストView
                           SELECT
                          T27.CD_HANBAITEN
                         ,T27.CD_RTT
                         ,T27.CD_KAOTUTI
                         ,T27.CD_CSTMR
                         ,T27.KN_OKYAKUSE
                         ,T27.KN_OKYAKUME
                         ,T27.KJ_OKYAKUM
                         ,T27.KB_ZOKUGARA
                         ,T25.CD_KAISYA
                         ,T25.CD_TENPO
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.DT_KAOTUTI   ELSE M23.DT_SAKUSEI  END AS DT_KAOTUTI
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.CD_KAOTOROKU ELSE 0               END AS CD_KAOTOROKU
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.MJ_SKAOIMG   ELSE M23.MJ_SKAOIMG  END AS MJ_SKAOIMG
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.MJ_LKAOIMG   ELSE M23.MJ_LKAOIMG  END AS MJ_LKAOIMG
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.MJ_SSKAOIMG  ELSE M23.MJ_SSKAOIMG END AS MJ_SSKAOIMG
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.KB_ZYOUTAI   ELSE '0'             END AS KB_ZYOUTAI
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.KB_SAKUJYO   ELSE '0'             END AS KB_SAKUJYO
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.CD_KCAMERA   ELSE NULL            END AS CD_KCAMERA
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.CD_GROUP     ELSE NULL            END AS CD_GROUP
                         ,T25.DT_KENTI DT_SAKUSEI
                        FROM
                         TVWL225T T25
                        LEFT JOIN
                         TVWL227T T27
                        ON T25.CD_HANBAITEN = T27.CD_HANBAITEN
                        AND T25.CD_RTT = T27.CD_RTT
                        LEFT JOIN
                         TVWL226T T26
                        ON T27.CD_HANBAITEN = T26.CD_HANBAITEN
                        AND T27.CD_KAOTUTI = T26.CD_KAOTUTI
                        LEFT JOIN
                         TVWL233M M23
                         ON T25.CD_HANBAITEN = M23.CD_HANBAITEN
                        AND T25.CD_KAISYA = M23.CD_KAISYA
                        AND T25.CD_TENPO = M23.CD_TENPO
                        AND T27.CD_KAOTUTI = M23.CD_KAOTUTI
                        WHERE T25.CD_HANBAITEN = :CD_HANBAITEN
                         AND T25.CD_KAISYA = :CD_KAISYA
                         AND T25.CD_TENPO = :CD_TENPO
                         AND T25.CD_UKEST IN ('00','10','20','30') 
                        AND T25.DT_KENTI >= TO_DATE(TO_CHAR(SYSDATE,   :FORMAT), :FORMAT)
                    )L241V
                         ON L241V.CD_HANBAITEN     = L310T.CD_HANBAITEN
                        AND L241V.CD_RTT     = L310T.CD_RTT
                        AND L241V.CD_CSTMR   = L310T.CD_CSTMR
                  LEFT JOIN TVWL301M L301M   -- 店内エリアマスタ
                         ON L310T.CD_HANBAITEN  = L301M.CD_HANBAITEN
                        AND L310T.CD_KAISYA  = L301M.CD_KAISYA
                        AND L310T.CD_TENPO   = L301M.CD_TENPO
                        AND L310T.CD_TAREA   = L301M.CD_TAREA
                  LEFT JOIN TVWL302M L302M   -- 店内テーブルマスタ
                         ON L310T.CD_HANBAITEN  = L302M.CD_HANBAITEN      
                        AND L310T.CD_KAISYA  = L302M.CD_KAISYA      
                        AND L310T.CD_TENPO   = L302M.CD_TENPO       
                        AND L310T.CD_TAREA   = L302M.CD_TAREA       
                        AND L310T.CD_TABLENO = L302M.CD_TABLENO   
                  LEFT JOIN TVWL307T L307T   -- 作業報告実績
                         ON L240V.CD_HANBAITEN  = L307T.CD_HANBAITEN
                        AND L240V.CD_KAISYA  = L307T.CD_KAISYA
                        AND L240V.CD_TENPO   = L307T.CD_TENPO
                        AND L240V.CD_RTT     = L307T.CD_RTT
                  LEFT JOIN ( 
                         SELECT
                             -- 洗車計画情報
                               L315T.CD_HANBAITEN
                             , L315T.CD_KAISYA
                             , L315T.CD_TENPO
                             , L315T.DD_WASHPLAN
                             , L315T.NO_WASH
                             , L315T.DT_DISABLED  
                          FROM TVWL315T L315T          -- 洗車リスト
                         LEFT JOIN TVWL313T L313T      -- 作業実績
                            ON L315T.CD_HANBAITEN        = L313T.CD_HANBAITEN
                            AND L315T.CD_KAISYA         = L313T.CD_KAISYA
                            AND L315T.CD_TENPO         = L313T.CD_TENPO
                            AND L315T.DD_WASHPLAN      = L313T.DD_WASHPLAN
                            AND L315T.NO_WASH          = L313T.NO_WASH
                         LEFT JOIN TVWL101T L101T      -- 来店予定リスト
                            ON L101T.CD_HANBAITEN         = L315T.CD_HANBAITEN
                            AND L101T.CD_YOYAKU         = L315T.CD_YOYAKU
                            AND L101T.KB_DELETE   = '0'
                         LEFT JOIN TVWL026M L026M
                            ON  L101T.CD_HANBAITEN        = L026M.CD_HANBAITEN
                            AND L101T.CD_KAISYA        = L026M.CD_KAISYA
                            AND L101T.CD_TENPO         = L026M.CD_TENPO
                            AND L101T.CD_JISEKIST      = L026M.CD_JISEKIST
                            
                         WHERE  L315T.CD_HANBAITEN = :CD_HANBAITEN
                           AND  L315T.DD_WASHPLAN = TO_CHAR(SYSTIMESTAMP, 'YYYYMMDD')
                           AND  L315T.KB_DELETE   = '0'
                           -- SMBのサブエリア以外か無料洗車
                           AND ((L315T.KB_LINK = '01' AND (L026M.FL_VEWASH = '0' OR L026M.FL_VEWASH IS NULL)) OR L315T.KB_LINK = '02')
                        )L315V
                        ON L315V.CD_HANBAITEN   = L313T.CD_HANBAITEN
                        AND L315V.CD_KAISYA   = L313T.CD_KAISYA
                        AND L315V.CD_TENPO    = L313T.CD_TENPO
                        AND L315V.DD_WASHPLAN = L313T.DD_WASHPLAN
                        AND L315V.NO_WASH     = L313T.NO_WASH
                  LEFT JOIN ( SELECT L241V.CD_HANBAITEN, L241V.CD_RTT
                                   , SUM( CASE WHEN L301T.KB_THUYO = '0' THEN 1 --呈茶必要者の総数
                                               ELSE 0 END) AS HISSU_SUM 
                                FROM (
                        SELECT
                          T27.CD_HANBAITEN
                         ,T27.CD_RTT
                         ,T27.CD_KAOTUTI
                         ,T27.CD_CSTMR
                         ,T27.KN_OKYAKUSE
                         ,T27.KN_OKYAKUME
                         ,T27.KJ_OKYAKUM
                         ,T27.KB_ZOKUGARA
                         ,T25.CD_KAISYA
                         ,T25.CD_TENPO
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.DT_KAOTUTI   ELSE M23.DT_SAKUSEI  END AS DT_KAOTUTI
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.CD_KAOTOROKU ELSE 0               END AS CD_KAOTOROKU
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.MJ_SKAOIMG   ELSE M23.MJ_SKAOIMG  END AS MJ_SKAOIMG
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.MJ_LKAOIMG   ELSE M23.MJ_LKAOIMG  END AS MJ_LKAOIMG
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.MJ_SSKAOIMG  ELSE M23.MJ_SSKAOIMG END AS MJ_SSKAOIMG
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.KB_ZYOUTAI   ELSE '0'             END AS KB_ZYOUTAI
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.KB_SAKUJYO   ELSE '0'             END AS KB_SAKUJYO
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.CD_KCAMERA   ELSE NULL            END AS CD_KCAMERA
                         ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.CD_GROUP     ELSE NULL            END AS CD_GROUP
                         ,T25.DT_KENTI DT_SAKUSEI
                        FROM
                             TVWL225T T25
                        LEFT JOIN
                         TVWL227T T27
                        ON T25.CD_HANBAITEN = T27.CD_HANBAITEN
                        AND T25.CD_RTT = T27.CD_RTT
                        LEFT JOIN
                         TVWL226T T26
                        ON T27.CD_HANBAITEN = T26.CD_HANBAITEN
                        AND T27.CD_KAOTUTI = T26.CD_KAOTUTI
                        LEFT JOIN
                         TVWL233M M23
                         ON T25.CD_HANBAITEN = M23.CD_HANBAITEN
                        AND T25.CD_KAISYA = M23.CD_KAISYA
                        AND T25.CD_TENPO = M23.CD_TENPO
                        AND T27.CD_KAOTUTI = M23.CD_KAOTUTI
                        WHERE T25.CD_HANBAITEN = :CD_HANBAITEN
                        AND T25.CD_KAISYA = :CD_KAISYA
                        AND T25.CD_TENPO = :CD_TENPO
                        AND T25.CD_UKEST IN ('00','10','20','30') 
                        AND T25.DT_KENTI >= TO_DATE(TO_CHAR(SYSDATE,   :FORMAT), :FORMAT)
                    )L241V
                                LEFT JOIN TVWL301T L301T
                                 ON L241V.CD_HANBAITEN                     = L301T.CD_HANBAITEN
                                 AND L241V.CD_KAISYA                     = L301T.CD_KAISYA
                                 AND L241V.CD_TENPO                     = L301T.CD_TENPO
                                  AND L241V.CD_CSTMR                     = L301T.CD_CSTMR
                                 AND TO_CHAR(L241V.DT_SAKUSEI, :FORMAT) = DD_RAITEN
                                 AND TO_CHAR(SYSTIMESTAMP,     :FORMAT) = DD_RAITEN
                               GROUP BY L241V.CD_HANBAITEN, L241V.CD_RTT ) COMPANION
                         ON L240V.CD_HANBAITEN     = COMPANION.CD_HANBAITEN
                         AND L240V.CD_RTT     = COMPANION.CD_RTT
                  LEFT JOIN TVWL101T L101T   -- 来店予定リスト
                         ON L310T.CD_HANBAITEN  = L101T.CD_HANBAITEN
                        AND L310T.CD_KAISYA  = L101T.CD_KAISYA
                        AND L310T.CD_TENPO   = L101T.CD_TENPO
                        AND L240V.CD_YOYAKU  = L101T.CD_YOYAKU
                        AND L101T.KB_DELETE  = :NOT_DELETE

                      WHERE L310T.CD_HANBAITEN  = :CD_HANBAITEN
                        AND L310T.CD_KAISYA  = :CD_KAISYA
                        AND L310T.CD_TENPO   = :CD_TENPO
                        AND L310T.NO_RCHIP   = :PARENT
                        AND L310T.KB_DELETE  = :NOT_DELETE
                        AND L310T.DD_TAITEN  IS NULL
                        AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   :FORMAT), :FORMAT)
                    ";

                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":PARENT", L3Constant.DB.KB_RCHIP.PARENT);
                cmd.Add(":NOT_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":FORMAT", L3Constant.Format.DD_RAITEN_SQL);
                cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                List<MC9L30340DTO> teicyaWarningList = new List<MC9L30340DTO>();
                CommonUtil.SetDTOListValueFromDataTable(teicyaWarningList, dt);

                return teicyaWarningList;
            }
        }

        /// <summary>
        /// 再呈茶遅延通知フラグ更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public int UpdateNoticedTeicyaFlg(MC9L30340DTO updateData, DateTime now)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 
                        UPDATE TVWL310T
                           SET FL_TSIJI  = :COMP_NOTICE,
                               DT_KOSIN  = :DT_KOSIN, 
                               CD_KSNSYA = :CD_KSNSYA,
                               CD_KSNKINO= :CD_KSNKINO
                         WHERE CD_HANBAITEN = :CD_HANBAITEN 
                           AND CD_KAISYA = :CD_KAISYA 
                           AND CD_TENPO  = :CD_TENPO  
                           AND CD_RTT    = :CD_RTT    
                           AND NO_RCHIP  = :NO_RCHIP  
                    ";

                // パラメータ設定
                cmd.Add(":COMP_NOTICE", L3Constant.DB.FLG_HOKOKU_NOTICE.COMP_NOTICE);
                cmd.Add(":DT_KOSIN", now);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", updateData.CdKaisya);
                cmd.Add(":CD_TENPO", updateData.CdTenpo);
                cmd.Add(":CD_RTT", updateData.CdRtt);
                cmd.Add(":NO_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);

                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 初回呈茶通知フラグ更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public int UpdateNoticedFirstTeicyaFlg(MC9L30340DTO updateData, DateTime now)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 
                        UPDATE TVWL310T
                           SET FL_TSIJI   = :COMP_NOTICE,
                               KB_TSIJI   = :KB_TSIJI,
                               DT_KOSIN   = :DT_KOSIN, 
                               CD_KSNSYA  = :CD_KSNSYA,
                               CD_KSNKINO = :CD_KSNKINO
                         WHERE CD_HANBAITEN  = :CD_HANBAITEN 
                           AND CD_KAISYA  = :CD_KAISYA 
                           AND CD_TENPO   = :CD_TENPO  
                           AND CD_RTT     = :CD_RTT    
                           AND NO_RCHIP   = :NO_RCHIP  
                    ";

                // パラメータ設定
                cmd.Add(":COMP_NOTICE", L3Constant.DB.FLG_HOKOKU_NOTICE.COMP_NOTICE);
                cmd.Add(":KB_TSIJI", L3Constant.DB.KB_TSIJI.DOING);
                cmd.Add(":DT_KOSIN", now);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", updateData.CdKaisya);
                cmd.Add(":CD_TENPO", updateData.CdTenpo);
                cmd.Add(":CD_RTT", updateData.CdRtt);
                cmd.Add(":NO_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);

                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 作業完了応対登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="noChip">お客様チップNO</param>
        /// <param name="cdOtai">応対区分</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns></returns>
        public bool ExistsWorkHoukokuOtai(string kaisyaCd, string tenpoCd, string notifyVisitCd)
        {
            bool ret = false;
            DataTable dt = new DataTable();

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 
                     SELECT COUNT(1) COUNT            
                       FROM TVWL307T                  
                      WHERE CD_HANBAITEN  = :CD_HANBAITEN  
                        AND CD_KAISYA  = :CD_KAISYA   
                        AND CD_TENPO   = :CD_TENPO    
                        AND CD_RTT     = :CD_RTT      
                    ";

                // パラメータ構築
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", notifyVisitCd);

                // 実行
                this.Fill(dt, cmd);

                if (0 < (decimal)dt.Rows[0][0])
                {
                    ret = true;
                }
            }
            return ret;
        }

        /// <summary>
        /// 作業応対登録
        /// </summary>
        /// <param name="insertData">送信データ</param>
        /// <param name="kbnInsert">挿入区分 1:作業完了通知 2:作業遅延通知 3:作業完了前通知</param>
        /// <returns></returns>
        public int InsertWorkHoukoku(MC9L30340DTO insertData, string kbnInsert)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" INSERT INTO TVWL307T     ");
                sql.AppendLine(" (                        ");
                sql.AppendLine("    CD_HANBAITEN,         ");
                sql.AppendLine(" 	CD_KAISYA,            ");
                sql.AppendLine(" 	CD_TENPO,             ");
                sql.AppendLine(" 	CD_RTT,               ");
                sql.AppendLine(" 	KB_YOTEI,             ");
                sql.AppendLine(" 	KB_KANRYO,            ");
                sql.AppendLine(" 	FL_WDELAYPH,          ");
                sql.AppendLine(" 	FL_WCOMPPH,           ");
                sql.AppendLine(" 	FL_WCOMPBFRPH,        ");
                sql.AppendLine(" 	CD_WDELAYSC,          ");
                sql.AppendLine(" 	CD_WCOMPSC,           ");
                sql.AppendLine(" 	CD_WCOMPBFRSC,        ");
                sql.AppendLine(" 	DT_SAKUSEI,           ");
                sql.AppendLine(" 	DT_KOSIN,             ");
                sql.AppendLine(" 	CD_SKSISYA,           ");
                sql.AppendLine(" 	CD_KSNSYA,            ");
                sql.AppendLine(" 	CD_SKSIKINO,          ");
                sql.AppendLine(" 	CD_KSNKINO            ");
                sql.AppendLine(" )                        ");
                sql.AppendLine(" VALUES                   ");
                sql.AppendLine(" (                        ");
                sql.AppendLine("    :CD_HANBAITEN,        ");
                sql.AppendLine(" 	:CD_KAISYA,           ");
                sql.AppendLine(" 	:CD_TENPO,            ");
                sql.AppendLine(" 	:CD_RTT,              ");
                sql.AppendLine(" 	'0',                  ");
                sql.AppendLine(" 	'0',                  ");
                sql.AppendLine(" 	:FL_WDELAYPH,         ");
                sql.AppendLine(" 	:FL_WCOMPPH,          ");
                sql.AppendLine(" 	:FL_WCOMPBFRPH,       ");
                sql.AppendLine(" 	NULL,                 ");
                sql.AppendLine(" 	NULL,                 ");
                sql.AppendLine(" 	NULL,                 ");
                sql.AppendLine(" 	SYSDATE,              ");
                sql.AppendLine(" 	SYSDATE,              ");
                sql.AppendLine(" 	:CD_KSNKINO,          ");
                sql.AppendLine(" 	:CD_KSNSYA,           ");
                sql.AppendLine(" 	:CD_KSNKINO,          ");
                sql.AppendLine(" 	:CD_KSNSYA            ");
                sql.AppendLine(" )                        ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", insertData.CdKaisya);
                command.Add(":CD_TENPO", insertData.CdTenpo);
                command.Add(":CD_RTT", insertData.CdRtt);

                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                if (kbnInsert == L3Constant.API_CONST.KB_NOTICE_FLG.WORK_DELAY)
                {
                    command.Add(":FL_WDELAYPH", L3Constant.DB.FLG_HOKOKU_NOTICE.COMP_NOTICE);
                }
                else
                {
                    command.Add(":FL_WDELAYPH", L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE);
                }

                if (kbnInsert == L3Constant.API_CONST.KB_NOTICE_FLG.WORK_COMP)
                {
                    command.Add(":FL_WCOMPPH", L3Constant.DB.FLG_HOKOKU_NOTICE.COMP_NOTICE);
                }
                else
                {
                    command.Add(":FL_WCOMPPH", L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE);
                }

                if (kbnInsert == L3Constant.API_CONST.KB_NOTICE_FLG.WORK_COMPBFR)
                {
                    command.Add(":FL_WCOMPBFRPH", L3Constant.DB.FLG_HOKOKU_NOTICE.COMP_NOTICE);
                }
                else
                {
                    command.Add(":FL_WCOMPBFRPH", L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE);
                }

                ret = this.ExecuteNonQuery(command);

            }
            return ret;
        }

        /// <summary>
        /// 作業状況通知フラグ更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public int UpdateNoticedWorkFlg(MC9L30340DTO updateData, DateTime now, string kbnUpdate)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                if (kbnUpdate == L3Constant.API_CONST.KB_NOTICE_FLG.WORK_COMP) 
                {
                    cmd.CommandText =
                        @"-- 
                        UPDATE TVWL307T
                           SET FL_WCOMPPH  = :COMP_NOTICE, 
                               DT_KOSIN    = :DT_KOSIN, 
                               CD_KSNSYA   = :CD_KSNSYA,
                               CD_KSNKINO  = :CD_KSNKINO
                         WHERE CD_HANBAITEN   = :CD_HANBAITEN
                           AND CD_KAISYA   = :CD_KAISYA 
                           AND CD_TENPO    = :CD_TENPO  
                           AND CD_RTT      = :CD_RTT    
                        ";
                }
                else if (kbnUpdate == L3Constant.API_CONST.KB_NOTICE_FLG.WORK_DELAY)
                {
                    cmd.CommandText =
                        @"-- 
                        UPDATE TVWL307T
                           SET FL_WDELAYPH = :COMP_NOTICE, 
                               DT_KOSIN    = :DT_KOSIN, 
                               CD_KSNSYA   = :CD_KSNSYA,
                               CD_KSNKINO  = :CD_KSNKINO
                         WHERE CD_HANBAITEN   = :CD_HANBAITEN
                           AND CD_KAISYA   = :CD_KAISYA 
                           AND CD_TENPO    = :CD_TENPO  
                           AND CD_RTT      = :CD_RTT    
                        ";
                }
                else if (kbnUpdate == L3Constant.API_CONST.KB_NOTICE_FLG.WORK_COMPBFR)
                {
                    cmd.CommandText =
                        @"-- 
                        UPDATE TVWL307T
                           SET FL_WCOMPBFRPH = :COMP_NOTICE,
                               DT_KOSIN    = :DT_KOSIN,
                               CD_KSNSYA   = :CD_KSNSYA,
                               CD_KSNKINO  = :CD_KSNKINO
                         WHERE CD_HANBAITEN   = :CD_HANBAITEN
                           AND CD_KAISYA   = :CD_KAISYA 
                           AND CD_TENPO    = :CD_TENPO
                           AND CD_RTT      = :CD_RTT
                        ";
                }

                // パラメータ設定
                cmd.Add(":COMP_NOTICE", L3Constant.DB.FLG_HOKOKU_NOTICE.COMP_NOTICE);
                cmd.Add(":DT_KOSIN", now);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", updateData.CdKaisya);
                cmd.Add(":CD_TENPO", updateData.CdTenpo);
                cmd.Add(":CD_RTT", updateData.CdRtt);

                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }
        #endregion
    }
}
