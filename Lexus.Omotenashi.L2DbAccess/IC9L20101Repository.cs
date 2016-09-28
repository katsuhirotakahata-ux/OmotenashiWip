using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;
using System;
using System.Data;
using System.Data.Common;
using System.Text;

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
        public IC9L20101Repository(string programId, DbConnection connection)
            : base(programId, connection)
        {
        }
        #endregion
        #region 公開関数
        /// <summary>
        /// 受信ナンバーを来店通知_非通知車両と照合する
        /// </summary>
        /// <param name="dto">受信データ</param>
        /// <returns>来店通知_非通知車両情報の数</returns>
        public int GetNonNotificationVehicle(TVWL208TDTO dto)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT CD_HTSYARYO");
            sql.AppendLine("     , CD_KAISYA");
            sql.AppendLine("     , CD_TENPO");
            sql.AppendLine("     , KJ_RIKUSIM");
            sql.AppendLine("     , KB_NOSYASYU");
            sql.AppendLine("     , CD_NOGYOTAI");
            sql.AppendLine("     , NO_NOSEIRI");
            sql.AppendLine("     , CD_HTSYUBETU");
            sql.AppendLine("     , MJ_HTMEMO");
            sql.AppendLine("     , DT_HTTR");
            sql.AppendLine("     , KJ_HTTRMEI");
            sql.AppendLine("     , DT_SAKUSEI");
            sql.AppendLine("     , DT_KOSIN");
            sql.AppendLine("     , CD_SKSISYA");
            sql.AppendLine("     , CD_KSNSYA");
            sql.AppendLine("     , CD_SKSIKINO");
            sql.AppendLine("     , CD_KSNKINO");
            sql.AppendLine("  FROM TVWL208T");
            sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("   AND KJ_RIKUSIM = :KJ_RIKUSIM");
            sql.AppendLine("   AND KB_NOSYASYU = :KB_NOSYASYU");
            sql.AppendLine("   AND CD_NOGYOTAI = :CD_NOGYOTAI");
            sql.AppendLine("   AND NO_NOSEIRI = :NO_NOSEIRI");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", dto.CdKaisya);
            command.Add(":CD_TENPO", dto.CdTenpo);
            command.Add(":KJ_RIKUSIM", dto.KjRikusim);
            command.Add(":KB_NOSYASYU", dto.KbNosyasyu);
            command.Add(":CD_NOGYOTAI", dto.CdNogyotai);
            command.Add(":NO_NOSEIRI", dto.NoNoseiri);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt.Rows.Count;
        }

        /// <summary>
        /// 受信ナンバーからai21の車両情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種番号</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetNotificationCarInfo(string cdKaisya, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  T1.CD_KAISYA");
            sql.AppendLine("  , T1.CD_NORIKUSI");
            sql.AppendLine("  , T1.KB_NOSYASYU");
            sql.AppendLine("  , T1.CD_NOGYOTAI");
            sql.AppendLine("  , T1.NO_NOSEIRI");
            sql.AppendLine("  , T1.CD_OKYAKU");
            sql.AppendLine("  , T1.MJ_SYAMEI");
            sql.AppendLine("  , T1.CD_COLOR");
            sql.AppendLine("FROM");
            sql.AppendLine("  TBAZ017M@ai21j T1");
            sql.AppendLine("WHERE");
            sql.AppendLine("  T1.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("  AND T1.CD_NORIKUSI = :CD_NORIKUSI");
            sql.AppendLine("  AND T1.KB_NOSYASYU = :KB_NOSYASYU");
            sql.AppendLine("  AND T1.CD_NOGYOTAI = :CD_NOGYOTAI");
            sql.AppendLine("  AND T1.NO_NOSEIRI = :NO_NOSEIRI");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":KJ_RIKUSIM", rikusimKj);
            command.Add(":KB_NOSYASYU", noSyasyuKb);
            command.Add(":CD_NOGYOTAI", noGyotaiCd);
            command.Add(":NO_NOSEIRI", noSeiriNo);

            // 実行
            DataTable dt = new DataTable();
            //TODO ai21のDBに接続可能になったらコメントをはずす
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 受信ナンバーから未登録車両テーブルの車両情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetUnRegisteredCarInfo(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  T1.CD_KAISYA");
            sql.AppendLine("  , T1.CD_NORIKUSI");
            sql.AppendLine("  , T1.KB_NOSYASYU");
            sql.AppendLine("  , T1.CD_NOGYOTAI");
            sql.AppendLine("  , T1.NO_NOSEIRI");
            sql.AppendLine("  , T1.CD_OKYAKU");
            sql.AppendLine("  , T1.MJ_SYAMEI");
            sql.AppendLine("  , T1.CD_COLOR");
            sql.AppendLine("  , P007.CD_OKYAKU AS ID_CSTMR");
            sql.AppendLine("  , P008.CD_STAFF AS CD_TNTSC");
            sql.AppendLine("  , P005.KJ_SYAINMEI AS KJ_TNTSC");
            sql.AppendLine("  , P005_SA.CD_SYAIN AS CD_TNTSV");
            sql.AppendLine("  , P005_SA.KJ_SYAINMEI AS KJ_TNTSV");
            sql.AppendLine("  , P007.KN_OKYAKUSE || P007.KN_OKYAKUME AS KN_MEIGIME");
            sql.AppendLine("  , P007.KJ_OKYAKUM1 || P007.KJ_OKYAKUM2 AS KJ_MEIGIME");
            sql.AppendLine("FROM");
            sql.AppendLine("  TBAZ017M@ai21j T1");
            sql.AppendLine("  LEFT JOIN TVWP007T P007");
            sql.AppendLine("    ON P007.CD_KAISYA = T1.CD_KAISYA");
            sql.AppendLine("    AND P007.CD_OKYAKU = T1.CD_OKYAKU");
            sql.AppendLine("  LEFT JOIN TVWP008T P008");
            sql.AppendLine("    ON P007.CD_KAISYA = P008.CD_KAISYA");
            sql.AppendLine("    AND P007.CD_OKYAKU = P008.CD_OKYAKU");
            sql.AppendLine("    AND (");
            sql.AppendLine("      P008.KB_TANTOBUN = '1'");
            sql.AppendLine("      OR P008.KB_TANTOBUN IS NULL");
            sql.AppendLine("    )");
            sql.AppendLine("  LEFT JOIN TVWP005T P005");
            sql.AppendLine("    ON P008.CD_KAISYA = P005.CD_KAISYA");
            sql.AppendLine("    AND P008.CD_STAFF = P005.CD_SYAIN");
            sql.AppendLine("  LEFT JOIN (");
            sql.AppendLine("    SELECT");
            sql.AppendLine("      P027.NO_YOYAKUID");
            sql.AppendLine("      , FIRST_VALUE(P027.CD_YOYKMSAI) OVER (");
            sql.AppendLine("        PARTITION BY");
            sql.AppendLine("          P027.CD_KAISYA");
            sql.AppendLine("          , P027.CD_TENPO");
            sql.AppendLine("          , P027.NO_YOYAKUID");
            sql.AppendLine("        ORDER BY");
            sql.AppendLine("          P027.CD_YOYKMSAI");
            sql.AppendLine("      ) AS CD_YOYKMSAI");
            sql.AppendLine("      , P026.CD_NORIKUSI");
            sql.AppendLine("      , P026.KB_NOSYASYU");
            sql.AppendLine("      , P026.CD_NOGYOTAI");
            sql.AppendLine("      , P026.NO_NOSEIRI");
            sql.AppendLine("      , P026.CD_KAISYA");
            sql.AppendLine("      , P026.CD_TENPO");
            sql.AppendLine("    FROM");
            sql.AppendLine("      TBSA001G@AI21J P026");
            sql.AppendLine("      INNER JOIN TBSA005G@AI21J P027");
            sql.AppendLine("        ON P026.CD_KAISYA = P027.CD_KAISYA");
            sql.AppendLine("        AND P026.CD_TENPO = P027.CD_TENPO");
            sql.AppendLine("        AND P026.NO_YOYAKUID = P027.NO_YOYAKUID");
            sql.AppendLine("    WHERE");
            sql.AppendLine("      P026.CD_NORIKUSI = :CD_NORIKUSI");
            sql.AppendLine("      AND P026.KB_NOSYASYU = :KB_NOSYASYU");
            sql.AppendLine("      AND P026.CD_NOGYOTAI = :CD_NOGYOTAI");
            sql.AppendLine("      AND P026.NO_NOSEIRI = :NO_NOSEIRI");
            sql.AppendLine("      AND P026.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("      AND ROWNUM = 1");
            sql.AppendLine("  ) YOYAKU");
            sql.AppendLine("    ON YOYAKU.CD_KAISYA = T1.CD_KAISYA");
            sql.AppendLine("    AND T1.CD_NORIKUSI = YOYAKU.CD_NORIKUSI");
            sql.AppendLine("    AND T1.KB_NOSYASYU = YOYAKU.KB_NOSYASYU");
            sql.AppendLine("    AND T1.CD_NOGYOTAI = YOYAKU.CD_NOGYOTAI");
            sql.AppendLine("    AND T1.NO_NOSEIRI = YOYAKU.NO_NOSEIRI");
            sql.AppendLine("  LEFT JOIN TBSA012G@AI21J P127");
            sql.AppendLine("    ON YOYAKU.CD_KAISYA = P127.CD_KAISYA");
            sql.AppendLine("    AND YOYAKU.CD_TENPO = P127.CD_TENPO");
            sql.AppendLine("    AND YOYAKU.NO_YOYAKUID = P127.NO_YOYAKUID");
            sql.AppendLine("    AND YOYAKU.CD_YOYKMSAI = P127.CD_YOYKMSAI");
            sql.AppendLine("  LEFT JOIN TVWP005T P005_SA");
            sql.AppendLine("    ON P127.CD_KAISYA = P005_SA.CD_KAISYA");
            sql.AppendLine("    AND P127.CD_SYAIN = P005_SA.CD_SYAIN");
            sql.AppendLine("WHERE");
            sql.AppendLine("  T1.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("  AND T1.CD_NORIKUSI = :CD_NORIKUSI");
            sql.AppendLine("  AND T1.KB_NOSYASYU = :KB_NOSYASYU");
            sql.AppendLine("  AND T1.CD_NOGYOTAI = :CD_NOGYOTAI");
            sql.AppendLine("  AND T1.NO_NOSEIRI = :NO_NOSEIRI");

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

            return dt;
        }

        /// <summary>
        /// 車両情報からai21の顧客情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="costumerID">顧客ID</param>
        /// <returns>顧客情報</returns>
        public DataTable GetCostomerInfo(string kaisyaCd, string customerID)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  P007.CD_OKYAKU AS ID_CSTMR");
            sql.AppendLine("  , P008.CD_STAFF AS CD_TNST");
            sql.AppendLine("  , P005.KJ_SYAINMEI AS KJ_TNSTNM");
            //TODO:顔写真？
            sql.AppendLine("  , P007.KN_OKYAKUSE || P007.KN_OKYAKUME AS KN_MEIGIME");
            sql.AppendLine("  , P007.KJ_OKYAKUM1 || P007.KJ_OKYAKUM2 AS KJ_MEIGIME");
            sql.AppendLine("  , P006.KJ_TENPOMEI AS MJ_TNTSC_KYOTEN");
            sql.AppendLine("  , P040.KJ_SYAINSEI AS KJ_TNTSC");
            sql.AppendLine("FROM");
            sql.AppendLine("  TBAZ000M P007");
            sql.AppendLine("  LEFT JOIN TBAZ006M P008");
            sql.AppendLine("    ON P007.CD_KAISYA = P008.CD_KAISYA");
            sql.AppendLine("    AND P007.CD_OKYAKU = P008.CD_OKYAKU");
            sql.AppendLine("    AND P008.KB_TANTOBUN = '1'");
            sql.AppendLine("  LEFT JOIN TBV0214M P005");
            sql.AppendLine("    ON P008.CD_KAISYA = P005.CD_KAISYA");
            sql.AppendLine("    AND P008.CD_STAFF = P005.CD_SYAIN");
            sql.AppendLine("  LEFT JOIN TBV0201M P006");
            sql.AppendLine("    ON P008.CD_KAISYA = P006.CD_KAISYA");
            sql.AppendLine("    AND P008.CD_STAFFTEN = P006.CD_TENPO");
            sql.AppendLine("  LEFT JOIN TVWC013M P040");//TODO:担当SC？
            sql.AppendLine("    ON P008.CD_KAISYA = P040.CD_KAISYA");
            sql.AppendLine("    AND P008.CD_STAFF = P040.CD_SYAIN");
            sql.AppendLine("WHERE");
            sql.AppendLine("  P007.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("  AND P007.CD_OKYAKU = :CD_OKYAKU");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_OKYAKU", customerID);

            // 実行
            DataTable dt = new DataTable();
            //TODO ai21のDBに接続可能になったらコメントをはずす
            //this.Fill(dt, command);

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
        /// <param name="dto">登録内容</param>
        /// <returns>処理結果</returns>
        public int SetNonNotificationVehicle(TVWL201TDTO dto)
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
                        sql.AppendLine("  INTO TVWL201T ( ");
                        sql.AppendLine("       CD_RTT ");
                        sql.AppendLine("     , CD_KAISYA ");
                        sql.AppendLine("     , CD_TENPO ");
                        sql.AppendLine("     , FG_TOHO ");
                        sql.AppendLine("     , DT_KENTI ");
                        sql.AppendLine("     , DT_UKETSIKE ");
                        sql.AppendLine("     , KJ_RIKUSIM ");
                        sql.AppendLine("     , KB_NOSYASYU ");
                        sql.AppendLine("     , CD_NOGYOTAI ");
                        sql.AppendLine("     , NO_NOSEIRI ");
                        sql.AppendLine("     , CD_GKAMERA ");
                        sql.AppendLine("     , KB_SYASYU ");
                        sql.AppendLine("     , KB_RTT ");
                        sql.AppendLine("     , CD_UKEST ");
                        sql.AppendLine("     , CD_UKESYA ");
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
                        sql.AppendLine("     , :FG_TOHO ");
                        sql.AppendLine("     , :DT_KENTI ");
                        sql.AppendLine("     , :DT_UKETSIKE ");
                        sql.AppendLine("     , :KJ_RIKUSIM ");
                        sql.AppendLine("     , :KB_NOSYASYU ");
                        sql.AppendLine("     , :CD_NOGYOTAI ");
                        sql.AppendLine("     , :NO_NOSEIRI ");
                        sql.AppendLine("     , :CD_GKAMERA ");
                        sql.AppendLine("     , :KB_SYASYU ");
                        sql.AppendLine("     , :KB_RTT ");
                        sql.AppendLine("     , :CD_UKEST ");
                        sql.AppendLine("     , :CD_UKESYA ");
                        sql.AppendLine("     , :DT_SAKUSEI ");
                        sql.AppendLine("     , :DT_KOSIN ");
                        sql.AppendLine("     , :CD_SKSISYA ");
                        sql.AppendLine("     , :CD_KSNSYA ");
                        sql.AppendLine("     , :CD_SKSIKINO ");
                        sql.AppendLine("     , :CD_KSNKINO ");
                        sql.AppendLine(") ");

                        command.CommandText = sql.ToString();

                        // パラメータ構築
                        command.Add(":CD_RTT", dto.CdRtt);
                        command.Add(":CD_KAISYA", dto.CdKaisya);
                        command.Add(":CD_TENPO", dto.CdTenpo);
                        command.Add(":FG_TOHO", dto.FgToho);
                        command.Add(":DT_KENTI", dto.DtKenti);
                        command.Add(":DT_UKETSIKE", dto.DtUketsike);
                        command.Add(":KJ_RIKUSIM", dto.KjRikusim);
                        command.Add(":KB_NOSYASYU", dto.KbNosyasyu);
                        command.Add(":CD_NOGYOTAI", dto.CdNogyotai);
                        command.Add(":NO_NOSEIRI", dto.NoNoseiri);
                        command.Add(":CD_GKAMERA", dto.CdGkamera);
                        command.Add(":KB_SYASYU", dto.KbSyasyu);
                        command.Add(":KB_RTT", dto.KbRtt);
                        command.Add(":CD_UKEST", dto.CdUkest);
                        command.Add(":CD_UKESYA", dto.CdUkesya);
                        command.Add(":DT_SAKUSEI", DateTime.Now);
                        command.Add(":DT_KOSIN", DateTime.Now);
                        command.Add(":CD_SKSISYA", dto.CdSksisya);
                        command.Add(":CD_KSNSYA", dto.CdKsnsya);
                        command.Add(":CD_SKSIKINO", dto.CdKsnkino);
                        command.Add(":CD_KSNKINO", dto.CdKsnkino);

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
        public decimal GetRttCd()
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT SEQ_CD_RTT.NEXTVAL AS CD_RTT ");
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
                    rttCd = (decimal)dt.Rows[0]["CD_RTT"];
                }
                catch (Exception)
                {
                    rttCd = 0;
                }
            }

            return rttCd;
        }
        #endregion
    }
}
