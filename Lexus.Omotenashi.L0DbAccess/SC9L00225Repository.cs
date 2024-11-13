using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// SC9L00225_新規登録・お客様検索のデータアクセスクラス
    /// </summary>
    class SC9L00225Repository : BaseRepository, ISC9L00225Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L00225Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 顧客車両情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoList(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  NVL(T1.CD_KAISYA, T2.CD_KAISYA) AS CD_KAISYA");
            sql.AppendLine("  , :CD_TENPO AS CD_TENPO");
            sql.AppendLine("  , null AS CD_CSTMR");
            sql.AppendLine("  , null AS CD_VCL");
            sql.AppendLine("  , NVL(T1.CD_DCSTMR, T2.CD_DCSTMR) AS CD_DCSTMR");
            sql.AppendLine("  , NVL(T1.CD_NORIKUSI, T2.CD_NORIKUSI) AS CD_NORIKUSI");
            sql.AppendLine("  , NVL(T1.KJ_RIKUSIM, T2.KJ_RIKUSIM) AS KJ_RIKUSIM");
            sql.AppendLine("  , NVL(T1.KB_NOSYASYU, T2.KB_NOSYASYU) AS KB_NOSYASYU");
            sql.AppendLine("  , NVL(T1.CD_NOGYOTAI, T2.CD_NOGYOTAI) AS CD_NOGYOTAI");
            sql.AppendLine("  , NVL(T1.NO_NOSEIRI, T2.NO_NOSEIRI) AS NO_NOSEIRI");
            sql.AppendLine("  , NVL(T1.MJ_SYAMEI, T2.MJ_SYAMEI) AS MJ_SYAMEI");
            sql.AppendLine("  , NVL(T1.MJ_COLOR, T2.MJ_COLOR) AS MJ_COLOR");
            sql.AppendLine("  , NVL(T1.CD_STAFF, T2.CD_STAFF) AS CD_STAFF");
            sql.AppendLine("  , NVL(T1.KJ_TNTSC, T2.KJ_TNTSC) AS KJ_TNTSC");
            sql.AppendLine("  , NVL(T1.CD_STAFFTEN, T2.CD_STAFFTEN) AS CD_STAFFTEN");
            sql.AppendLine("  , NVL(T1.NO_TEL, T2.NO_TEL) AS NO_TEL");
            sql.AppendLine("  , NVL(T1.NO_KEITAI, T2.NO_KEITAI) AS NO_KEITAI");
            sql.AppendLine("  , NVL(T1.KB_SEX, T2.KB_SEX) AS KB_SEX");
            sql.AppendLine("  , NVL2(T1.CD_DCSTMR, T1.KJ_OKYAKUM, T2.KJ_OKYAKUM) AS KJ_OKYAKUM");
            sql.AppendLine("  , NVL2(T1.CD_DCSTMR, T1.KN_OKYAKUSE, T2.KN_OKYAKUSE) AS KN_OKYAKUSE");
            sql.AppendLine("  , NVL2(T1.CD_DCSTMR, T1.KN_OKYAKUME, T2.KN_OKYAKUME) AS KN_OKYAKUME");
            sql.AppendLine("  , NVL(T1.CD_HANTENPO, T2.CD_HANTENPO) AS CD_HANTENPO");
            sql.AppendLine("  , NVL(T1.KJ_TENPOMEI, T2.KJ_TENPOMEI) AS KJ_TENPOMEI");
            sql.AppendLine("FROM");
            sql.AppendLine("  (");

            sql.AppendLine("     SELECT ");
            sql.AppendLine("       T05.CD_KAISYA ");
            sql.AppendLine("       , T05.CD_OKYAKU AS CD_DCSTMR ");
            sql.AppendLine("       , T05.CD_NORIKUSI ");
            sql.AppendLine("       , P044.KJ_RIKUSIM ");
            sql.AppendLine("       , T05.KB_NOSYASYU ");
            sql.AppendLine("       , T05.CD_NOGYOTAI ");
            sql.AppendLine("       , T05.NO_NOSEIRI ");
            sql.AppendLine("       , T05.MJ_SYAMEI ");
            sql.AppendLine("       , T05.CD_COLOR AS MJ_COLOR ");
            sql.AppendLine("       , P008.CD_STAFF ");
            sql.AppendLine("       , M2141.KJ_SYAINMEI AS KJ_TNTSC ");
            sql.AppendLine("       , P008.CD_STAFFTEN ");
            sql.AppendLine("       , T04.NO_TEL ");
            sql.AppendLine("       , T08.NO_KEITAI ");
            sql.AppendLine("       , T08.KB_SEIBETU AS KB_SEX ");
            sql.AppendLine("       , LTRIM(RTRIM(T04.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(T04.KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM  ");
            sql.AppendLine("       , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE ");
            sql.AppendLine("       , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME ");
            sql.AppendLine("       , M018.CD_HANTENPO AS CD_HANTENPO ");
            sql.AppendLine("       , M201.KJ_TENPOMEI ");
            sql.AppendLine("     FROM ");
            sql.AppendLine("       TBAZ000M@ai21j T04 /* 顧客基本ＤＢ */ ");
            sql.AppendLine("       LEFT JOIN TBAZ017M@ai21j T05 /*車両基本ＤＢ*/ ");
            sql.AppendLine("         ON T04.CD_KAISYA = T05.CD_KAISYA ");
            sql.AppendLine("         AND T04.CD_OKYAKU = T05.CD_OKYAKU ");
            sql.AppendLine("       INNER JOIN TBV0213M@ai21j P044 /*陸支コードDB*/ ");
            sql.AppendLine("         ON P044.CD_RIKUSI = T05.CD_NORIKUSI ");
            sql.AppendLine("         AND P044.CD_KAISYA = T05.CD_KAISYA ");
            sql.AppendLine("       LEFT JOIN  ");
            sql.AppendLine("           (  ");
            sql.AppendLine("             SELECT T.CD_KAISYA   ");
            sql.AppendLine("                  , T.CD_OKYAKU   ");
            sql.AppendLine("                  , T.CD_STAFFTEN  ");
            sql.AppendLine("                  , T.CD_STAFF  ");
            sql.AppendLine("               FROM   ");
            sql.AppendLine("               (  ");
            sql.AppendLine("                SELECT UT.CD_KAISYA   ");
            sql.AppendLine("                     , UT.CD_OKYAKU   ");
            sql.AppendLine("                     , UT.CD_STAFFTEN , UT.CD_STAFF   ");
            sql.AppendLine("                     , ROW_NUMBER() OVER (  ");
            sql.AppendLine("                         PARTITION BY UT.CD_KAISYA   ");
            sql.AppendLine("                                     , UT.CD_OKYAKU   ");
            sql.AppendLine("                             ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_TENPO  THEN 0   ");
            sql.AppendLine("                                           ELSE 0   ");
            sql.AppendLine("                                      END   ");
            sql.AppendLine("                                    , CASE WHEN UT.KB_TANTOBUN = '5'  THEN '0'   ");
            sql.AppendLine("                                           ELSE UT.KB_TANTOBUN    ");
            sql.AppendLine("                                      END   ");
            sql.AppendLine("                                    , UT.KB_TANTOBUN   ");
            sql.AppendLine("                       ) PICK  ");
            sql.AppendLine("                  FROM TBAZ006M@AI21J UT  ");
            sql.AppendLine("                 WHERE UT.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("               ) T  ");
            sql.AppendLine("              WHERE T.PICK = 1  ");
            sql.AppendLine("           ) P008 /* 顧客担当DB */ ");
            sql.AppendLine("         ON  T04.CD_KAISYA = P008.CD_KAISYA ");
            sql.AppendLine("        AND  T04.CD_OKYAKU = P008.CD_OKYAKU ");
            sql.AppendLine("       LEFT JOIN TBV0214M@AI21J M2141 /* 社員DB */ ");
            sql.AppendLine("         ON P008.CD_KAISYA = M2141.CD_KAISYA ");
            sql.AppendLine("         AND P008.CD_STAFF = M2141.CD_SYAIN ");
            sql.AppendLine("       LEFT JOIN TBAZ001M@ai21j T08 /* 顧客付加ＤＢ */ ");
            sql.AppendLine("         ON T04.CD_OKYAKU = T08.CD_OKYAKU ");
            sql.AppendLine("         AND T04.CD_KAISYA = T08.CD_KAISYA ");
            sql.AppendLine("       LEFT JOIN TBAZ018M@AI21J M018 /* 車両付加DB */ ");
            sql.AppendLine("         ON T05.CD_KAISYA = M018.CD_KAISYA ");
            sql.AppendLine("         AND T05.CD_OKYAKU = M018.CD_OKYAKU ");
            sql.AppendLine("         AND T05.CD_NORIKUSI = M018.CD_NORIKUSI ");
            sql.AppendLine("         AND T05.KB_NOSYASYU = M018.KB_NOSYASYU ");
            sql.AppendLine("         AND T05.CD_NOGYOTAI = M018.CD_NOGYOTAI ");
            sql.AppendLine("         AND T05.NO_NOSEIRI = M018.NO_NOSEIRI ");
            sql.AppendLine("       LEFT JOIN TBV0201M@AI21J M201 /* 共通店舗DB */ ");
            sql.AppendLine("         ON P008.CD_KAISYA = M201.CD_KAISYA ");
            sql.AppendLine("         AND P008.CD_STAFFTEN = M201.CD_TENPO ");
            sql.AppendLine("     WHERE ");
            sql.AppendLine("       T05.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("       AND T05.KB_SYAMASSY <> '1' ");

            if (!string.IsNullOrEmpty(rikusimKj))
            {
                sql.AppendLine("          AND RTRIM(P044.KJ_RIKUSIM,' 　') = :KJ_RIKUSIM ");
            }
            if (!string.IsNullOrEmpty(noSyasyuKb))
            {
                sql.AppendLine("          AND T05.KB_NOSYASYU = :KB_NOSYASYU ");
            }
            if (!string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("          AND T05.CD_NOGYOTAI = :CD_NOGYOTAI ");
            }
            if (!string.IsNullOrEmpty(noSeiriNo))
            {
                sql.AppendLine("          AND T05.NO_NOSEIRI = :NO_NOSEIRI");
            }
            if (!string.IsNullOrEmpty(KnOkyakuse))
            {
                sql.AppendLine("          AND (TRIM(T04.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE ||'%' OR TRIM(T04.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE_HAN ||'%' )");
            }
            if (!string.IsNullOrEmpty(KnOkyakume))
            {
                sql.AppendLine("          AND (TRIM(T04.KN_OKYAKUME) LIKE '%'|| :KN_OKYAKUME ||'%' OR TRIM(T04.KN_OKYAKUME) LIKE '%'|| :KN_OKYAKUME_HAN ||'%')");
            }
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("          AND TRIM(T04.KJ_OKYAKUM1) || ' ' || TRIM(T04.KJ_OKYAKUM2) LIKE '%'|| :KJ_OKYAKUM ||'%'");
            }
            if (!string.IsNullOrEmpty(NoTel))
            {
                sql.AppendLine("          AND TRIM(T04.NO_TEL) = :NO_TEL");
            }
            sql.AppendLine("  ) T1");
            sql.AppendLine("  FULL outer join (");

            sql.AppendLine("  SELECT  ");
            sql.AppendLine("    T05.CD_KAISYA  ");
            sql.AppendLine("    , T05.CD_OKYAKU AS CD_DCSTMR  ");
            sql.AppendLine("    , T05.CD_NORIKUSI  ");
            sql.AppendLine("    , P044.KJ_RIKUSIM  ");
            sql.AppendLine("    , T05.KB_NOSYASYU  ");
            sql.AppendLine("    , T05.CD_NOGYOTAI  ");
            sql.AppendLine("    , T05.NO_NOSEIRI  ");
            sql.AppendLine("    , CASE WHEN TRIM(T05.DD_SYOTORO) IS NULL THEN NULL  ");
            sql.AppendLine("           ELSE TO_DATE(T05.DD_SYOTORO,'YYYYMMDD')  ");
            sql.AppendLine("      END AS DD_SYOTORO  ");
            sql.AppendLine("    , T05.MJ_SYAMEI  ");
            sql.AppendLine("    , T05.MJ_FRAMEKAT  ");
            sql.AppendLine("    , T05.NO_FRAME  ");
            sql.AppendLine("    , T05.CD_COLOR AS MJ_COLOR  ");
            sql.AppendLine("    , NVL(P008.CD_STAFF, T08.CD_JTSTAFF) AS CD_STAFF  ");
            sql.AppendLine("    , NVL(M2141.KJ_SYAINMEI, M2141J.KJ_SYAINMEI) AS KJ_TNTSC  ");
            sql.AppendLine("    , T08.CD_JTTENPO AS CD_STAFFTEN  ");
            sql.AppendLine("    , T04.NO_TEL  ");
            sql.AppendLine("    , NVL(T008.NO_KEITAI, T08.NO_KEITAI) AS NO_KEITAI  ");
            sql.AppendLine("    , T08.KB_SEIBETU AS KB_SEX  ");
            sql.AppendLine("    , LTRIM(RTRIM(T04.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(T04.KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM  AS KJ_OKYAKUM  ");
            sql.AppendLine("    , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE  ");
            sql.AppendLine("    , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME  ");
            sql.AppendLine("    , TRIM(T04.KJ_OKYAKUM1) AS KJ_OKYAKUM1  ");
            sql.AppendLine("    , TRIM(T04.KJ_OKYAKUM2) AS KJ_OKYAKUM2  ");
            sql.AppendLine("    , M018.CD_HANTENPO AS CD_HANTENPO  ");
            sql.AppendLine("    , NVL(M201.KJ_TENPOMEI, M201J.KJ_TENPOMEI) AS KJ_TENPOMEI  ");
            sql.AppendLine("  FROM  ");
            sql.AppendLine("    TBTEC04G@ai21j T04 /* 顧客管理ＤＢ */  ");
            sql.AppendLine("    LEFT JOIN TBTEC05G@ai21j T05 /*車両管理ＤＢ*/  ");
            sql.AppendLine("      ON T04.CD_KAISYA = T05.CD_KAISYA  ");
            sql.AppendLine("      AND T04.CD_OKYAKU = T05.CD_OKYAKU  ");
            sql.AppendLine("    INNER JOIN TBV0213M@ai21j P044 /*陸支コードDB*/  ");
            sql.AppendLine("      ON P044.CD_RIKUSI = T05.CD_NORIKUSI  ");
            sql.AppendLine("      AND P044.CD_KAISYA = T05.CD_KAISYA  ");
            sql.AppendLine("    LEFT JOIN   ");
            sql.AppendLine("      (   ");
            sql.AppendLine("        SELECT T.CD_KAISYA    ");
            sql.AppendLine("             , T.CD_OKYAKU    ");
            sql.AppendLine("             , T.CD_STAFFTEN   ");
            sql.AppendLine("             , T.CD_STAFF   ");
            sql.AppendLine("          FROM    ");
            sql.AppendLine("          (   ");
            sql.AppendLine("           SELECT UT.CD_KAISYA    ");
            sql.AppendLine("                , UT.CD_OKYAKU    ");
            sql.AppendLine("                , UT.CD_STAFFTEN , UT.CD_STAFF    ");
            sql.AppendLine("                , ROW_NUMBER() OVER (   ");
            sql.AppendLine("                    PARTITION BY UT.CD_KAISYA    ");
            sql.AppendLine("                               , UT.CD_OKYAKU    ");
            sql.AppendLine("                        ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_TENPO  THEN 0    ");
            sql.AppendLine("                                      ELSE 0    ");
            sql.AppendLine("                                 END    ");
            sql.AppendLine("                               , CASE WHEN UT.KB_TANTOBUN = '5'  THEN '0'    ");
            sql.AppendLine("                                      ELSE UT.KB_TANTOBUN     ");
            sql.AppendLine("                                 END    ");
            sql.AppendLine("                               , UT.KB_TANTOBUN    ");
            sql.AppendLine("                  ) PICK   ");
            sql.AppendLine("             FROM TBAZ006M@AI21J UT   ");
            sql.AppendLine("            WHERE UT.CD_KAISYA = :CD_KAISYA  ");
            sql.AppendLine("          ) T   ");
            sql.AppendLine("         WHERE T.PICK = 1   ");
            sql.AppendLine("      )  P008 /* 顧客担当DB */ ");
            sql.AppendLine("       ON  T04.CD_KAISYA = P008.CD_KAISYA ");
            sql.AppendLine("      AND  T04.CD_OKYAKU = P008.CD_OKYAKU ");
            sql.AppendLine("    LEFT JOIN TBAZ001M@ai21j T008 /* 顧客付加ＤＢ */  ");
            sql.AppendLine("      ON T04.CD_OKYAKU = T008.CD_OKYAKU  ");
            sql.AppendLine("     AND T04.CD_KAISYA = T008.CD_KAISYA  ");
            sql.AppendLine("    LEFT JOIN TBV0214M@AI21J M2141 /* 社員DB */  ");
            sql.AppendLine("      ON P008.CD_KAISYA = M2141.CD_KAISYA  ");
            sql.AppendLine("      AND P008.CD_STAFF = M2141.CD_SYAIN  ");
            sql.AppendLine("    LEFT JOIN TBTEC08G@ai21j T08 /* Ｊ顧客付加ＤＢ */  ");
            sql.AppendLine("      ON T04.CD_OKYAKU = T08.CD_OKYAKU  ");
            sql.AppendLine("      AND T04.CD_KAISYA = T08.CD_KAISYA  ");
            sql.AppendLine("    LEFT JOIN TBV0214M@AI21J M2141J /* 社員DB */  ");
            sql.AppendLine("      ON T08.CD_KAISYA = M2141J.CD_KAISYA  ");
            sql.AppendLine("      AND T08.CD_JTSTAFF = M2141J.CD_SYAIN  ");
            sql.AppendLine("    LEFT JOIN TBAZ018M@AI21J M018 /* 車両付加DB */  ");
            sql.AppendLine("      ON T05.CD_KAISYA = M018.CD_KAISYA  ");
            sql.AppendLine("      AND T05.CD_OKYAKU = M018.CD_OKYAKU  ");
            sql.AppendLine("      AND T05.CD_NORIKUSI = M018.CD_NORIKUSI ");
            sql.AppendLine("      AND T05.KB_NOSYASYU = M018.KB_NOSYASYU ");
            sql.AppendLine("      AND T05.CD_NOGYOTAI = M018.CD_NOGYOTAI ");
            sql.AppendLine("      AND T05.NO_NOSEIRI = M018.NO_NOSEIRI  ");
            sql.AppendLine("    LEFT JOIN TBV0201M@AI21J M201 /* 共通店舗DB */  ");
            sql.AppendLine("      ON P008.CD_KAISYA = M201.CD_KAISYA  ");
            sql.AppendLine("      AND P008.CD_STAFFTEN = M201.CD_TENPO  ");
            sql.AppendLine("    LEFT JOIN TBV0201M@AI21J M201J /* 共通店舗DB */  ");
            sql.AppendLine("      ON T08.CD_KAISYA = M201J.CD_KAISYA  ");
            sql.AppendLine("      AND T08.CD_JTTENPO = M201J.CD_TENPO  ");
            sql.AppendLine("  WHERE  ");
            sql.AppendLine("    T05.CD_KAISYA = :CD_KAISYA  ");
            sql.AppendLine("       AND T05.KB_SYAMASSY <> '1' ");

            if (!string.IsNullOrEmpty(rikusimKj))
            {
                sql.AppendLine("          AND RTRIM(P044.KJ_RIKUSIM,'　 ') = :KJ_RIKUSIM ");
            }
            if (!string.IsNullOrEmpty(noSyasyuKb))
            {
                sql.AppendLine("          AND T05.KB_NOSYASYU = :KB_NOSYASYU ");
            }
            if (!string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("          AND T05.CD_NOGYOTAI = :CD_NOGYOTAI ");
            }
            if (!string.IsNullOrEmpty(noSeiriNo))
            {
                sql.AppendLine("          AND T05.NO_NOSEIRI = :NO_NOSEIRI");
            }
            if (!string.IsNullOrEmpty(KnOkyakuse))
            {
                sql.AppendLine("          AND (TRIM(T04.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE ||'%' OR TRIM(T04.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE_HAN ||'%')");
            }
            if (!string.IsNullOrEmpty(KnOkyakume))
            {
                sql.AppendLine("          AND (TRIM(T04.KN_OKYAKUME) LIKE '%'|| :KN_OKYAKUME ||'%' OR TRIM(T04.KN_OKYAKUME) LIKE '%'|| :KN_OKYAKUME_HAN ||'%')");
            }
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("          AND TRIM(T04.KJ_OKYAKUM1) || ' ' || TRIM(T04.KJ_OKYAKUM2) LIKE '%'|| :KJ_OKYAKUM ||'%'");
            }
            if (!string.IsNullOrEmpty(NoTel))
            {
                sql.AppendLine("          AND TRIM(T04.NO_TEL) = :NO_TEL");
            }
            sql.AppendLine("  ) T2");
            sql.AppendLine("    ON T1.CD_KAISYA = T2.CD_KAISYA");
            sql.AppendLine("    AND T1.CD_NORIKUSI = T2.CD_NORIKUSI");
            sql.AppendLine("    AND T1.KB_NOSYASYU = T2.KB_NOSYASYU");
            sql.AppendLine("    AND T1.CD_NOGYOTAI = T2.CD_NOGYOTAI");
            sql.AppendLine("    AND T1.NO_NOSEIRI = T2.NO_NOSEIRI");
            sql.AppendLine("  UNION");
            sql.AppendLine("    SELECT");
            sql.AppendLine("      T10.CD_KAISYA");
            sql.AppendLine("      , :CD_TENPO AS CD_TENPO");
            sql.AppendLine("      , T10.CD_CSTMR");
            sql.AppendLine("      , T11.CD_VCL");
            sql.AppendLine("      , T10.CD_DCSTMR");
            sql.AppendLine("      , T11.CD_NORIKUSI");
            sql.AppendLine("      , T11.KJ_RIKUSIM");
            sql.AppendLine("      , T11.KB_NOSYASYU");
            sql.AppendLine("      , T11.CD_NOGYOTAI");
            sql.AppendLine("      , T11.NO_NOSEIRI");
            sql.AppendLine("      , T11.MJ_SYAMEI");
            sql.AppendLine("      , T11.MJ_COLOR");
            sql.AppendLine("      , T10.CD_STAFF");
            sql.AppendLine("      , M2141.KJ_SYAINMEI AS KJ_TNTSC");
            sql.AppendLine("      , T10.CD_STAFFTEN");
            sql.AppendLine("      , T10.NO_TEL");
            sql.AppendLine("      , T10.NO_KEITAI");
            sql.AppendLine("      , T10.KB_SEX");
            sql.AppendLine("      , T10.KJ_OKYAKUM");
            sql.AppendLine("      , TRIM(T10.KN_OKYAKUSE) AS KN_OKYAKUSE");
            sql.AppendLine("      , TRIM(T10.KN_OKYAKUME) AS KN_OKYAKUME");
            sql.AppendLine("      , T11.CD_HANTENPO AS CD_HANTENPO");
            sql.AppendLine("      , M201.KJ_TENPOMEI");
            sql.AppendLine("    FROM");
            sql.AppendLine("      TVWL011T T11");
            sql.AppendLine("      INNER JOIN TVWL010T T10");
            sql.AppendLine("        ON T11.CD_CSTMR = T10.CD_CSTMR");
            sql.AppendLine("      LEFT JOIN TBV0214M@AI21J M2141 /* 社員DB */");
            sql.AppendLine("        ON T10.CD_KAISYA = M2141.CD_KAISYA");
            sql.AppendLine("        AND T10.CD_STAFF = M2141.CD_SYAIN");
            sql.AppendLine("      LEFT JOIN TBV0201M@AI21J M201 /* 共通店舗DB */");
            sql.AppendLine("        ON T10.CD_KAISYA = M201.CD_KAISYA");
            sql.AppendLine("        AND T10.CD_STAFFTEN = M201.CD_TENPO");
            sql.AppendLine("    WHERE");
            sql.AppendLine("      TRIM(T11.CD_KAISYA) = :CD_KAISYA");
            sql.AppendLine("      AND TRIM(T10.CD_KAISYA) = :CD_KAISYA");
            sql.AppendLine("      AND T10.CD_DCSTMR IS NULL");
            if (!string.IsNullOrEmpty(rikusimKj))
            {
                sql.AppendLine("          AND RTRIM(T11.KJ_RIKUSIM,'　 ') = :KJ_RIKUSIM ");
                command.Add(":KJ_RIKUSIM", rikusimKj);
            }
            if (!string.IsNullOrEmpty(noSyasyuKb))
            {
                sql.AppendLine("          AND TRIM(T11.KB_NOSYASYU) = :KB_NOSYASYU ");
                // 登録NO車種区分(右半角スペース埋め)
                string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
                command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            }
            if (!string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("          AND TRIM(T11.CD_NOGYOTAI) = :CD_NOGYOTAI ");
                // 登録NO業態コード(半角カナ変換)
                string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            }
            if (!string.IsNullOrEmpty(noSeiriNo))
            {
                sql.AppendLine("          AND TRIM(T11.NO_NOSEIRI) = :NO_NOSEIRI");
                // 登録NO整理番号(左0埋め)
                string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');
                command.Add(":NO_NOSEIRI", keyNoSeiriNo);
            }
            if (!string.IsNullOrEmpty(KnOkyakuse))
            {
                sql.AppendLine("          AND (TRIM(T10.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE ||'%' OR TRIM(T10.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE_HAN ||'%')");
                string KnOkyakuse_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse,
                            Microsoft.VisualBasic.VbStrConv.Wide,
                            0x411);
                command.Add(":KN_OKYAKUSE", KnOkyakuse_zen);
                string KnOkyakuse_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse,
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":KN_OKYAKUSE_HAN", KnOkyakuse_han);
            }
            if (!string.IsNullOrEmpty(KnOkyakume))
            {
                sql.AppendLine("          AND (TRIM(T10.KN_OKYAKUME) LIKE '%'|| :KN_OKYAKUME ||'%' OR TRIM(T10.KN_OKYAKUME) LIKE '%'|| :KN_OKYAKUME_HAN ||'%')");
                string KnOkyakume_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                             Microsoft.VisualBasic.VbStrConv.Wide,
                             0x411);
                command.Add(":KN_OKYAKUME", KnOkyakume_zen);
                string KnOkyakume_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":KN_OKYAKUME_HAN", KnOkyakume_han);
            }
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("          AND TRIM(T10.KJ_OKYAKUM) LIKE '%'|| :KJ_OKYAKUM ||'%'");
                command.Add(":KJ_OKYAKUM", KjOkyakum);
            }
            if (!string.IsNullOrEmpty(NoTel))
            {
                sql.AppendLine("          AND TRIM(T10.NO_TEL) = :NO_TEL");
                command.Add(":NO_TEL", NoTel);
            }

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 顧客車両情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <param name="KnOkyakuse">お客姓カナ</param>
        /// <param name="KnOkyakume">お客名カナ</param>
        /// <param name="KjOkyakum">お客名漢字</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="NoSaysyu">車種</param>
        /// <param name="CdTantoSc">担当SC</param>
        /// <param name="CdDcstmr">基幹顧客ID</param>
        /// <param name="CdDealer">ディーラーコード</param>
        /// <param name="allStoreFlg">全店舗フラグ</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoListForAi21(string kaisyaCd, string tenpoCd,
            string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo,
            string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string NoSaysyu, string CdTantoSc, string CdDcstmr, string CdDealer, string allStoreFlg = "1")
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("/*+ NO_MERGE(AI21) */");
            sql.AppendLine("    AI21.*");

            sql.AppendLine("    /* 来店予定情報取得 */");
            sql.AppendLine("    ,T101.TM_YOTEI    ");
            sql.AppendLine("    ,T101.MJ_MOKUP_LIST");
            sql.AppendLine("FROM");
            sql.AppendLine("(");
            sql.AppendLine("    SELECT");
            sql.AppendLine("       T05.CD_KAISYA");
            sql.AppendLine("           , :CD_TENPO AS CD_TENPO ");
            sql.AppendLine("       , T05.CD_OKYAKU AS CD_DCSTMR ");
            sql.AppendLine("       , T05.CD_NORIKUSI ");
            sql.AppendLine("       , P044.KJ_RIKUSIM ");
            sql.AppendLine("       , T05.KB_NOSYASYU ");
            sql.AppendLine("       , T05.CD_NOGYOTAI ");
            sql.AppendLine("       , T05.NO_NOSEIRI ");
            sql.AppendLine("       , T05.DD_SYODOTOR AS DD_SYOTORO ");
            sql.AppendLine("       , T05.MJ_SYAMEI ");
            sql.AppendLine("       , T05.MJ_FRAMEKAT ");
            sql.AppendLine("       , T05.NO_FRAME ");
            sql.AppendLine("       , T05.CD_COLOR AS MJ_COLOR ");
            sql.AppendLine("       , P008.CD_STAFF ");
            sql.AppendLine("       , M2141.KJ_SYAINMEI AS KJ_TNTSC ");
            sql.AppendLine("       , P008.CD_STAFFTEN ");
            sql.AppendLine("       , T04.NO_TEL ");
            sql.AppendLine("       , T08.NO_KEITAI ");
            sql.AppendLine("       , T08.KB_SEIBETU AS KB_SEX ");
            sql.AppendLine("       , LTRIM(RTRIM(T04.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(T04.KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM  ");
            sql.AppendLine("       , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE ");
            sql.AppendLine("       , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME ");
            sql.AppendLine("       , TRIM(T04.KJ_OKYAKUM1) AS KJ_OKYAKUM1 ");
            sql.AppendLine("       , TRIM(T04.KJ_OKYAKUM2) AS KJ_OKYAKUM2 ");
            sql.AppendLine("       , M018.CD_HANKAISY AS CD_HANKAISY ");
            sql.AppendLine("       , M018.CD_HANTENPO AS CD_HANTENPO ");
            sql.AppendLine("       , M018.KB_SYRYSKBT AS KB_SYRYSKBT ");
            sql.AppendLine("       , DECODE(LTRIM(RTRIM(T04.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(T04.KJ_OKYAKUM2,' 　'),' 　'), NVL(LTRIM(RTRIM(M082.MJ_SIYOSYA,' 　'),' 　'), LTRIM(RTRIM(M018.MJ_SIYOSYA,' 　'),' 　')), NULL, NVL(LTRIM(RTRIM(M082.MJ_SIYOSYA,' 　'),' 　'), LTRIM(RTRIM(M018.MJ_SIYOSYA,' 　'),' 　'))) MJ_SIYOSYA ");
            sql.AppendLine("       , M201.KJ_TENTANMS KJ_TENPOMEI ");

            sql.AppendLine("        /* カラー情報取得 */");
            sql.AppendLine("        , Trim(T075.MJ_SYATAISK) AS KJ_COLOR");

            sql.AppendLine("     FROM ");
            sql.AppendLine("       TBAZ000M@ai21j T04 /* 顧客基本ＤＢ */ ");
            sql.AppendLine("       LEFT JOIN TBAZ017M@ai21j T05 /*車両基本ＤＢ*/ ");
            sql.AppendLine("         ON T04.CD_KAISYA = T05.CD_KAISYA ");
            sql.AppendLine("         AND T04.CD_OKYAKU = T05.CD_OKYAKU ");
            sql.AppendLine("       INNER JOIN TBV0213M@ai21j P044 /*陸支コードDB*/ ");
            sql.AppendLine("         ON P044.CD_RIKUSI = T05.CD_NORIKUSI ");
            sql.AppendLine("         AND P044.CD_KAISYA = T05.CD_KAISYA ");
            sql.AppendLine("       LEFT JOIN  ");
            sql.AppendLine("         (   ");
            sql.AppendLine("           SELECT T.CD_KAISYA    ");
            sql.AppendLine("                , T.CD_OKYAKU    ");
            sql.AppendLine("                , T.CD_STAFFTEN   ");
            sql.AppendLine("                , T.CD_STAFF   ");
            sql.AppendLine("             FROM    ");
            sql.AppendLine("             (   ");
            sql.AppendLine("              SELECT UT.CD_KAISYA    ");
            sql.AppendLine("                   , UT.CD_OKYAKU    ");
            sql.AppendLine("                   , UT.CD_STAFFTEN , UT.CD_STAFF    ");
            sql.AppendLine("                   , ROW_NUMBER() OVER (   ");
            sql.AppendLine("                       PARTITION BY UT.CD_KAISYA    ");
            sql.AppendLine("                                   , UT.CD_OKYAKU    ");
            sql.AppendLine("                           ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_TENPO  THEN 0    ");
            sql.AppendLine("                                           ELSE 1  ");
            sql.AppendLine("                                      END  ");
            sql.AppendLine("                                   ,CASE WHEN UT.KB_TANTOBUN = '3' THEN 2 --ＤＵＯ担当");
            sql.AppendLine("                                         WHEN UT.KB_TANTOBUN = '5' THEN 3 --レクサス担当");
            sql.AppendLine("                                         WHEN UT.KB_TANTOBUN = '1' THEN 4 --主担当");
            sql.AppendLine("                                         WHEN UT.KB_TANTOBUN = '4' THEN 5 --Ｕ－Ｃａｒ担当");
            sql.AppendLine("                                         WHEN UT.KB_TANTOBUN = '2' THEN 6 --サブ担当");
            sql.AppendLine("                                           ELSE 7  ");
            sql.AppendLine("                                      END  ");
            sql.AppendLine("                     ) PICK   ");
            sql.AppendLine("                FROM TBAZ006M@AI21J UT   ");
            sql.AppendLine("               WHERE UT.CD_KAISYA = :CD_KAISYA  ");

            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("               AND UT.CD_STAFFTEN = :CD_TENPO");
            }

            sql.AppendLine("             ) T   ");
            sql.AppendLine("            WHERE T.PICK = 1   ");
            sql.AppendLine("         )  P008 /* 顧客担当DB */ ");
            sql.AppendLine("         ON  T04.CD_KAISYA = P008.CD_KAISYA ");
            sql.AppendLine("         AND  T04.CD_OKYAKU = P008.CD_OKYAKU ");
            sql.AppendLine("       LEFT JOIN TBV0214M@AI21J M2141 /* 社員DB */ ");
            sql.AppendLine("         ON P008.CD_KAISYA = M2141.CD_KAISYA ");
            sql.AppendLine("         AND P008.CD_STAFF = M2141.CD_SYAIN ");
            sql.AppendLine("       LEFT JOIN TBAZ001M@ai21j T08 /* 顧客付加ＤＢ */ ");
            sql.AppendLine("         ON T04.CD_OKYAKU = T08.CD_OKYAKU ");
            sql.AppendLine("         AND T04.CD_KAISYA = T08.CD_KAISYA ");
            sql.AppendLine("       LEFT JOIN TBAZ018M@AI21J M018 /* 車両付加DB */ ");
            sql.AppendLine("         ON T05.CD_KAISYA = M018.CD_KAISYA ");
            sql.AppendLine("         AND T05.CD_OKYAKU = M018.CD_OKYAKU ");
            sql.AppendLine("         AND T05.CD_NORIKUSI = M018.CD_NORIKUSI ");
            sql.AppendLine("         AND T05.KB_NOSYASYU = M018.KB_NOSYASYU ");
            sql.AppendLine("         AND T05.CD_NOGYOTAI = M018.CD_NOGYOTAI ");
            sql.AppendLine("         AND T05.NO_NOSEIRI = M018.NO_NOSEIRI ");
            sql.AppendLine("       LEFT JOIN TBAZ082M@AI21J M082 /* 車検証情報ＤＢ */ ");
            sql.AppendLine("         ON T05.CD_KAISYA = M082.CD_KAISYA ");
            sql.AppendLine("         AND T05.CD_OKYAKU = M082.CD_OKYAKU ");
            sql.AppendLine("         AND T05.CD_NORIKUSI = M082.CD_NORIKUSI ");
            sql.AppendLine("         AND T05.KB_NOSYASYU = M082.KB_NOSYASYU ");
            sql.AppendLine("         AND T05.CD_NOGYOTAI = M082.CD_NOGYOTAI ");
            sql.AppendLine("         AND T05.NO_NOSEIRI = M082.NO_NOSEIRI ");
            sql.AppendLine("       LEFT JOIN TBV0201M@AI21J M201 /* 共通店舗DB */ ");
            sql.AppendLine("         ON P008.CD_KAISYA = M201.CD_KAISYA ");
            sql.AppendLine("         AND P008.CD_STAFFTEN = M201.CD_TENPO ");

            sql.AppendLine("        /* カラー情報結合 */");
            sql.AppendLine("        LEFT JOIN TBBG075M@AI21J T075");
            sql.AppendLine("              ON T075.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("              AND T075.CD_SYATAISK = T05.CD_COLOR");

            sql.AppendLine("    WHERE");
            sql.AppendLine("      T05.CD_KAISYA = :CD_KAISYA");

            //sql.AppendLine("  AND P044.KJ_RIKUSIM = :KJ_RIKUSIM");
            //sql.AppendLine("  AND T05.KB_NOSYASYU = :KB_NOSYASYU");
            //sql.AppendLine("  AND T05.CD_NOGYOTAI = :CD_NOGYOTAI");
            //sql.AppendLine("  AND T05.NO_NOSEIRI = :NO_NOSEIRI");
            if (!string.IsNullOrEmpty(rikusimKj))
            {
                sql.AppendLine("          AND P044.KJ_RIKUSIM = :KJ_RIKUSIM ");
                // 登録NO陸支名称(右全角スペース埋め)
                string keyRikusimKj = (rikusimKj + "　　　").Substring(0, 4);
                command.Add(":KJ_RIKUSIM", keyRikusimKj);
            }
            if (!string.IsNullOrEmpty(noSyasyuKb))
            {
                sql.AppendLine("          AND T05.KB_NOSYASYU = :KB_NOSYASYU ");
                // 登録NO車種区分(右半角スペース埋め)
                string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
                command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            }
            if (!string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("          AND T05.CD_NOGYOTAI = :CD_NOGYOTAI ");
                // 登録NO業態コード(半角カナ変換)
                string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            }
            if (!string.IsNullOrEmpty(noSeiriNo))
            {
                sql.AppendLine("          AND T05.NO_NOSEIRI = :NO_NOSEIRI");
                // 登録NO整理番号(左0埋め)
                string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');
                command.Add(":NO_NOSEIRI", keyNoSeiriNo);
            }
            if (!string.IsNullOrEmpty(KnOkyakuse))
            {
                // おもてなし-1123 sh.ka 2019/09/19 START
                //sql.AppendLine("          AND (TRIM(T04.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE ||'%' OR TRIM(T04.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE_HAN ||'%' )");
                sql.AppendLine("          AND (T04.KN_OKYAKUSE LIKE '%'|| :KN_OKYAKUSE ||'%' OR T04.KN_OKYAKUSE LIKE '%'|| :KN_OKYAKUSE_HAN ||'%' )");
                // おもてなし-1123 sh.ka 2019/09/19 END
                string KnOkyakuse_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse,
                 Microsoft.VisualBasic.VbStrConv.Wide,
                 0x411);
                command.Add(":KN_OKYAKUSE", KnOkyakuse_zen);
                string KnOkyakuse_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse,
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":KN_OKYAKUSE_HAN", KnOkyakuse_han);
            }
            if (!string.IsNullOrEmpty(KnOkyakume))
            {
                // おもてなし-1123 sh.ka 2019/09/19 START
                //sql.AppendLine("          AND (TRIM(T04.KN_OKYAKUME) LIKE '%'|| :KN_OKYAKUME ||'%' OR TRIM(T04.KN_OKYAKUME) LIKE '%'|| :KN_OKYAKUME_HAN ||'%')");
                sql.AppendLine("          AND (T04.KN_OKYAKUME LIKE '%'|| :KN_OKYAKUME ||'%' OR T04.KN_OKYAKUME LIKE '%'|| :KN_OKYAKUME_HAN ||'%')");
                // おもてなし-1123 sh.ka 2019/09/19 END
                string KnOkyakume_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                             Microsoft.VisualBasic.VbStrConv.Wide,
                             0x411);
                command.Add(":KN_OKYAKUME", KnOkyakume_zen);
                string KnOkyakume_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":KN_OKYAKUME_HAN", KnOkyakume_han);
            }
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("          AND (TRIM(T04.KJ_OKYAKUM1) || ' ' || TRIM(T04.KJ_OKYAKUM2) LIKE '%'|| :KJ_OKYAKUM ||'%'");
                sql.AppendLine("          OR TRIM(M018.MJ_SIYOSYA) LIKE '%'|| :KJ_OKYAKUM ||'%')");
                command.Add(":KJ_OKYAKUM", KjOkyakum);
            }
            if (!string.IsNullOrEmpty(NoTel))
            {
                sql.AppendLine("          AND SUBSTR(TRIM(T04.NO_TEL),-4) = :NO_TEL");
                command.Add(":NO_TEL", NoTel);
            }
            if (!string.IsNullOrEmpty(NoSaysyu))
            {
                sql.AppendLine("          AND TRIM(T05.MJ_SYAMEI) LIKE :MJ_SYAMEI||'%'");
                command.Add(":MJ_SYAMEI", NoSaysyu);
            }
            if (!string.IsNullOrEmpty(CdTantoSc))
            {
                sql.AppendLine("          AND P008.CD_STAFF = :CD_STAFF");
                command.Add(":CD_STAFF", CdTantoSc);
            }
            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("          AND P008.CD_STAFFTEN = :CD_TENPO");
            }
            //sql.AppendLine(" ORDER BY ");
            //sql.AppendLine("   case P008.CD_STAFFTEN when :CD_TENPO THEN 1 ELSE 2 END "); // 担当店が自店舗のものを上位に
            //if (!string.IsNullOrEmpty(CdDealer))
            //{
            //    sql.AppendLine(" , case M018.CD_HANKAISY when :CD_HANKAISY THEN 1 ELSE 2 END "); // 販売が他販社のものを下位に
            //    command.Add(":CD_HANKAISY", CdDealer);
            //}

            sql.AppendLine(") AI21");

            sql.AppendLine("    /* 来店予定情報結合 */");
            sql.AppendLine("    LEFT JOIN");
            sql.AppendLine("    (");
            sql.AppendLine("        SELECT *");
            sql.AppendLine("            FROM");
            sql.AppendLine("                (");
            sql.AppendLine("                    SELECT");
            sql.AppendLine("                          CD_KAISYA");
            sql.AppendLine("                        , CD_TENPO");
            sql.AppendLine("                        , CD_NORIKUSI");
            sql.AppendLine("                        , KB_NOSYASYU");
            sql.AppendLine("                        , CD_NOGYOTAI");
            sql.AppendLine("                        , NO_NOSEIRI");
            sql.AppendLine("                        , TM_YOTEI");
            sql.AppendLine("                        --目的名称の結合");
            sql.AppendLine("                        , LISTAGG(MJ_MOKUP,'/') WITHIN GROUP( order by CD_MOKUTEKI ) MJ_MOKUP_LIST");
            sql.AppendLine("                        ,ROW_NUMBER() OVER( PARTITION BY CD_KAISYA, CD_TENPO, CD_NORIKUSI, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI ORDER BY TM_YOTEI ) ROW_NUM");
            sql.AppendLine("                       FROM    TVWL101T");
            sql.AppendLine("                       WHERE   ");
            sql.AppendLine("                                 CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("                             AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("                             AND DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD')");
            sql.AppendLine("                             AND MJ_MOKUP IS NOT NULL");
            sql.AppendLine("                             AND (KB_DELETE IS NULL");
            sql.AppendLine("                                 OR KB_DELETE = '0')");
            sql.AppendLine("                             --未来店の予約に絞る");
            sql.AppendLine("                             AND (CD_STATUS IS NULL");
            sql.AppendLine("                                 OR CD_STATUS= '01')");
            sql.AppendLine("                       GROUP BY ");
            sql.AppendLine("                              CD_KAISYA, CD_TENPO, ");
            sql.AppendLine("                              CD_NORIKUSI, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI,");
            sql.AppendLine("                              TM_YOTEI");
            sql.AppendLine("                ) ");
            sql.AppendLine("            WHERE ROW_NUM = 1");

            sql.AppendLine("    )T101");
            sql.AppendLine("    ON ");
            sql.AppendLine("             T101.CD_KAISYA = AI21.CD_KAISYA");
            sql.AppendLine("         AND T101.CD_TENPO = AI21.CD_TENPO");
            sql.AppendLine("         AND T101.CD_NORIKUSI = AI21.CD_NORIKUSI");
            sql.AppendLine("         AND T101.KB_NOSYASYU = AI21.KB_NOSYASYU");
            sql.AppendLine("         AND T101.CD_NOGYOTAI = AI21.CD_NOGYOTAI");
            sql.AppendLine("         AND T101.NO_NOSEIRI = AI21.NO_NOSEIRI");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 顧客車両情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoListForICJ(string kaisyaCd, string tenpoCd,
            string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo,
            string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel,
            string NoSaysyu, string CdTantoSc, string CdDcstmr, string allStoreFlg = "1")
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("    /*+ NO_MERGE(ICJ) */");
            sql.AppendLine("    ICJ.*");

            sql.AppendLine("    /* 来店予定情報取得 */");
            sql.AppendLine("    ,T101.TM_YOTEI    ");
            sql.AppendLine("    ,T101.MJ_MOKUP_LIST");

            sql.AppendLine("FROM");
            sql.AppendLine("(");
            sql.AppendLine("      SELECT  ");
            sql.AppendLine("        T05.CD_KAISYA  ");
            sql.AppendLine("           , :CD_TENPO AS CD_TENPO ");
            sql.AppendLine("        , T05.CD_OKYAKU AS CD_DCSTMR  ");
            sql.AppendLine("        , T05.CD_NORIKUSI  ");
            sql.AppendLine("        , P044.KJ_RIKUSIM  ");
            sql.AppendLine("        , T05.KB_NOSYASYU  ");
            sql.AppendLine("        , T05.CD_NOGYOTAI  ");
            sql.AppendLine("        , T05.NO_NOSEIRI  ");
            sql.AppendLine("        , CASE WHEN TRIM(T05.DD_SYOTORO) IS NULL THEN NULL  ");
            sql.AppendLine("               ELSE TO_DATE(T05.DD_SYOTORO,'YYYYMMDD')  ");
            sql.AppendLine("          END AS DD_SYOTORO  ");
            sql.AppendLine("        , T05.MJ_SYAMEI  ");
            sql.AppendLine("        , T05.MJ_FRAMEKAT  ");
            sql.AppendLine("        , T05.NO_FRAME  ");
            sql.AppendLine("        , T05.CD_COLOR AS MJ_COLOR  ");
            sql.AppendLine("        , NVL(P008.CD_STAFF, T08.CD_JTSTAFF) AS CD_STAFF  ");
            sql.AppendLine("        , NVL(P008.KJ_SYAINMEI, M2141J.KJ_SYAINMEI) AS KJ_TNTSC  ");
            sql.AppendLine("        , P008.CD_STAFFTEN AS CD_STAFFTEN  ");
            sql.AppendLine("        , T04.NO_TEL  ");
            sql.AppendLine("        , NVL(T008.NO_KEITAI, T08.NO_KEITAI) AS NO_KEITAI  ");
            sql.AppendLine("        , T08.KB_SEIBETU AS KB_SEX  ");
            sql.AppendLine("        , LTRIM(RTRIM(T04.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(T04.KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM  ");
            sql.AppendLine("        , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE  ");
            sql.AppendLine("        , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME  ");
            sql.AppendLine("        , TRIM(T04.KJ_OKYAKUM1) AS KJ_OKYAKUM1  ");
            sql.AppendLine("        , TRIM(T04.KJ_OKYAKUM2) AS KJ_OKYAKUM2  ");
            sql.AppendLine("        , M018.CD_HANTENPO AS CD_HANTENPO  ");
            sql.AppendLine("        , NULL MJ_SIYOSYA "); // i-Crop-Jで使用者が取得されることはないので、NULLを返しておく
            sql.AppendLine("        , NVL(P008.KJ_TENTANMS, M201J.KJ_TENTANMS) AS KJ_TENPOMEI  ");

            sql.AppendLine("        /* カラー情報取得 */");
            sql.AppendLine("        , Trim(T075.MJ_SYATAISK) AS KJ_COLOR");

            sql.AppendLine("      FROM  ");
            sql.AppendLine("        TBTEC04G@AI21J T04 /* 顧客管理ＤＢ */  ");
            sql.AppendLine("        LEFT JOIN TBTEC05G@AI21J T05 /*車両管理ＤＢ*/  ");
            sql.AppendLine("          ON T04.CD_KAISYA = T05.CD_KAISYA  ");
            sql.AppendLine("          AND T04.CD_OKYAKU = T05.CD_OKYAKU  ");
            sql.AppendLine("        INNER JOIN TBV0213M@AI21J P044 /*陸支コードDB*/  ");
            sql.AppendLine("          ON P044.CD_RIKUSI = T05.CD_NORIKUSI  ");
            sql.AppendLine("          AND P044.CD_KAISYA = T05.CD_KAISYA  ");
            sql.AppendLine("        LEFT JOIN  ");
            sql.AppendLine("               (   ");
            sql.AppendLine("                 SELECT T.CD_KAISYA    ");
            sql.AppendLine("                      , T.CD_OKYAKU    ");
            sql.AppendLine("                      , T.CD_STAFFTEN   ");
            sql.AppendLine("                      , T.CD_STAFF   ");
            sql.AppendLine("                      , M2141.KJ_SYAINMEI   ");
            sql.AppendLine("                      , M201.KJ_TENTANMS   ");
            sql.AppendLine("                   FROM    ");
            sql.AppendLine("                   (   ");
            sql.AppendLine("                    SELECT UT.CD_KAISYA    ");
            sql.AppendLine("                         , UT.CD_OKYAKU    ");
            sql.AppendLine("                         , UT.CD_STAFFTEN , UT.CD_STAFF    ");
            sql.AppendLine("                         , ROW_NUMBER() OVER (   ");
            sql.AppendLine("                             PARTITION BY UT.CD_KAISYA    ");
            sql.AppendLine("                                        , UT.CD_OKYAKU    ");
            sql.AppendLine("                                 ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_TENPO  THEN '0'    ");
            sql.AppendLine("                                               ELSE UT.CD_STAFFTEN    ");
            sql.AppendLine("                                          END    ");
            sql.AppendLine("                                        , CASE WHEN UT.KB_TANTOBUN = '5'  THEN '0'    ");
            sql.AppendLine("                                               ELSE UT.KB_TANTOBUN     ");
            sql.AppendLine("                                          END    ");
            sql.AppendLine("                           ) PICK   ");
            sql.AppendLine("                      FROM TBAZ006M@AI21J UT   ");
            sql.AppendLine("                     WHERE UT.CD_KAISYA = :CD_KAISYA  ");
            sql.AppendLine("                   ) T   ");
            sql.AppendLine("        LEFT JOIN TBV0201M@AI21J M201 /* 共通店舗DB */  ");
            sql.AppendLine("          ON T.CD_KAISYA = M201.CD_KAISYA  ");
            sql.AppendLine("          AND T.CD_STAFFTEN = M201.CD_TENPO  ");
            sql.AppendLine("        LEFT JOIN TBV0214M@AI21J M2141 /* 社員DB */  ");
            sql.AppendLine("          ON T.CD_KAISYA = M2141.CD_KAISYA  ");
            sql.AppendLine("          AND T.CD_STAFF = M2141.CD_SYAIN  ");
            sql.AppendLine("                  WHERE T.PICK = 1   ");
            sql.AppendLine("               )  P008 /* 顧客担当DB */ ");
            sql.AppendLine("             ON  T04.CD_KAISYA = P008.CD_KAISYA ");
            sql.AppendLine("            AND  T04.CD_OKYAKU = P008.CD_OKYAKU ");
            sql.AppendLine("        LEFT JOIN TBAZ001M@AI21J T008 /* 顧客付加ＤＢ */  ");
            sql.AppendLine("          ON T04.CD_OKYAKU = T008.CD_OKYAKU  ");
            sql.AppendLine("         AND T04.CD_KAISYA = T008.CD_KAISYA  ");
            sql.AppendLine("        LEFT JOIN TBTEC08G@AI21J T08 /* Ｊ顧客付加ＤＢ */  ");
            sql.AppendLine("          ON T04.CD_OKYAKU = T08.CD_OKYAKU  ");
            sql.AppendLine("          AND T04.CD_KAISYA = T08.CD_KAISYA  ");
            sql.AppendLine("        LEFT JOIN TBV0214M@AI21J M2141J /* 社員DB */  ");
            sql.AppendLine("          ON T08.CD_KAISYA = M2141J.CD_KAISYA  ");
            sql.AppendLine("          AND T08.CD_JTSTAFF = M2141J.CD_SYAIN  ");
            sql.AppendLine("        LEFT JOIN TBAZ018M@AI21J M018 /* 車両付加DB */  ");
            sql.AppendLine("          ON T05.CD_KAISYA = M018.CD_KAISYA  ");
            sql.AppendLine("          AND T05.CD_OKYAKU = M018.CD_OKYAKU  ");
            sql.AppendLine("          AND T05.CD_NORIKUSI = M018.CD_NORIKUSI ");
            sql.AppendLine("          AND T05.KB_NOSYASYU = M018.KB_NOSYASYU ");
            sql.AppendLine("          AND T05.CD_NOGYOTAI = M018.CD_NOGYOTAI ");
            sql.AppendLine("          AND T05.NO_NOSEIRI = M018.NO_NOSEIRI  ");
            sql.AppendLine("        LEFT JOIN TBV0201M@AI21J M201J /* 共通店舗DB */  ");
            sql.AppendLine("          ON T08.CD_KAISYA = M201J.CD_KAISYA  ");
            sql.AppendLine("          AND T08.CD_JTTENPO = M201J.CD_TENPO  ");

            sql.AppendLine("        /* カラー情報結合 */");
            sql.AppendLine("        LEFT JOIN TBBG075M@AI21J T075");
            sql.AppendLine("              ON T075.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("              AND T075.CD_SYATAISK = T05.CD_COLOR");

            sql.AppendLine("     WHERE ");
            sql.AppendLine("       T05.CD_KAISYA = :CD_KAISYA ");

            //sql.AppendLine("  AND P044.KJ_RIKUSIM = :KJ_RIKUSIM");
            //sql.AppendLine("  AND T05.KB_NOSYASYU = :KB_NOSYASYU");
            //sql.AppendLine("  AND T05.CD_NOGYOTAI = :CD_NOGYOTAI");
            //sql.AppendLine("  AND T05.NO_NOSEIRI = :NO_NOSEIRI");
            if (!string.IsNullOrEmpty(rikusimKj))
            {
                sql.AppendLine("          AND P044.KJ_RIKUSIM = :KJ_RIKUSIM ");
                // 登録NO陸支名称(右全角スペース埋め)
                string keyRikusimKj = (rikusimKj + "　　　").Substring(0, 4);
                command.Add(":KJ_RIKUSIM", keyRikusimKj);
            }
            if (!string.IsNullOrEmpty(noSyasyuKb))
            {
                sql.AppendLine("          AND T05.KB_NOSYASYU = :KB_NOSYASYU ");
                // 登録NO車種区分(右半角スペース埋め)
                string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
                command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            }
            if (!string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("          AND T05.CD_NOGYOTAI = :CD_NOGYOTAI ");
                // 登録NO業態コード(半角カナ変換)
                string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            }
            if (!string.IsNullOrEmpty(noSeiriNo))
            {
                sql.AppendLine("          AND T05.NO_NOSEIRI = :NO_NOSEIRI");
                // 登録NO整理番号(左0埋め)
                string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');
                command.Add(":NO_NOSEIRI", keyNoSeiriNo);
            }
            if (!string.IsNullOrEmpty(KnOkyakuse))
            {
                // おもてなし-1123 sh.ka 2019/09/19 START
                //sql.AppendLine("          AND (TRIM(T04.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE ||'%' OR TRIM(T04.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE_HAN ||'%' )");
                sql.AppendLine("          AND (T04.KN_OKYAKUSE LIKE '%'|| :KN_OKYAKUSE ||'%' OR T04.KN_OKYAKUSE LIKE '%'|| :KN_OKYAKUSE_HAN ||'%' )");
                // おもてなし-1123 sh.ka 2019/09/19 END
                string KnOkyakuse_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse,
                 Microsoft.VisualBasic.VbStrConv.Wide,
                 0x411);
                command.Add(":KN_OKYAKUSE", KnOkyakuse_zen);
                string KnOkyakuse_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse,
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":KN_OKYAKUSE_HAN", KnOkyakuse_han);
            }
            if (!string.IsNullOrEmpty(KnOkyakume))
            {
                // おもてなし-1123 sh.ka 2019/09/19 START
                //sql.AppendLine("          AND (TRIM(T04.KN_OKYAKUME) LIKE '%'|| :KN_OKYAKUME ||'%' OR TRIM(T04.KN_OKYAKUME) LIKE '%'|| :KN_OKYAKUME_HAN ||'%')");
                sql.AppendLine("          AND (T04.KN_OKYAKUME LIKE '%'|| :KN_OKYAKUME ||'%' OR T04.KN_OKYAKUME LIKE '%'|| :KN_OKYAKUME_HAN ||'%')");
                // おもてなし-1123 sh.ka 2019/09/19 END
                string KnOkyakume_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                             Microsoft.VisualBasic.VbStrConv.Wide,
                             0x411);
                command.Add(":KN_OKYAKUME", KnOkyakume_zen);
                string KnOkyakume_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":KN_OKYAKUME_HAN", KnOkyakume_han);
            }
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("          AND (TRIM(T04.KJ_OKYAKUM1) || ' ' || TRIM(T04.KJ_OKYAKUM2) LIKE '%'|| :KJ_OKYAKUM ||'%'");
                sql.AppendLine("          OR TRIM(M018.MJ_SIYOSYA) LIKE '%'|| :KJ_OKYAKUM ||'%')");
                command.Add(":KJ_OKYAKUM", KjOkyakum);
            }
            if (!string.IsNullOrEmpty(NoTel))
            {
                sql.AppendLine("          AND SUBSTR(TRIM(T04.NO_TEL),-4) = :NO_TEL");
                command.Add(":NO_TEL", NoTel);
            }
            if (!string.IsNullOrEmpty(NoSaysyu))
            {
                sql.AppendLine("          AND TRIM(T05.MJ_SYAMEI) LIKE :MJ_SYAMEI||'%'");
                command.Add(":MJ_SYAMEI", NoSaysyu);
            }
            if (!string.IsNullOrEmpty(CdTantoSc))
            {
                sql.AppendLine("          AND (P008.CD_STAFF = :CD_STAFF OR T08.CD_JTSTAFF = :CD_STAFF )");
                command.Add(":CD_STAFF", CdTantoSc);
            }
            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("          AND (P008.CD_STAFFTEN = :CD_TENPO OR T08.CD_JTTENPO = :CD_TENPO )");
            }

            sql.AppendLine("      ORDER BY ");
            sql.AppendLine("            CASE WHEN P008.CD_STAFFTEN = :CD_TENPO THEN 0 ");
            sql.AppendLine("                 ELSE 1");
            sql.AppendLine("            END");
            sql.AppendLine("          , T05.DT_KOSIN DESC");
            sql.AppendLine(") ICJ");

            sql.AppendLine("    /* 来店予定情報結合 */");
            sql.AppendLine("    LEFT JOIN");
            sql.AppendLine("    (");
            sql.AppendLine("        SELECT *");
            sql.AppendLine("            FROM");
            sql.AppendLine("                (");
            sql.AppendLine("                    SELECT");
            sql.AppendLine("                          CD_KAISYA");
            sql.AppendLine("                        , CD_TENPO");
            sql.AppendLine("                        , CD_NORIKUSI");
            sql.AppendLine("                        , KB_NOSYASYU");
            sql.AppendLine("                        , CD_NOGYOTAI");
            sql.AppendLine("                        , NO_NOSEIRI");
            sql.AppendLine("                        , TM_YOTEI");
            sql.AppendLine("                        --目的名称の結合");
            sql.AppendLine("                        , LISTAGG(MJ_MOKUP,'/') WITHIN GROUP( order by CD_MOKUTEKI ) MJ_MOKUP_LIST");
            sql.AppendLine("                        ,ROW_NUMBER() OVER( PARTITION BY CD_KAISYA, CD_TENPO, CD_NORIKUSI, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI ORDER BY TM_YOTEI ) ROW_NUM");
            sql.AppendLine("                       FROM    TVWL101T");
            sql.AppendLine("                       WHERE   ");
            sql.AppendLine("                                 CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("                             AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("                             AND DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD')");
            sql.AppendLine("                             AND MJ_MOKUP IS NOT NULL");
            sql.AppendLine("                             AND (KB_DELETE IS NULL");
            sql.AppendLine("                                 OR KB_DELETE = '0')");
            sql.AppendLine("                             --未来店の予約に絞る");
            sql.AppendLine("                             AND (CD_STATUS IS NULL");
            sql.AppendLine("                                 OR CD_STATUS= '01')");
            sql.AppendLine("                       GROUP BY ");
            sql.AppendLine("                              CD_KAISYA, CD_TENPO, ");
            sql.AppendLine("                              CD_NORIKUSI, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI,");
            sql.AppendLine("                              TM_YOTEI");
            sql.AppendLine("                ) ");
            sql.AppendLine("            WHERE ROW_NUM = 1");

            sql.AppendLine("    )T101");
            sql.AppendLine("    ON ");
            sql.AppendLine("             T101.CD_KAISYA = ICJ.CD_KAISYA");
            sql.AppendLine("         AND T101.CD_TENPO = ICJ.CD_TENPO");
            sql.AppendLine("         AND T101.CD_NORIKUSI = ICJ.CD_NORIKUSI");
            sql.AppendLine("         AND T101.KB_NOSYASYU = ICJ.KB_NOSYASYU");
            sql.AppendLine("         AND T101.CD_NOGYOTAI = ICJ.CD_NOGYOTAI");
            sql.AppendLine("         AND T101.NO_NOSEIRI = ICJ.NO_NOSEIRI");


            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 顧客車両情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="okyakuCd">お客様コード</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoListForAi21NoCar(string kaisyaCd, string tenpoCd, string okyakuCd)
        {
            DbCommand command = this.Connection.CreateCommand();

            var sql = @"SELECT
                    /*+ NO_MERGE(AI21) */
                        AI21.*
                        /* 来店予定情報取得 */
                        ,T101.TM_YOTEI    
                        ,T101.MJ_MOKUP_LIST
                    FROM
                    (
                        SELECT
                           T04.CD_KAISYA
                               , :CD_TENPO AS CD_TENPO 
                           , T04.CD_OKYAKU AS CD_DCSTMR 
                           , T05.CD_NORIKUSI 
                           , P044.KJ_RIKUSIM 
                           , T05.KB_NOSYASYU 
                           , T05.CD_NOGYOTAI 
                           , T05.NO_NOSEIRI 
                           , T05.DD_SYODOTOR AS DD_SYOTORO 
                           , T05.MJ_SYAMEI 
                           , T05.MJ_FRAMEKAT 
                           , T05.NO_FRAME 
                           , T05.CD_COLOR AS MJ_COLOR 
                           , P008.CD_STAFF 
                           , M2141.KJ_SYAINMEI AS KJ_TNTSC 
                           , P008.CD_STAFFTEN 
                           , T04.NO_TEL 
                           , T08.NO_KEITAI 
                           , T08.KB_SEIBETU AS KB_SEX 
                           , LTRIM(RTRIM(T04.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(T04.KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM  
                           , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE 
                           , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME 
                           , TRIM(T04.KJ_OKYAKUM1) AS KJ_OKYAKUM1 
                           , TRIM(T04.KJ_OKYAKUM2) AS KJ_OKYAKUM2 
                           , M018.CD_HANKAISY AS CD_HANKAISY 
                           , M018.CD_HANTENPO AS CD_HANTENPO 
                           , M018.KB_SYRYSKBT AS KB_SYRYSKBT 
                           , DECODE(LTRIM(RTRIM(T04.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(T04.KJ_OKYAKUM2,' 　'),' 　'), NVL(LTRIM(RTRIM(M082.MJ_SIYOSYA,' 　'),' 　'), LTRIM(RTRIM(M018.MJ_SIYOSYA,' 　'),' 　')), NULL, NVL(LTRIM(RTRIM(M082.MJ_SIYOSYA,' 　'),' 　'), LTRIM(RTRIM(M018.MJ_SIYOSYA,' 　'),' 　'))) MJ_SIYOSYA 
                           , M201.KJ_TENTANMS KJ_TENPOMEI 
                            /* カラー情報取得 */
                            , Trim(T075.MJ_SYATAISK) AS KJ_COLOR
                         FROM 
                           TBAZ000M@ai21j T04 /* 顧客基本ＤＢ */ 
                           LEFT JOIN TBAZ017M@ai21j T05 /*車両基本ＤＢ*/ 
                             ON T04.CD_KAISYA = T05.CD_KAISYA 
                             AND T04.CD_OKYAKU = T05.CD_OKYAKU 
                           LEFT JOIN TBV0213M@ai21j P044 /*陸支コードDB*/ 
                             ON P044.CD_RIKUSI = T05.CD_NORIKUSI 
                             AND P044.CD_KAISYA = T05.CD_KAISYA 
                           LEFT JOIN  
                             (   
                               SELECT T.CD_KAISYA    
                                    , T.CD_OKYAKU    
                                    , T.CD_STAFFTEN   
                                    , T.CD_STAFF   
                                 FROM    
                                 (   
                                  SELECT UT.CD_KAISYA    
                                       , UT.CD_OKYAKU    
                                       , UT.CD_STAFFTEN , UT.CD_STAFF    
                                       , ROW_NUMBER() OVER (   
                                           PARTITION BY UT.CD_KAISYA    
                                                       , UT.CD_OKYAKU    
                                               ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_TENPO  THEN 0    
                                                               ELSE 1  
                                                          END  
                                                       ,CASE WHEN UT.KB_TANTOBUN = '3' THEN 2 --ＤＵＯ担当
                                                             WHEN UT.KB_TANTOBUN = '5' THEN 3 --レクサス担当
                                                             WHEN UT.KB_TANTOBUN = '1' THEN 4 --主担当
                                                             WHEN UT.KB_TANTOBUN = '4' THEN 5 --Ｕ－Ｃａｒ担当
                                                             WHEN UT.KB_TANTOBUN = '2' THEN 6 --サブ担当
                                                               ELSE 7  
                                                          END  
                                         ) PICK   
                                    FROM TBAZ006M@AI21J UT   
                                   WHERE UT.CD_KAISYA = :CD_KAISYA  
                                 ) T   
                                WHERE T.PICK = 1   
                             )  P008 /* 顧客担当DB */ 
                             ON  T04.CD_KAISYA = P008.CD_KAISYA 
                             AND  T04.CD_OKYAKU = P008.CD_OKYAKU 
                           LEFT JOIN TBV0214M@AI21J M2141 /* 社員DB */ 
                             ON P008.CD_KAISYA = M2141.CD_KAISYA 
                             AND P008.CD_STAFF = M2141.CD_SYAIN 
                           LEFT JOIN TBAZ001M@ai21j T08 /* 顧客付加ＤＢ */ 
                             ON T04.CD_OKYAKU = T08.CD_OKYAKU 
                             AND T04.CD_KAISYA = T08.CD_KAISYA 
                           LEFT JOIN TBAZ018M@AI21J M018 /* 車両付加DB */ 
                             ON T05.CD_KAISYA = M018.CD_KAISYA 
                             AND T05.CD_OKYAKU = M018.CD_OKYAKU 
                             AND T05.CD_NORIKUSI = M018.CD_NORIKUSI 
                             AND T05.KB_NOSYASYU = M018.KB_NOSYASYU 
                             AND T05.CD_NOGYOTAI = M018.CD_NOGYOTAI 
                             AND T05.NO_NOSEIRI = M018.NO_NOSEIRI 
                           LEFT JOIN TBAZ082M@AI21J M082 /* 車検証情報ＤＢ */ 
                             ON T05.CD_KAISYA = M082.CD_KAISYA 
                             AND T05.CD_OKYAKU = M082.CD_OKYAKU 
                             AND T05.CD_NORIKUSI = M082.CD_NORIKUSI 
                             AND T05.KB_NOSYASYU = M082.KB_NOSYASYU 
                             AND T05.CD_NOGYOTAI = M082.CD_NOGYOTAI 
                             AND T05.NO_NOSEIRI = M082.NO_NOSEIRI 
                           LEFT JOIN TBV0201M@AI21J M201 /* 共通店舗DB */ 
                             ON P008.CD_KAISYA = M201.CD_KAISYA 
                             AND P008.CD_STAFFTEN = M201.CD_TENPO 
                            /* カラー情報結合 */
                            LEFT JOIN TBBG075M@AI21J T075
                                  ON T075.CD_KAISYA = :CD_KAISYA
                                  AND T075.CD_SYATAISK = T05.CD_COLOR
                        WHERE
                          T04.CD_KAISYA = :CD_KAISYA
                              AND T04.CD_OKYAKU = :CD_OKYAKU
                    ) AI21
                        /* 来店予定情報結合 */
                        LEFT JOIN
                        (
                            SELECT *
                                FROM
                                    (
                                        SELECT
                                              CD_KAISYA
                                            , CD_TENPO
                                            , CD_OKYAKU
                                            , TM_YOTEI
                                            --目的名称の結合
                                            , LISTAGG(MJ_MOKUP,'/') WITHIN GROUP( order by CD_MOKUTEKI ) MJ_MOKUP_LIST
                                            ,ROW_NUMBER() OVER( PARTITION BY CD_KAISYA, CD_TENPO, CD_OKYAKU ORDER BY TM_YOTEI ) ROW_NUM
                                           FROM    TVWL101T
                                           WHERE   
                                                     CD_KAISYA = :CD_KAISYA
                                                 AND CD_TENPO = :CD_TENPO
                                                 AND DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD')
                                                 AND MJ_MOKUP IS NOT NULL
                                                 AND (KB_DELETE IS NULL
                                                     OR KB_DELETE = '0')
                                                 --未来店の予約に絞る
                                                 AND (CD_STATUS IS NULL
                                                     OR CD_STATUS= '01')
                                           GROUP BY 
                                                  CD_KAISYA, CD_TENPO, 
                                                  CD_OKYAKU,
                                                  TM_YOTEI
                                    ) 
                                WHERE ROW_NUM = 1
                        )T101
                        ON 
                                 T101.CD_KAISYA = AI21.CD_KAISYA
                             AND T101.CD_OKYAKU = AI21.CD_DCSTMR
                ";

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_OKYAKU", okyakuCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 顧客車両情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="okyakuCd">お客様コード</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoListForICJNoCar(string kaisyaCd, string tenpoCd, string okyakuCd)
        {
            DbCommand command = this.Connection.CreateCommand();

            var sql = @"SELECT
                        /*+ NO_MERGE(ICJ) */
                        ICJ.*
                        /* 来店予定情報取得 */
                        ,T101.TM_YOTEI    
                        ,T101.MJ_MOKUP_LIST
                    FROM
                    (
                          SELECT  
                            T04.CD_KAISYA  
                               , :CD_TENPO AS CD_TENPO 
                            , T04.CD_OKYAKU AS CD_DCSTMR  
                            , T05.CD_NORIKUSI  
                            , P044.KJ_RIKUSIM  
                            , T05.KB_NOSYASYU  
                            , T05.CD_NOGYOTAI  
                            , T05.NO_NOSEIRI  
                            , CASE WHEN TRIM(T05.DD_SYOTORO) IS NULL THEN NULL  
                                   ELSE TO_DATE(T05.DD_SYOTORO,'YYYYMMDD')  
                              END AS DD_SYOTORO  
                            , T05.MJ_SYAMEI  
                            , T05.MJ_FRAMEKAT  
                            , T05.NO_FRAME  
                            , T05.CD_COLOR AS MJ_COLOR  
                            , NVL(P008.CD_STAFF, T08.CD_JTSTAFF) AS CD_STAFF  
                            , NVL(P008.KJ_SYAINMEI, M2141J.KJ_SYAINMEI) AS KJ_TNTSC  
                            , P008.CD_STAFFTEN AS CD_STAFFTEN  
                            , T04.NO_TEL  
                            , NVL(T008.NO_KEITAI, T08.NO_KEITAI) AS NO_KEITAI  
                            , T08.KB_SEIBETU AS KB_SEX  
                            , LTRIM(RTRIM(T04.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(T04.KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM  
                            , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE  
                            , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME  
                            , TRIM(T04.KJ_OKYAKUM1) AS KJ_OKYAKUM1  
                            , TRIM(T04.KJ_OKYAKUM2) AS KJ_OKYAKUM2  
                            , M018.CD_HANTENPO AS CD_HANTENPO  
                            , NULL MJ_SIYOSYA 
                            , NVL(P008.KJ_TENTANMS, M201J.KJ_TENTANMS) AS KJ_TENPOMEI  
                            /* カラー情報取得 */
                            , Trim(T075.MJ_SYATAISK) AS KJ_COLOR
                          FROM  
                            TBTEC04G@AI21J T04 /* 顧客管理ＤＢ */  
                            LEFT JOIN TBTEC05G@AI21J T05 /*車両管理ＤＢ*/  
                              ON T04.CD_KAISYA = T05.CD_KAISYA  
                              AND T04.CD_OKYAKU = T05.CD_OKYAKU  
                            LEFT JOIN TBV0213M@AI21J P044 /*陸支コードDB*/  
                              ON P044.CD_RIKUSI = T05.CD_NORIKUSI  
                              AND P044.CD_KAISYA = T05.CD_KAISYA  
                            LEFT JOIN  
                                   (   
                                     SELECT T.CD_KAISYA    
                                          , T.CD_OKYAKU    
                                          , T.CD_STAFFTEN   
                                          , T.CD_STAFF   
                                          , M2141.KJ_SYAINMEI   
                                          , M201.KJ_TENTANMS   
                                       FROM    
                                       (   
                                        SELECT UT.CD_KAISYA    
                                             , UT.CD_OKYAKU    
                                             , UT.CD_STAFFTEN , UT.CD_STAFF    
                                             , ROW_NUMBER() OVER (   
                                                 PARTITION BY UT.CD_KAISYA    
                                                            , UT.CD_OKYAKU    
                                                     ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_TENPO  THEN '0'    
                                                                   ELSE UT.CD_STAFFTEN    
                                                              END    
                                                            , CASE WHEN UT.KB_TANTOBUN = '5'  THEN '0'    
                                                                   ELSE UT.KB_TANTOBUN     
                                                              END    
                                               ) PICK   
                                          FROM TBAZ006M@AI21J UT   
                                         WHERE UT.CD_KAISYA = :CD_KAISYA  
                                       ) T   
                            LEFT JOIN TBV0201M@AI21J M201 /* 共通店舗DB */  
                              ON T.CD_KAISYA = M201.CD_KAISYA  
                              AND T.CD_STAFFTEN = M201.CD_TENPO  
                            LEFT JOIN TBV0214M@AI21J M2141 /* 社員DB */  
                              ON T.CD_KAISYA = M2141.CD_KAISYA  
                              AND T.CD_STAFF = M2141.CD_SYAIN  
                                      WHERE T.PICK = 1   
                                   )  P008 /* 顧客担当DB */ 
                                 ON  T04.CD_KAISYA = P008.CD_KAISYA 
                                AND  T04.CD_OKYAKU = P008.CD_OKYAKU 
                            LEFT JOIN TBAZ001M@AI21J T008 /* 顧客付加ＤＢ */  
                              ON T04.CD_OKYAKU = T008.CD_OKYAKU  
                             AND T04.CD_KAISYA = T008.CD_KAISYA  
                            LEFT JOIN TBTEC08G@AI21J T08 /* Ｊ顧客付加ＤＢ */  
                              ON T04.CD_OKYAKU = T08.CD_OKYAKU  
                              AND T04.CD_KAISYA = T08.CD_KAISYA  
                            LEFT JOIN TBV0214M@AI21J M2141J /* 社員DB */  
                              ON T08.CD_KAISYA = M2141J.CD_KAISYA  
                              AND T08.CD_JTSTAFF = M2141J.CD_SYAIN  
                            LEFT JOIN TBAZ018M@AI21J M018 /* 車両付加DB */  
                              ON T05.CD_KAISYA = M018.CD_KAISYA  
                              AND T05.CD_OKYAKU = M018.CD_OKYAKU  
                              AND T05.CD_NORIKUSI = M018.CD_NORIKUSI 
                              AND T05.KB_NOSYASYU = M018.KB_NOSYASYU 
                              AND T05.CD_NOGYOTAI = M018.CD_NOGYOTAI 
                              AND T05.NO_NOSEIRI = M018.NO_NOSEIRI  
                            LEFT JOIN TBV0201M@AI21J M201J /* 共通店舗DB */  
                              ON T08.CD_KAISYA = M201J.CD_KAISYA  
                              AND T08.CD_JTTENPO = M201J.CD_TENPO  
                            /* カラー情報結合 */
                            LEFT JOIN TBBG075M@AI21J T075
                                  ON T075.CD_KAISYA = :CD_KAISYA
                                  AND T075.CD_SYATAISK = T05.CD_COLOR
                         WHERE 
                           T04.CD_KAISYA = :CD_KAISYA 
                              AND T04.CD_OKYAKU = :CD_OKYAKU
                          ORDER BY 
                                CASE WHEN P008.CD_STAFFTEN = :CD_TENPO THEN 0 
                                     ELSE 1
                                END
                              , T04.DT_KOSIN DESC
                    ) ICJ
                        /* 来店予定情報結合 */
                        LEFT JOIN
                        (
                            SELECT *
                                FROM
                                    (
                                        SELECT
                                              CD_KAISYA
                                            , CD_TENPO
                                            , CD_OKYAKU
                                            , TM_YOTEI
                                            --目的名称の結合
                                            , LISTAGG(MJ_MOKUP,'/') WITHIN GROUP( order by CD_MOKUTEKI ) MJ_MOKUP_LIST
                                            ,ROW_NUMBER() OVER( PARTITION BY CD_KAISYA, CD_TENPO, CD_OKYAKU ORDER BY TM_YOTEI ) ROW_NUM
                                           FROM    TVWL101T
                                           WHERE   
                                                     CD_KAISYA = :CD_KAISYA
                                                 AND CD_TENPO = :CD_TENPO
                                                 AND DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD')
                                                 AND MJ_MOKUP IS NOT NULL
                                                 AND (KB_DELETE IS NULL
                                                     OR KB_DELETE = '0')
                                                 --未来店の予約に絞る
                                                 AND (CD_STATUS IS NULL
                                                     OR CD_STATUS= '01')
                                           GROUP BY 
                                                  CD_KAISYA, CD_TENPO, 
                                                  CD_OKYAKU,
                                                  TM_YOTEI
                                    ) 
                                WHERE ROW_NUM = 1
                        )T101
                        ON 
                                 T101.CD_KAISYA = ICJ.CD_KAISYA
                             AND T101.CD_OKYAKU = ICJ.CD_DCSTMR
                ";

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_OKYAKU", okyakuCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// ai21・i-CROP-Jの顧客車両情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="rikushiCd">登録NO陸支コード</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="KnOkyakuse">お客姓カナ</param>
        /// <param name="KnOkyakume">お客名カナ</param>
        /// <param name="KjOkyakum">お客名漢字</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="NoSaysyu">車種</param>
        /// <param name="CdTantoSc">担当SC</param>
        /// <param name="CdDcstmr">基幹顧客ID</param>
        /// <param name="searchPattern">検索方式</param>
        /// <param name="allStoreFlg">全店舗フラグ</param>
        /// <returns>顧客車両情報</returns>
        public DataTable GetCarAndCostomerInfoListForAi21ICJ(string kaisyaCd, string tenpoCd, string rikusimKj,
            string rikushiCd, string noSyasyuKb, string noGyotaiCd, string noSeiriNo,
            string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel,
            string NoSaysyu, string CdTantoSc, string CdDcstmr,  string allStoreFlg = "1")
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT ");
            sql.AppendLine("    /*+ NO_MERGE(Ai21ICJ) */ ");
            sql.AppendLine("    Ai21ICJ.* ");
            sql.AppendLine("    /* 来店予定情報取得 */ ");
            sql.AppendLine("    ,T101.TM_YOTEI ");
            sql.AppendLine("    ,T101.MJ_MOKUP_LIST ");
            sql.AppendLine("FROM ");
            sql.AppendLine("( ");
            sql.AppendLine("      SELECT  ");

            // お客様名-漢字の絞込がある場合のみ、ヒント句を追加
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("        /*+ ORDERED */ ");
            }

            sql.AppendLine("        T04.CD_KAISYA  ");
            sql.AppendLine("           , :CD_TENPO AS CD_TENPO ");
            sql.AppendLine("        , T04.CD_OKYAKU AS CD_DCSTMR  ");
            sql.AppendLine("        , T05.CD_NORIKUSI  ");
            sql.AppendLine("        , P044.KJ_RIKUSIM  ");
            sql.AppendLine("        , T05.KB_NOSYASYU  ");
            sql.AppendLine("        , T05.CD_NOGYOTAI  ");
            sql.AppendLine("        , T05.NO_NOSEIRI  ");
            sql.AppendLine("        , T05.MJ_SYAMEI  ");
            sql.AppendLine("        , T05.CD_COLOR AS MJ_COLOR  ");
            sql.AppendLine("        , NVL(P008.CD_STAFF, T08.CD_JTSTAFF) AS CD_STAFF  ");
            sql.AppendLine("        , NVL(P008.KJ_SYAINMEI, M2141J.KJ_SYAINMEI) AS KJ_TNTSC  ");
            sql.AppendLine("        , P008.CD_STAFFTEN AS CD_STAFFTEN  ");
            sql.AppendLine("        , T04.NO_TEL  ");
            sql.AppendLine("        , LTRIM(RTRIM(T04.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(T04.KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM  ");
            sql.AppendLine("        , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE  ");
            sql.AppendLine("        , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME  ");
            sql.AppendLine("        , NULL MJ_SIYOSYA ");
            sql.AppendLine("        , NVL(P008.KJ_TENTANMS, M201J.KJ_TENTANMS) AS KJ_TENPOMEI  ");
            sql.AppendLine("        /* カラー情報取得 */");
            sql.AppendLine("        , Trim(T075.MJ_SYATAISK) AS KJ_COLOR");
            sql.AppendLine("        , NVL(T05.DT_KOSIN, T04.DT_KOSIN) AS DT_KOSIN");
            sql.AppendLine("      FROM  ");
            sql.AppendLine("      (   ");
            sql.AppendLine("        SELECT T.CD_KAISYA    ");
            sql.AppendLine("             , T.CD_OKYAKU    ");
            sql.AppendLine("             , T.CD_STAFF   ");
            sql.AppendLine("             , T.CD_STAFFTEN   ");
            sql.AppendLine("             , M2141.KJ_SYAINMEI   ");
            sql.AppendLine("             , M201.KJ_TENTANMS   ");
            sql.AppendLine("          FROM    ");
            sql.AppendLine("          (   ");
            sql.AppendLine("           SELECT UT.CD_KAISYA ");
            sql.AppendLine("                , UT.CD_OKYAKU ");
            sql.AppendLine("                , UT.CD_STAFF ");
            sql.AppendLine("                , UT.CD_STAFFTEN ");
            sql.AppendLine("                , ROW_NUMBER() OVER (   ");
            sql.AppendLine("                    PARTITION BY UT.CD_KAISYA    ");
            sql.AppendLine("                               , UT.CD_OKYAKU    ");
            sql.AppendLine("                        ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_TENPO  THEN '0'    ");
            sql.AppendLine("                                      ELSE UT.CD_STAFFTEN    ");
            sql.AppendLine("                                 END    ");
            sql.AppendLine("                               , CASE WHEN UT.KB_TANTOBUN = '5'  THEN '0'    ");
            sql.AppendLine("                                      ELSE UT.KB_TANTOBUN     ");
            sql.AppendLine("                                 END    ");
            sql.AppendLine("                  ) PICK   ");
            sql.AppendLine("           FROM TBAZ006M@AI21J UT");
            sql.AppendLine("           WHERE EXISTS ( ");
            sql.AppendLine("               SELECT 1 ");
            sql.AppendLine("               FROM ");
            sql.AppendLine("                   TBTEC04G@AI21J T04 /* 顧客管理ＤＢ */ ");

            // お客様名-漢字の絞込がある場合のみ車両付加DBで絞込みをするため、テーブル結合を追加
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("               LEFT JOIN TBAZ018M@AI21J M018 /* 車両付加DB */ ");
                sql.AppendLine("                   ON T04.CD_KAISYA = M018.CD_KAISYA ");
                sql.AppendLine("                   AND T04.CD_OKYAKU = M018.CD_OKYAKU ");
            }

            sql.AppendLine("               WHERE ");
            sql.AppendLine("                   T04.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("                   AND T04.CD_KAISYA = UT.CD_KAISYA ");
            sql.AppendLine("                   AND T04.CD_OKYAKU = UT.CD_OKYAKU ");

            // 自店舗検索の場合は店舗コードで絞込
            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("                   AND UT.CD_STAFFTEN = :CD_TENPO ");
            }

            // お客様名-姓カナの絞込
            if (!string.IsNullOrEmpty(KnOkyakuse))
            {
                    sql.AppendLine("              AND (T04.KN_ASYUKUME LIKE :KN_OKYAKUSE ||'%') ");
                
                command.Add(":KN_OKYAKUSE", KnOkyakuse);
            }

            // お客様名-名カナの絞込
            if (!string.IsNullOrEmpty(KnOkyakume))
            {

                    sql.AppendLine("              AND (T04.KN_OKYAKUME LIKE :KN_OKYAKUME ||'%') ");
                
                command.Add(":KN_OKYAKUME", KnOkyakume);
            }

            // 電話番号下4桁の絞込
            if (!string.IsNullOrEmpty(NoTel))
            {
                sql.AppendLine("                   AND T04.NO_KEYTEL4 = :NO_TEL");
                command.Add(":NO_TEL", NoTel);
            }

            // お客様名-漢字の絞込
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                    sql.AppendLine("              AND (TRIM(T04.KJ_OKYAKUM1) || ' ' || TRIM(T04.KJ_OKYAKUM2) LIKE :KJ_OKYAKUM ||'%' ");
                    sql.AppendLine("              OR TRIM(M018.MJ_SIYOSYA) LIKE :KJ_OKYAKUM ||'%') ");
                command.Add(":KJ_OKYAKUM", KjOkyakum);
            }

            sql.AppendLine("           ) ");
            sql.AppendLine("          ) T ");
            sql.AppendLine("          LEFT JOIN TBV0201M@AI21J M201 /* 共通店舗DB */  ");
            sql.AppendLine("            ON T.CD_KAISYA = M201.CD_KAISYA  ");
            sql.AppendLine("            AND T.CD_STAFFTEN = M201.CD_TENPO  ");
            sql.AppendLine("          LEFT JOIN TBV0214M@AI21J M2141 /* 社員DB */  ");
            sql.AppendLine("            ON T.CD_KAISYA = M2141.CD_KAISYA  ");
            sql.AppendLine("            AND T.CD_STAFF = M2141.CD_SYAIN  ");
            sql.AppendLine("            WHERE T.PICK = 1   ");
            sql.AppendLine("          UNION ALL");
            sql.AppendLine("          SELECT ");
            sql.AppendLine("              T04.CD_KAISYA ");
            sql.AppendLine("            , T04.CD_OKYAKU ");
            sql.AppendLine("            , T08.CD_JTSTAFF ");
            sql.AppendLine("            , T08.CD_JTTENPO ");
            sql.AppendLine("            , NULL    ");
            sql.AppendLine("            , NULL ");
            sql.AppendLine("          FROM  TBTEC04G@AI21J T04 /* 顧客管理ＤＢ */ ");

            // お客様名-漢字の絞込がある場合のみ車両付加DBで絞込みをするため、テーブル結合を追加
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("          LEFT JOIN TBAZ018M@AI21J M018 /* 車両付加DB */ ");
                sql.AppendLine("              ON T04.CD_KAISYA = M018.CD_KAISYA ");
                sql.AppendLine("              AND T04.CD_OKYAKU = M018.CD_OKYAKU ");
            }
            sql.AppendLine("          INNER JOIN TBTEC08G@AI21J T08 /* Ｊ顧客付加ＤＢ */ ");
            sql.AppendLine("              ON T04.CD_OKYAKU = T08.CD_OKYAKU   ");
            sql.AppendLine("              AND T04.CD_KAISYA = T08.CD_KAISYA  ");
            sql.AppendLine("          WHERE  ");
            sql.AppendLine("              T04.CD_KAISYA = :CD_KAISYA ");

            // 自店舗検索の場合は店舗コードで絞込
            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("              AND T08.CD_JTTENPO = :CD_TENPO ");
            }

            // お客様名-姓カナの絞込
            if (!string.IsNullOrEmpty(KnOkyakuse))
            {
                    sql.AppendLine("              AND (T04.KN_ASYUKUME LIKE :KN_OKYAKUSE ||'%') ");

                command.Add(":KN_OKYAKUSE", KnOkyakuse);
            }

            // お客様名-名カナの絞込
            if (!string.IsNullOrEmpty(KnOkyakume))
            {
                    sql.AppendLine("              AND (T04.KN_OKYAKUME LIKE :KN_OKYAKUME ||'%') ");
                command.Add(":KN_OKYAKUME", KnOkyakume);
            }

            // 電話番号下4桁の絞込
            if (!string.IsNullOrEmpty(NoTel))
            {
                sql.AppendLine("              AND T04.NO_KEYTEL4 = :NO_TEL");
                command.Add(":NO_TEL", NoTel);
            }

            // お客様名-漢字の絞込
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("              AND (TRIM(T04.KJ_OKYAKUM1) || ' ' || TRIM(T04.KJ_OKYAKUM2) LIKE :KJ_OKYAKUM ||'%' ");
                sql.AppendLine("              OR TRIM(M018.MJ_SIYOSYA) LIKE :KJ_OKYAKUM ||'%') ");

                command.Add(":KJ_OKYAKUM", KjOkyakum);
            }
            // 登録NO陸支コードの絞込
            if (!string.IsNullOrEmpty(rikusimKj))
            {
                sql.AppendLine("       AND T05.CD_NORIKUSI = :CD_NORIKUSI ");
                command.Add(":CD_NORIKUSI", rikushiCd.PadRight(5));
            }

            // 登録NO車種区分の絞込
            if (!string.IsNullOrEmpty(noSyasyuKb))
            {
                sql.AppendLine("       AND T05.KB_NOSYASYU = :KB_NOSYASYU ");
                // 登録NO車種区分(右半角スペース埋め)
                string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
                command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            }

            // 登録NO業態コードの絞込
            if (!string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("       AND T05.CD_NOGYOTAI = :CD_NOGYOTAI ");
                // 登録NO業態コード(半角カナ変換)
                string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            }

            // 登録NO整理番号の絞込
            if (!string.IsNullOrEmpty(noSeiriNo))
            {
                sql.AppendLine("       AND T05.NO_NOSEIRI = :NO_NOSEIRI ");
                // 登録NO整理番号(左0埋め)
                string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');
                command.Add(":NO_NOSEIRI", keyNoSeiriNo);
            }

            // 担当SCの絞込
            if (!string.IsNullOrEmpty(CdTantoSc))
            {
                sql.AppendLine("       AND (P008.CD_STAFF = :CD_STAFF OR T08.CD_JTSTAFF = :CD_STAFF) ");
                command.Add(":CD_STAFF", CdTantoSc);
            }

            // 車種名の絞込
            if (!string.IsNullOrEmpty(NoSaysyu))
            {
                sql.AppendLine("       AND TRIM(T05.MJ_SYAMEI) LIKE :MJ_SYAMEI||'%' ");
                command.Add(":MJ_SYAMEI", NoSaysyu);
            }

            // 自店舗検索の場合は店舗コードで絞込
            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("          AND (P008.CD_STAFFTEN = :CD_TENPO OR T08.CD_JTTENPO = :CD_TENPO )");
            }

            sql.AppendLine("      ORDER BY ");
            sql.AppendLine("            CASE WHEN P008.CD_STAFFTEN = :CD_TENPO THEN 0 ");
            sql.AppendLine("                 ELSE 1 ");
            sql.AppendLine("            END ");
            sql.AppendLine("          , T05.DT_KOSIN DESC ");
            sql.AppendLine(") Ai21ICJ ");
            sql.AppendLine("/* 来店予定情報結合 */ ");
            sql.AppendLine("LEFT JOIN ");
            sql.AppendLine("( ");
            sql.AppendLine("    SELECT * ");
            sql.AppendLine("    FROM ");
            sql.AppendLine("    ( ");
            sql.AppendLine("     SELECT");
            sql.AppendLine("         CD_KAISYA");
            sql.AppendLine("       , CD_TENPO");
            sql.AppendLine("       , CD_NORIKUSI");
            sql.AppendLine("       , KB_NOSYASYU");
            sql.AppendLine("       , CD_NOGYOTAI");
            sql.AppendLine("       , NO_NOSEIRI");
            sql.AppendLine("       , NULL AS CD_OKYAKU");
            sql.AppendLine("       , TM_YOTEI");
            sql.AppendLine("       --目的名称の結合");
            sql.AppendLine("       , LISTAGG(MJ_MOKUP,'/') WITHIN GROUP( order by CD_MOKUTEKI ) MJ_MOKUP_LIST");
            sql.AppendLine("       ,ROW_NUMBER() OVER( PARTITION BY CD_KAISYA, CD_TENPO, CD_NORIKUSI, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI ORDER BY TM_YOTEI ) ROW_NUM");
            sql.AppendLine("     FROM TVWL101T ");
            sql.AppendLine("     WHERE   ");
            sql.AppendLine("         CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("         AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("         AND DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD')");
            sql.AppendLine("         AND MJ_MOKUP IS NOT NULL");
            sql.AppendLine("         AND (KB_DELETE IS NULL");
            sql.AppendLine("              OR KB_DELETE = '0')");
            sql.AppendLine("         --未来店の予約に絞る");
            sql.AppendLine("         AND (CD_STATUS IS NULL");
            sql.AppendLine("         OR CD_STATUS= '01')");
            sql.AppendLine("         AND CD_NORIKUSI IS NOT NULL");
            sql.AppendLine("     GROUP BY ");
            sql.AppendLine("         CD_KAISYA, CD_TENPO, ");
            sql.AppendLine("         CD_NORIKUSI, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI,");
            sql.AppendLine("         TM_YOTEI");
            sql.AppendLine("    ) ");
            sql.AppendLine("    WHERE ROW_NUM = 1");
            sql.AppendLine("    UNION ALL");
            sql.AppendLine("    SELECT *");
            sql.AppendLine("        FROM");
            sql.AppendLine("            (");
            sql.AppendLine("                SELECT");
            sql.AppendLine("                    CD_KAISYA");
            sql.AppendLine("                  , CD_TENPO");
            sql.AppendLine("                  , NULL AS CD_NORIKUSI");
            sql.AppendLine("                  , NULL AS KB_NOSYASYU");
            sql.AppendLine("                  , NULL AS CD_NOGYOTAI");
            sql.AppendLine("                  , NULL AS NO_NOSEIRI");
            sql.AppendLine("                  , CD_OKYAKU");
            sql.AppendLine("                  , TM_YOTEI");
            sql.AppendLine("                  , LISTAGG(MJ_MOKUP,'/') WITHIN GROUP( order by CD_MOKUTEKI ) MOCK_UP_LIST");
            sql.AppendLine("                  , ROW_NUMBER() OVER( PARTITION BY CD_KAISYA, CD_TENPO, CD_OKYAKU ORDER BY TM_YOTEI ) ROW_NUM");
            sql.AppendLine("                    FROM TVWL101T");
            sql.AppendLine("                    WHERE");
            sql.AppendLine("                        CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("                        AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("                        AND DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD')");
            sql.AppendLine("                        AND MJ_MOKUP IS NOT NULL");
            sql.AppendLine("                        AND (KB_DELETE IS NULL");
            sql.AppendLine("                            OR KB_DELETE = '0')");
            sql.AppendLine("                        AND (CD_STATUS IS NULL ");
            sql.AppendLine("                            OR CD_STATUS = '01')");
            sql.AppendLine("                        AND CD_NORIKUSI IS NULL");
            sql.AppendLine("                    GROUP BY");
            sql.AppendLine("                        CD_KAISYA, CD_TENPO, CD_OKYAKU, TM_YOTEI");
            sql.AppendLine("            )");
            sql.AppendLine("        WHERE ROW_NUM = 1");
            sql.AppendLine(") T101");
            sql.AppendLine("ON ");
            sql.AppendLine("    T101.CD_KAISYA = Ai21ICJ.CD_KAISYA");
            sql.AppendLine("    AND T101.CD_TENPO = Ai21ICJ.CD_TENPO");
            sql.AppendLine("    AND NVL(T101.CD_NORIKUSI, T101.CD_OKYAKU) = NVL(Ai21ICJ.CD_NORIKUSI,Ai21ICJ.CD_DCSTMR)");
            sql.AppendLine("    AND NVL(T101.KB_NOSYASYU,'0') = NVL(Ai21ICJ.KB_NOSYASYU,'0')");
            sql.AppendLine("    AND NVL(TRIM(T101.CD_NOGYOTAI),'0') = NVL(Ai21ICJ.CD_NOGYOTAI,'0')");
            sql.AppendLine("    AND NVL(T101.NO_NOSEIRI,'0') = NVL(Ai21ICJ.NO_NOSEIRI,'0')");
            sql.AppendLine(" ORDER BY DECODE(SUBSTR(Ai21ICJ.CD_DCSTMR,1 , 1), 'J', 2, 1), ");
            sql.AppendLine("    Ai21ICJ.DT_KOSIN DESC ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        public DataTable GetCarAndCostomerInfoListForAi21Search(string kaisyaCd, string tenpoCd, string rikusimKj,
           string rikushiCd, string noSyasyuKb, string noGyotaiCd, string noSeiriNo,
           string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel,
           string NoSaysyu, string CdTantoSc, string CdDcstmr, string allStoreFlg = "1")
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine("/*+ NO_MERGE(AI21) */");
            sql.AppendLine("    AI21.*");

            sql.AppendLine("    /* 来店予定情報取得 */");
            sql.AppendLine("    ,T101.TM_YOTEI    ");
            sql.AppendLine("    ,T101.MJ_MOKUP_LIST");
            sql.AppendLine("FROM");
            sql.AppendLine("(");
            sql.AppendLine("    SELECT");
            sql.AppendLine("       T04.CD_KAISYA");
            sql.AppendLine("           , :CD_TENPO AS CD_TENPO ");
            sql.AppendLine("       , T04.CD_OKYAKU AS CD_DCSTMR ");
            sql.AppendLine("       , T05.CD_NORIKUSI ");
            sql.AppendLine("       , P044.KJ_RIKUSIM ");
            sql.AppendLine("       , T05.KB_NOSYASYU ");
            sql.AppendLine("       , T05.CD_NOGYOTAI ");
            sql.AppendLine("       , T05.NO_NOSEIRI ");
            sql.AppendLine("       , T05.MJ_SYAMEI ");
            sql.AppendLine("       , T05.CD_COLOR AS MJ_COLOR ");
            sql.AppendLine("       , P008.CD_STAFF ");
            sql.AppendLine("       , M2141.KJ_SYAINMEI AS KJ_TNTSC ");
            sql.AppendLine("       , P008.CD_STAFFTEN ");
            sql.AppendLine("       , T04.NO_TEL ");
            sql.AppendLine("       , LTRIM(RTRIM(T04.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(T04.KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM  ");
            sql.AppendLine("       , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE ");
            sql.AppendLine("       , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME ");
            sql.AppendLine("       , NULL  MJ_SIYOSYA  ");
            sql.AppendLine("       , M201.KJ_TENTANMS KJ_TENPOMEI ");
            sql.AppendLine("       , Trim(T075.MJ_SYATAISK) AS KJ_COLOR ");
            sql.AppendLine("        /* カラー情報取得 */");
            sql.AppendLine("        , NVL(T05.DT_KOSIN, T04.DT_KOSIN) AS DT_KOSIN");

            sql.AppendLine("     FROM ");
            sql.AppendLine("       TBAZ000M@ai21j T04 /* 顧客基本ＤＢ */ ");
            sql.AppendLine("       LEFT JOIN TBAZ017M@ai21j T05 /*車両基本ＤＢ*/ ");
            sql.AppendLine("         ON T04.CD_KAISYA = T05.CD_KAISYA ");
            sql.AppendLine("         AND T04.CD_OKYAKU = T05.CD_OKYAKU ");
            sql.AppendLine("        LEFT JOIN TBV0213M@ai21j P044 /*陸支コードDB*/ ");
            sql.AppendLine("         ON P044.CD_RIKUSI = T05.CD_NORIKUSI ");
            sql.AppendLine("         AND P044.CD_KAISYA = T05.CD_KAISYA ");
            sql.AppendLine("       LEFT JOIN  ");
            sql.AppendLine("         (   ");
            sql.AppendLine("           SELECT T.CD_KAISYA    ");
            sql.AppendLine("                , T.CD_OKYAKU    ");
            sql.AppendLine("                , T.CD_STAFFTEN   ");
            sql.AppendLine("                , T.CD_STAFF   ");
            sql.AppendLine("             FROM    ");
            sql.AppendLine("             (   ");
            sql.AppendLine("              SELECT UT.CD_KAISYA    ");
            sql.AppendLine("                   , UT.CD_OKYAKU    ");
            sql.AppendLine("                   , UT.CD_STAFFTEN , UT.CD_STAFF    ");
            sql.AppendLine("                   , ROW_NUMBER() OVER (   ");
            sql.AppendLine("                       PARTITION BY UT.CD_KAISYA    ");
            sql.AppendLine("                                   , UT.CD_OKYAKU    ");
            sql.AppendLine("                           ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_TENPO  THEN '0'    ");
            sql.AppendLine("                                           ELSE UT.CD_STAFFTEN      ");
            sql.AppendLine("                                      END  ");
            sql.AppendLine("                                   ,CASE WHEN UT.KB_TANTOBUN = '5'  THEN '0'  ");
            sql.AppendLine("                                           ELSE UT.KB_TANTOBUN  ");
            sql.AppendLine("                                      END  ");
            sql.AppendLine("                     ) PICK   ");
            sql.AppendLine("                FROM TBAZ006M@AI21J UT   ");
            sql.AppendLine("               WHERE UT.CD_KAISYA = :CD_KAISYA  ");

            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("               AND UT.CD_STAFFTEN = :CD_TENPO");
            }

            sql.AppendLine("             ) T   ");
            sql.AppendLine("            WHERE T.PICK = 1   ");
            sql.AppendLine("         )  P008 /* 顧客担当DB */ ");
            sql.AppendLine("         ON  T04.CD_KAISYA = P008.CD_KAISYA ");
            sql.AppendLine("         AND  T04.CD_OKYAKU = P008.CD_OKYAKU ");
            sql.AppendLine("       LEFT JOIN TBV0214M@AI21J M2141 /* 社員DB */ ");
            sql.AppendLine("         ON P008.CD_KAISYA = M2141.CD_KAISYA ");
            sql.AppendLine("         AND P008.CD_STAFF = M2141.CD_SYAIN ");
            sql.AppendLine("       LEFT JOIN TBAZ001M@ai21j T08 /* 顧客付加ＤＢ */ ");
            sql.AppendLine("         ON T04.CD_OKYAKU = T08.CD_OKYAKU ");
            sql.AppendLine("         AND T04.CD_KAISYA = T08.CD_KAISYA ");
            sql.AppendLine("       LEFT JOIN TBV0201M@AI21J M201 /* 共通店舗DB */ ");
            sql.AppendLine("         ON P008.CD_KAISYA = M201.CD_KAISYA ");
            sql.AppendLine("         AND P008.CD_STAFFTEN = M201.CD_TENPO ");

            sql.AppendLine("        /* カラー情報結合 */");
            sql.AppendLine("        LEFT JOIN TBBG075M@AI21J T075");
            sql.AppendLine("              ON T075.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("              AND T075.CD_SYATAISK = T05.CD_COLOR");
            //「漢字氏名」の条件指定がある場合のみ、以下の結合を追加
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("      LEFT JOIN TBAZ018M@AI21J M018 /* 車両付加DB */  ");
                sql.AppendLine("          ON T05.CD_KAISYA = M018.CD_KAISYA  ");
                sql.AppendLine("          AND T05.CD_OKYAKU = M018.CD_OKYAKU  ");
                sql.AppendLine("          AND T05.CD_NORIKUSI = M018.CD_NORIKUSI ");
                sql.AppendLine("          AND T05.KB_NOSYASYU = M018.KB_NOSYASYU ");
                sql.AppendLine("          AND T05.CD_NOGYOTAI = M018.CD_NOGYOTAI ");
                sql.AppendLine("          AND T05.NO_NOSEIRI = M018.NO_NOSEIRI  ");
            }
            sql.AppendLine("    WHERE");
            sql.AppendLine("      T04.CD_KAISYA = :CD_KAISYA");
            //登録ナンバー(陸支名)、登録ナンバー(車種区分)、登録NO整理番号、登録NO業態コードのいずれかに条件指定がある場合のみ
            if (!string.IsNullOrEmpty(rikusimKj)
                || !string.IsNullOrEmpty(noSyasyuKb)
                || !string.IsNullOrEmpty(noSeiriNo)
                || !string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("       AND T05.CD_KAISYA = :CD_KAISYA ");
            }

            if (!string.IsNullOrEmpty(KnOkyakuse) || !string.IsNullOrEmpty(KnOkyakume))
            {
                string KnOkyaku_zen = "";
                string KnOkyaku_han = "";
                if (!string.IsNullOrEmpty(KnOkyakuse))
                {
                    string KnOkyakuse_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse, Microsoft.VisualBasic.VbStrConv.Wide, 0x411);
                    string KnOkyakuse_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse, Microsoft.VisualBasic.VbStrConv.Narrow, 0x411);
                    KnOkyaku_zen += KnOkyakuse_zen;
                    KnOkyaku_han += KnOkyakuse_han;
                }
                if (!string.IsNullOrEmpty(KnOkyakume))
                {
                    string KnOkyakume_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                            Microsoft.VisualBasic.VbStrConv.Wide,
                            0x411);
                    string KnOkyakume_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                                Microsoft.VisualBasic.VbStrConv.Narrow,
                                0x411);
                    KnOkyaku_zen += KnOkyakume_zen;
                    KnOkyaku_han += KnOkyakume_zen;
                }
                sql.AppendLine("          AND (TRIM(T04.KN_OKYAKUSE) ||''||TRIM(T04.KN_OKYAKUME)  LIKE :KN_OKYAKU ||'%' ");
                sql.AppendLine("              OR (TRIM(T04.KN_OKYAKUSE) ||''||TRIM(T04.KN_OKYAKUME)) LIKE :KN_OKYAKU_HAN ||'%') ");
                // おもてなし-1123 sh.ka 2019/09/19 END

                command.Add(":KN_OKYAKU", KnOkyaku_zen.Trim());

                command.Add(":KN_OKYAKU_HAN", KnOkyaku_han.Trim());
            }
            // 電話番号の絞込
            if (!string.IsNullOrEmpty(NoTel))
            {
                sql.AppendLine("              AND TRIM(T04.NO_TEL) = :NO_TEL");
                command.Add(":NO_TEL", NoTel.Trim());
            }
            // 登録NO陸支コードの絞込
            if (!string.IsNullOrEmpty(rikusimKj))
            {
                sql.AppendLine("       AND T05.CD_NORIKUSI = :CD_NORIKUSI ");
                command.Add(":CD_NORIKUSI", rikushiCd.PadRight(5));
            }

            // 登録NO車種区分の絞込
            if (!string.IsNullOrEmpty(noSyasyuKb))
            {
                sql.AppendLine("       AND T05.KB_NOSYASYU = :KB_NOSYASYU ");
                // 登録NO車種区分(右半角スペース埋め)
                string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
                command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            }

            // 登録NO業態コードの絞込
            if (!string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("       AND T05.CD_NOGYOTAI = :CD_NOGYOTAI ");
                // 登録NO業態コード(半角カナ変換)
                string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            }

            // 登録NO整理番号の絞込
            if (!string.IsNullOrEmpty(noSeiriNo))
            {
                sql.AppendLine("       AND T05.NO_NOSEIRI = :NO_NOSEIRI ");
                // 登録NO整理番号(左0埋め)
                string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');
                command.Add(":NO_NOSEIRI", keyNoSeiriNo);
            }

            // 担当SCの絞込
            if (!string.IsNullOrEmpty(CdTantoSc))
            {
                sql.AppendLine("       AND P008.CD_STAFF = :CD_STAFF ");
                command.Add(":CD_STAFF", CdTantoSc);
            }

            // お客様名-漢字の絞込
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("              AND (TRIM(T04.KJ_OKYAKUM1) || ' ' || TRIM(T04.KJ_OKYAKUM2) LIKE :KJ_OKYAKUM ||'%' ");
                sql.AppendLine("              OR TRIM(M018.MJ_SIYOSYA) LIKE :KJ_OKYAKUM ||'%') ");

                command.Add(":KJ_OKYAKUM", KjOkyakum);
            }

            // 車種名の絞込
            if (!string.IsNullOrEmpty(NoSaysyu))
            {
                sql.AppendLine("       AND TRIM(T05.MJ_SYAMEI) LIKE :MJ_SYAMEI||'%' ");
                command.Add(":MJ_SYAMEI", NoSaysyu);
            }
            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("          AND P008.CD_STAFFTEN = :CD_TENPO");
            }
            sql.AppendLine(") AI21");
            sql.AppendLine("/* 来店予定情報結合 */ ");
            sql.AppendLine("LEFT JOIN ");
            sql.AppendLine("( ");
            sql.AppendLine("    SELECT * ");
            sql.AppendLine("    FROM ");
            sql.AppendLine("    ( ");
            sql.AppendLine("     SELECT");
            sql.AppendLine("         CD_KAISYA");
            sql.AppendLine("       , CD_TENPO");
            sql.AppendLine("       , CD_NORIKUSI");
            sql.AppendLine("       , KB_NOSYASYU");
            sql.AppendLine("       , CD_NOGYOTAI");
            sql.AppendLine("       , NO_NOSEIRI");
            sql.AppendLine("       , NULL AS CD_OKYAKU");
            sql.AppendLine("       , TM_YOTEI");
            sql.AppendLine("       --目的名称の結合");
            sql.AppendLine("       , LISTAGG(MJ_MOKUP,'/') WITHIN GROUP( order by CD_MOKUTEKI ) MJ_MOKUP_LIST");
            sql.AppendLine("       ,ROW_NUMBER() OVER( PARTITION BY CD_KAISYA, CD_TENPO, CD_NORIKUSI, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI ORDER BY TM_YOTEI ) ROW_NUM");
            sql.AppendLine("     FROM TVWL101T ");
            sql.AppendLine("     WHERE   ");
            sql.AppendLine("         CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("         AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("         AND DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD')");
            sql.AppendLine("         AND MJ_MOKUP IS NOT NULL");
            sql.AppendLine("         AND (KB_DELETE IS NULL");
            sql.AppendLine("              OR KB_DELETE = '0')");
            sql.AppendLine("         --未来店の予約に絞る");
            sql.AppendLine("         AND (CD_STATUS IS NULL");
            sql.AppendLine("         OR CD_STATUS= '01')");
            sql.AppendLine("         AND CD_NORIKUSI IS NOT NULL");
            sql.AppendLine("     GROUP BY ");
            sql.AppendLine("         CD_KAISYA, CD_TENPO, ");
            sql.AppendLine("         CD_NORIKUSI, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI,");
            sql.AppendLine("         TM_YOTEI");
            sql.AppendLine("    ) ");
            sql.AppendLine("    WHERE ROW_NUM = 1");
            sql.AppendLine("    UNION ALL");
            sql.AppendLine("    SELECT *");
            sql.AppendLine("        FROM");
            sql.AppendLine("            (");
            sql.AppendLine("                SELECT");
            sql.AppendLine("                    CD_KAISYA");
            sql.AppendLine("                  , CD_TENPO");
            sql.AppendLine("                  , NULL AS CD_NORIKUSI");
            sql.AppendLine("                  , NULL AS KB_NOSYASYU");
            sql.AppendLine("                  , NULL AS CD_NOGYOTAI");
            sql.AppendLine("                  , NULL AS NO_NOSEIRI");
            sql.AppendLine("                  , CD_OKYAKU");
            sql.AppendLine("                  , TM_YOTEI");
            sql.AppendLine("                  , LISTAGG(MJ_MOKUP,'/') WITHIN GROUP( order by CD_MOKUTEKI ) MOCK_UP_LIST");
            sql.AppendLine("                  , ROW_NUMBER() OVER( PARTITION BY CD_KAISYA, CD_TENPO, CD_OKYAKU ORDER BY TM_YOTEI ) ROW_NUM");
            sql.AppendLine("                    FROM TVWL101T");
            sql.AppendLine("                    WHERE");
            sql.AppendLine("                        CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("                        AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("                        AND DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD')");
            sql.AppendLine("                        AND MJ_MOKUP IS NOT NULL");
            sql.AppendLine("                        AND (KB_DELETE IS NULL");
            sql.AppendLine("                            OR KB_DELETE = '0')");
            sql.AppendLine("                        AND (CD_STATUS IS NULL ");
            sql.AppendLine("                            OR CD_STATUS = '01')");
            sql.AppendLine("                        AND CD_NORIKUSI IS NULL");
            sql.AppendLine("                    GROUP BY");
            sql.AppendLine("                        CD_KAISYA, CD_TENPO, CD_OKYAKU, TM_YOTEI");
            sql.AppendLine("            )");
            sql.AppendLine("        WHERE ROW_NUM = 1");
            sql.AppendLine(") T101");
            sql.AppendLine("ON ");
            sql.AppendLine("    T101.CD_KAISYA = Ai21.CD_KAISYA");
            sql.AppendLine("    AND T101.CD_TENPO = Ai21.CD_TENPO");
            sql.AppendLine("    AND NVL(T101.CD_NORIKUSI, T101.CD_OKYAKU) = NVL(Ai21.CD_NORIKUSI,Ai21.CD_DCSTMR)");
            sql.AppendLine("    AND NVL(T101.KB_NOSYASYU,'0') = NVL(Ai21.KB_NOSYASYU,'0')");
            sql.AppendLine("    AND NVL(TRIM(T101.CD_NOGYOTAI),'0') = NVL(Ai21.CD_NOGYOTAI,'0')");
            sql.AppendLine("    AND NVL(T101.NO_NOSEIRI,'0') = NVL(Ai21.NO_NOSEIRI,'0')");
            sql.AppendLine(" ORDER BY DECODE(SUBSTR(Ai21.CD_DCSTMR,1 , 1), 'J', 2, 1), ");
            sql.AppendLine("    Ai21.DT_KOSIN DESC ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 顧客車両情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoListForICJSearch(string kaisyaCd, string tenpoCd, string rikusimKj,
           string rikushiCd, string noSyasyuKb, string noGyotaiCd, string noSeiriNo,
           string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel,
           string NoSaysyu, string CdTantoSc, string CdDcstmr, string allStoreFlg = "1")
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("    /*+ NO_MERGE(ICJ) */");
            sql.AppendLine("    ICJ.*");

            sql.AppendLine("    /* 来店予定情報取得 */");
            sql.AppendLine("    ,T101.TM_YOTEI    ");
            sql.AppendLine("    ,T101.MJ_MOKUP_LIST");

            sql.AppendLine("FROM");
            sql.AppendLine("(");
            sql.AppendLine("      SELECT  ");
            sql.AppendLine("        T05.CD_KAISYA  ");
            sql.AppendLine("           , :CD_TENPO AS CD_TENPO ");
            sql.AppendLine("        , T05.CD_OKYAKU AS CD_DCSTMR  ");
            sql.AppendLine("        , T05.CD_NORIKUSI  ");
            sql.AppendLine("        , P044.KJ_RIKUSIM  ");
            sql.AppendLine("        , T05.KB_NOSYASYU  ");
            sql.AppendLine("        , T05.CD_NOGYOTAI  ");
            sql.AppendLine("        , T05.NO_NOSEIRI  ");;
            sql.AppendLine("        , T05.MJ_SYAMEI  ");
            sql.AppendLine("        , T05.CD_COLOR AS MJ_COLOR  ");
            sql.AppendLine("        , NVL(P008.CD_STAFF, T08.CD_JTSTAFF) AS CD_STAFF  ");
            sql.AppendLine("        , NVL(P008.KJ_SYAINMEI, M2141J.KJ_SYAINMEI) AS KJ_TNTSC  ");
            sql.AppendLine("        , P008.CD_STAFFTEN AS CD_STAFFTEN  ");
            sql.AppendLine("        , T04.NO_TEL  ");
            sql.AppendLine("        , LTRIM(RTRIM(T04.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(T04.KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM  ");
            sql.AppendLine("        , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE  ");
            sql.AppendLine("        , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME  ");
            sql.AppendLine("        , M018.CD_HANTENPO AS CD_HANTENPO  ");
            sql.AppendLine("        , NULL MJ_SIYOSYA "); // i-Crop-Jで使用者が取得されることはないので、NULLを返しておく
            sql.AppendLine("        , NVL(P008.KJ_TENTANMS, M201J.KJ_TENTANMS) AS KJ_TENPOMEI  ");

            sql.AppendLine("        /* カラー情報取得 */");
            sql.AppendLine("        , Trim(T075.MJ_SYATAISK) AS KJ_COLOR");
            sql.AppendLine("        , NVL(T05.DT_KOSIN, T04.DT_KOSIN) AS DT_KOSIN");
            sql.AppendLine("      FROM  ");
            sql.AppendLine("        TBTEC04G@AI21J T04 /* 顧客管理ＤＢ */  ");
            sql.AppendLine("        LEFT JOIN TBTEC05G@AI21J T05 /*車両管理ＤＢ*/  ");
            sql.AppendLine("          ON T04.CD_KAISYA = T05.CD_KAISYA  ");
            sql.AppendLine("          AND T04.CD_OKYAKU = T05.CD_OKYAKU  ");
            sql.AppendLine("        INNER JOIN TBV0213M@AI21J P044 /*陸支コードDB*/  ");
            sql.AppendLine("          ON P044.CD_RIKUSI = T05.CD_NORIKUSI  ");
            sql.AppendLine("          AND P044.CD_KAISYA = T05.CD_KAISYA  ");
            sql.AppendLine("        LEFT JOIN  ");
            sql.AppendLine("               (   ");
            sql.AppendLine("                 SELECT T.CD_KAISYA    ");
            sql.AppendLine("                      , T.CD_OKYAKU    ");
            sql.AppendLine("                      , T.CD_STAFFTEN   ");
            sql.AppendLine("                      , T.CD_STAFF   ");
            sql.AppendLine("                      , M2141.KJ_SYAINMEI   ");
            sql.AppendLine("                      , M201.KJ_TENTANMS   ");
            sql.AppendLine("                   FROM    ");
            sql.AppendLine("                   (   ");
            sql.AppendLine("                    SELECT UT.CD_KAISYA    ");
            sql.AppendLine("                         , UT.CD_OKYAKU    ");
            sql.AppendLine("                         , UT.CD_STAFFTEN , UT.CD_STAFF    ");
            sql.AppendLine("                         , ROW_NUMBER() OVER (   ");
            sql.AppendLine("                             PARTITION BY UT.CD_KAISYA    ");
            sql.AppendLine("                                        , UT.CD_OKYAKU    ");
            sql.AppendLine("                                 ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_TENPO  THEN '0'    ");
            sql.AppendLine("                                               ELSE UT.CD_STAFFTEN    ");
            sql.AppendLine("                                          END    ");
            sql.AppendLine("                                        , CASE WHEN UT.KB_TANTOBUN = '5'  THEN '0'    ");
            sql.AppendLine("                                               ELSE UT.KB_TANTOBUN     ");
            sql.AppendLine("                                          END    ");
            sql.AppendLine("                           ) PICK   ");
            sql.AppendLine("                      FROM TBAZ006M@AI21J UT   ");
            sql.AppendLine("                     WHERE UT.CD_KAISYA = :CD_KAISYA  ");
            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("               AND UT.CD_STAFFTEN = :CD_TENPO");
            }
            sql.AppendLine("                   ) T   ");
            sql.AppendLine("        LEFT JOIN TBV0201M@AI21J M201 /* 共通店舗DB */  ");
            sql.AppendLine("          ON T.CD_KAISYA = M201.CD_KAISYA  ");
            sql.AppendLine("          AND T.CD_STAFFTEN = M201.CD_TENPO  ");
            sql.AppendLine("        LEFT JOIN TBV0214M@AI21J M2141 /* 社員DB */  ");
            sql.AppendLine("          ON T.CD_KAISYA = M2141.CD_KAISYA  ");
            sql.AppendLine("          AND T.CD_STAFF = M2141.CD_SYAIN  ");
            sql.AppendLine("                  WHERE T.PICK = 1   ");
            sql.AppendLine("               )  P008 /* 顧客担当DB */ ");
            sql.AppendLine("             ON  T04.CD_KAISYA = P008.CD_KAISYA ");
            sql.AppendLine("            AND  T04.CD_OKYAKU = P008.CD_OKYAKU ");
            sql.AppendLine("        LEFT JOIN TBAZ001M@AI21J T008 /* 顧客付加ＤＢ */  ");
            sql.AppendLine("          ON T04.CD_OKYAKU = T008.CD_OKYAKU  ");
            sql.AppendLine("         AND T04.CD_KAISYA = T008.CD_KAISYA  ");
            sql.AppendLine("        LEFT JOIN TBTEC08G@AI21J T08 /* Ｊ顧客付加ＤＢ */  ");
            sql.AppendLine("          ON T04.CD_OKYAKU = T08.CD_OKYAKU  ");
            sql.AppendLine("          AND T04.CD_KAISYA = T08.CD_KAISYA  ");
            sql.AppendLine("        LEFT JOIN TBV0214M@AI21J M2141J /* 社員DB */  ");
            sql.AppendLine("          ON T08.CD_KAISYA = M2141J.CD_KAISYA  ");
            sql.AppendLine("          AND T08.CD_JTSTAFF = M2141J.CD_SYAIN  ");
            sql.AppendLine("        LEFT JOIN TBAZ018M@AI21J M018 /* 車両付加DB */  ");
            sql.AppendLine("          ON T05.CD_KAISYA = M018.CD_KAISYA  ");
            sql.AppendLine("          AND T05.CD_OKYAKU = M018.CD_OKYAKU  ");
            sql.AppendLine("          AND T05.CD_NORIKUSI = M018.CD_NORIKUSI ");
            sql.AppendLine("          AND T05.KB_NOSYASYU = M018.KB_NOSYASYU ");
            sql.AppendLine("          AND T05.CD_NOGYOTAI = M018.CD_NOGYOTAI ");
            sql.AppendLine("          AND T05.NO_NOSEIRI = M018.NO_NOSEIRI  ");
            sql.AppendLine("        LEFT JOIN TBV0201M@AI21J M201J /* 共通店舗DB */  ");
            sql.AppendLine("          ON T08.CD_KAISYA = M201J.CD_KAISYA  ");
            sql.AppendLine("          AND T08.CD_JTTENPO = M201J.CD_TENPO  ");
            sql.AppendLine("        /* カラー情報結合 */");
            sql.AppendLine("        LEFT JOIN TBBG075M@AI21J T075");
            sql.AppendLine("              ON T075.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("              AND T075.CD_SYATAISK = T05.CD_COLOR");
            //「漢字氏名」の条件指定がある場合のみ、以下の結合を追加
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("      LEFT JOIN TBAZ018M@AI21J M018 /* 車両付加DB */  ");
                sql.AppendLine("          ON T05.CD_KAISYA = M018.CD_KAISYA  ");
                sql.AppendLine("          AND T05.CD_OKYAKU = M018.CD_OKYAKU  ");
                sql.AppendLine("          AND T05.CD_NORIKUSI = M018.CD_NORIKUSI ");
                sql.AppendLine("          AND T05.KB_NOSYASYU = M018.KB_NOSYASYU ");
                sql.AppendLine("          AND T05.CD_NOGYOTAI = M018.CD_NOGYOTAI ");
                sql.AppendLine("          AND T05.NO_NOSEIRI = M018.NO_NOSEIRI  ");
            }
            sql.AppendLine("    WHERE");
            sql.AppendLine("      T04.CD_KAISYA = :CD_KAISYA");
            //登録ナンバー(陸支名)、登録ナンバー(車種区分)、登録NO整理番号、登録NO業態コードのいずれかに条件指定がある場合のみ
            if (!string.IsNullOrEmpty(rikusimKj)
                || !string.IsNullOrEmpty(noSyasyuKb)
                || !string.IsNullOrEmpty(noSeiriNo)
                || !string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("       AND T05.CD_KAISYA = :CD_KAISYA ");
            }

            //sql.AppendLine("  AND P044.KJ_RIKUSIM = :KJ_RIKUSIM");
            //sql.AppendLine("  AND T05.KB_NOSYASYU = :KB_NOSYASYU");
            //sql.AppendLine("  AND T05.CD_NOGYOTAI = :CD_NOGYOTAI");
            //sql.AppendLine("  AND T05.NO_NOSEIRI = :NO_NOSEIRI");
            // 登録NO陸支コードの絞込
            if (!string.IsNullOrEmpty(rikusimKj))
            {
                sql.AppendLine("       AND T05.CD_NORIKUSI = :CD_NORIKUSI ");
                command.Add(":CD_NORIKUSI", rikushiCd.PadRight(5));
            }
            if (!string.IsNullOrEmpty(noSyasyuKb))
            {
                sql.AppendLine("          AND T05.KB_NOSYASYU = :KB_NOSYASYU ");
                // 登録NO車種区分(右半角スペース埋め)
                string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
                command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            }
            if (!string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("          AND T05.CD_NOGYOTAI = :CD_NOGYOTAI ");
                // 登録NO業態コード(半角カナ変換)
                string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            }
            if (!string.IsNullOrEmpty(noSeiriNo))
            {
                sql.AppendLine("          AND T05.NO_NOSEIRI = :NO_NOSEIRI");
                // 登録NO整理番号(左0埋め)
                string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');
                command.Add(":NO_NOSEIRI", keyNoSeiriNo);
            }
            if (!string.IsNullOrEmpty(KnOkyakuse) || !string.IsNullOrEmpty(KnOkyakume))
            {
                string KnOkyaku_zen = "";
                string KnOkyaku_han = "";
                if (!string.IsNullOrEmpty(KnOkyakuse))
                {
                    string KnOkyakuse_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse, Microsoft.VisualBasic.VbStrConv.Wide, 0x411);
                    string KnOkyakuse_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse, Microsoft.VisualBasic.VbStrConv.Narrow, 0x411);
                    KnOkyaku_zen += KnOkyakuse_zen;
                    KnOkyaku_han += KnOkyakuse_han;
                }
                if (!string.IsNullOrEmpty(KnOkyakume))
                {
                    string KnOkyakume_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                            Microsoft.VisualBasic.VbStrConv.Wide,
                            0x411);
                    string KnOkyakume_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                                Microsoft.VisualBasic.VbStrConv.Narrow,
                                0x411);
                    KnOkyaku_zen += KnOkyakume_zen;
                    KnOkyaku_han += KnOkyakume_zen;
                }
                sql.AppendLine("          AND (TRIM(T04.KN_OKYAKUSE) ||''||TRIM(T04.KN_OKYAKUME)  LIKE :KN_OKYAKU ||'%' ");
                sql.AppendLine("              OR (TRIM(T04.KN_OKYAKUSE) ||''||TRIM(T04.KN_OKYAKUME)) LIKE :KN_OKYAKU_HAN ||'%') ");
                // おもてなし-1123 sh.ka 2019/09/19 END

                command.Add(":KN_OKYAKU", KnOkyaku_zen.Trim());

                command.Add(":KN_OKYAKU_HAN", KnOkyaku_han.Trim());
            }
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("          AND (TRIM(T04.KJ_OKYAKUM1) || ' ' || TRIM(T04.KJ_OKYAKUM2) LIKE '%'|| :KJ_OKYAKUM ||'%'");
                sql.AppendLine("          OR TRIM(M018.MJ_SIYOSYA) LIKE '%'|| :KJ_OKYAKUM ||'%')");
                command.Add(":KJ_OKYAKUM", KjOkyakum);
            }
            if (!string.IsNullOrEmpty(NoTel))
            {
                sql.AppendLine("          AND TRIM(T04.NO_TEL) = :NO_TEL");
                command.Add(":NO_TEL", NoTel.Trim());
            }
            if (!string.IsNullOrEmpty(NoSaysyu))
            {
                sql.AppendLine("          AND TRIM(T05.MJ_SYAMEI) LIKE :MJ_SYAMEI||'%'");
                command.Add(":MJ_SYAMEI", NoSaysyu);
            }
            if (!string.IsNullOrEmpty(CdTantoSc))
            {
                sql.AppendLine("          AND (P008.CD_STAFF = :CD_STAFF OR T08.CD_JTSTAFF = :CD_STAFF )");
                command.Add(":CD_STAFF", CdTantoSc);
            }
            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("          AND (P008.CD_STAFFTEN = :CD_TENPO OR T08.CD_JTTENPO = :CD_TENPO )");
            }

            sql.AppendLine("      ORDER BY ");
            sql.AppendLine("            CASE WHEN P008.CD_STAFFTEN = :CD_TENPO THEN 0 ");
            sql.AppendLine("                 ELSE 1");
            sql.AppendLine("            END");
            sql.AppendLine("          , T05.DT_KOSIN DESC");
            sql.AppendLine(") ICJ");

            sql.AppendLine("/* 来店予定情報結合 */ ");
            sql.AppendLine("LEFT JOIN ");
            sql.AppendLine("( ");
            sql.AppendLine("    SELECT * ");
            sql.AppendLine("    FROM ");
            sql.AppendLine("    ( ");
            sql.AppendLine("     SELECT");
            sql.AppendLine("         CD_KAISYA");
            sql.AppendLine("       , CD_TENPO");
            sql.AppendLine("       , CD_NORIKUSI");
            sql.AppendLine("       , KB_NOSYASYU");
            sql.AppendLine("       , CD_NOGYOTAI");
            sql.AppendLine("       , NO_NOSEIRI");
            sql.AppendLine("       , NULL AS CD_OKYAKU");
            sql.AppendLine("       , TM_YOTEI");
            sql.AppendLine("       --目的名称の結合");
            sql.AppendLine("       , LISTAGG(MJ_MOKUP,'/') WITHIN GROUP( order by CD_MOKUTEKI ) MJ_MOKUP_LIST");
            sql.AppendLine("       ,ROW_NUMBER() OVER( PARTITION BY CD_KAISYA, CD_TENPO, CD_NORIKUSI, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI ORDER BY TM_YOTEI ) ROW_NUM");
            sql.AppendLine("     FROM TVWL101T ");
            sql.AppendLine("     WHERE   ");
            sql.AppendLine("         CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("         AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("         AND DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD')");
            sql.AppendLine("         AND MJ_MOKUP IS NOT NULL");
            sql.AppendLine("         AND (KB_DELETE IS NULL");
            sql.AppendLine("              OR KB_DELETE = '0')");
            sql.AppendLine("         --未来店の予約に絞る");
            sql.AppendLine("         AND (CD_STATUS IS NULL");
            sql.AppendLine("         OR CD_STATUS= '01')");
            sql.AppendLine("         AND CD_NORIKUSI IS NOT NULL");
            sql.AppendLine("     GROUP BY ");
            sql.AppendLine("         CD_KAISYA, CD_TENPO, ");
            sql.AppendLine("         CD_NORIKUSI, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI,");
            sql.AppendLine("         TM_YOTEI");
            sql.AppendLine("    ) ");
            sql.AppendLine("    WHERE ROW_NUM = 1");
            sql.AppendLine("    UNION ALL");
            sql.AppendLine("    SELECT *");
            sql.AppendLine("        FROM");
            sql.AppendLine("            (");
            sql.AppendLine("                SELECT");
            sql.AppendLine("                    CD_KAISYA");
            sql.AppendLine("                  , CD_TENPO");
            sql.AppendLine("                  , NULL AS CD_NORIKUSI");
            sql.AppendLine("                  , NULL AS KB_NOSYASYU");
            sql.AppendLine("                  , NULL AS CD_NOGYOTAI");
            sql.AppendLine("                  , NULL AS NO_NOSEIRI");
            sql.AppendLine("                  , CD_OKYAKU");
            sql.AppendLine("                  , TM_YOTEI");
            sql.AppendLine("                  , LISTAGG(MJ_MOKUP,'/') WITHIN GROUP( order by CD_MOKUTEKI ) MOCK_UP_LIST");
            sql.AppendLine("                  , ROW_NUMBER() OVER( PARTITION BY CD_KAISYA, CD_TENPO, CD_OKYAKU ORDER BY TM_YOTEI ) ROW_NUM");
            sql.AppendLine("                    FROM TVWL101T");
            sql.AppendLine("                    WHERE");
            sql.AppendLine("                        CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("                        AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("                        AND DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD')");
            sql.AppendLine("                        AND MJ_MOKUP IS NOT NULL");
            sql.AppendLine("                        AND (KB_DELETE IS NULL");
            sql.AppendLine("                            OR KB_DELETE = '0')");
            sql.AppendLine("                        AND (CD_STATUS IS NULL ");
            sql.AppendLine("                            OR CD_STATUS = '01')");
            sql.AppendLine("                        AND CD_NORIKUSI IS NULL");
            sql.AppendLine("                    GROUP BY");
            sql.AppendLine("                        CD_KAISYA, CD_TENPO, CD_OKYAKU, TM_YOTEI");
            sql.AppendLine("            )");
            sql.AppendLine("        WHERE ROW_NUM = 1");
            sql.AppendLine(") T101");
            sql.AppendLine("ON ");
            sql.AppendLine("    T101.CD_KAISYA = ICJ.CD_KAISYA");
            sql.AppendLine("    AND T101.CD_TENPO = ICJ.CD_TENPO");
            sql.AppendLine("    AND NVL(T101.CD_NORIKUSI, T101.CD_OKYAKU) = NVL(ICJ.CD_NORIKUSI,ICJ.CD_DCSTMR)");
            sql.AppendLine("    AND NVL(T101.KB_NOSYASYU,'0') = NVL(ICJ.KB_NOSYASYU,'0')");
            sql.AppendLine("    AND NVL(TRIM(T101.CD_NOGYOTAI),'0') = NVL(ICJ.CD_NOGYOTAI,'0')");
            sql.AppendLine("    AND NVL(T101.NO_NOSEIRI,'0') = NVL(ICJ.NO_NOSEIRI,'0')");
            sql.AppendLine(" ORDER BY DECODE(SUBSTR(ICJ.CD_DCSTMR,1 , 1), 'J', 2, 1), ");
            sql.AppendLine("    ICJ.DT_KOSIN DESC ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        public int GetCarAndCostomerInfoListForAi21Count(string kaisyaCd, string tenpoCd, string rikusimKj,
   string rikushiCd, string noSyasyuKb, string noGyotaiCd, string noSeiriNo,
   string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel,
   string NoSaysyu, string CdTantoSc, string CdDcstmr, string allStoreFlg = "1")
        {
            int count = -1;
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("    SELECT");
            sql.AppendLine("       COUNT(*)");
            sql.AppendLine("     FROM ");
            sql.AppendLine("       TBAZ000M@ai21j T04 /* 顧客基本ＤＢ */ ");
            sql.AppendLine("       LEFT JOIN TBAZ017M@ai21j T05 /*車両基本ＤＢ*/ ");
            sql.AppendLine("         ON T04.CD_KAISYA = T05.CD_KAISYA ");
            sql.AppendLine("         AND T04.CD_OKYAKU = T05.CD_OKYAKU ");
            sql.AppendLine("        LEFT JOIN TBV0213M@ai21j P044 /*陸支コードDB*/ ");
            sql.AppendLine("         ON P044.CD_RIKUSI = T05.CD_NORIKUSI ");
            sql.AppendLine("         AND P044.CD_KAISYA = T05.CD_KAISYA ");
            sql.AppendLine("       LEFT JOIN  ");
            sql.AppendLine("         (   ");
            sql.AppendLine("           SELECT T.CD_KAISYA    ");
            sql.AppendLine("                , T.CD_OKYAKU    ");
            sql.AppendLine("                , T.CD_STAFFTEN   ");
            sql.AppendLine("                , T.CD_STAFF   ");
            sql.AppendLine("             FROM    ");
            sql.AppendLine("             (   ");
            sql.AppendLine("              SELECT UT.CD_KAISYA    ");
            sql.AppendLine("                   , UT.CD_OKYAKU    ");
            sql.AppendLine("                   , UT.CD_STAFFTEN , UT.CD_STAFF    ");
            sql.AppendLine("                   , ROW_NUMBER() OVER (   ");
            sql.AppendLine("                       PARTITION BY UT.CD_KAISYA    ");
            sql.AppendLine("                                   , UT.CD_OKYAKU    ");
            sql.AppendLine("                           ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_TENPO  THEN '0'    ");
            sql.AppendLine("                                           ELSE UT.CD_STAFFTEN      ");
            sql.AppendLine("                                      END  ");
            sql.AppendLine("                                   ,CASE WHEN UT.KB_TANTOBUN = '5'  THEN '0'  ");
            sql.AppendLine("                                           ELSE UT.KB_TANTOBUN  ");
            sql.AppendLine("                                      END  ");
            sql.AppendLine("                     ) PICK   ");
            sql.AppendLine("                FROM TBAZ006M@AI21J UT   ");
            sql.AppendLine("               WHERE UT.CD_KAISYA = :CD_KAISYA  ");

            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("               AND UT.CD_STAFFTEN = :CD_TENPO");
            }

            sql.AppendLine("             ) T   ");
            sql.AppendLine("            WHERE T.PICK = 1   ");
            sql.AppendLine("         )  P008 /* 顧客担当DB */ ");
            sql.AppendLine("         ON  T04.CD_KAISYA = P008.CD_KAISYA ");
            sql.AppendLine("         AND  T04.CD_OKYAKU = P008.CD_OKYAKU ");
            //「漢字氏名」の条件指定がある場合のみ、以下の結合を追加
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("      LEFT JOIN TBAZ018M@AI21J M018 /* 車両付加DB */  ");
                sql.AppendLine("          ON T05.CD_KAISYA = M018.CD_KAISYA  ");
                sql.AppendLine("          AND T05.CD_OKYAKU = M018.CD_OKYAKU  ");
                sql.AppendLine("          AND T05.CD_NORIKUSI = M018.CD_NORIKUSI ");
                sql.AppendLine("          AND T05.KB_NOSYASYU = M018.KB_NOSYASYU ");
                sql.AppendLine("          AND T05.CD_NOGYOTAI = M018.CD_NOGYOTAI ");
                sql.AppendLine("          AND T05.NO_NOSEIRI = M018.NO_NOSEIRI  ");
            }
            sql.AppendLine("    WHERE");
            sql.AppendLine("      T04.CD_KAISYA = :CD_KAISYA");
            //登録ナンバー(陸支名)、登録ナンバー(車種区分)、登録NO整理番号、登録NO業態コードのいずれかに条件指定がある場合のみ
            if (!string.IsNullOrEmpty(rikusimKj)
                || !string.IsNullOrEmpty(noSyasyuKb)
                || !string.IsNullOrEmpty(noSeiriNo)
                || !string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("       AND T05.CD_KAISYA = :CD_KAISYA ");
            }

            if (!string.IsNullOrEmpty(KnOkyakuse) || !string.IsNullOrEmpty(KnOkyakume))
            {
                string KnOkyaku_zen = "";
                string KnOkyaku_han = "";
                if (!string.IsNullOrEmpty(KnOkyakuse))
                {
                    string KnOkyakuse_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse, Microsoft.VisualBasic.VbStrConv.Wide, 0x411);
                    string KnOkyakuse_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse, Microsoft.VisualBasic.VbStrConv.Narrow, 0x411);
                    KnOkyaku_zen += KnOkyakuse_zen;
                    KnOkyaku_han += KnOkyakuse_han;
                }
                if (!string.IsNullOrEmpty(KnOkyakume))
                {
                    string KnOkyakume_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                            Microsoft.VisualBasic.VbStrConv.Wide,
                            0x411);
                    string KnOkyakume_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                                Microsoft.VisualBasic.VbStrConv.Narrow,
                                0x411);
                    KnOkyaku_zen += KnOkyakume_zen;
                    KnOkyaku_han += KnOkyakume_zen;
                }
                sql.AppendLine("          AND (TRIM(T04.KN_OKYAKUSE) ||''||TRIM(T04.KN_OKYAKUME)  LIKE :KN_OKYAKU ||'%' ");
                sql.AppendLine("              OR (TRIM(T04.KN_OKYAKUSE) ||''||TRIM(T04.KN_OKYAKUME)) LIKE :KN_OKYAKU_HAN ||'%') ");
                // おもてなし-1123 sh.ka 2019/09/19 END

                command.Add(":KN_OKYAKU", KnOkyaku_zen.Trim());

                command.Add(":KN_OKYAKU_HAN", KnOkyaku_han.Trim());
            }
            // 電話番号の絞込
            if (!string.IsNullOrEmpty(NoTel))
            {
                sql.AppendLine("              AND TRIM(T04.NO_TEL) = :NO_TEL");
                command.Add(":NO_TEL", NoTel.Trim());
            }
            // 登録NO陸支コードの絞込
            if (!string.IsNullOrEmpty(rikusimKj))
            {
                sql.AppendLine("       AND T05.CD_NORIKUSI = :CD_NORIKUSI ");
                command.Add(":CD_NORIKUSI", rikushiCd.PadRight(5));
            }

            // 登録NO車種区分の絞込
            if (!string.IsNullOrEmpty(noSyasyuKb))
            {
                sql.AppendLine("       AND T05.KB_NOSYASYU = :KB_NOSYASYU ");
                // 登録NO車種区分(右半角スペース埋め)
                string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
                command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            }

            // 登録NO業態コードの絞込
            if (!string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("       AND T05.CD_NOGYOTAI = :CD_NOGYOTAI ");
                // 登録NO業態コード(半角カナ変換)
                string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            }

            // 登録NO整理番号の絞込
            if (!string.IsNullOrEmpty(noSeiriNo))
            {
                sql.AppendLine("       AND T05.NO_NOSEIRI = :NO_NOSEIRI ");
                // 登録NO整理番号(左0埋め)
                string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');
                command.Add(":NO_NOSEIRI", keyNoSeiriNo);
            }

            // 担当SCの絞込
            if (!string.IsNullOrEmpty(CdTantoSc))
            {
                sql.AppendLine("       AND P008.CD_STAFF = :CD_STAFF ");
                command.Add(":CD_STAFF", CdTantoSc);
            }

            // お客様名-漢字の絞込
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("              AND (TRIM(T04.KJ_OKYAKUM1) || ' ' || TRIM(T04.KJ_OKYAKUM2) LIKE :KJ_OKYAKUM ||'%' ");
                sql.AppendLine("              OR TRIM(M018.MJ_SIYOSYA) LIKE :KJ_OKYAKUM ||'%') ");

                command.Add(":KJ_OKYAKUM", KjOkyakum);
            }

            // 車種名の絞込
            if (!string.IsNullOrEmpty(NoSaysyu))
            {
                sql.AppendLine("       AND TRIM(T05.MJ_SYAMEI) LIKE :MJ_SYAMEI||'%' ");
                command.Add(":MJ_SYAMEI", NoSaysyu);
            }
            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("          AND P008.CD_STAFFTEN = :CD_TENPO");
            }

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            count = Convert.ToInt32(this.ExecuteScalar(command));

            return count;
        }

        /// <summary>
        /// 顧客車両情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public int GetCarAndCostomerInfoListForICJCount(string kaisyaCd, string tenpoCd, string rikusimKj,
           string rikushiCd, string noSyasyuKb, string noGyotaiCd, string noSeiriNo,
           string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel,
           string NoSaysyu, string CdTantoSc, string CdDcstmr, string allStoreFlg = "1")
        {
            int count=- 1;
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("      SELECT  ");
            sql.AppendLine("        COUNT(*)  ");
            sql.AppendLine("      FROM  ");
            sql.AppendLine("        TBTEC04G@AI21J T04 /* 顧客管理ＤＢ */  ");
            sql.AppendLine("        LEFT JOIN TBTEC05G@AI21J T05 /*車両管理ＤＢ*/  ");
            sql.AppendLine("          ON T04.CD_KAISYA = T05.CD_KAISYA  ");
            sql.AppendLine("          AND T04.CD_OKYAKU = T05.CD_OKYAKU  ");
            sql.AppendLine("        INNER JOIN TBV0213M@AI21J P044 /*陸支コードDB*/  ");
            sql.AppendLine("          ON P044.CD_RIKUSI = T05.CD_NORIKUSI  ");
            sql.AppendLine("          AND P044.CD_KAISYA = T05.CD_KAISYA  ");
            sql.AppendLine("        LEFT JOIN  ");
            sql.AppendLine("               (   ");
            sql.AppendLine("                 SELECT T.CD_KAISYA    ");
            sql.AppendLine("                      , T.CD_OKYAKU    ");
            sql.AppendLine("                      , T.CD_STAFFTEN   ");
            sql.AppendLine("                      , T.CD_STAFF   ");
            sql.AppendLine("                      , M2141.KJ_SYAINMEI   ");
            sql.AppendLine("                      , M201.KJ_TENTANMS   ");
            sql.AppendLine("                   FROM    ");
            sql.AppendLine("                   (   ");
            sql.AppendLine("                    SELECT UT.CD_KAISYA    ");
            sql.AppendLine("                         , UT.CD_OKYAKU    ");
            sql.AppendLine("                         , UT.CD_STAFFTEN , UT.CD_STAFF    ");
            sql.AppendLine("                         , ROW_NUMBER() OVER (   ");
            sql.AppendLine("                             PARTITION BY UT.CD_KAISYA    ");
            sql.AppendLine("                                        , UT.CD_OKYAKU    ");
            sql.AppendLine("                                 ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_TENPO  THEN '0'    ");
            sql.AppendLine("                                               ELSE UT.CD_STAFFTEN    ");
            sql.AppendLine("                                          END    ");
            sql.AppendLine("                                        , CASE WHEN UT.KB_TANTOBUN = '5'  THEN '0'    ");
            sql.AppendLine("                                               ELSE UT.KB_TANTOBUN     ");
            sql.AppendLine("                                          END    ");
            sql.AppendLine("                           ) PICK   ");
            sql.AppendLine("                      FROM TBAZ006M@AI21J UT   ");
            sql.AppendLine("                     WHERE UT.CD_KAISYA = :CD_KAISYA  ");
            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("               AND UT.CD_STAFFTEN = :CD_TENPO");
            }
            sql.AppendLine("                   ) T   ");
            sql.AppendLine("        LEFT JOIN TBV0201M@AI21J M201 /* 共通店舗DB */  ");
            sql.AppendLine("          ON T.CD_KAISYA = M201.CD_KAISYA  ");
            sql.AppendLine("          AND T.CD_STAFFTEN = M201.CD_TENPO  ");
            sql.AppendLine("        LEFT JOIN TBV0214M@AI21J M2141 /* 社員DB */  ");
            sql.AppendLine("          ON T.CD_KAISYA = M2141.CD_KAISYA  ");
            sql.AppendLine("          AND T.CD_STAFF = M2141.CD_SYAIN  ");
            sql.AppendLine("                  WHERE T.PICK = 1   ");
            sql.AppendLine("               )  P008 /* 顧客担当DB */ ");
            sql.AppendLine("             ON  T04.CD_KAISYA = P008.CD_KAISYA ");
            sql.AppendLine("            AND  T04.CD_OKYAKU = P008.CD_OKYAKU ");
            sql.AppendLine("        LEFT JOIN TBTEC08G@AI21J T08 /* Ｊ顧客付加ＤＢ */  ");
            sql.AppendLine("          ON T04.CD_OKYAKU = T08.CD_OKYAKU  ");
            sql.AppendLine("          AND T04.CD_KAISYA = T08.CD_KAISYA  ");
            //「漢字氏名」の条件指定がある場合のみ、以下の結合を追加
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("      LEFT JOIN TBAZ018M@AI21J M018 /* 車両付加DB */  ");
                sql.AppendLine("          ON T05.CD_KAISYA = M018.CD_KAISYA  ");
                sql.AppendLine("          AND T05.CD_OKYAKU = M018.CD_OKYAKU  ");
                sql.AppendLine("          AND T05.CD_NORIKUSI = M018.CD_NORIKUSI ");
                sql.AppendLine("          AND T05.KB_NOSYASYU = M018.KB_NOSYASYU ");
                sql.AppendLine("          AND T05.CD_NOGYOTAI = M018.CD_NOGYOTAI ");
                sql.AppendLine("          AND T05.NO_NOSEIRI = M018.NO_NOSEIRI  ");
            }
            sql.AppendLine("    WHERE");
            sql.AppendLine("      T04.CD_KAISYA = :CD_KAISYA");
            //登録ナンバー(陸支名)、登録ナンバー(車種区分)、登録NO整理番号、登録NO業態コードのいずれかに条件指定がある場合のみ
            if (!string.IsNullOrEmpty(rikusimKj)
                || !string.IsNullOrEmpty(noSyasyuKb)
                || !string.IsNullOrEmpty(noSeiriNo)
                || !string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("       AND T05.CD_KAISYA = :CD_KAISYA ");
            }

            //sql.AppendLine("  AND P044.KJ_RIKUSIM = :KJ_RIKUSIM");
            //sql.AppendLine("  AND T05.KB_NOSYASYU = :KB_NOSYASYU");
            //sql.AppendLine("  AND T05.CD_NOGYOTAI = :CD_NOGYOTAI");
            //sql.AppendLine("  AND T05.NO_NOSEIRI = :NO_NOSEIRI");
            // 登録NO陸支コードの絞込
            if (!string.IsNullOrEmpty(rikusimKj))
            {
                sql.AppendLine("       AND T05.CD_NORIKUSI = :CD_NORIKUSI ");
                command.Add(":CD_NORIKUSI", rikushiCd.PadRight(5));
            }
            if (!string.IsNullOrEmpty(noSyasyuKb))
            {
                sql.AppendLine("          AND T05.KB_NOSYASYU = :KB_NOSYASYU ");
                // 登録NO車種区分(右半角スペース埋め)
                string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
                command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            }
            if (!string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("          AND T05.CD_NOGYOTAI = :CD_NOGYOTAI ");
                // 登録NO業態コード(半角カナ変換)
                string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            }
            if (!string.IsNullOrEmpty(noSeiriNo))
            {
                sql.AppendLine("          AND T05.NO_NOSEIRI = :NO_NOSEIRI");
                // 登録NO整理番号(左0埋め)
                string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');
                command.Add(":NO_NOSEIRI", keyNoSeiriNo);
            }
            if (!string.IsNullOrEmpty(KnOkyakuse) || !string.IsNullOrEmpty(KnOkyakume))
            {
                string KnOkyaku_zen = "";
                string KnOkyaku_han = "";
                if (!string.IsNullOrEmpty(KnOkyakuse))
                {
                    string KnOkyakuse_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse, Microsoft.VisualBasic.VbStrConv.Wide, 0x411);
                    string KnOkyakuse_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse, Microsoft.VisualBasic.VbStrConv.Narrow, 0x411);
                    KnOkyaku_zen += KnOkyakuse_zen;
                    KnOkyaku_han += KnOkyakuse_han;
                }
                if (!string.IsNullOrEmpty(KnOkyakume))
                {
                    string KnOkyakume_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                            Microsoft.VisualBasic.VbStrConv.Wide,
                            0x411);
                    string KnOkyakume_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                                Microsoft.VisualBasic.VbStrConv.Narrow,
                                0x411);
                    KnOkyaku_zen += KnOkyakume_zen;
                    KnOkyaku_han += KnOkyakume_zen;
                }
                sql.AppendLine("          AND (TRIM(T04.KN_OKYAKUSE) ||''||TRIM(T04.KN_OKYAKUME)  LIKE :KN_OKYAKU ||'%' ");
                sql.AppendLine("              OR (TRIM(T04.KN_OKYAKUSE) ||''||TRIM(T04.KN_OKYAKUME)) LIKE :KN_OKYAKU_HAN ||'%') ");
                // おもてなし-1123 sh.ka 2019/09/19 END

                command.Add(":KN_OKYAKU", KnOkyaku_zen.Trim());

                command.Add(":KN_OKYAKU_HAN", KnOkyaku_han.Trim());
            }
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("          AND (TRIM(T04.KJ_OKYAKUM1) || ' ' || TRIM(T04.KJ_OKYAKUM2) LIKE '%'|| :KJ_OKYAKUM ||'%'");
                sql.AppendLine("          OR TRIM(M018.MJ_SIYOSYA) LIKE '%'|| :KJ_OKYAKUM ||'%')");
                command.Add(":KJ_OKYAKUM", KjOkyakum);
            }
            if (!string.IsNullOrEmpty(NoTel))
            {
                sql.AppendLine("          AND TRIM(T04.NO_TEL) = :NO_TEL");
                command.Add(":NO_TEL", NoTel.Trim());
            }
            if (!string.IsNullOrEmpty(NoSaysyu))
            {
                sql.AppendLine("          AND TRIM(T05.MJ_SYAMEI) LIKE :MJ_SYAMEI||'%'");
                command.Add(":MJ_SYAMEI", NoSaysyu);
            }
            if (!string.IsNullOrEmpty(CdTantoSc))
            {
                sql.AppendLine("          AND (P008.CD_STAFF = :CD_STAFF OR T08.CD_JTSTAFF = :CD_STAFF )");
                command.Add(":CD_STAFF", CdTantoSc);
            }
            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("          AND (P008.CD_STAFFTEN = :CD_TENPO OR T08.CD_JTTENPO = :CD_TENPO )");
            }

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            count = Convert.ToInt32(this.ExecuteScalar(command));

            return count;
        }
        public int GetCarAndCustomerInfoListForOmtnsCount(string kaisyaCd, string tenpoCd,
    string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo,
    string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string NoSaysyu, string CdTantoSc, string allStoreFlg = "1")
        {
            DbCommand command = this.Connection.CreateCommand();
            int count = -1;
            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("    SELECT");
            sql.AppendLine("      COUNT(*) ");
            sql.AppendLine("    FROM");
            sql.AppendLine("    TVWL011T T11 /* おもてなし_車両基本 */");
            sql.AppendLine("    INNER JOIN TVWL013T T13 /* 顧客関連性 */");
            sql.AppendLine("      ON T11.CD_VCL = T13.CD_VCL AND T11.CD_CSTMR = T13.CD_CSTMR");
            sql.AppendLine("      INNER JOIN TVWL010T T10 /* おもてなし_顧客基本 */");
            sql.AppendLine("        ON T13.CD_CSTMR = T10.CD_CSTMR");
            sql.AppendLine("        LEFT JOIN TVWL010T T10_2 /* おもてなし_顧客基本 */");
            sql.AppendLine("          ON T13.CD_KANRENCSTMR = T10_2.CD_CSTMR");
            sql.AppendLine("    WHERE");
            sql.AppendLine("      T11.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("      AND T10.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("      AND T10.CD_DCSTMR IS NULL");

            if (!string.IsNullOrEmpty(rikusimKj))
            {
                sql.AppendLine("    AND      TRIM(T11.KJ_RIKUSIM) = :KJ_RIKUSIM ");
                string keyrikusimKj = rikusimKj.PadRight(8);
                command.Add(":KJ_RIKUSIM", keyrikusimKj.Trim());
            }
            if (!string.IsNullOrEmpty(noSyasyuKb))
            {
                sql.AppendLine("          AND T11.KB_NOSYASYU = :KB_NOSYASYU ");
                // 登録NO車種区分(右半角スペース埋め)
                string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
                command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            }
            if (!string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("          AND T11.CD_NOGYOTAI = :CD_NOGYOTAI ");
                // 登録NO業態コード(半角カナ変換)
                string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411).PadRight(3);
                command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            }
            if (!string.IsNullOrEmpty(noSeiriNo))
            {
                sql.AppendLine("          AND T11.NO_NOSEIRI = :NO_NOSEIRI");
                // 登録NO整理番号(左0埋め)3
                string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');
                command.Add(":NO_NOSEIRI", keyNoSeiriNo);
            }
            if (!string.IsNullOrEmpty(KnOkyakuse) || !string.IsNullOrEmpty(KnOkyakume))
            {
                string KnOkyaku_zen = "";
                string KnOkyaku = "";


                if (!string.IsNullOrEmpty(KnOkyakuse))
                {
                    string KnOkyakuse_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse,
            Microsoft.VisualBasic.VbStrConv.Wide,
            0x411);
                    string KnOkyakuse_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse,
                                Microsoft.VisualBasic.VbStrConv.Narrow,
                                0x411);
                    KnOkyaku_zen += KnOkyakuse_zen.Trim();
                    KnOkyaku += KnOkyakuse_han.Trim();
                }
                if (!string.IsNullOrEmpty(KnOkyakume))
                {
                    string KnOkyakume_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                 Microsoft.VisualBasic.VbStrConv.Wide,
                 0x411);

                    string KnOkyakume_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                                Microsoft.VisualBasic.VbStrConv.Narrow,
                                0x411);
                    KnOkyaku_zen += KnOkyakume_zen.Trim();
                    KnOkyaku += KnOkyakume_han.Trim();
                }
                sql.AppendLine("          AND ((TRIM(T10.KN_OKYAKUSE)||''||TRIM(T10.KN_OKYAKUME) LIKE :KN_OKYAKU ||'%' OR TRIM(T10.KN_OKYAKUSE)||''||TRIM(T10.KN_OKYAKUME) LIKE  :KN_OKYAKU_HAN ||'%')");
                sql.AppendLine("          OR (TRIM(T10_2.KN_OKYAKUSE)||''||TRIM(T10_2.KN_OKYAKUME) LIKE :KN_OKYAKU ||'%' OR TRIM(T10_2.KN_OKYAKUSE)||''||TRIM(T10_2.KN_OKYAKUME) LIKE :KN_OKYAKU_HAN ||'%'))");

                // おもてなし-1123 sh.ka 2019/09/18 START
                //sql.AppendLine("          AND ((TRIM(T10.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE ||'%' OR TRIM(T10.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE_HAN ||'%')");
                //sql.AppendLine("          OR (TRIM(T10_2.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE ||'%' OR TRIM(T10_2.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE_HAN ||'%'))");

                // おもてなし-1123 sh.ka 2019/09/18 END
                command.Add(":KN_OKYAKU", KnOkyaku_zen);
                command.Add(":KN_OKYAKU_HAN", KnOkyaku);
            }
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                sql.AppendLine("          AND (T10.KJ_OKYAKUM LIKE  :KJ_OKYAKUM ||'%' OR T10_2.KJ_OKYAKUM LIKE  :KJ_OKYAKUM ||'%')");

                command.Add(":KJ_OKYAKUM", KjOkyakum);
            }
            if (!string.IsNullOrEmpty(NoTel))
            {
                sql.AppendLine("          AND TRIM(T10.NO_TEL)= :NO_TEL");
                command.Add(":NO_TEL", NoTel.Trim());
            }
            if (!string.IsNullOrEmpty(NoSaysyu))
            {
                sql.AppendLine("          AND T11.MJ_SYAMEI LIKE :MJ_SYAMEI||'%'");
                command.Add(":MJ_SYAMEI", NoSaysyu.PadRight(20));
            }
            if (!string.IsNullOrEmpty(CdTantoSc))
            {
                sql.AppendLine("          AND T10.CD_STAFF = :CD_STAFF");
                command.Add(":CD_STAFF", CdTantoSc);
            }
            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("          AND T10.CD_STAFFTEN = :CD_TENPO");
            }
            command.CommandText = sql.ToString();
            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            count = Convert.ToInt32(this.ExecuteScalar(command));

            return count;
        }

        /// <summary>
        /// 基幹、おもてなしSysの顧客・車両を検索する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <param name="KnOkyakuse">カナ氏名（性）</param>
        /// <param name="KnOkyakume">カナ氏名（名）</param>
        /// <param name="KjOkyakum">漢字氏名</param>
        /// <param name="NoTel">電話番号</param>
        /// <returns>顧客・車両情報</returns>
        public DataTable GetCarAndCustomerInfoListForOmtns(string kaisyaCd, string tenpoCd,
            string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo,
            string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string NoSaysyu, string CdTantoSc, string allStoreFlg = "1")
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("    SELECT");
            sql.AppendLine("      T10.CD_KAISYA");
            sql.AppendLine("      , :CD_TENPO AS CD_TENPO");
            sql.AppendLine("      , T10.CD_CSTMR");
            sql.AppendLine("      , T11.CD_VCL");
            sql.AppendLine("      , T10.CD_DCSTMR");
            sql.AppendLine("      , T11.CD_NORIKUSI");
            sql.AppendLine("      , T11.KJ_RIKUSIM");
            sql.AppendLine("      , T11.KB_NOSYASYU");
            sql.AppendLine("      , T11.CD_NOGYOTAI");
            sql.AppendLine("      , T11.NO_NOSEIRI");
            sql.AppendLine("      , T11.MJ_SYAMEI");
            sql.AppendLine("      , T11.MJ_COLOR");
            sql.AppendLine("      , T10.CD_STAFF");
            sql.AppendLine("      , M2141.KJ_SYAINMEI AS KJ_TNTSC");
            sql.AppendLine("      , T10.CD_STAFFTEN");
            sql.AppendLine("      , T10.NO_TEL");
            sql.AppendLine("      , T10.NO_KEITAI");
            sql.AppendLine("      , T10.KB_SEX");
            sql.AppendLine("      , T10.KJ_OKYAKUM");
            sql.AppendLine("      , TRIM(T10.KN_OKYAKUSE) AS KN_OKYAKUSE");
            sql.AppendLine("      , TRIM(T10.KN_OKYAKUME) AS KN_OKYAKUME");
            sql.AppendLine("      , DECODE(T13.CD_CSTMR, T13.CD_KANRENCSTMR, NULL, T10_2.KJ_OKYAKUM) MJ_SIYOSYA ");
            sql.AppendLine("      , M201.KJ_TENTANMS KJ_TENPOMEI");
            sql.AppendLine("      , 3 AS KB_DB");

            sql.AppendLine("      /* 来店予定情報取得(車番で紐づけ) */");
            sql.AppendLine("      ,T101_VCL.TM_YOTEI    ");
            sql.AppendLine("      ,T101_VCL.MJ_MOKUP_LIST");

            sql.AppendLine("      /* 来店予定情報取得(車両ID、顧客IDで紐づけ) */");
            sql.AppendLine("      ,T101_ID.TM_YOTEI AS TM_YOTEI_ID");
            sql.AppendLine("      ,T101_ID.MJ_MOKUP_LIST AS MJ_MOKUP_LIST_ID");

            sql.AppendLine("    FROM");
            sql.AppendLine("    TVWL011T T11 /* おもてなし_車両基本 */");
            sql.AppendLine("    INNER JOIN TVWL013T T13 /* 顧客関連性 */");
            sql.AppendLine("      ON T11.CD_VCL = T13.CD_VCL AND T11.CD_CSTMR = T13.CD_CSTMR");
            sql.AppendLine("      INNER JOIN TVWL010T T10 /* おもてなし_顧客基本 */");
            sql.AppendLine("        ON T13.CD_CSTMR = T10.CD_CSTMR");
            sql.AppendLine("        LEFT JOIN TVWL010T T10_2 /* おもてなし_顧客基本 */");
            sql.AppendLine("          ON T13.CD_KANRENCSTMR = T10_2.CD_CSTMR");
            sql.AppendLine("      LEFT JOIN TVWL244S M2141 /* 社員DB マテリアライズドビュー */");
            sql.AppendLine("        ON T10.CD_KAISYA = M2141.CD_KAISYA");
            sql.AppendLine("        AND T10.CD_STAFF = M2141.CD_SYAIN");
            sql.AppendLine("      LEFT JOIN TVWL243S M201 /* 共通店舗DB マテリアライズドビュー */");
            sql.AppendLine("        ON T10.CD_KAISYA = M201.CD_KAISYA");
            sql.AppendLine("        AND T10.CD_STAFFTEN = M201.CD_TENPO");

            sql.AppendLine("    /* 来店予定情報結合(車番で紐づけ) */");
            sql.AppendLine("    -- 新規予約画面の検索結果から選択して登録したおもてなしのみ顧客の予約は、");
            sql.AppendLine("    -- 陸支コードが空なので、陸支名称で紐づける");
            sql.AppendLine("    LEFT JOIN");
            sql.AppendLine("    (");
            sql.AppendLine("        SELECT *");
            sql.AppendLine("            FROM");
            sql.AppendLine("                (");
            sql.AppendLine("                    SELECT");
            sql.AppendLine("                          CD_KAISYA");
            sql.AppendLine("                        , CD_TENPO");
            sql.AppendLine("                        , KJ_RIKUSIM");
            sql.AppendLine("                        , KB_NOSYASYU");
            sql.AppendLine("                        , CD_NOGYOTAI");
            sql.AppendLine("                        , NO_NOSEIRI");
            sql.AppendLine("                        , TM_YOTEI");
            sql.AppendLine("                        --目的名称の結合");
            sql.AppendLine("                        , LISTAGG(MJ_MOKUP,'/') WITHIN GROUP( order by CD_MOKUTEKI ) MJ_MOKUP_LIST");
            sql.AppendLine("                        ,ROW_NUMBER() OVER( PARTITION BY CD_KAISYA, CD_TENPO, KJ_RIKUSIM, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI ORDER BY TM_YOTEI ) ROW_NUM");
            sql.AppendLine("                       FROM    TVWL101T");
            sql.AppendLine("                       WHERE   ");
            sql.AppendLine("                                 CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("                             AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("                             AND DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD')");
            sql.AppendLine("                             AND MJ_MOKUP IS NOT NULL");
            sql.AppendLine("                             AND (KB_DELETE IS NULL");
            sql.AppendLine("                                 OR KB_DELETE = '0')");
            sql.AppendLine("                             --未来店の予約に絞る");
            sql.AppendLine("                             AND (CD_STATUS IS NULL");
            sql.AppendLine("                                 OR CD_STATUS= '01')");
            sql.AppendLine("                       GROUP BY ");
            sql.AppendLine("                              CD_KAISYA, CD_TENPO, ");
            sql.AppendLine("                              KJ_RIKUSIM, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI,");
            sql.AppendLine("                              TM_YOTEI");
            sql.AppendLine("                ) ");
            sql.AppendLine("            WHERE ROW_NUM = 1");

            sql.AppendLine("    )T101_VCL");
            sql.AppendLine("    ON ");
            sql.AppendLine("             T101_VCL.CD_KAISYA = T10.CD_KAISYA");
            sql.AppendLine("         AND T101_VCL.CD_TENPO = :CD_TENPO");
            sql.AppendLine("         AND T101_VCL.KJ_RIKUSIM = T11.KJ_RIKUSIM");
            sql.AppendLine("         AND T101_VCL.KB_NOSYASYU = T11.KB_NOSYASYU");
            sql.AppendLine("         AND T101_VCL.CD_NOGYOTAI = T11.CD_NOGYOTAI");
            sql.AppendLine("         AND T101_VCL.NO_NOSEIRI = T11.NO_NOSEIRI");

            sql.AppendLine("    /* 来店予定情報結合(車両ID、顧客IDで紐づけ) */");
            sql.AppendLine("    LEFT JOIN");
            sql.AppendLine("    (");
            sql.AppendLine("        SELECT *");
            sql.AppendLine("            FROM");
            sql.AppendLine("                (");
            sql.AppendLine("                    SELECT");
            sql.AppendLine("                          CD_KAISYA");
            sql.AppendLine("                        , CD_TENPO");
            sql.AppendLine("                        , CD_VCL");
            sql.AppendLine("                        , CD_CSTMR");
            sql.AppendLine("                        , TM_YOTEI");
            sql.AppendLine("                        --目的名称の結合");
            sql.AppendLine("                        , LISTAGG(MJ_MOKUP,'/') WITHIN GROUP( order by CD_MOKUTEKI ) MJ_MOKUP_LIST");
            sql.AppendLine("                        ,ROW_NUMBER() OVER( PARTITION BY CD_KAISYA, CD_TENPO, CD_VCL, CD_CSTMR ORDER BY TM_YOTEI ) ROW_NUM");
            sql.AppendLine("                       FROM    TVWL101T");
            sql.AppendLine("                       WHERE   ");
            sql.AppendLine("                                 CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("                             AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("                             AND DT_YOYAKU = TO_CHAR(SYSDATE, 'YYYYMMDD')");
            sql.AppendLine("                             AND MJ_MOKUP IS NOT NULL");
            sql.AppendLine("                             AND (KB_DELETE IS NULL");
            sql.AppendLine("                                 OR KB_DELETE = '0')");
            sql.AppendLine("                             --未来店の予約に絞る");
            sql.AppendLine("                             AND (CD_STATUS IS NULL");
            sql.AppendLine("                                 OR CD_STATUS= '01')");
            sql.AppendLine("                       GROUP BY ");
            sql.AppendLine("                              CD_KAISYA, CD_TENPO, ");
            sql.AppendLine("                              CD_VCL, CD_CSTMR,");
            sql.AppendLine("                              TM_YOTEI");
            sql.AppendLine("                ) ");
            sql.AppendLine("            WHERE ROW_NUM = 1");

            sql.AppendLine("    )T101_ID");
            sql.AppendLine("    ON ");
            sql.AppendLine("             T101_ID.CD_KAISYA = T10.CD_KAISYA");
            sql.AppendLine("         AND T101_ID.CD_TENPO = :CD_TENPO");
            sql.AppendLine("         AND T101_ID.CD_VCL = T11.CD_VCL");
            sql.AppendLine("         AND T101_ID.CD_CSTMR = T11.CD_CSTMR");

            sql.AppendLine("    /* カラー情報取得 */");
            sql.AppendLine("    --TVWL011TのMJ_COLORに、コードでなく名称が格納されているため、取得は不要");

            sql.AppendLine("    WHERE");
            sql.AppendLine("      T11.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("      AND T10.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("      AND T10.CD_DCSTMR IS NULL");

            if (!string.IsNullOrEmpty(rikusimKj))
            {
                sql.AppendLine("    AND      TRIM(T11.KJ_RIKUSIM) = :KJ_RIKUSIM ");
                string keyrikusimKj = rikusimKj.PadRight(8);
                command.Add(":KJ_RIKUSIM", keyrikusimKj.Trim());
            }
            if (!string.IsNullOrEmpty(noSyasyuKb))
            {
                sql.AppendLine("          AND T11.KB_NOSYASYU = :KB_NOSYASYU ");
                // 登録NO車種区分(右半角スペース埋め)
                string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
                command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            }
            if (!string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("          AND T11.CD_NOGYOTAI = :CD_NOGYOTAI ");
                // 登録NO業態コード(半角カナ変換)
                string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411).PadRight(3);
                command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            }
            if (!string.IsNullOrEmpty(noSeiriNo))
            {
                sql.AppendLine("          AND T11.NO_NOSEIRI = :NO_NOSEIRI");
                // 登録NO整理番号(左0埋め)3
                string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');
                command.Add(":NO_NOSEIRI", keyNoSeiriNo);
            }
            if (!string.IsNullOrEmpty(KnOkyakuse) || !string.IsNullOrEmpty(KnOkyakume))
            {
                string KnOkyaku_zen = "";
                string KnOkyaku = "";


                if (!string.IsNullOrEmpty(KnOkyakuse))
                {
                    string KnOkyakuse_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse,
            Microsoft.VisualBasic.VbStrConv.Wide,
            0x411);
                    string KnOkyakuse_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakuse,
                                Microsoft.VisualBasic.VbStrConv.Narrow,
                                0x411);
                    KnOkyaku_zen += KnOkyakuse_zen.Trim();
                    KnOkyaku += KnOkyakuse_han.Trim();
                }
                if (!string.IsNullOrEmpty(KnOkyakume))
                {
                    string KnOkyakume_zen = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                 Microsoft.VisualBasic.VbStrConv.Wide,
                 0x411);

                    string KnOkyakume_han = Microsoft.VisualBasic.Strings.StrConv(KnOkyakume,
                                Microsoft.VisualBasic.VbStrConv.Narrow,
                                0x411);
                    KnOkyaku_zen += KnOkyakume_zen.Trim();
                    KnOkyaku += KnOkyakume_han.Trim();
                }
                sql.AppendLine("          AND ((TRIM(T10.KN_OKYAKUSE)||''||TRIM(T10.KN_OKYAKUME) LIKE :KN_OKYAKU ||'%' OR TRIM(T10.KN_OKYAKUSE)||''||TRIM(T10.KN_OKYAKUME) LIKE  :KN_OKYAKU_HAN ||'%')");
                sql.AppendLine("          OR (TRIM(T10_2.KN_OKYAKUSE)||''||TRIM(T10_2.KN_OKYAKUME) LIKE :KN_OKYAKU ||'%' OR TRIM(T10_2.KN_OKYAKUSE)||''||TRIM(T10_2.KN_OKYAKUME) LIKE :KN_OKYAKU_HAN ||'%'))");

                // おもてなし-1123 sh.ka 2019/09/18 START
                //sql.AppendLine("          AND ((TRIM(T10.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE ||'%' OR TRIM(T10.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE_HAN ||'%')");
                //sql.AppendLine("          OR (TRIM(T10_2.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE ||'%' OR TRIM(T10_2.KN_OKYAKUSE) LIKE '%'|| :KN_OKYAKUSE_HAN ||'%'))");

                // おもてなし-1123 sh.ka 2019/09/18 END
                command.Add(":KN_OKYAKU", KnOkyaku_zen);
                command.Add(":KN_OKYAKU_HAN", KnOkyaku);
            }
            if (!string.IsNullOrEmpty(KjOkyakum))
            {
                    sql.AppendLine("          AND (T10.KJ_OKYAKUM LIKE  :KJ_OKYAKUM ||'%' OR T10_2.KJ_OKYAKUM LIKE  :KJ_OKYAKUM ||'%')");

                command.Add(":KJ_OKYAKUM", KjOkyakum);
            }
            if (!string.IsNullOrEmpty(NoTel))
            {
                sql.AppendLine("          AND TRIM(T10.NO_TEL)= :NO_TEL");
                command.Add(":NO_TEL", NoTel.Trim());
            }
            if (!string.IsNullOrEmpty(NoSaysyu))
            {
                sql.AppendLine("          AND T11.MJ_SYAMEI LIKE :MJ_SYAMEI||'%'");
                command.Add(":MJ_SYAMEI", NoSaysyu.Trim());
            }
            if (!string.IsNullOrEmpty(CdTantoSc))
            {
                sql.AppendLine("          AND T10.CD_STAFF = :CD_STAFF");
                command.Add(":CD_STAFF", CdTantoSc);
            }
            if (!"1".Equals(allStoreFlg))
            {
                sql.AppendLine("          AND T10.CD_STAFFTEN = :CD_TENPO");
            }
            sql.AppendLine("          ORDER BY T10.CD_CSTMR ASC");
            command.CommandText = sql.ToString();
            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// おもてなし顧客車両情報を取得（存在チェック用）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoListForOmtns(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string CdDcstmr, string CdCstmr)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  T1.*");
            sql.AppendLine("  , T2.*");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL010T T1");
            sql.AppendLine("  LEFT JOIN TVWL011T T2");
            sql.AppendLine("    ON T1.CD_CSTMR = T2.CD_CSTMR");
            if (!string.IsNullOrEmpty(rikusimKj))
            {
                sql.AppendLine("          AND RTRIM(T2.KJ_RIKUSIM, ' 　') = :KJ_RIKUSIM ");
                command.Add(":KJ_RIKUSIM", rikusimKj);
            }
            if (!string.IsNullOrEmpty(noSyasyuKb))
            {
                sql.AppendLine("          AND TRIM(T2.KB_NOSYASYU) = :KB_NOSYASYU ");
                // 登録NO車種区分(右半角スペース埋め)
                string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
                command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            }
            if (!string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("          AND TRIM(T2.CD_NOGYOTAI) = :CD_NOGYOTAI ");
                // 登録NO業態コード(半角カナ変換)
                string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            }
            if (!string.IsNullOrEmpty(noSeiriNo))
            {
                sql.AppendLine("          AND TRIM(T2.NO_NOSEIRI) = :NO_NOSEIRI");
                // 登録NO整理番号(左0埋め)
                string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');
                command.Add(":NO_NOSEIRI", keyNoSeiriNo);
            }
            sql.AppendLine("WHERE");
            sql.AppendLine("  TRIM(T1.CD_KAISYA) = :CD_KAISYA");
            if (!string.IsNullOrEmpty(CdDcstmr))
            {
                sql.AppendLine("          AND T1.CD_DCSTMR = :CD_DCSTMR");
                command.Add(":CD_DCSTMR", CdDcstmr);
            }
            if (!string.IsNullOrEmpty(CdCstmr))
            {
                sql.AppendLine("          AND T1.CD_CSTMR = :CD_CSTMR");
                command.Add(":CD_CSTMR", CdCstmr);
            }

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }


        /// <summary>
        /// おもてなし顧客車両情報を取得（存在チェック用）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCustInfoForOmtns(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("    T1.*");
            sql.AppendLine("  , T2.*");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL010T T1");
            sql.AppendLine("  INNER JOIN TVWL011T T2");
            sql.AppendLine("    ON T1.CD_CSTMR = T2.CD_CSTMR");

            sql.AppendLine("WHERE");
            sql.AppendLine("  TRIM(T1.CD_KAISYA) = :CD_KAISYA");

            if (!string.IsNullOrEmpty(rikusimKj))
            {
                sql.AppendLine("          AND RTRIM(T2.KJ_RIKUSIM, ' 　') = :KJ_RIKUSIM ");
                command.Add(":KJ_RIKUSIM", rikusimKj);
            }
            if (!string.IsNullOrEmpty(noSyasyuKb))
            {
                sql.AppendLine("          AND T2.KB_NOSYASYU = :KB_NOSYASYU ");
                // 登録NO車種区分(右半角スペース埋め)
                string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
                command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            }
            if (!string.IsNullOrEmpty(noGyotaiCd))
            {
                sql.AppendLine("          AND TRIM(T2.CD_NOGYOTAI) = :CD_NOGYOTAI ");
                // 登録NO業態コード(半角カナ変換)
                string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                            Microsoft.VisualBasic.VbStrConv.Katakana |
                            Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            }
            if (!string.IsNullOrEmpty(noSeiriNo))
            {
                sql.AppendLine("          AND TRIM(T2.NO_NOSEIRI) = :NO_NOSEIRI");
                // 登録NO整理番号(左0埋め)
                string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');
                command.Add(":NO_NOSEIRI", keyNoSeiriNo);
            }
            sql.AppendLine("ORDER BY T2.DT_SAKUSEI DESC");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            if (dt != null && dt.Rows.Count != 0)
            {
                return dt;
            }

            // 取得できない場合はNULL
            return null;
        }

        /// <summary>
        /// ゲートカメラマスタ情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd"></param>
        /// <param name="cameraList">除外カメラコードリスト</param>
        /// <returns></returns>
        public DataTable GetGetoCameraMaster(string kaisyaCd, string tenpoCd, string[] cameraList)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine(" SELECT TRIM(CD_GETO) AS CD_GCAMERA ");
            sb.AppendLine("     , MJ_GCAMERANM ");
            sb.AppendLine("     , CD_PAREA ");
            sb.AppendLine("     , MIN(NO_DISPODR) AS NO_DISPODR ");
            sb.AppendLine("  FROM TVWL201M ");
            sb.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("   AND CD_TENPO = :CD_TENPO ");

            // 取得除外カメラコード
            if (cameraList != null && cameraList.Count() != 0)
            {
                sb.Append("   AND CD_GETO NOT IN (");
                for (int i = 0; i < cameraList.Length; i++)
                {
                    if (string.IsNullOrEmpty(cameraList[i]))
                    {
                        continue;
                    }

                    if (i == 0)
                    {
                        sb.Append("'" + cameraList[i] + "'");
                    }
                    else
                    {
                        sb.Append(", '" + cameraList[i] + "'");
                    }
                }
                sb.AppendLine(")");
            }
            sb.AppendLine(" GROUP BY CD_GETO ");
            sb.AppendLine("        , MJ_GCAMERANM ");
            sb.AppendLine("        , CD_PAREA ");
            sb.AppendLine(" ORDER BY NO_DISPODR  ");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 顧客車両情報を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="CdCstmr"></param>
        /// <param name="CdVcl"></param>
        /// <returns></returns>
        public DataTable GetCarAndCostomerInfo(string kaisyaCd, string CdCstmr, string CdVcl)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  T1.*");
            sql.AppendLine("  , T2.*");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL010T T1");
            sql.AppendLine("  LEFT JOIN TVWL011T T2");
            sql.AppendLine("    ON T1.CD_CSTMR = T2.CD_CSTMR");
            sql.AppendLine("WHERE");
            sql.AppendLine("  TRIM(T1.CD_KAISYA) = :CD_KAISYA");
            sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR");
            sql.AppendLine("    AND T2.CD_VCL = :CD_VCL");

            command.CommandText = sql.ToString();

            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_CSTMR", CdCstmr);
            command.Add(":CD_VCL", CdVcl);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// SCリストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="scCode">SC役職コード</param>
        /// <returns>スタッフ情報</returns>
        public DataTable GetSCSyainList(string kaisyaCd, string tenpoCd, string scCode)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("SELECT DISTINCT");
                sb.AppendLine("  CD_KAISYA");
                sb.AppendLine("  , CD_TENPO");
                sb.AppendLine("  , CD_SYAIN AS CD");
                sb.AppendLine("  , TRIM(SYAINSEIYAKU) AS VALUE");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL224V");
                sb.AppendLine("WHERE");
                sb.AppendLine("  CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  and CD_TENPO = :CD_TENPO");
                sb.AppendLine("  and CD_YAKUSYOKU = :CD_YAKUSYOKU");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  CD_SYAIN");

                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_YAKUSYOKU", scCode);

                command.CommandText = sb.ToString();

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 陸支名称リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <returns>スタッフ情報</returns>
        public DataTable GetRikusiList(string kaisyaCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("SELECT ");
                sb.AppendLine("    RTRIM(KJ_RIKUSIM,' 　') AS CD");
                sb.AppendLine("  , RTRIM(KJ_RIKUSIM,' 　') AS VALUE");
                sb.AppendLine("FROM");
                sb.AppendLine("  TBV0213M@AI21J");
                sb.AppendLine("WHERE");
                sb.AppendLine("      CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  AND MJ_SYASYUKT = '1'");
                sb.AppendLine("GROUP BY");
                sb.AppendLine("  KJ_RIKUSIM");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  CASE WHEN ");
                sb.AppendLine("    MIN(MJ_NARABIJY) = '  ' THEN 1 ELSE 0 END ");
                sb.AppendLine("  , MIN(MJ_NARABIJY) ");
                sb.AppendLine("  , MIN(CD_RIKUSI)");

                command.Add(":CD_KAISYA", kaisyaCd);

                command.CommandText = sb.ToString();

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 陸支名称から陸支コードを取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="rikusimKj">陸支名称</param>
        /// <returns></returns>
        public string GetRikushiCd(string kaisyaCd, string rikusimKj)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT CD_RIKUSI");
            sql.AppendLine("  FROM TBV0213M@AI21J");
            sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("   AND RTRIM(KJ_RIKUSIM,'　') = :KJ_RIKUSIM");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":KJ_RIKUSIM", rikusimKj);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            //データが0件の場合、空文字を返却
            if (dt.Rows.Count == 0)
            {
                return string.Empty;
            }
            else
            {
                return dt.Rows[0]["CD_RIKUSI"].ToString();
            }
        }

        #endregion
    }
}
