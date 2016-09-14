using Lexus.Omotenashi.Common.DbUtil;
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
        public IC9L20101Repository(DbConnection connection)
            : base(connection)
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
        /// <returns>来店通知_非通知車両情報</returns>
        public DataTable GetNonNotificationVehicle(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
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
        /// 来店通知情報の登録
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tohoFg">徒歩来店フラグ</param>
        /// <param name="kentiDt">検知日時</param>
        /// <param name="uketsikeDt">受付日時</param>
        /// <param name="rikusimKj">登録ＮＯ陸支名称</param>
        /// <param name="noSyasyuKb">登録ＮＯ車種区分</param>
        /// <param name="noGyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="noSeiriNo">登録ＮＯ整理番号</param>
        /// <param name="gKameraCd">ゲートカメラコード</param>
        /// <param name="syasyuKb">車種区分</param>
        /// <param name="rttKb">通知区分</param>
        /// <param name="ukestCd">受付ステータス</param>
        /// <param name="ukesyaCd">受付ユーザーID</param>
        /// <param name="sksisyaCd">データ作成ユーザーID</param>
        /// <param name="ksnsyaCd">データ更新ユーザーID</param>
        /// <param name="sksikinoCd">データ作成アプリID</param>
        /// <param name="ksnkinoCd">データ更新アプリID</param>
        /// <returns>処理結果</returns>
        public int GetNonNotificationVehicle(decimal rttCd, string kaisyaCd, string tenpoCd, string tohoFg, 
            DateTime kentiDt, DateTime uketsikeDt, string rikusimKj, string noSyasyuKb, string noGyotaiCd, 
            string noSeiriNo, string gKameraCd, string syasyuKb, string rttKb, string ukestCd, string ukesyaCd, 
            string sksisyaCd, string ksnsyaCd, string sksikinoCd, string ksnkinoCd)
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
                        command.Add(":CD_RTT", rttCd);
                        command.Add(":CD_KAISYA", kaisyaCd);
                        command.Add(":CD_TENPO", tenpoCd);
                        command.Add(":FG_TOHO", tohoFg);
                        command.Add(":DT_KENTI", kentiDt);
                        command.Add(":DT_UKETSIKE", uketsikeDt);
                        command.Add(":KJ_RIKUSIM", rikusimKj);
                        command.Add(":KB_NOSYASYU", noSyasyuKb);
                        command.Add(":CD_NOGYOTAI", noGyotaiCd);
                        command.Add(":NO_NOSEIRI", noSeiriNo);
                        command.Add(":CD_GKAMERA", gKameraCd);
                        command.Add(":KB_SYASYU", syasyuKb);
                        command.Add(":KB_RTT", rttKb);
                        command.Add(":CD_UKEST", ukestCd);
                        command.Add(":CD_UKESYA", ukesyaCd);
                        command.Add(":DT_SAKUSEI", DateTime.Now);
                        command.Add(":DT_KOSIN", DateTime.Now);
                        command.Add(":CD_SKSISYA", sksisyaCd);
                        command.Add(":CD_KSNSYA", ksnsyaCd);
                        command.Add(":CD_SKSIKINO", sksikinoCd);
                        command.Add(":CD_KSNKINO", ksnkinoCd);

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
