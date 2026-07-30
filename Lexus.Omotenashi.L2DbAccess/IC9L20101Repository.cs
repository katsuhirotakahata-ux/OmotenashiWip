using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;
using System;
using System.Data;
using System.Data.Common;
using System.Text;
using Microsoft.VisualBasic;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// ナンバー通知APIデータアクセスクラスのインターフェイス
    /// </summary>
    class IC9L20101Repository : BaseRepository, IIC9L20101Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L20101Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion
        #region 公開関数
        /// <summary>
        /// 受信ナンバーを来店通知_非通知車両と照合する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>来店通知_非通知車両情報の数</returns>
        public int GetNonNotificationVehicle(string kaisyaCd, string tenpoCd, string rikusimKj,
            string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT CD_HTSYARYO");
            sql.AppendLine("  FROM TVWL228T");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("   AND RTRIM(KJ_RIKUSIM,' 　') = RTRIM(:KJ_RIKUSIM,' 　')");
            sql.AppendLine("   AND KB_NOSYASYU = :KB_NOSYASYU");
            sql.AppendLine("   AND CD_NOGYOTAI = :CD_NOGYOTAI");
            sql.AppendLine("   AND NO_NOSEIRI = :NO_NOSEIRI");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":KJ_RIKUSIM", rikusimKj);
            command.Add(":KB_NOSYASYU", noSyasyuKb);
            command.Add(":CD_NOGYOTAI", noGyotaiCd);
            command.Add(":NO_NOSEIRI", noSeiriNo);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt.Rows.Count;
        }

        /// <summary>
        /// 受信ナンバーからAi21の車両情報と顧客情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoForAi21j(string kaisyaCd, string tenpoCd, string rikusimKj,
            string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // 登録NO陸支名称(右全角スペース埋め)
            string keyRikusimKj = (rikusimKj ?? string.Empty).PadRight(4, '　').Substring(0, 4);
            // 登録NO車種区分(右半角スペース埋め)
            string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
            // 登録NO業態コード(半角カナ変換)
            string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                Microsoft.VisualBasic.VbStrConv.Katakana |
                Microsoft.VisualBasic.VbStrConv.Narrow,
                0x411);
            // 登録NO整理番号(左0埋め)
            string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" SELECT ");
            sql.AppendLine("   VHC.CD_KAISYA ");
            sql.AppendLine("   , VHC.ID_CSTMR AS CD_DCSTMR ");
            sql.AppendLine("   , VHC.CD_NORIKUSI ");
            sql.AppendLine("   , VHC.KB_NOSYASYU ");
            sql.AppendLine("   , VHC.CD_NOGYOTAI ");
            sql.AppendLine("   , VHC.NO_NOSEIRI ");
            sql.AppendLine("   , VHC.DD_SYOTORO ");
            sql.AppendLine("   , VHC.MJ_SYAMEI ");
            sql.AppendLine("   , VHC.MJ_FRAMEKAT ");
            sql.AppendLine("   , VHC.NO_FRAME ");
            sql.AppendLine("   , VHC.CD_COLOR AS MJ_COLOR ");
            sql.AppendLine("   , P008.CD_STAFF ");
            sql.AppendLine("   , P008.CD_STAFFTEN ");
            sql.AppendLine("   , T04.NO_TEL ");
            sql.AppendLine("   , T08.NO_KEITAI ");
            sql.AppendLine("   , T08.KB_SEIBETU AS KB_SEX ");
            sql.AppendLine("   , LTRIM(RTRIM(T04.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(T04.KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM  ");
            sql.AppendLine("   , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE ");
            sql.AppendLine("   , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME ");
            sql.AppendLine("   , TRIM(T04.KJ_OKYAKUM1) AS KJ_OKYAKUM1 ");
            sql.AppendLine("   , TRIM(T04.KJ_OKYAKUM2) AS KJ_OKYAKUM2 ");
            sql.AppendLine("   , M018.CD_HANKAISY AS CD_HANKAISY ");
            sql.AppendLine("   , M018.CD_HANTENPO AS CD_HANTENPO ");
            sql.AppendLine("   , M018.KB_SYRYSKBT AS KB_SYRYSKBT ");
            sql.AppendLine("   , M018.MJ_SIYOSYA ");
            sql.AppendLine("  FROM ");
            sql.AppendLine("   (  ");
            sql.AppendLine("         SELECT ");
            sql.AppendLine("           T05.CD_HANBAITEN ");
            sql.AppendLine("           , T05.CD_KAISYA ");
            sql.AppendLine("           , P044.KJ_RIKUSIM ");
            sql.AppendLine("           , T05.CD_NORIKUSI ");
            sql.AppendLine("           , T05.KB_NOSYASYU ");
            sql.AppendLine("           , T05.CD_NOGYOTAI ");
            sql.AppendLine("           , T05.NO_NOSEIRI ");
            sql.AppendLine("           , T05.CD_OKYAKU AS ID_CSTMR ");
            sql.AppendLine("           , T05.MJ_SYAMEI ");
            sql.AppendLine("           , T05.CD_COLOR ");
            sql.AppendLine("           , T05.MJ_FRAMEKAT ");
            sql.AppendLine("           , T05.NO_FRAME ");
            sql.AppendLine("           , T05.DD_SYODOTOR AS DD_SYOTORO  ");
            sql.AppendLine("         FROM ");
            sql.AppendLine("           TBAZ017M T05  /*車両基本ＤＢ*/ ");
            sql.AppendLine("           INNER JOIN TBV0213M P044 /*陸支コードDB*/ ");
            sql.AppendLine("             ON P044.CD_HANBAITEN = T05.CD_HANBAITEN  ");
            sql.AppendLine("             AND P044.CD_RIKUSI = T05.CD_NORIKUSI  ");
            sql.AppendLine("             AND P044.CD_KAISYA = T05.CD_KAISYA  ");
            sql.AppendLine("         WHERE ");
            sql.AppendLine("           T05.CD_HANBAITEN = :CD_HANBAITEN  ");
            sql.AppendLine("           AND T05.CD_KAISYA = :CD_KAISYA  ");
            sql.AppendLine("           AND P044.KJ_RIKUSIM = :KJ_RIKUSIM  ");
            sql.AppendLine("           AND T05.KB_NOSYASYU = :KB_NOSYASYU  ");
            sql.AppendLine("           AND T05.CD_NOGYOTAI = :CD_NOGYOTAI  ");
            sql.AppendLine("           AND T05.NO_NOSEIRI = :NO_NOSEIRI ");
            sql.AppendLine("   ) VHC  ");
            sql.AppendLine("   LEFT JOIN TBAZ000M T04 /* 顧客基本ＤＢ */ ");
            sql.AppendLine("     ON T04.CD_HANBAITEN = VHC.CD_HANBAITEN  ");
            sql.AppendLine("     AND T04.CD_KAISYA = VHC.CD_KAISYA  ");
            sql.AppendLine("     AND T04.CD_OKYAKU = VHC.ID_CSTMR  ");
            sql.AppendLine("   LEFT JOIN  ");
            sql.AppendLine("      ( ");
            sql.AppendLine("         SELECT T.CD_HANBAITEN  ");
            sql.AppendLine("              , T.CD_KAISYA  ");
            sql.AppendLine("              , T.CD_OKYAKU  ");
            sql.AppendLine("              , T.CD_STAFFTEN ");
            sql.AppendLine("              , T.CD_STAFF ");
            sql.AppendLine("           FROM  ");
            sql.AppendLine("           ( ");
            sql.AppendLine("            SELECT UT.CD_HANBAITEN  ");
            sql.AppendLine("                 , UT.CD_KAISYA  ");
            sql.AppendLine("                 , UT.CD_OKYAKU  ");
            sql.AppendLine("                 , UT.CD_STAFFTEN , UT.CD_STAFF  ");
            sql.AppendLine("                 , ROW_NUMBER() OVER ( ");
            sql.AppendLine("                     PARTITION BY UT.CD_KAISYA  ");
            sql.AppendLine("                                 , UT.CD_OKYAKU  ");
            // おもてなし-1242 2019/11/18 sh.ka START
            sql.AppendLine("                         ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_STAFFTEN THEN 0  ");
            sql.AppendLine("                                       ELSE 1  ");
            sql.AppendLine("                                  END  ");
            sql.AppendLine("                                 ,CASE WHEN UT.KB_TANTOBUN = '3' THEN 2 --ＤＵＯ担当");
            sql.AppendLine("                                       WHEN UT.KB_TANTOBUN = '5' THEN 3 --レクサス担当");
            sql.AppendLine("                                       WHEN UT.KB_TANTOBUN = '1' THEN 4 --主担当");
            sql.AppendLine("                                       WHEN UT.KB_TANTOBUN = '4' THEN 5 --Ｕ－Ｃａｒ担当");
            sql.AppendLine("                                       WHEN UT.KB_TANTOBUN = '2' THEN 6 --サブ担当");
            sql.AppendLine("                                       ELSE 7  ");
            sql.AppendLine("                                  END  ");
            //sql.AppendLine("                         ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_STAFFTEN THEN 0  ");
            //sql.AppendLine("                                       ELSE 0  ");
            //sql.AppendLine("                                  END  ");
            //sql.AppendLine("                                , CASE WHEN UT.KB_TANTOBUN = '5'  THEN '0'  ");
            //sql.AppendLine("                                       ELSE UT.KB_TANTOBUN   ");
            //sql.AppendLine("                                  END  ");
            //sql.AppendLine("                                , UT.KB_TANTOBUN  ");
            // おもてなし-1242 2019/11/18 sh.ka END
            sql.AppendLine("                   ) PICK ");
            sql.AppendLine("              FROM TBAZ006M UT ");
            sql.AppendLine("             WHERE UT.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("               AND UT.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("           ) T ");
            sql.AppendLine("          WHERE T.PICK = 1 ");
            sql.AppendLine("       ) P008 ");
            sql.AppendLine("      ON  T04.CD_HANBAITEN = P008.CD_HANBAITEN ");
            sql.AppendLine("     AND  T04.CD_KAISYA = P008.CD_KAISYA ");
            sql.AppendLine("     AND  T04.CD_OKYAKU = P008.CD_OKYAKU ");
            sql.AppendLine("   LEFT JOIN TBV0214M M2141 /* 社員DB */ ");
            sql.AppendLine("     ON P008.CD_HANBAITEN = M2141.CD_HANBAITEN  ");
            sql.AppendLine("     AND P008.CD_KAISYA = M2141.CD_KAISYA  ");
            sql.AppendLine("     AND P008.CD_STAFF = M2141.CD_SYAIN  ");
            sql.AppendLine("   LEFT JOIN TBAZ001M T08 /* 顧客付加ＤＢ */ ");
            sql.AppendLine("   ON VHC.CD_HANBAITEN = T08.CD_HANBAITEN ");
            sql.AppendLine("   AND VHC.ID_CSTMR = T08.CD_OKYAKU ");
            sql.AppendLine("   AND VHC.CD_KAISYA = T08.CD_KAISYA ");
            sql.AppendLine("  LEFT JOIN TBAZ018M M018 /* 車両付加DB */ ");
            sql.AppendLine("     ON VHC.CD_HANBAITEN = M018.CD_HANBAITEN ");
            sql.AppendLine("     AND VHC.CD_KAISYA = M018.CD_KAISYA ");
            sql.AppendLine("     AND VHC.ID_CSTMR = M018.CD_OKYAKU ");
            sql.AppendLine("     AND VHC.CD_NORIKUSI = M018.CD_NORIKUSI ");
            sql.AppendLine("     AND VHC.KB_NOSYASYU = M018.KB_NOSYASYU ");
            sql.AppendLine("     AND VHC.CD_NOGYOTAI = M018.CD_NOGYOTAI ");
            sql.AppendLine("     AND VHC.NO_NOSEIRI = M018.NO_NOSEIRI ");
            sql.AppendLine("  LEFT JOIN TBV0201M M201 /* 共通店舗DB */ ");
            sql.AppendLine("     ON M018.CD_HANBAITEN = M201.CD_HANBAITEN ");
            sql.AppendLine("     AND M018.CD_KAISYA = M201.CD_KAISYA ");
            sql.AppendLine("     AND M018.CD_HANTENPO = M201.CD_TENPO ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_STAFFTEN", tenpoCd);
            command.Add(":KJ_RIKUSIM", keyRikusimKj);
            command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            command.Add(":NO_NOSEIRI", keyNoSeiriNo);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 受信ナンバーからi-CROP-Jの車両情報と顧客情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoForICJ(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // 登録NO陸支名称(右全角スペース埋め)
            string keyRikusimKj = (rikusimKj ?? string.Empty).PadRight(4, '　').Substring(0, 4);
            // 登録NO車種区分(右半角スペース埋め)
            string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
            // 登録NO業態コード(半角カナ変換)
            string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                        Microsoft.VisualBasic.VbStrConv.Katakana |
                        Microsoft.VisualBasic.VbStrConv.Narrow,
                        0x411);
            // 登録NO整理番号(左0埋め)
            string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("  SELECT VHC.CD_KAISYA ");
            sql.AppendLine("       , VHC.ID_CSTMR AS CD_DCSTMR ");
            sql.AppendLine("       , VHC.CD_NORIKUSI ");
            sql.AppendLine("       , VHC.KB_NOSYASYU ");
            sql.AppendLine("       , VHC.CD_NOGYOTAI ");
            sql.AppendLine("       , VHC.NO_NOSEIRI ");
            sql.AppendLine("       , CASE WHEN TRIM(VHC.DD_SYOTORO) IS NULL THEN NULL ");
            sql.AppendLine("              ELSE TO_DATE(VHC.DD_SYOTORO,'YYYYMMDD') ");
            sql.AppendLine("         END AS DD_SYOTORO ");
            sql.AppendLine("       , VHC.MJ_SYAMEI ");
            sql.AppendLine("       , VHC.MJ_FRAMEKAT ");
            sql.AppendLine("       , VHC.NO_FRAME ");
            sql.AppendLine("       , VHC.CD_COLOR AS MJ_COLOR ");
            sql.AppendLine("       , NVL(P008.CD_STAFFTEN, T08.CD_JTTENPO) AS CD_STAFFTEN ");
            sql.AppendLine("       , NVL(P008.CD_STAFF, T08.CD_JTSTAFF) AS CD_STAFF ");
            sql.AppendLine("       , T04.NO_TEL ");
            sql.AppendLine("       , NVL(T008.NO_KEITAI, T08.NO_KEITAI) AS NO_KEITAI ");
            sql.AppendLine("       , T08.KB_SEIBETU AS KB_SEX ");
            sql.AppendLine("       , LTRIM(RTRIM(T04.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(T04.KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM  ");
            sql.AppendLine("       , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE ");
            sql.AppendLine("       , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME ");
            sql.AppendLine("       , TRIM(T04.KJ_OKYAKUM1) AS KJ_OKYAKUM1 ");
            sql.AppendLine("       , TRIM(T04.KJ_OKYAKUM2) AS KJ_OKYAKUM2 ");
            sql.AppendLine("       , M201.KJ_TENTANMS AS MJ_KONYUTENPO ");
            sql.AppendLine("    FROM ");
            sql.AppendLine("    (  ");
            sql.AppendLine("     SELECT T05.CD_HANBAITEN ");
            sql.AppendLine("          , T05.CD_KAISYA ");
            sql.AppendLine("          , P044.KJ_RIKUSIM ");
            sql.AppendLine("          , T05.CD_NORIKUSI ");
            sql.AppendLine("          , T05.KB_NOSYASYU ");
            sql.AppendLine("          , T05.CD_NOGYOTAI ");
            sql.AppendLine("          , T05.NO_NOSEIRI ");
            sql.AppendLine("          , T05.CD_OKYAKU AS ID_CSTMR ");
            sql.AppendLine("          , T05.MJ_SYAMEI ");
            sql.AppendLine("          , T05.CD_COLOR ");
            sql.AppendLine("          , T05.MJ_FRAMEKAT ");
            sql.AppendLine("          , T05.NO_FRAME ");
            sql.AppendLine("          , T05.DD_SYOTORO  ");
            sql.AppendLine("          , T05.DT_KOSIN  ");
            sql.AppendLine("       FROM TBTEC05G T05  /*車両管理ＤＢ*/ ");
            sql.AppendLine("      INNER JOIN TBV0213M P044 /*陸支コードDB*/ ");
            sql.AppendLine("         ON P044.CD_HANBAITEN = T05.CD_HANBAITEN ");
            sql.AppendLine("        AND P044.CD_RIKUSI = T05.CD_NORIKUSI ");
            sql.AppendLine("        AND P044.CD_KAISYA = T05.CD_KAISYA  ");
            sql.AppendLine("      WHERE T05.CD_HANBAITEN = :CD_HANBAITEN  ");
            sql.AppendLine("        AND T05.CD_KAISYA = :CD_KAISYA  ");
            sql.AppendLine("        AND P044.KJ_RIKUSIM = :KJ_RIKUSIM  ");
            sql.AppendLine("        AND T05.KB_NOSYASYU = :KB_NOSYASYU  ");
            sql.AppendLine("        AND T05.CD_NOGYOTAI = :CD_NOGYOTAI  ");
            sql.AppendLine("        AND T05.NO_NOSEIRI = :NO_NOSEIRI ");
            sql.AppendLine("    ) VHC  ");
            sql.AppendLine("    LEFT JOIN TBTEC04G T04 /* 顧客管理ＤＢ */ ");
            sql.AppendLine("      ON T04.CD_HANBAITEN = VHC.CD_HANBAITEN  ");
            sql.AppendLine("     AND T04.CD_KAISYA = VHC.CD_KAISYA  ");
            sql.AppendLine("     AND T04.CD_OKYAKU = VHC.ID_CSTMR  ");
            sql.AppendLine("    LEFT JOIN TBTEC08G T08 /* Ｊ顧客付加ＤＢ */ ");
            sql.AppendLine("      ON VHC.CD_HANBAITEN = T08.CD_HANBAITEN ");
            sql.AppendLine("     AND VHC.ID_CSTMR = T08.CD_OKYAKU ");
            sql.AppendLine("     AND VHC.CD_KAISYA = T08.CD_KAISYA ");
            sql.AppendLine("    LEFT JOIN TBV0214M M2142 /* 社員DB */  ");
            sql.AppendLine("      ON T08.CD_HANBAITEN = M2142.CD_HANBAITEN  ");
            sql.AppendLine("     AND T08.CD_JTSTAFF = M2142.CD_SYAIN  ");
            sql.AppendLine("     AND T08.CD_KAISYA = M2142.CD_KAISYA  ");
            sql.AppendLine("    LEFT JOIN ");
            sql.AppendLine("       (  ");
            sql.AppendLine("         SELECT T.CD_HANBAITEN   ");
            sql.AppendLine("              , T.CD_KAISYA   ");
            sql.AppendLine("              , T.CD_OKYAKU   ");
            sql.AppendLine("              , T.CD_STAFFTEN  ");
            sql.AppendLine("              , T.CD_STAFF  ");
            sql.AppendLine("           FROM   ");
            sql.AppendLine("           (  ");
            sql.AppendLine("            SELECT UT.CD_HANBAITEN   ");
            sql.AppendLine("                 , UT.CD_KAISYA   ");
            sql.AppendLine("                 , UT.CD_OKYAKU   ");
            sql.AppendLine("                 , UT.CD_STAFFTEN , UT.CD_STAFF   ");
            sql.AppendLine("                 , ROW_NUMBER() OVER (  ");
            sql.AppendLine("                     PARTITION BY UT.CD_KAISYA   ");
            sql.AppendLine("                                 , UT.CD_OKYAKU   ");
            sql.AppendLine("                         ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_STAFFTEN  THEN 0   ");
            sql.AppendLine("                                       ELSE 0   ");
            sql.AppendLine("                                  END   ");
            sql.AppendLine("                                , CASE WHEN UT.KB_TANTOBUN = '5'  THEN '0'   ");
            sql.AppendLine("                                       ELSE UT.KB_TANTOBUN    ");
            sql.AppendLine("                                  END   ");
            sql.AppendLine("                                , UT.KB_TANTOBUN   ");
            sql.AppendLine("                   ) PICK  ");
            sql.AppendLine("              FROM TBAZ006M UT  ");
            sql.AppendLine("             WHERE UT.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("               AND UT.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("           ) T  ");
            sql.AppendLine("          WHERE T.PICK = 1  ");
            sql.AppendLine("       ) P008  /* 顧客担当DB */ ");
            sql.AppendLine("      ON T04.CD_HANBAITEN = P008.CD_HANBAITEN ");
            sql.AppendLine("     AND T04.CD_KAISYA = P008.CD_KAISYA ");
            sql.AppendLine("     AND T04.CD_OKYAKU = P008.CD_OKYAKU ");
            sql.AppendLine("    LEFT JOIN TBV0214M M2142I /* 社員DB */  ");
            sql.AppendLine("      ON P008.CD_HANBAITEN = M2142I.CD_HANBAITEN  ");
            sql.AppendLine("     AND P008.CD_STAFF = M2142I.CD_SYAIN  ");
            sql.AppendLine("     AND P008.CD_KAISYA = M2142I.CD_KAISYA  ");
            sql.AppendLine("    LEFT JOIN TBAZ001M T008 /* 顧客付加ＤＢ */ ");
            sql.AppendLine("      ON T04.CD_HANBAITEN = T008.CD_HANBAITEN ");
            sql.AppendLine("     AND T04.CD_OKYAKU = T008.CD_OKYAKU ");
            sql.AppendLine("     AND T04.CD_KAISYA = T008.CD_KAISYA ");
            sql.AppendLine("    LEFT JOIN TBAZ018M M018 /* 車両付加DB */ ");
            sql.AppendLine("      ON VHC.CD_HANBAITEN = M018.CD_HANBAITEN ");
            sql.AppendLine("     AND VHC.CD_KAISYA = M018.CD_KAISYA ");
            sql.AppendLine("     AND VHC.ID_CSTMR = M018.CD_OKYAKU ");
            sql.AppendLine("     AND VHC.CD_NORIKUSI = M018.CD_NORIKUSI ");
            sql.AppendLine("     AND VHC.KB_NOSYASYU = M018.KB_NOSYASYU ");
            sql.AppendLine("     AND VHC.CD_NOGYOTAI = M018.CD_NOGYOTAI ");
            sql.AppendLine("     AND VHC.NO_NOSEIRI = M018.NO_NOSEIRI ");
            sql.AppendLine("    LEFT JOIN TBV0201M M201 /* 共通店舗DB */ ");
            sql.AppendLine("      ON M018.CD_HANBAITEN = M201.CD_HANBAITEN ");
            sql.AppendLine("     AND M018.CD_KAISYA = M201.CD_KAISYA ");
            sql.AppendLine("     AND M018.CD_HANTENPO = M201.CD_TENPO ");

            // i-CROP-Jの自店舗の情報を優先
            // i-CROP-Jに自店舗の情報がなければ、一番新しい情報を表示
            sql.AppendLine("   ORDER BY ");
            sql.AppendLine("         CASE WHEN P008.CD_STAFFTEN = :CD_STAFFTEN  THEN 0 ");
            sql.AppendLine("              ELSE 1 ");
            sql.AppendLine("         END ");
            sql.AppendLine("       , VHC.DT_KOSIN DESC ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":KJ_RIKUSIM", keyRikusimKj);
            command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            command.Add(":NO_NOSEIRI", keyNoSeiriNo);
            command.Add(":CD_STAFFTEN", tenpoCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 受信ナンバーからおもてなし_顧客基本とおもてなし_車両基本を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoForOmotenashi(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // 登録NO車種区分(右半角スペース埋め)
            string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
            // 登録NO整理番号(左0埋め)
            string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  T1.*");
            sql.AppendLine("  , T2.*");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL011T T1");
            sql.AppendLine("  INNER JOIN TVWL010T T2");
            sql.AppendLine("    ON T1.CD_HANBAITEN = T2.CD_HANBAITEN");
            sql.AppendLine("    AND T1.CD_CSTMR = T2.CD_CSTMR");
            sql.AppendLine("WHERE");
            sql.AppendLine("  T1.CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("  AND T1.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("  AND T2.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("  AND T1.KJ_RIKUSIM = :KJ_RIKUSIM");
            sql.AppendLine("  AND T1.KB_NOSYASYU = :KB_NOSYASYU");
            sql.AppendLine("  AND T1.CD_NOGYOTAID = :CD_NOGYOTAID");
            sql.AppendLine("  AND T1.NO_NOSEIRI = :NO_NOSEIRI");
            sql.AppendLine("ORDER BY T1.DT_KOSIN DESC");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            //command.Add(":CD_TENPO", tenpoCd);
            string keyRikusimKj = (rikusimKj ?? string.Empty).Trim();
            keyRikusimKj = ChangeValue(keyRikusimKj, 8);
            command.Add(":KJ_RIKUSIM", keyRikusimKj);
            command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            string cdNogyotaid = (noGyotaiCd ?? string.Empty).Trim();
            cdNogyotaid = ChangeValue(cdNogyotaid, 3);
            command.Add(":CD_NOGYOTAID", cdNogyotaid);
            command.Add(":NO_NOSEIRI", keyNoSeiriNo);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 車両情報から未登録顧客テーブルの顧客情報を取得する
        /// </summary>
        /// <param name="costomerID">顧客ID</param>
        /// <returns>顧客情報</returns>
        public DataTable GetUnRegisteredCostomerInfo(string costomerID)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT ID_CSTMR");
            sql.AppendLine("     , CD_KAISYA");
            sql.AppendLine("     , CD_TENPO");
            sql.AppendLine("     , KN_MEIGIME");
            sql.AppendLine("     , KJ_MEIGIME");
            sql.AppendLine("     , DT_SAKUSEI");
            sql.AppendLine("     , DT_KOSIN");
            sql.AppendLine("     , CD_SKSISYA");
            sql.AppendLine("     , CD_KSNSYA");
            sql.AppendLine("     , CD_SKSIKINO");
            sql.AppendLine("     , CD_KSNKINO");
            sql.AppendLine("  FROM TVWL209T");
            sql.AppendLine(" WHERE ID_CSTMR = :ID_CSTMR");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":ID_CSTMR", costomerID);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 来店通知情報の登録
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kentiDt">検知日時</param>
        /// <param name="rikusimKj">登録ＮＯ陸支名称</param>
        /// <param name="noSyasyuKb">登録ＮＯ車種区分</param>
        /// <param name="noGyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="noSeiriNo">登録ＮＯ整理番号</param>
        /// <param name="gKameraCd">ゲートカメラコード</param>
        /// <param name="syasyuKb">車種区分</param>
        /// <param name="inOutkb">入出区分</param>
        /// <param name="vclpicnmMj">車両画像ファイル名</param>
        /// <param name="rttKb">通知区分</param>
        /// <param name="tohoFg">徒歩来店フラグ</param>
        /// <param name="ukestCd">受付ステータス</param>
        /// <returns>処理結果</returns>
        public int SetNonNotificationVehicle(decimal rttCd, string kaisyaCd, string tenpoCd, string kentiDt, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string gKameraCd, string syasyuKb, string inOutkb, string vclpicnmMj, string rttKb, string tohoFg, string ukestCd)
        {
            int ret;

            try
            {
                this.Connection.Open();
                using (var tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        DbCommand command = this.Connection.CreateCommand();
                        command.Transaction = tx;

                        // SQL構築
                        StringBuilder sql = new StringBuilder();

                        sql.AppendLine("INSERT ");
                        sql.AppendLine("  INTO TVWL225T ( ");
                        sql.AppendLine("       CD_HANBAITEN ");
                        sql.AppendLine("     , CD_RTT ");
                        sql.AppendLine("     , CD_KAISYA ");
                        sql.AppendLine("     , CD_TENPO ");
                        sql.AppendLine("     , DT_KENTI ");
                        sql.AppendLine("     , KJ_RIKUSIM ");
                        sql.AppendLine("     , KB_NOSYASYU ");
                        sql.AppendLine("     , CD_NOGYOTAI ");
                        sql.AppendLine("     , NO_NOSEIRI ");
                        sql.AppendLine("     , CD_GCAMERA ");
                        sql.AppendLine("     , KB_SYASYU ");
                        sql.AppendLine("     , KB_INOUT ");
                        sql.AppendLine("     , MJ_VCLPICNM ");
                        sql.AppendLine("     , KB_RTT ");
                        sql.AppendLine("     , FG_TOHO ");
                        sql.AppendLine("     , CD_UKEST ");
                        sql.AppendLine("     , DT_SAKUSEI ");
                        sql.AppendLine("     , DT_KOSIN ");
                        sql.AppendLine("     , CD_SKSISYA ");
                        sql.AppendLine("     , CD_KSNSYA ");
                        sql.AppendLine("     , CD_SKSIKINO ");
                        sql.AppendLine("     , CD_KSNKINO ");
                        sql.AppendLine(") ");
                        sql.AppendLine("VALUES ( ");
                        sql.AppendLine("       :CD_HANBAITEN ");
                        sql.AppendLine("     , :CD_RTT ");
                        sql.AppendLine("     , :CD_KAISYA ");
                        sql.AppendLine("     , :CD_TENPO ");
                        sql.AppendLine("     , :DT_KENTI ");
                        sql.AppendLine("     , :KJ_RIKUSIM ");
                        sql.AppendLine("     , :KB_NOSYASYU ");
                        sql.AppendLine("     , :CD_NOGYOTAI ");
                        sql.AppendLine("     , :NO_NOSEIRI ");
                        sql.AppendLine("     , :CD_GCAMERA ");
                        sql.AppendLine("     , :KB_SYASYU ");
                        sql.AppendLine("     , :KB_INOUT ");
                        sql.AppendLine("     , :MJ_VCLPICNM ");
                        sql.AppendLine("     , :KB_RTT ");
                        sql.AppendLine("     , :FG_TOHO ");
                        sql.AppendLine("     , :CD_UKEST ");
                        sql.AppendLine("     , SYSDATE ");
                        sql.AppendLine("     , SYSDATE ");
                        sql.AppendLine("     , :CD_SKSISYA ");
                        sql.AppendLine("     , :CD_KSNSYA ");
                        sql.AppendLine("     , :CD_SKSIKINO ");
                        sql.AppendLine("     , :CD_KSNKINO ");
                        sql.AppendLine(") ");

                        command.CommandText = sql.ToString();

                        // パラメータ構築
                        command.Add(":CD_HANBAITEN", ChangeNulltoDBNull(this.HanbaitenCd));
                        command.Add(":CD_RTT", ChangeNulltoDBNull(rttCd));
                        command.Add(":CD_KAISYA", ChangeNulltoDBNull(kaisyaCd));
                        command.Add(":CD_TENPO", ChangeNulltoDBNull(tenpoCd));
                        command.Add(":DT_KENTI", ChangeNulltoDBNull(DateTime.Parse(kentiDt)));
                        command.Add(":KJ_RIKUSIM", ChangeNulltoDBNull(rikusimKj));
                        command.Add(":KB_NOSYASYU", ChangeNulltoDBNull(noSyasyuKb));
                        command.Add(":CD_NOGYOTAI", ChangeNulltoDBNull(noGyotaiCd));
                        command.Add(":NO_NOSEIRI", ChangeNulltoDBNull(noSeiriNo));
                        command.Add(":CD_GCAMERA", ChangeNulltoDBNull(gKameraCd));
                        command.Add(":KB_SYASYU", ChangeNulltoDBNull(syasyuKb));
                        command.Add(":KB_INOUT", ChangeNulltoDBNull(inOutkb));
                        command.Add(":MJ_VCLPICNM", ChangeNulltoDBNull(vclpicnmMj));
                        command.Add(":KB_RTT", ChangeNulltoDBNull(rttKb));
                        command.Add(":FG_TOHO", ChangeNulltoDBNull(tohoFg));
                        command.Add(":CD_UKEST", ChangeNulltoDBNull(ukestCd));
                        command.Add(":CD_SKSISYA", ChangeNulltoDBNull(this.UserId));
                        command.Add(":CD_KSNSYA", ChangeNulltoDBNull(this.UserId));
                        command.Add(":CD_SKSIKINO", ChangeNulltoDBNull(this.ProgramId));
                        command.Add(":CD_KSNKINO", ChangeNulltoDBNull(this.ProgramId));

                        ret = this.ExecuteNonQuery(command);

                        tx.Commit();
                    }
                    catch (Exception)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();

                        throw;
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }

            return ret;
        }

        /// <summary>
        /// 来店通知IDを取得
        /// </summary>
        /// <returns>来店通知ID</returns>
        public decimal GetRttCd(DbTransaction trans = null)
        {
            DbCommand command = this.Connection.CreateCommand();
            if (trans != null)
            {
                command.Transaction = trans;
            }

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TVWL225S.NEXTVAL AS CD_RTT ");
            sql.AppendLine("  FROM DUAL ");

            command.CommandText = sql.ToString();

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            decimal rttCd = 0;

            if (dt.Rows.Count > 0)
            {
                try
                {
                    rttCd = Convert.ToDecimal(dt.Rows[0]["CD_RTT"]);
                }
                catch (Exception)
                {
                    rttCd = 0;
                }
            }

            return rttCd;
        }

        /// <summary>
        /// nullをDBNullに変換して返す
        /// </summary>
        /// <param name="value">object</param>
        /// <returns>object</returns>
        private object ChangeNulltoDBNull(object value)
        {
            if (value == null)
            {
                return DBNull.Value;
            }
            return value;
        }

        /// <summary>
        /// 陸支名称DB存在チェック
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <returns></returns>
        public int GetRikush(string rikush)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT CD_RIKUSI");
            sql.AppendLine("  FROM TBV0213M");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine(" AND RTRIM(KJ_RIKUSIM,' 　') = RTRIM(:KJ_RIKUSIM,' 　')");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":KJ_RIKUSIM", rikush);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt.Rows.Count;
        }

        /// <summary>
        /// 受信ナンバーからおもてなし車両基本情報（TVWL011T）を取得する
        /// </summary>
        /// <remarks>
        /// 腹持ちDB の TVWL011T を直接参照（ふりわけくんAPI 経由ではない）。
        /// CD_HANBAITEN は this.HanbaitenCd を使用。
        /// </remarks>
        public List<TVWL011TDTO> GetVehicleInfoByVehicleKey(
            string kaisyaCd,
            string cdNorikusi,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // ── パラメータ整形（既存 GetCarAndCostomerInfoForAi21j と同じ流儀）─────
            string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
            string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(
                noGyotaiCd,
                Microsoft.VisualBasic.VbStrConv.Katakana |
                Microsoft.VisualBasic.VbStrConv.Narrow,
                0x411);
            string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');

            // ── SQL 構築 ──────────────────────────────────────────────────
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" SELECT *                                  ");
            sql.AppendLine("   FROM TVWL011T                           ");
            sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN       ");
            sql.AppendLine("    AND CD_KAISYA    = :CD_KAISYA          ");
            sql.AppendLine("    AND CD_NORIKUSI  = :CD_NORIKUSI        ");
            sql.AppendLine("    AND KB_NOSYASYU  = :KB_NOSYASYU        ");
            sql.AppendLine("    AND CD_NOGYOTAI  = :CD_NOGYOTAI        ");
            sql.AppendLine("    AND NO_NOSEIRI   = :NO_NOSEIRI         ");

            command.CommandText = sql.ToString();

            // ── パラメータバインド ────────────────────────────────────────
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_NORIKUSI", cdNorikusi);
            command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            command.Add(":NO_NOSEIRI", keyNoSeiriNo);

            // ── 実行・DTO 化 ─────────────────────────────────────────────
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<TVWL011TDTO>();
            if (dt == null || dt.Rows.Count == 0) return list;

            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }



        /// <summary>
        /// 来店状況として「来店中」または「再来店」の判断をするための情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd"></param>
        /// <param name="CdVcl"></param>
        /// <param name="CdCstmr"></param>
        /// <returns></returns>
        public DataTable GetRaitenStatusInfo(string kaisyaCd, string tenpoCd, decimal CdVcl, decimal CdCstmr)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            //sb.AppendLine("SELECT");
            //sb.AppendLine("  SUM(");
            //sb.AppendLine("  CASE WHEN T2.KB_RCHIP = '1' AND T2.DD_TAITEN IS NULL ");
            //sb.AppendLine("  THEN 1");
            //sb.AppendLine("  ELSE 0 END");
            //sb.AppendLine("  ) AS FG_RAITEN");
            //sb.AppendLine("  , MAX(T1.DT_KENTI) AS DT_ZRITEN");
            //sb.AppendLine("FROM");
            //sb.AppendLine("  TVWL225T T1");
            //sb.AppendLine("  INNER JOIN TVWL310T T2");
            //sb.AppendLine("    ON T2.CD_RTT = T1.CD_RTT");
            //sb.AppendLine("    AND T1.CD_KAISYA = T2.CD_KAISYA");
            //sb.AppendLine("    AND T1.CD_TENPO = T2.CD_TENPO");
            //sb.AppendLine("WHERE");
            //sb.AppendLine("  T1.CD_KAISYA = :CD_KAISYA");
            //sb.AppendLine("  AND T1.CD_TENPO = :CD_TENPO");
            //sb.AppendLine("  AND T1.CD_VCL = :CD_VCL");
            //sb.AppendLine("  AND T1.CD_CSTMR = :CD_CSTMR");
            //sb.AppendLine("  AND T1.CD_UKEST = '30'");
            //sb.AppendLine("  AND T1.DT_KENTI BETWEEN :DT_KENTI1 AND :DT_KENTI2");
            //sb.AppendLine("    GROUP BY ");
            //sb.AppendLine("    T1.CD_KAISYA");
            //sb.AppendLine("    ,T1.CD_TENPO");

            sb.AppendLine("SELECT");
            sb.AppendLine("  SUM(");
            sb.AppendLine("  CASE WHEN T1.CD_UKEST = '30' ");   //来店中のカウント
            sb.AppendLine("  THEN 1");
            sb.AppendLine("  ELSE 0 END");
            sb.AppendLine("  ) AS FG_RAITEN");
            sb.AppendLine("  , MAX(CASE WHEN T1.CD_UKEST IN ('40','60') THEN T1.DT_KENTI ELSE NULL END) AS DT_ZRITEN"); //直近の削除または退店データの検知時刻
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL225V T1");
            sb.AppendLine("WHERE");
            sb.AppendLine("  T1.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND T1.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND T1.CD_TENPO = :CD_TENPO");
            sb.AppendLine("  AND T1.CD_VCL = :CD_VCL");
            sb.AppendLine("  AND T1.CD_CSTMR = :CD_CSTMR");
            sb.AppendLine("  AND T1.CD_UKEST IN('30','40','60')");
            sb.AppendLine("  AND T1.DT_KENTI BETWEEN :DT_KENTI1 AND :DT_KENTI2");
            sb.AppendLine("    GROUP BY ");
            sb.AppendLine("    T1.CD_KAISYA");
            sb.AppendLine("    ,T1.CD_TENPO");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_VCL", CdVcl);
            command.Add(":CD_CSTMR", CdCstmr);
            command.Add(":DT_KENTI1", DateTime.Today);
            command.Add(":DT_KENTI2", DateTime.Today.AddDays(1).AddSeconds(-1));

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 顧客予備区分を設定する
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        public DataTable GetKokyakuYobi(decimal kokyakuId)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT KJ_KYYOBIT1");
            sql.AppendLine("     , KJ_KYAYOBI1");
            sql.AppendLine("     , KJ_KYYOBIT2");
            sql.AppendLine("     , KJ_KYAYOBI2");
            sql.AppendLine("  FROM TVWL010T");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine(" AND CD_CSTMR = :CD_CSTMR");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_CSTMR", kokyakuId);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// ゲートカメラマスタ情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdGcamera"></param>
        /// <returns></returns>
        public DataTable GetGetoCameraMaster(string kaisyaCd, string tenpoCd, string cdGcamera)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("SELECT");
            sb.AppendLine("  CD_KAISYA");
            sb.AppendLine("  , CD_TENPO");
            sb.AppendLine("  , CD_GCAMERA");
            sb.AppendLine("  , MJ_GCAMERANM");
            sb.AppendLine("  , CD_GETO");
            sb.AppendLine("  , NO_DISPODR");
            sb.AppendLine("  , CD_PAREA");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL201M");
            sb.AppendLine("WHERE");
            sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  and CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  and CD_TENPO = :CD_TENPO");
            sb.AppendLine("  and TRIM(CD_GCAMERA) = :CD_GCAMERA");
            sb.AppendLine("ORDER BY");
            sb.AppendLine("  CD_KAISYA");
            sb.AppendLine("  , CD_TENPO");
            sb.AppendLine("  , CD_GCAMERA");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_GCAMERA", cdGcamera);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 顧客情報を取得
        /// </summary>
        /// <param name="CdCstmr">顧客ID</param>
        public DataTable GetCustomerInfo(decimal CdCstmr)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("SELECT * ");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL010T");
            sb.AppendLine("WHERE");
            sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND CD_CSTMR = :CD_CSTMR");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_CSTMR", CdCstmr);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 車両情報を取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        public DataTable GetCarInfo(decimal CdVcl, decimal CdCstmr)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("SELECT * ");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL011T");
            sb.AppendLine("WHERE");
            sb.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND CD_VCL = :CD_VCL");
            sb.AppendLine("  AND CD_CSTMR = :CD_CSTMR");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_VCL", CdVcl);
            command.Add(":CD_CSTMR", CdCstmr);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 外出中車両情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>外出中車両情報</returns>
        public DataTable SearchGoOutVehicle(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb,
            string noGyotaiCd, string noSeiriNo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T225.* ");
                sql.AppendLine("   FROM TVWL310V V310 ");
                sql.AppendLine("  INNER JOIN  ");
                sql.AppendLine("        TVWL225T T225 ");
                sql.AppendLine("     ON V310.CD_HANBAITEN = T225.CD_HANBAITEN ");
                sql.AppendLine("    AND V310.CD_RTT = T225.CD_RTT ");
                sql.AppendLine("  WHERE V310.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND V310.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND V310.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND V310.FL_GAISYUTU = '1' ");
                sql.AppendLine("    AND TRIM(T225.KJ_RIKUSIM) = :KJ_RIKUSIM ");
                sql.AppendLine("    AND T225.KB_NOSYASYU = :KB_NOSYASYU ");
                sql.AppendLine("    AND T225.CD_NOGYOTAI = :CD_NOGYOTAI ");
                sql.AppendLine("    AND T225.NO_NOSEIRI = :NO_NOSEIRI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                command.Add(":KJ_RIKUSIM", rikusimKj);
                command.Add(":KB_NOSYASYU", noSyasyuKb);
                command.Add(":CD_NOGYOTAI", noGyotaiCd);
                command.Add(":NO_NOSEIRI", noSeiriNo);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }
        private string ChangeValue(string parameter, int length)
        {
            while (System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(parameter) < length)
            {
                parameter += " ";
            }
            if (System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(parameter) > length)
            {
                while (System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(parameter) > length)
                {
                    parameter = parameter.Substring(0, parameter.Length - 1);
                }
            }
            return parameter;
        }
        #endregion
    }
}
