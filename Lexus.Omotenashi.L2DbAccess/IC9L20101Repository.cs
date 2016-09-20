using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.Entity;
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
        public IC9L20101Repository(string programId, DbConnection connection)
            : base(programId, connection)
        {
        }
        #endregion
        #region 公開関数
        /// <summary>
        /// 受信ナンバーを来店通知_非通知車両と照合する
        /// </summary>
        /// <param name="entity">受信データ</param>
        /// <returns>来店通知_非通知車両情報の数</returns>
        public int GetNonNotificationVehicle(TVWL208TEntity entity)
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
            command.Add(":CD_KAISYA", entity.CdKaisya);
            command.Add(":CD_TENPO", entity.CdTenpo);
            command.Add(":KJ_RIKUSIM", entity.KjRikusim);
            command.Add(":KB_NOSYASYU", entity.KbNosyasyu);
            command.Add(":CD_NOGYOTAI", entity.CdNogyotai);
            command.Add(":NO_NOSEIRI", entity.NoNoseiri);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt.Rows.Count;
        }

        /// <summary>
        /// 来店通知情報の登録
        /// </summary>
        /// <param name="entity">登録内容</param>
        /// <returns>処理結果</returns>
        public int GetNonNotificationVehicle(TVWL201TEntity entity)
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
                        command.Add(":CD_RTT", entity.CdRtt);
                        command.Add(":CD_KAISYA", entity.CdKaisya);
                        command.Add(":CD_TENPO", entity.CdTenpo);
                        command.Add(":FG_TOHO", entity.FgToho);
                        command.Add(":DT_KENTI", entity.DtKenti);
                        command.Add(":DT_UKETSIKE", entity.DtUketsike);
                        command.Add(":KJ_RIKUSIM", entity.KjRikusim);
                        command.Add(":KB_NOSYASYU", entity.KbNosyasyu);
                        command.Add(":CD_NOGYOTAI", entity.CdNogyotai);
                        command.Add(":NO_NOSEIRI", entity.NoNoseiri);
                        command.Add(":CD_GKAMERA", entity.CdGkamera);
                        command.Add(":KB_SYASYU", entity.KbSyasyu);
                        command.Add(":KB_RTT", entity.KbRtt);
                        command.Add(":CD_UKEST", entity.CdUkest);
                        command.Add(":CD_UKESYA", entity.CdUkesya);
                        command.Add(":DT_SAKUSEI", DateTime.Now);
                        command.Add(":DT_KOSIN", DateTime.Now);
                        command.Add(":CD_SKSISYA", entity.CdSksisya);
                        command.Add(":CD_KSNSYA", entity.CdKsnsya);
                        command.Add(":CD_SKSIKINO", entity.CdKsnkino);
                        command.Add(":CD_KSNKINO", entity.CdKsnkino);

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
