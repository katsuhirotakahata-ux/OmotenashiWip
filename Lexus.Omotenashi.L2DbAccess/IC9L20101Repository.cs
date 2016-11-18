using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;
using System;
using System.Data;
using System.Data.Common;
using System.Text;
using Microsoft.VisualBasic;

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
            sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("   AND RTRIM(KJ_RIKUSIM,' 　') = RTRIM(:KJ_RIKUSIM,' 　')");
            sql.AppendLine("   AND KB_NOSYASYU = :KB_NOSYASYU");
            sql.AppendLine("   AND CD_NOGYOTAI = :CD_NOGYOTAI");
            sql.AppendLine("   AND NO_NOSEIRI = :NO_NOSEIRI");

            command.CommandText = sql.ToString();

            // パラメータ構築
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
        public DataTable GetCarAndCostomerInfoForAi21j(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // 登録NO陸支名称(右全角スペース埋め)
            string keyRikusimKj = (rikusimKj + "　　　").Substring(0, 4);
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

            sql.AppendLine("SELECT");
            sql.AppendLine("  VHC.CD_KAISYA");
            sql.AppendLine("  , VHC.ID_CSTMR AS CD_DCSTMR");
            sql.AppendLine("  , VHC.CD_NORIKUSI");
            sql.AppendLine("  , VHC.KB_NOSYASYU");
            sql.AppendLine("  , VHC.CD_NOGYOTAI");
            sql.AppendLine("  , VHC.NO_NOSEIRI");
            sql.AppendLine("  , VHC.DD_SYOTORO");
            sql.AppendLine("  , VHC.MJ_SYAMEI");
            sql.AppendLine("  , VHC.CD_COLOR AS MJ_COLOR");
            sql.AppendLine("  , P008.CD_STAFF");
            sql.AppendLine("  , P008.CD_STAFFTEN");
            sql.AppendLine("  , T04.NO_TEL");
            sql.AppendLine("  , T08.NO_KEITAI");
            sql.AppendLine("  , T08.KB_SEIBETU AS KB_SEX");
            sql.AppendLine("  , TRIM(T04.KJ_OKYAKUM1) || ' ' || TRIM(T04.KJ_OKYAKUM2) AS KJ_OKYAKUM ");
            sql.AppendLine("  , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE");
            sql.AppendLine("  , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME");
            sql.AppendLine("  , TRIM(T04.KJ_OKYAKUM1) AS KJ_OKYAKUM1");
            sql.AppendLine("  , TRIM(T04.KJ_OKYAKUM2) AS KJ_OKYAKUM2");
            sql.AppendLine("  , M018.CD_HANKAISY AS CD_HANKAISY");
            sql.AppendLine("  , M018.CD_HANTENPO AS CD_HANTENPO");
            sql.AppendLine(" FROM");
            sql.AppendLine("  ( ");
            sql.AppendLine("        SELECT");
            sql.AppendLine("          T05.CD_KAISYA");
            sql.AppendLine("          , P044.KJ_RIKUSIM");
            sql.AppendLine("          , T05.CD_NORIKUSI");
            sql.AppendLine("          , T05.KB_NOSYASYU");
            sql.AppendLine("          , T05.CD_NOGYOTAI");
            sql.AppendLine("          , T05.NO_NOSEIRI");
            sql.AppendLine("          , T05.CD_OKYAKU AS ID_CSTMR");
            sql.AppendLine("          , T05.MJ_SYAMEI");
            sql.AppendLine("          , T05.CD_COLOR");
            sql.AppendLine("          , T05.DD_SYODOTOR AS DD_SYOTORO ");
            sql.AppendLine("        FROM");
            sql.AppendLine("          TBAZ017M@ai21j T05  /*車両基本ＤＢ*/");
            sql.AppendLine("          INNER JOIN TBV0213M@ai21j P044 /*陸支コードDB*/");
            sql.AppendLine("            ON P044.CD_RIKUSI = T05.CD_NORIKUSI ");
            sql.AppendLine("            AND P044.CD_KAISYA = T05.CD_KAISYA ");
            sql.AppendLine("        WHERE");
            sql.AppendLine("          T05.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("          AND P044.KJ_RIKUSIM = :KJ_RIKUSIM ");
            sql.AppendLine("          AND T05.KB_NOSYASYU = :KB_NOSYASYU ");
            sql.AppendLine("          AND T05.CD_NOGYOTAI = :CD_NOGYOTAI ");
            sql.AppendLine("          AND T05.NO_NOSEIRI = :NO_NOSEIRI");
            sql.AppendLine("  ) VHC ");
            sql.AppendLine("  LEFT JOIN TBAZ000M@ai21j T04 /* 顧客基本ＤＢ */");
            sql.AppendLine("    ON T04.CD_KAISYA = VHC.CD_KAISYA ");
            sql.AppendLine("    AND T04.CD_OKYAKU = VHC.ID_CSTMR ");
            sql.AppendLine("  LEFT JOIN TBAZ006M@AI21J P008 /* 顧客担当DB */");
            sql.AppendLine("    ON VHC.CD_KAISYA = P008.CD_KAISYA ");
            sql.AppendLine("    AND VHC.ID_CSTMR = P008.CD_OKYAKU ");
            sql.AppendLine("    AND ( ");
            sql.AppendLine("      P008.KB_TANTOBUN = '1' ");
            sql.AppendLine("      OR P008.KB_TANTOBUN IS NULL");
            sql.AppendLine("    ) ");
            sql.AppendLine("  LEFT JOIN TBV0214M@AI21J M2141 /* 社員DB */");
            sql.AppendLine("    ON P008.CD_KAISYA = M2141.CD_KAISYA ");
            sql.AppendLine("    AND P008.CD_STAFF = M2141.CD_SYAIN ");
            sql.AppendLine("  LEFT JOIN TBAZ001M@ai21j T08 /* 顧客付加ＤＢ */");
            sql.AppendLine("  ON VHC.ID_CSTMR = T08.CD_OKYAKU");
            sql.AppendLine("  AND VHC.CD_KAISYA = T08.CD_KAISYA");
            sql.AppendLine(" LEFT JOIN TBAZ018M@AI21J M018 /* 車両付加DB */");
            sql.AppendLine("    ON VHC.CD_KAISYA = M018.CD_KAISYA");
            sql.AppendLine("    AND VHC.ID_CSTMR = M018.CD_OKYAKU");
            sql.AppendLine("    AND VHC.NO_NOSEIRI = M018.NO_NOSEIRI");
            sql.AppendLine(" LEFT JOIN TBV0201M@AI21J M201 /* 共通店舗DB */");
            sql.AppendLine("    ON M018.CD_KAISYA = M201.CD_KAISYA");
            sql.AppendLine("    AND M018.CD_HANTENPO = M201.CD_TENPO");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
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
            string keyRikusimKj = (rikusimKj + "　　　").Substring(0, 4);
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

            sql.AppendLine("SELECT");
            sql.AppendLine("  VHC.CD_KAISYA");
            sql.AppendLine("  , VHC.ID_CSTMR AS CD_DCSTMR");
            sql.AppendLine("  , VHC.CD_NORIKUSI");
            sql.AppendLine("  , VHC.KB_NOSYASYU");
            sql.AppendLine("  , VHC.CD_NOGYOTAI");
            sql.AppendLine("  , VHC.NO_NOSEIRI");
            sql.AppendLine("  , TO_DATE(VHC.DD_SYOTORO,'YYYYMMDD') AS DD_SYOTORO");
            sql.AppendLine("  , VHC.MJ_SYAMEI");
            sql.AppendLine("  , VHC.CD_COLOR AS MJ_COLOR");
            sql.AppendLine("  , T08.CD_JTTENPO AS CD_STAFFTEN");
            sql.AppendLine("  , T08.CD_JTSTAFF AS CD_STAFF");
            sql.AppendLine("  , T04.NO_TEL");
            sql.AppendLine("  , T08.NO_KEITAI");
            sql.AppendLine("  , T08.KB_SEIBETU AS KB_SEX");
            sql.AppendLine("  , TRIM(T04.KJ_OKYAKUM1) || ' ' || TRIM(T04.KJ_OKYAKUM2) AS KJ_SIMEI ");
            sql.AppendLine("  , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE");
            sql.AppendLine("  , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME");
            sql.AppendLine("  , TRIM(T04.KJ_OKYAKUM1) AS KJ_OKYAKUM1");
            sql.AppendLine("  , TRIM(T04.KJ_OKYAKUM2) AS KJ_OKYAKUM2");
            sql.AppendLine("  , M201.KJ_TENTANMS AS MJ_KONYUTENPO");
            sql.AppendLine("  , M018.CD_HANTENPO AS CD_HANTENPO");
            sql.AppendLine(" FROM");
            sql.AppendLine("  ( ");
            sql.AppendLine("        SELECT");
            sql.AppendLine("          T05.CD_KAISYA");
            sql.AppendLine("          , P044.KJ_RIKUSIM");
            sql.AppendLine("          , T05.CD_NORIKUSI");
            sql.AppendLine("          , T05.KB_NOSYASYU");
            sql.AppendLine("          , T05.CD_NOGYOTAI");
            sql.AppendLine("          , T05.NO_NOSEIRI");
            sql.AppendLine("          , T05.CD_OKYAKU AS ID_CSTMR");
            sql.AppendLine("          , T05.MJ_SYAMEI");
            sql.AppendLine("          , T05.CD_COLOR");
            sql.AppendLine("          , T05.DD_SYOTORO ");
            sql.AppendLine("        FROM");
            sql.AppendLine("          TBTEC05G@ai21j T05  /*車両管理ＤＢ*/");
            sql.AppendLine("          INNER JOIN TBV0213M@ai21j P044 /*陸支コードDB*/");
            sql.AppendLine("            ON P044.CD_RIKUSI = T05.CD_NORIKUSI ");
            sql.AppendLine("            AND P044.CD_KAISYA = T05.CD_KAISYA ");
            sql.AppendLine("        WHERE");
            sql.AppendLine("          T05.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("          AND P044.KJ_RIKUSIM = :KJ_RIKUSIM ");
            sql.AppendLine("          AND T05.KB_NOSYASYU = :KB_NOSYASYU ");
            sql.AppendLine("          AND T05.CD_NOGYOTAI = :CD_NOGYOTAI ");
            sql.AppendLine("          AND T05.NO_NOSEIRI = :NO_NOSEIRI");
            sql.AppendLine("  ) VHC ");
            sql.AppendLine("  LEFT JOIN TBTEC04G@ai21j T04 /* 顧客管理ＤＢ */");
            sql.AppendLine("    ON T04.CD_KAISYA = VHC.CD_KAISYA ");
            sql.AppendLine("    AND T04.CD_OKYAKU = VHC.ID_CSTMR ");
            sql.AppendLine("  LEFT JOIN TBTEC08G@ai21j T08 /* Ｊ顧客付加ＤＢ */");
            sql.AppendLine("  ON VHC.ID_CSTMR = T08.CD_OKYAKU");
            sql.AppendLine("  AND VHC.CD_KAISYA = T08.CD_KAISYA");
            sql.AppendLine("  LEFT JOIN TBV0214M@AI21J M2142 /* 社員DB */ ");
            sql.AppendLine("    ON T08.CD_JTSTAFF = M2142.CD_SYAIN ");
            sql.AppendLine("    AND T08.CD_KAISYA = M2142.CD_KAISYA ");
            sql.AppendLine(" LEFT JOIN TBAZ018M@AI21J M018 /* 車両付加DB */");
            sql.AppendLine("    ON VHC.CD_KAISYA = M018.CD_KAISYA");
            sql.AppendLine("    AND VHC.ID_CSTMR = M018.CD_OKYAKU");
            sql.AppendLine("    AND VHC.NO_NOSEIRI = M018.NO_NOSEIRI");
            sql.AppendLine(" LEFT JOIN TBV0201M@AI21J M201 /* 共通店舗DB */");
            sql.AppendLine("    ON M018.CD_KAISYA = M201.CD_KAISYA");
            sql.AppendLine("    AND M018.CD_HANTENPO = M201.CD_TENPO");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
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
            sql.AppendLine("    ON T1.CD_CSTMR = T2.CD_CSTMR");
            sql.AppendLine("WHERE");
            sql.AppendLine("  TRIM(T1.CD_KAISYA) = :CD_KAISYA");
            sql.AppendLine("  AND TRIM(T2.CD_KAISYA) = :CD_KAISYA");
            sql.AppendLine("  AND TRIM(T1.KJ_RIKUSIM) = :KJ_RIKUSIM");
            sql.AppendLine("  AND TRIM(T1.KB_NOSYASYU) = :KB_NOSYASYU");
            sql.AppendLine("  AND TRIM(T1.CD_NOGYOTAID) = :CD_NOGYOTAID");
            sql.AppendLine("  AND TRIM(T1.NO_NOSEIRI) = :NO_NOSEIRI");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            //command.Add(":CD_TENPO", tenpoCd);
            command.Add(":KJ_RIKUSIM", rikusimKj);
            command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            command.Add(":CD_NOGYOTAID", noGyotaiCd);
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
                        sql.AppendLine("       CD_RTT ");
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
                        sql.AppendLine("       :CD_RTT ");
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
                    rttCd = dt.Rows[0].Field<decimal>("CD_RTT");
                }
                catch (Exception)
                {
                    rttCd = 0;
                }
            }

            return rttCd;
        }

        /// <summary>
        /// 顧客ID採番
        /// </summary>
        /// <returns>顧客ID</returns>
        public decimal GetCstmrCd(DbTransaction trans = null)
        {
            DbCommand command = this.Connection.CreateCommand();
            if (trans != null)
            {
                command.Transaction = trans;
            }

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TVWL010S.NEXTVAL AS CD_CSTMR ");
            sql.AppendLine("  FROM DUAL ");

            command.CommandText = sql.ToString();

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            decimal cstmrCd = 0;

            if (dt.Rows.Count > 0)
            {
                try
                {
                    cstmrCd = dt.Rows[0].Field<decimal>("CD_CSTMR");
                }
                catch (Exception)
                {
                    cstmrCd = 0;
                }
            }

            return cstmrCd;
        }

        /// <summary>
        /// 車両ID採番
        /// </summary>
        /// <returns>車両ID</returns>
        public decimal GetVclCd(DbTransaction trans = null)
        {
            DbCommand command = this.Connection.CreateCommand();
            if (trans != null)
            {
                command.Transaction = trans;
            }

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TVWL011S.NEXTVAL AS CD_VCL ");
            sql.AppendLine("  FROM DUAL ");

            command.CommandText = sql.ToString();

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            decimal vclCd = 0;

            if (dt.Rows.Count > 0)
            {
                try
                {
                    vclCd = dt.Rows[0].Field<decimal>("CD_VCL");
                }
                catch (Exception)
                {
                    vclCd = 0;
                }
            }

            return vclCd;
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
            sql.AppendLine("  FROM TBV0213M@AI21J");
            sql.AppendLine(" WHERE RTRIM(KJ_RIKUSIM,' 　') = RTRIM(:KJ_RIKUSIM,' 　')");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":KJ_RIKUSIM", rikush);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt.Rows.Count;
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

            sb.AppendLine("SELECT");
            sb.AppendLine("  COUNT(*)");
            sb.AppendLine("  , COUNT(T2.CD_KAISYA)");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL225T T1");
            sb.AppendLine("  LEFT JOIN TVWL301T T2");
            sb.AppendLine("    ON T2.CD_RTT = T1.CD_RTT");
            sb.AppendLine("    AND T1.CD_KAISYA = T2.CD_KAISYA");
            sb.AppendLine("    AND T1.CD_TENPO = T2.CD_TENPO");
            sb.AppendLine("    AND T2.DD_TAITEN IS NOT NULL");
            sb.AppendLine("WHERE");
            sb.AppendLine("  T1.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND T1.CD_TENPO = :CD_TENPO");
            sb.AppendLine("  AND T1.CD_VCL = :CD_VCL");
            sb.AppendLine("  AND T1.CD_CSTMR = :CD_CSTMR");
            sb.AppendLine("  AND T1.DT_KENTI BETWEEN :DT_KENTI1 AND :DT_KENTI2");

            command.CommandText = sb.ToString();

            // パラメータ構築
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
        /// 顧客予備区分のタイトルと値名称の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="CdCstmr"></param>
        /// <param name="MjBlockid"></param>
        /// <param name="MjKubunid"></param>
        /// <returns></returns>
        public DataTable GetCustomersYobiKbn(string kaisyaCd, string CdCstmr, bool ai21kbn,
            string MjBlockid1, string MjKubunid1, string column1
            , string MjBlockid2, string MjKubunid2, string column2)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("SELECT");
            sb.AppendLine("  T2.MJ_KUBUNMEI AS KJ_KYYOBIT1");
            sb.AppendLine("  , T2.MJ_KUBUNNAI AS KJ_KYAYOBI1");
            sb.AppendLine("  , T3.MJ_KUBUNMEI AS KJ_KYYOBIT2");
            sb.AppendLine("  , T3.MJ_KUBUNNAI AS KJ_KYAYOBI2");
            sb.AppendLine("FROM");
            if (ai21kbn)
            {
                sb.AppendLine("  TBAZ015M@ai21j T1");
            }
            else
            {
                sb.AppendLine("  TBTEC13G@ai21j T1");
            }
            sb.AppendLine("  LEFT JOIN TBV0231M@ai21j T2");
            sb.AppendLine("    ON T2.CD_KAISYA = T1.CD_KAISYA");
            sb.AppendLine("    AND T1." + column1 + " = T2.CD_KUBUN");
            sb.AppendLine("  LEFT JOIN TBV0231M@ai21j T3");
            sb.AppendLine("    ON T3.CD_KAISYA = T1.CD_KAISYA");
            sb.AppendLine("    AND T1." + column2 + " = T3.CD_KUBUN");
            sb.AppendLine("WHERE");
            sb.AppendLine("  T1.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND T1.CD_OKYAKU = :CD_OKYAKU");
            sb.AppendLine("  AND T2.MJ_BLOCKID = :MJ_BLOCKID1");
            sb.AppendLine("  AND T2.MJ_KUBUNID = :MJ_KUBUNID1");
            sb.AppendLine("  AND T3.MJ_BLOCKID = :MJ_BLOCKID2");
            sb.AppendLine("  AND T3.MJ_KUBUNID = :MJ_KUBUNID2");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_OKYAKU", CdCstmr);
            command.Add(":MJ_BLOCKID1", MjBlockid1);
            command.Add(":MJ_KUBUNID1", MjKubunid1);
            command.Add(":MJ_BLOCKID2", MjBlockid2);
            command.Add(":MJ_KUBUNID2", MjKubunid2);

            // 実行
            DataTable dt = new DataTable();
            //this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 顧客関連性を登録
        /// </summary>
        /// <param name="dto">顧客関連性DTO</param>
        /// <returns></returns>
        public int SetRenkeiCustomerInfo(TVWL013TDTO dto, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("INSERT");
            sb.AppendLine("INTO TVWL013T(");
            sb.AppendLine("  CD_VCL");
            sb.AppendLine("  , CD_CSTMR");
            sb.AppendLine("  , CD_KANRENCSTMR");
            sb.AppendLine("  , KB_ZOKUGARA");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine(")");
            sb.AppendLine("VALUES (");
            sb.AppendLine("  :CD_VCL");
            sb.AppendLine("  , :CD_CSTMR");
            sb.AppendLine("  , :CD_KANRENCSTMR");
            sb.AppendLine("  , :KB_ZOKUGARA");
            sb.AppendLine("  , :DT_SAKUSEI");
            sb.AppendLine("  , :DT_KOSIN");
            sb.AppendLine("  , :CD_SKSISYA");
            sb.AppendLine("  , :CD_KSNSYA");
            sb.AppendLine("  , :CD_SKSIKINO");
            sb.AppendLine("  , :CD_KSNKINO");
            sb.AppendLine(")");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_VCL", ChangeNulltoDBNull(dto.CdVcl));        // 車両ID 
            command.Add(":CD_CSTMR", ChangeNulltoDBNull(dto.CdCstmr));        // 顧客ID 
            command.Add(":CD_KANRENCSTMR", ChangeNulltoDBNull(dto.CdKanrencstmr));        // 関連顧客ID 
            command.Add(":KB_ZOKUGARA", ChangeNulltoDBNull(dto.KbZokugara));        // 続柄区分 
            command.Add(":DT_SAKUSEI", ChangeNulltoDBNull(dto.DtSakusei));        // データ作成日時 
            command.Add(":DT_KOSIN", ChangeNulltoDBNull(dto.DtKosin));        // テータ更新日時 
            command.Add(":CD_SKSISYA", ChangeNulltoDBNull(dto.CdSksisya));        // データ作成ユーザーID 
            command.Add(":CD_KSNSYA", ChangeNulltoDBNull(dto.CdKsnsya));        // データ更新ユーザーID 
            command.Add(":CD_SKSIKINO", ChangeNulltoDBNull(dto.CdSksikino));        // データ作成アプリＩＤ 
            command.Add(":CD_KSNKINO", ChangeNulltoDBNull(dto.CdKsnkino));        // データ更新アプリＩＤ 

            // 実行
            return this.ExecuteNonQuery(command);
        }

        #endregion
    }
}
