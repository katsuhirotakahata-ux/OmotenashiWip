using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// SC9L20123_顧客車両情報検索のデータアクセスクラス
    /// </summary>
    class SC9L20123Repository : BaseRepository, ISC9L20123Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L20123Repository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 顧客車両情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tuutiDt">通知日</param>
        /// <returns>来店通知情報</returns>
        public DataTable GetCarAndCostomerInfoList(string kaisyaCd, string tenpoCd, string tuutiDt)
        {
            DataTable dt = new DataTable();
            
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT");
                sql.AppendLine("  *");
                sql.AppendLine("FROM");
                sql.AppendLine("  TVWL225T");
                sql.AppendLine("WHERE");
                sql.AppendLine("  CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("  and CD_TENPO = :CD_TENPO");
                sql.AppendLine("ORDER BY");
                sql.AppendLine("  CD_RTT");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);
            }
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
        public DataTable GetCarAndCostomerInfoList(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  VHC.CD_KAISYA");
            sql.AppendLine("  , VHC.ID_CSTMR AS CD_DCSTMR");
            sql.AppendLine("  , VHC.CD_NORIKUSI");
            sql.AppendLine("  , VHC.KJ_RIKUSIM");
            sql.AppendLine("  , VHC.KB_NOSYASYU");
            sql.AppendLine("  , VHC.CD_NOGYOTAI");
            sql.AppendLine("  , VHC.NO_NOSEIRI");
            sql.AppendLine("  , VHC.DD_SYOTORO");
            sql.AppendLine("  , VHC.MJ_SYAMEI");
            sql.AppendLine("  , VHC.CD_COLOR AS MJ_COLOR");
            sql.AppendLine("  , T04.NO_TEL AS NO_TEL");
            sql.AppendLine("  , NVL(P008.CD_STAFF,T08.CD_JTSTAFF) AS CD_TNTSC");
            sql.AppendLine("  , CASE WHEN P008.CD_STAFF IS NOT NULL THEN  M2141.KJ_SYAINMEI ELSE M2142.KJ_SYAINMEI END AS KJ_TNTSC");
            sql.AppendLine("  , TRIM(T04.KN_OKYAKUSE) || ' ' || TRIM(T04.KN_OKYAKUME) AS KN_SIMEI");
            sql.AppendLine("  , TRIM(T04.KJ_OKYAKUM1) || ' ' || TRIM(T04.KJ_OKYAKUM2) AS KJ_SIMEI ");
            sql.AppendLine("  , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE");
            sql.AppendLine("  , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME");
            sql.AppendLine("  , TRIM(T04.KJ_OKYAKUM1) AS KJ_OKYAKUSE");
            sql.AppendLine("  , TRIM(T04.KJ_OKYAKUM2) AS KJ_OKYAKUME");
            sql.AppendLine("  , M201.KJ_TENTANMS AS MJ_KONYUTENPO");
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
            sql.AppendLine("  ) VHC ");
            sql.AppendLine("  INNER JOIN TBTEC04G@ai21j T04 /* 顧客管理ＤＢ */");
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

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        #endregion
    }
}
