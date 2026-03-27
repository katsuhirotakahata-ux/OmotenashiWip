using System;
using System.Data;
using System.Data.Common;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30334;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository;

namespace Lexus.Omotenashi.L3DbAccess.Repository
{
    /// <summary>
    /// お客様行先管理画面(退店客リストタブ)
    /// </summary>
    public class SC9L30334Repository : L3BaseRepository, ISC9L30334Repository
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30334Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        private enum sMode
        {
            cstmrName = 0,
            noSeiri = 1,
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 退店客リスト情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sortTarget">並び替え対象(visitingtime: 来店時間, name: お名前, responsible: 担当SC, model: 車種, registrationNumber: 登録NO, visitPurpose: 来店目的, leavingtime: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="dateFrom">開始日</param>
        /// <param name="dateTo">終了日</param>
        /// <param name="page">ページャー設定</param>
        /// <returns></returns>
        public List<SC9L30334_Visitor_DTO> GetAllClosedCustomer(string kaisyaCd, string tenpoCd, string sortTarget, string order, DateTime dateFrom, DateTime dateTo, int page)
        {
            return ExcuteClosedCustomer(kaisyaCd, tenpoCd, sortTarget, order, null, null, null, null, null, dateFrom, dateTo, page);
        }

        /// <summary>
        /// 検索退店客リスト情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sortTarget">並び替え対象(visitingtime: 来店時間, name: お名前, responsible: 担当SC, model: 車種, registrationNumber: 登録NO, visitPurpose: 来店目的, leavingtime: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="target">検索対象項目(名前、車番)</param>
        /// <param name="word">検索条件</param>
        /// <param name="isKanji">漢字フラグ</param>
        /// <param name="dateFrom">開始日</param>
        /// <param name="dateTo">終了日</param>
        /// <param name="page">ページャー設定</param>
        /// <returns></returns>
        public List<SC9L30334_Visitor_DTO> GetSearchClosedCustomer(string kaisyaCd, string tenpoCd, string sortTarget, string order, int searchTarget, string word, bool? isKanji, DateTime dateFrom, DateTime dateTo, int page)
        {
            return ExcuteClosedCustomer(kaisyaCd, tenpoCd, sortTarget, order, searchTarget, word, null, null, isKanji, dateFrom, dateTo, page);
        }

        /// <summary>
        /// 検索退店客リスト情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sortTarget">並び替え対象(visitingtime: 来店時間, name: お名前, responsible: 担当SC, model: 車種, registrationNumber: 登録NO, visitPurpose: 来店目的, leavingtime: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="target">検索対象項目(名前、車番)</param>
        /// <param name="word">検索条件</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップ番号</param>
        /// <param name="isKanji">漢字フラグ</param>
        /// <param name="dateFrom">開始日</param>
        /// <param name="dateTo">終了日</param>
        /// <param name="page">ページャー設定</param>
        /// <returns></returns>
        public List<SC9L30334_Visitor_DTO> GetSearchClosedCustomer(string kaisyaCd, string tenpoCd, string sortTarget, string order, int searchTarget, string word, decimal rttId, decimal chipNo, bool? isKanji, DateTime dateFrom, DateTime dateTo, int page)
        {
            return ExcuteClosedCustomer(kaisyaCd, tenpoCd, sortTarget, order, searchTarget, word, rttId, chipNo, isKanji, dateFrom, dateTo, page);
        }

        /// <summary>
        /// 検索退店客リスト情報の取得実行
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sortTarget">並び替え対象(visitingtime: 来店時間, name: お名前, responsible: 担当SC, model: 車種, registrationNumber: 登録NO, visitPurpose: 来店目的, leavingtime: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="target">検索対象項目(名前、車番)</param>
        /// <param name="word">検索条件</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップ番号</param>
        /// <param name="isKanji">漢字フラグ</param>
        /// <param name="dateFrom">開始日</param>
        /// <param name="dateTo">終了日</param>
        /// <param name="page">ページャー設定</param>
        /// <returns></returns>
        private List<SC9L30334_Visitor_DTO> ExcuteClosedCustomer(string kaisyaCd, string tenpoCd, string sortTarget, string order, int? searchTarget, string word, decimal? rttId, decimal? chipNo, bool? isKanji, DateTime dateFrom, DateTime dateTo, int page)
        {
            //ページャー設定
            var limit = 100;
            var offset = (page - 1) * limit;
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                //並び順設定
                string orderStr = "";
                switch (sortTarget)
                {
                    case "visit":
                        orderStr = "ORDER BY L225T.DT_KENTI " + order + ", L310T.DD_TAITEN " + order + ", L310T.CD_RTT " + order;
                        break;
                    case "leave":
                        orderStr = "ORDER BY L310T.DD_TAITEN " + order + ", L225T.DT_UKETSIKE " + order + ", L310T.CD_RTT " + order;
                        break;
                    case "name":
                        orderStr = "ORDER BY L225T.KJ_OKYAKUM " + order + ", L310T.CD_RTT " + order;
                        break;
                    case "responsible":
                        orderStr = "ORDER BY MJ_WTANTO " + order + ", L310T.CD_RTT " + order;
                        break;
                    case "model":
                        orderStr = "ORDER BY L225T.MJ_SYASYU " + order + ", L310T.CD_RTT " + order;
                        break;
                    case "registrationNumber":
                        orderStr = "ORDER BY L225T.KJ_RIKUSIM " + order + ", L225T.KB_NOSYASYU " + order + ", L225T.CD_NOGYOTAI " + order + ", L225T.NO_NOSEIRI " + order + ", L310T.CD_RTT " + order;
                        break;
                    case "visitPurpose":
                        orderStr = "ORDER BY MJ_UMOKUTEKI " + order + ", L310T.CD_RTT " + order;
                        break;
                    default:
                        break;
                }

                //検索設定
                string condition = "";
                if (!string.IsNullOrEmpty(word) && isKanji != null)
                {
                    switch (searchTarget)
                    {
                        case (int)sMode.cstmrName:
                            //名前検索の場合
                            if (isKanji == true)
                            {
                                //漢字の場合
                                condition += "   AND L225T.KJ_OKYAKUM   LIKE :WORD   ";
                            }
                            else
                            {
                                condition += "   AND (L225T.KN_OKYAKUSE   LIKE :WORD ";
                                condition += "   OR L225T.KN_OKYAKUME   LIKE :WORD ) ";
                            }
                            break;
                        case (int)sMode.noSeiri:
                            //車番検索の場合
                            condition += "   AND L225T.NO_NOSEIRI    LIKE :WORD                         ";
                            break;
                        default:
                            break;
                    }
                }

                if (rttId != null)
                {
                    //来店通知IDが指定されている場合
                    condition += " AND L225T.CD_RTT = :CD_RTT ";
                }
                if (chipNo != null)
                {
                    //チップ番号が指定されている場合
                    condition += " AND L310T.NO_RCHIP = :NO_RCHIP ";
                }


                cmd.CommandText =
                  @"-- 退店客リスト画面(SC9L30334)
                  SELECT
                    L310T.CD_RTT,                       -- 来店通知ID
                    L310T.NO_RCHIP,                     -- チップNO
                    L310T.CD_CSTMR,                     -- 顧客ID
                    L225T.DT_KENTI,                     -- 来店時間（検知日時）
                    CASE 
                        WHEN L225T.FG_NEW = '1' 
                            THEN CASE 
                            WHEN L225T.CD_YOYAKU = 0 
                                THEN '新規お客様' 
                            ELSE '予約お客様' 
                            END 
                        ELSE L225T.KJ_OKYAKUM
                        END KJ_OKYAKUM,                   -- お名前（お客様名漢字)
                    REPLACE ( 
                        CASE L010T.KB_KYAKUZOKUSEI 
                            WHEN '14' THEN '他社ｵｰﾅｰ' 
                            WHEN '17' THEN '' 
                            ELSE CASE 
                                WHEN L010T.CD_STAFFTEN = L225T.CD_TENPO 
                                    THEN ( 
                                    SELECT
                                        CASE M003.MJ_SETVALUE 
                                            WHEN '1' THEN REGEXP_REPLACE(M222.KJ_SYAINMEI, '[ 　].*$', '') || NVL(M231.MJ_YAKUSYOKU, '') 
                                            WHEN '0' THEN REGEXP_REPLACE(M222.KJ_SYAINMEI, '　', '') 
                                            ELSE REGEXP_REPLACE(M222.KJ_SYAINMEI, '[ 　].*$', '') || NVL(M231.MJ_YAKUSYOKU, '') 
                                            END SYAINSEIYAKU 
                                    FROM
                                        TVWL222M M222 
                                        LEFT JOIN TVWL223M M223 
                                            ON  M222.CD_HANBAITEN = M223.CD_HANBAITEN 
                                            AND M222.CD_KAISYA = M223.CD_KAISYA 
                                            AND M222.CD_SYAIN = M223.CD_SYAIN 
                                        LEFT JOIN TVWL003M M003 
                                            ON  M223.CD_HANBAITEN = M003.CD_HANBAITEN 
                                            AND M223.CD_KAISYA = M003.CD_KAISYA 
                                            AND M223.CD_TENPO = M003.CD_TENPO 
                                        LEFT JOIN TVWL231M M231 
                                            ON  M223.CD_HANBAITEN = M231.CD_HANBAITEN 
                                            AND M223.CD_KAISYA = M231.CD_KAISYA 
                                            AND M223.CD_TENPO = M231.CD_TENPO 
                                            AND M223.CD_YAKUSYOKU = M231.CD_YAKUSYOKU 
                                    WHERE
                                            M222.CD_HANBAITEN = :CD_HANBAITEN
                                        AND M003.CD_SETTING = '0049' 
                                        AND M222.CD_KAISYA = :CD_KAISYA
                                        AND M222.CD_TENPO = :CD_TENPO
                                        AND M222.CD_SYAIN = L010T.CD_STAFF
                                    UNION ALL 
                                    SELECT
                                        CASE M003.MJ_SETVALUE 
                                            WHEN '1' THEN REGEXP_REPLACE(AJ214.KJ_SYAINMEI, '[ 　].*$', '') || NVL(M231.MJ_YAKUSYOKU, '') 
                                            WHEN '0' THEN REGEXP_REPLACE(AJ214.KJ_SYAINMEI, '　', '') 
                                            ELSE REGEXP_REPLACE(AJ214.KJ_SYAINMEI, '[ 　].*$', '') || NVL(M231.MJ_YAKUSYOKU, '') 
                                            END SYAINSEIYAKU 
                                    FROM
                                        TBV0214M AJ214 
                                        LEFT JOIN TVWL223M M223 
                                            ON  AJ214.CD_HANBAITEN = M223.CD_HANBAITEN 
                                            AND AJ214.CD_KAISYA = M223.CD_KAISYA 
                                            AND AJ214.CD_SYAIN = M223.CD_SYAIN 
                                        LEFT JOIN TVWL231M M231 
                                            ON  M223.CD_HANBAITEN = M231.CD_HANBAITEN 
                                            AND M223.CD_KAISYA = M231.CD_KAISYA 
                                            AND M223.CD_TENPO = M231.CD_TENPO 
                                            AND M223.CD_YAKUSYOKU = M231.CD_YAKUSYOKU 
                                        LEFT JOIN TVWL003M M003 
                                            ON  M231.CD_HANBAITEN = M003.CD_HANBAITEN 
                                            AND M231.CD_KAISYA = M003.CD_KAISYA 
                                            AND M231.CD_TENPO = M003.CD_TENPO 
                                    WHERE
                                            AJ214.CD_HANBAITEN = :CD_HANBAITEN
                                        AND M003.CD_SETTING = '0049'
                                        AND AJ214.CD_KAISYA = :CD_KAISYA
                                        AND AJ214.CD_SYOZOTEN = :CD_TENPO
                                        AND AJ214.CD_SYAIN = L010T.CD_STAFF
                                ) 
                                ELSE NVL(M0201.KJ_TENTANMS, '') 
                                END 
                            END
                        , '　'
                        , ''
                    ) AS MJ_WTANTO,                     -- 担当SC名
                    L225T.MJ_SYASYU MJ_SYASYU,          -- 車種
                    L225T.MJ_COLOR,                     -- カラー名称
                    L225T.KJ_RIKUSIM,                   -- 登録NO（陸支名称）
                    L225T.KB_NOSYASYU,                  -- 登録NO（車種区分）
                    L225T.CD_NOGYOTAI,                  -- 登録NO（業態コード）
                    L225T.NO_NOSEIRI,                   -- 登録NO（整理番号）
                    NVL( 
                        NVL(T101P.MJ_MOKUP, L101T.MJ_MOKUP)
                        , L225T.MJ_UMOKUTEKI
                    ) MJ_UMOKUTEKI,                     -- 受付時来店目的名称
                        NVL( 
                    NVL(T101P.CD_MOKUTEKI, L101T.CD_MOKUTEKI)
                        , L225T.CD_UMOKUTEKI
                    ) CD_UMOKUTEKI,                     -- 来店目的コード            
                    L310T.DD_TAITEN                     -- 退店時間
                    FROM
                        TVWL310T L310T 
                        INNER JOIN TVWL225T L225T                   -- 来店通知
                            ON  L310T.CD_HANBAITEN = L225T.CD_HANBAITEN 
                            AND L310T.CD_KAISYA = L225T.CD_KAISYA 
                            AND L310T.CD_TENPO = L225T.CD_TENPO 
                            AND L310T.CD_RTT = L225T.CD_RTT 
                        LEFT JOIN                                   --顧客基本
                        TVWL010T L010T 
                            ON  L225T.CD_HANBAITEN = L010T.CD_HANBAITEN 
                            AND L225T.CD_CSTMR = L010T.CD_CSTMR 
                        LEFT JOIN TBV0201M M0201 
                            ON  M0201.CD_HANBAITEN = L010T.CD_HANBAITEN 
                            AND M0201.CD_KAISYA = L010T.CD_KAISYA 
                            AND M0201.CD_TENPO = L010T.CD_STAFFTEN 
                            AND L010T.CD_STAFFTEN IS NOT NULL       --※NULL値の結合があると速度がでないので重要
                        LEFT JOIN                                   --受付後の来店目的
                        ( 
                            SELECT
                                T101.CD_HANBAITEN
                                , T101.CD_RTT                       --最優先目的の決定
                                , MIN(T101.CD_MOKUTEKI) KEEP( 
                                    DENSE_RANK FIRST 
                                    ORDER BY
                                        M.KB_MOKUTEKI
                                        , TO_NUMBER(T101.CD_MOKUTEKI)
                                        , T101.CD_YOYAKU
                                ) CD_MOKUTEKI                       --目的名称の結合
                                , LISTAGG(T101.MJ_MOKUP, '/') WITHIN GROUP ( 
                                    ORDER BY
                                        M.KB_MOKUTEKI
                                        , TO_NUMBER(T101.CD_MOKUTEKI)
                                        , T101.CD_YOYAKU
                                ) MJ_MOKUP 
                            FROM
                                TVWL101T T101 
                                LEFT JOIN TVWL221M M 
                                    ON  T101.CD_HANBAITEN = M.CD_HANBAITEN 
                                    AND T101.CD_KAISYA = M.CD_KAISYA 
                                    AND T101.CD_TENPO = M.CD_TENPO 
                                    AND T101.CD_MOKUTEKI = M.CD_MOKUTEKI 
                            WHERE
                                T101.CD_HANBAITEN = :CD_HANBAITEN
                                AND T101.CD_STATUS <> '01'          --来店済み・退店
                                AND T101.KB_DELETE <> '1'           --削除されていない
                                AND T101.CD_RTT > 0 
                                AND T101.CD_KAISYA = :CD_KAISYA
                                AND T101.CD_TENPO = :CD_TENPO
                            GROUP BY
                                T101.CD_HANBAITEN
                                , T101.CD_RTT
                        ) T101P 
                            ON  L225T.CD_HANBAITEN = T101P.CD_HANBAITEN 
                            AND L225T.CD_RTT = T101P.CD_RTT 
                        LEFT JOIN ( 
                            SELECT
                                L101T.CD_HANBAITEN
                                , L101T.CD_KAISYA
                                , L101T.CD_TENPO
                                , L101T.CD_VCL
                                , L101T.CD_CSTMR
                                , L101T.DT_RAITEN                   --最優先目的の決定
                                , MIN(L101T.CD_MOKUTEKI) KEEP( 
                                    DENSE_RANK FIRST 
                                    ORDER BY
                                        M.KB_MOKUTEKI
                                        , TO_NUMBER(L101T.CD_MOKUTEKI)
                                        , L101T.CD_YOYAKU
                                ) CD_MOKUTEKI                       --目的名称の結合
                                , LISTAGG(L101T.MJ_MOKUP, '/') WITHIN GROUP ( 
                                    ORDER BY
                                        M.KB_MOKUTEKI
                                        , TO_NUMBER(L101T.CD_MOKUTEKI)
                                        , L101T.CD_YOYAKU
                                ) AS MJ_MOKUP 
                            FROM
                                ( 
                                    SELECT
                                        T101.CD_HANBAITEN
                                        , T101.CD_KAISYA
                                        , T101.CD_TENPO
                                        , T101.CD_VCL
                                        , T101.CD_CSTMR
                                        , T101.DT_YOYAKU DT_RAITEN
                                        , T101.MJ_MOKUP
                                        , T101.CD_MOKUTEKI
                                        , T101.CD_YOYAKU 
                                    FROM
                                        TVWL101T T101 
                                        INNER JOIN ( 
                                            SELECT
                                                T101.CD_HANBAITEN
                                                , T101.CD_KAISYA
                                                , T101.CD_TENPO
                                                , T101.CD_VCL
                                                , T101.CD_CSTMR
                                                , T101.DT_YOYAKU DT_RAITEN
                                                , MIN(T101.TM_YOTEI) TM_RAITEN
                                                , MIN(T101.DT_SAKUSEI) DT_SAKUSEI 
                                            FROM
                                                TVWL101T T101 
                                            WHERE
                                                T101.CD_HANBAITEN = :CD_HANBAITEN
                                                AND T101.CD_KAISYA = :CD_KAISYA
                                                AND T101.CD_TENPO = :CD_TENPO
                                                AND T101.DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD') 
                                                AND T101.CD_STATUS = '01' 
                                                AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL) 
                                            GROUP BY
                                                T101.CD_HANBAITEN
                                                , T101.CD_KAISYA
                                                , T101.CD_TENPO
                                                , T101.CD_VCL
                                                , T101.CD_CSTMR
                                                , T101.DT_YOYAKU
                                        ) TGT 
                                            ON  T101.CD_HANBAITEN = TGT.CD_HANBAITEN 
                                            AND T101.CD_KAISYA = TGT.CD_KAISYA 
                                            AND T101.CD_TENPO = TGT.CD_TENPO 
                                            AND T101.CD_VCL = TGT.CD_VCL 
                                            AND T101.CD_CSTMR = TGT.CD_CSTMR 
                                            AND T101.DT_YOYAKU = TGT.DT_RAITEN 
                                            AND T101.TM_YOTEI = TGT.TM_RAITEN 
                                    WHERE
                                        T101.CD_HANBAITEN = :CD_HANBAITEN
                                        AND NOT EXISTS ( 
                                            SELECT
                                                1 
                                            FROM
                                                TVWL106T TW 
                                            WHERE
                                                TW.CD_HANBAITEN = T101.CD_HANBAITEN
                                                AND TW.CD_KAISYA = T101.CD_KAISYA
                                                AND TW.CD_TENPO = T101.CD_TENPO
                                                AND TW.CD_YOYAKU = T101.CD_YOYAKU
                                        ) 
                                        AND NOT EXISTS ( 
                                            SELECT
                                                1 
                                            FROM
                                                TVWL225T T25 
                                            WHERE
                                                T25.CD_HANBAITEN = T101.CD_HANBAITEN 
                                                AND T25.CD_KAISYA = T101.CD_KAISYA 
                                                AND T25.CD_TENPO = T101.CD_TENPO 
                                                AND T25.CD_VCL = T101.CD_VCL 
                                                AND T25.CD_CSTMR = T101.CD_CSTMR 
                                                AND T25.DT_KENTI BETWEEN TRUNC(SYSDATE) AND SYSDATE 
                                                AND TGT.DT_SAKUSEI > T25.DT_SAKUSEI 
                                                AND T25.CD_UKEST IN ('00', '10', '20')
                                        ) 
                                        AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL) 
                                        AND T101.CD_KAISYA = :CD_KAISYA
                                        AND T101.CD_TENPO = :CD_TENPO
                                    UNION ALL 
                                    SELECT
                                        T106.CD_HANBAITEN
                                        , T106.CD_KAISYA
                                        , T106.CD_TENPO
                                        , T106.CD_VCL
                                        , T106.CD_CSTMR
                                        , T106.DT_YOYAKU DT_RAITEN
                                        , T106.MJ_MOKUP
                                        , T106.CD_MOKUTEKI
                                        , T106.CD_YOYAKU 
                                    FROM
                                        TVWL106T T106 
                                    WHERE
                                        T106.CD_HANBAITEN = :CD_HANBAITEN
                                        AND T106.DT_RAITEN = TO_CHAR(SYSDATE, 'YYYYMMDD') 
                                        AND (T106.KB_DELETE = '0' OR T106.KB_DELETE IS NULL)
                                        AND T106.CD_KAISYA = :CD_KAISYA
                                        AND T106.CD_TENPO = :CD_TENPO
                                ) L101T                            
                                LEFT JOIN TVWL221M M 
                                    ON  L101T.CD_HANBAITEN = M.CD_HANBAITEN 
                                    AND L101T.CD_KAISYA = M.CD_KAISYA 
                                    AND L101T.CD_TENPO = M.CD_TENPO 
                                    AND L101T.CD_MOKUTEKI = M.CD_MOKUTEKI 
                            GROUP BY
                                L101T.CD_HANBAITEN
                                , L101T.CD_KAISYA
                                , L101T.CD_TENPO
                                , L101T.CD_VCL
                                , L101T.CD_CSTMR
                                , L101T.DT_RAITEN
                        ) L101T                 
                            ON  L225T.CD_HANBAITEN = L101T.CD_HANBAITEN 
                            AND L225T.CD_KAISYA = L101T.CD_KAISYA 
                            AND L225T.CD_TENPO = L101T.CD_TENPO 
                            AND L225T.CD_VCL = L101T.CD_VCL 
                            AND L225T.CD_CSTMR = L101T.CD_CSTMR 
                            AND L225T.DT_KENTI BETWEEN TO_DATE(L101T.DT_RAITEN, 'YYYYMMDD') AND TO_DATE(L101T.DT_RAITEN || '235959', 'YYYYMMDDHH24MISS')
                  WHERE
                        L310T.CD_HANBAITEN = :CD_HANBAITEN
                    AND L310T.CD_KAISYA = :CD_KAISYA
                    AND L310T.CD_TENPO  = :CD_TENPO
                    AND L310T.KB_DELETE = :KB_DELETE
                    AND L310T.KB_RCHIP  = :KB_PARENT_CHIP
                    AND L310T.DD_TAITEN BETWEEN :START_DATE AND :END_DATE
                  " + condition + @"
                  " + orderStr + @"
                  OFFSET " + offset + @" ROWS FETCH NEXT " + limit + @" ROWS ONLY";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":KB_PARENT_CHIP", L3Constant.DB.KB_RCHIP.PARENT);
                if (!string.IsNullOrEmpty(word) && isKanji != null)
                {
                    //検索条件を持っている場合
                    switch (searchTarget)
                    {
                        case (int)sMode.cstmrName:
                            //名前検索の場合
                            cmd.Add(":WORD", word + "%");
                            break;
                        case (int)sMode.noSeiri:
                            //車番検索の場合
                            cmd.Add(":WORD", word);
                            break;
                        default:
                            cmd.Add(":WORD", word);
                            break;
                    }
                }
                if (rttId != null)
                {
                    //来店通知IDを持っている場合
                    cmd.Add(":CD_RTT", rttId);
                }
                if (chipNo != null)
                {
                    //チップ番号を持っている場合
                    cmd.Add(":NO_RCHIP", chipNo);
                }
                cmd.Add(":START_DATE", dateFrom);
                cmd.Add(":END_DATE", dateTo);

                this.Fill(dt, cmd);

                var list = new List<SC9L30334_Visitor_DTO>();
                CommonUtil.SetDTOListValueFromDataTable<SC9L30334_Visitor_DTO>(list, dt);

                return list;
            }
        }

        /// <summary>
        /// 検索退店客リスト情報の総件数の取得実行(トータルページ数算出用)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sortTarget">並び替え対象(visitingtime: 来店時間, name: お名前, responsible: 担当SC, model: 車種, registrationNumber: 登録NO, visitPurpose: 来店目的, leavingtime: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="target">検索対象項目(名前、車番)</param>
        /// <param name="word">検索条件</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップ番号</param>
        /// <param name="isKanji">漢字フラグ</param>
        /// <param name="dateFrom">開始日</param>
        /// <param name="dateTo">終了日</param>
        /// <returns></returns>
        public int CountClosedCustomer(string kaisyaCd, string tenpoCd, string sortTarget, string order, int? searchTarget, string word, decimal? rttId, decimal? chipNo, bool? isKanji, DateTime dateFrom, DateTime dateTo)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                //検索設定
                string condition = "";
                if (!string.IsNullOrEmpty(word) && isKanji != null)
                {
                    switch (searchTarget)
                    {
                        case (int)sMode.cstmrName:
                            //名前検索の場合
                            if (isKanji == true)
                            {
                                //漢字の場合
                                condition += "   AND L225T.KJ_OKYAKUM   LIKE :WORD   ";
                            }
                            else
                            {
                                condition += "   AND (L225T.KN_OKYAKUSE   LIKE :WORD ";
                                condition += "   OR L225T.KN_OKYAKUME   LIKE :WORD ) ";
                            }
                            break;
                        case (int)sMode.noSeiri:
                            //車番検索の場合
                            condition += "   AND L225T.NO_NOSEIRI    LIKE :WORD                         ";
                            break;
                        default:
                            break;
                    }
                }

                if (rttId != null)
                {
                    //来店通知IDが指定されている場合
                    condition += " AND L225T.CD_RTT = :CD_RTT ";
                }
                if (chipNo != null)
                {
                    //チップ番号が指定されている場合
                    condition += " AND L310T.NO_RCHIP = :NO_RCHIP ";
                }

                cmd.CommandText =
                  @"-- 退店客リスト画面(SC9L30334)
                  SELECT
                      COUNT(*) 
                                    FROM
                        TVWL310T L310T 
                        INNER JOIN TVWL225T L225T                   -- 来店通知
                            ON  L310T.CD_HANBAITEN = L225T.CD_HANBAITEN 
                            AND L310T.CD_KAISYA = L225T.CD_KAISYA 
                            AND L310T.CD_TENPO = L225T.CD_TENPO 
                            AND L310T.CD_RTT = L225T.CD_RTT 
                        LEFT JOIN                                   --顧客基本
                        TVWL010T L010T 
                            ON  L225T.CD_HANBAITEN = L010T.CD_HANBAITEN 
                            AND L225T.CD_CSTMR = L010T.CD_CSTMR 
                        LEFT JOIN TBV0201M M0201 
                            ON  M0201.CD_HANBAITEN = L010T.CD_HANBAITEN 
                            AND M0201.CD_KAISYA = L010T.CD_KAISYA 
                            AND M0201.CD_TENPO = L010T.CD_STAFFTEN 
                            AND L010T.CD_STAFFTEN IS NOT NULL       --※NULL値の結合があると速度がでないので重要
                        LEFT JOIN                                   --受付後の来店目的
                        ( 
                            SELECT
                                T101.CD_HANBAITEN
                                , T101.CD_RTT                       --最優先目的の決定
                                , MIN(T101.CD_MOKUTEKI) KEEP( 
                                    DENSE_RANK FIRST 
                                    ORDER BY
                                        M.KB_MOKUTEKI
                                        , TO_NUMBER(T101.CD_MOKUTEKI)
                                        , T101.CD_YOYAKU
                                ) CD_MOKUTEKI                       --目的名称の結合
                                , LISTAGG(T101.MJ_MOKUP, '/') WITHIN GROUP ( 
                                    ORDER BY
                                        M.KB_MOKUTEKI
                                        , TO_NUMBER(T101.CD_MOKUTEKI)
                                        , T101.CD_YOYAKU
                                ) MJ_MOKUP 
                            FROM
                                TVWL101T T101 
                                LEFT JOIN TVWL221M M 
                                    ON  T101.CD_HANBAITEN = M.CD_HANBAITEN 
                                    AND T101.CD_KAISYA = M.CD_KAISYA 
                                    AND T101.CD_TENPO = M.CD_TENPO 
                                    AND T101.CD_MOKUTEKI = M.CD_MOKUTEKI 
                            WHERE
                                T101.CD_HANBAITEN = :CD_HANBAITEN
                                AND T101.CD_STATUS <> '01'          --来店済み・退店
                                AND T101.KB_DELETE <> '1'           --削除されていない
                                AND T101.CD_RTT > 0 
                                AND T101.CD_KAISYA = :CD_KAISYA
                                AND T101.CD_TENPO = :CD_TENPO
                            GROUP BY
                                T101.CD_HANBAITEN
                                , T101.CD_RTT
                        ) T101P 
                            ON  L225T.CD_HANBAITEN = T101P.CD_HANBAITEN 
                            AND L225T.CD_RTT = T101P.CD_RTT 
                        LEFT JOIN ( 
                            SELECT
                                L101T.CD_HANBAITEN
                                , L101T.CD_KAISYA
                                , L101T.CD_TENPO
                                , L101T.CD_VCL
                                , L101T.CD_CSTMR
                                , L101T.DT_RAITEN                   --最優先目的の決定
                                , MIN(L101T.CD_MOKUTEKI) KEEP( 
                                    DENSE_RANK FIRST 
                                    ORDER BY
                                        M.KB_MOKUTEKI
                                        , TO_NUMBER(L101T.CD_MOKUTEKI)
                                        , L101T.CD_YOYAKU
                                ) CD_MOKUTEKI                       --目的名称の結合
                                , LISTAGG(L101T.MJ_MOKUP, '/') WITHIN GROUP ( 
                                    ORDER BY
                                        M.KB_MOKUTEKI
                                        , TO_NUMBER(L101T.CD_MOKUTEKI)
                                        , L101T.CD_YOYAKU
                                ) AS MJ_MOKUP 
                            FROM
                                ( 
                                    SELECT
                                        T101.CD_HANBAITEN
                                        , T101.CD_KAISYA
                                        , T101.CD_TENPO
                                        , T101.CD_VCL
                                        , T101.CD_CSTMR
                                        , T101.DT_YOYAKU DT_RAITEN
                                        , T101.MJ_MOKUP
                                        , T101.CD_MOKUTEKI
                                        , T101.CD_YOYAKU 
                                    FROM
                                        TVWL101T T101 
                                        INNER JOIN ( 
                                            SELECT
                                                T101.CD_HANBAITEN
                                                , T101.CD_KAISYA
                                                , T101.CD_TENPO
                                                , T101.CD_VCL
                                                , T101.CD_CSTMR
                                                , T101.DT_YOYAKU DT_RAITEN
                                                , MIN(T101.TM_YOTEI) TM_RAITEN
                                                , MIN(T101.DT_SAKUSEI) DT_SAKUSEI 
                                            FROM
                                                TVWL101T T101 
                                            WHERE
                                                T101.CD_HANBAITEN = :CD_HANBAITEN
                                                AND T101.CD_KAISYA = :CD_KAISYA
                                                AND T101.CD_TENPO = :CD_TENPO
                                                AND T101.DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD') 
                                                AND T101.CD_STATUS = '01' 
                                                AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL) 
                                            GROUP BY
                                                T101.CD_HANBAITEN
                                                , T101.CD_KAISYA
                                                , T101.CD_TENPO
                                                , T101.CD_VCL
                                                , T101.CD_CSTMR
                                                , T101.DT_YOYAKU
                                        ) TGT 
                                            ON  T101.CD_HANBAITEN = TGT.CD_HANBAITEN 
                                            AND T101.CD_KAISYA = TGT.CD_KAISYA 
                                            AND T101.CD_TENPO = TGT.CD_TENPO 
                                            AND T101.CD_VCL = TGT.CD_VCL 
                                            AND T101.CD_CSTMR = TGT.CD_CSTMR 
                                            AND T101.DT_YOYAKU = TGT.DT_RAITEN 
                                            AND T101.TM_YOTEI = TGT.TM_RAITEN 
                                    WHERE
                                        T101.CD_HANBAITEN = :CD_HANBAITEN
                                        AND NOT EXISTS ( 
                                            SELECT
                                                1 
                                            FROM
                                                TVWL106T TW 
                                            WHERE
                                                TW.CD_HANBAITEN = T101.CD_HANBAITEN
                                                AND TW.CD_KAISYA = T101.CD_KAISYA
                                                AND TW.CD_TENPO = T101.CD_TENPO
                                                AND TW.CD_YOYAKU = T101.CD_YOYAKU
                                        ) 
                                        AND NOT EXISTS ( 
                                            SELECT
                                                1 
                                            FROM
                                                TVWL225T T25 
                                            WHERE
                                                T25.CD_HANBAITEN = T101.CD_HANBAITEN 
                                                AND T25.CD_KAISYA = T101.CD_KAISYA 
                                                AND T25.CD_TENPO = T101.CD_TENPO 
                                                AND T25.CD_VCL = T101.CD_VCL 
                                                AND T25.CD_CSTMR = T101.CD_CSTMR 
                                                AND T25.DT_KENTI BETWEEN TRUNC(SYSDATE) AND SYSDATE 
                                                AND TGT.DT_SAKUSEI > T25.DT_SAKUSEI 
                                                AND T25.CD_UKEST IN ('00', '10', '20')
                                        ) 
                                        AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL) 
                                        AND T101.CD_KAISYA = :CD_KAISYA
                                        AND T101.CD_TENPO = :CD_TENPO
                                    UNION ALL 
                                    SELECT
                                        T106.CD_HANBAITEN
                                        , T106.CD_KAISYA
                                        , T106.CD_TENPO
                                        , T106.CD_VCL
                                        , T106.CD_CSTMR
                                        , T106.DT_YOYAKU DT_RAITEN
                                        , T106.MJ_MOKUP
                                        , T106.CD_MOKUTEKI
                                        , T106.CD_YOYAKU 
                                    FROM
                                        TVWL106T T106 
                                    WHERE
                                        T106.CD_HANBAITEN = :CD_HANBAITEN
                                        AND T106.DT_RAITEN = TO_CHAR(SYSDATE, 'YYYYMMDD') 
                                        AND (T106.KB_DELETE = '0' OR T106.KB_DELETE IS NULL)
                                        AND T106.CD_KAISYA = :CD_KAISYA
                                        AND T106.CD_TENPO = :CD_TENPO
                                ) L101T                            
                                LEFT JOIN TVWL221M M 
                                    ON  L101T.CD_HANBAITEN = M.CD_HANBAITEN 
                                    AND L101T.CD_KAISYA = M.CD_KAISYA 
                                    AND L101T.CD_TENPO = M.CD_TENPO 
                                    AND L101T.CD_MOKUTEKI = M.CD_MOKUTEKI 
                            GROUP BY
                                L101T.CD_HANBAITEN
                                , L101T.CD_KAISYA
                                , L101T.CD_TENPO
                                , L101T.CD_VCL
                                , L101T.CD_CSTMR
                                , L101T.DT_RAITEN
                        ) L101T                 
                            ON  L225T.CD_HANBAITEN = L101T.CD_HANBAITEN 
                            AND L225T.CD_KAISYA = L101T.CD_KAISYA 
                            AND L225T.CD_TENPO = L101T.CD_TENPO 
                            AND L225T.CD_VCL = L101T.CD_VCL 
                            AND L225T.CD_CSTMR = L101T.CD_CSTMR 
                            AND L225T.DT_KENTI BETWEEN TO_DATE(L101T.DT_RAITEN, 'YYYYMMDD') AND TO_DATE(L101T.DT_RAITEN || '235959', 'YYYYMMDDHH24MISS')
                  WHERE
                        L310T.CD_HANBAITEN = :CD_HANBAITEN
                    AND L310T.CD_KAISYA = :CD_KAISYA
                    AND L310T.CD_TENPO  = :CD_TENPO
                    AND L310T.KB_DELETE = :KB_DELETE
                    AND L310T.KB_RCHIP  = :KB_PARENT_CHIP
                    AND L310T.DD_TAITEN BETWEEN :START_DATE AND :END_DATE
                  " + condition;

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":KB_PARENT_CHIP", L3Constant.DB.KB_RCHIP.PARENT);
                if (!string.IsNullOrEmpty(word) && isKanji != null)
                {
                    //検索条件を持っている場合
                    switch (searchTarget)
                    {
                        case (int)sMode.cstmrName:
                            //名前検索の場合
                            cmd.Add(":WORD", word + "%");
                            break;
                        case (int)sMode.noSeiri:
                            //車番検索の場合
                            cmd.Add(":WORD", word);
                            break;
                        default:
                            cmd.Add(":WORD", word);
                            break;
                    }
                }
                if (rttId != null)
                {
                    //来店通知IDを持っている場合
                    cmd.Add(":CD_RTT", rttId);
                }
                if (chipNo != null)
                {
                    //チップ番号を持っている場合
                    cmd.Add(":NO_RCHIP", chipNo);
                }
                cmd.Add(":START_DATE", dateFrom);
                cmd.Add(":END_DATE", dateTo);

                this.Fill(dt, cmd);

                return (dt.Rows.Count > 0) ? Convert.ToInt32(dt.Rows[0][0]) : 0;
            }
        }

        #endregion
    }
}
