using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.Entity;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// SC9L20124_非通知追加確認画面のデータアクセスクラス
    /// </summary>
    class SC9L20124Repository : BaseRepository, ISC9L20124Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="connection">DbConnection</param>
        public SC9L20124Repository(DbConnection connection)
            : base(connection)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// 来店通知情報を取得
        /// </summary>
        /// <returns>来店通知情報</returns>
        public DataTable GetNotifyVisitInfo(decimal notifyVisitId)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder(); 
            sql.AppendLine("SELECT CD_RTT");
            sql.AppendLine("     , CD_KAISYA");
            sql.AppendLine("     , CD_TENPO");
            sql.AppendLine("     , FG_TOHO");
            sql.AppendLine("     , DT_KENTI");
            sql.AppendLine("     , DT_UKETSIKE");
            sql.AppendLine("     , KJ_RIKUSIM");
            sql.AppendLine("     , KB_NOSYASYU");
            sql.AppendLine("     , CD_NOGYOTAI");
            sql.AppendLine("     , NO_NOSEIRI");
            sql.AppendLine("     , CD_GKAMERA");
            sql.AppendLine("     , KB_SYASYU");
            sql.AppendLine("     , KB_RTT");
            sql.AppendLine("     , CD_UKEST");
            sql.AppendLine("     , CD_UKESYA");
            sql.AppendLine("     , DT_SAKUSEI");
            sql.AppendLine("     , DT_KOSIN");
            sql.AppendLine("     , CD_SKSISYA");
            sql.AppendLine("     , CD_KSNSYA");
            sql.AppendLine("     , CD_SKSIKINO");
            sql.AppendLine("     , CD_KSNKINO");
            sql.AppendLine("  FROM TVWL201T");
            sql.AppendLine(" WHERE CD_RTT = :CD_RTT");

            command.CommandText = sql.ToString();
            
            // パラメータ構築
            command.Add(":CD_RTT", notifyVisitId);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 非通知種別情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>非通知種別情報</returns>
        public DataTable GetNonNotificationTypeInfo(string kaisyaCd, string tenpoCd)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT CD_KAISYA");
            sql.AppendLine("     , CD_TENPO");
            sql.AppendLine("     , CD_HTSYUBETU");
            sql.AppendLine("     , MJ_HTNM");
            sql.AppendLine("     , DT_SAKUSEI");
            sql.AppendLine("     , DT_KOSIN");
            sql.AppendLine("     , CD_SKSISYA");
            sql.AppendLine("     , CD_KSNSYA");
            sql.AppendLine("     , CD_SKSIKINO");
            sql.AppendLine("     , CD_KSNKINO");
            sql.AppendLine("  FROM TVWL202M");
            sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("   AND CD_TENPO = :CD_TENPO");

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
        /// 非通知車両IDを取得
        /// </summary>
        /// <returns>非通知車両ID</returns>
        public decimal GetHtsyaryoCd()
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT SEQ_CD_HTSYARYO.NEXTVAL AS CD_HTSYARYO ");
            sql.AppendLine("  FROM DUAL ");

            command.CommandText = sql.ToString();

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            decimal htsyaryoCd = 0;

            if (dt.Rows.Count > 0)
            {
                try
                {
                    htsyaryoCd = (decimal)dt.Rows[0]["CD_HTSYARYO"];
                }
                catch (Exception)
                {
                    htsyaryoCd = 0;
                }
            }

            return htsyaryoCd;
        }

        /// <summary>
        /// 非通知情報の登録
        /// </summary>
        /// <param name="entity">TVWL208TテーブルEntity</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>処理結果</returns>
        public int CreateNonNotificationInfo(TVWL208TEntity entity, decimal rttCd)
        {
            int ret;

            try
            {
                this.Connection.Open();
                using (DbTransaction tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        // 来店通知_非通知車両を作成
                        ret = InsertTVWL208T(tx, entity);

                        // 来店通知を更新
                        ret = UpdateTVWL201T(tx, entity, rttCd);

                        // コミット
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

        #endregion

        #region 非公開メソッド

        /// <summary>
        /// 来店通知_非通知車両を作成
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="entity">TVWL208TテーブルEntity</param>
        /// <returns>処理結果</returns>
        private int InsertTVWL208T(DbTransaction tx, TVWL208TEntity entity)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("INSERT ");
                sql.AppendLine("  INTO TVWL208T ( ");
                sql.AppendLine("       CD_HTSYARYO ");
                sql.AppendLine("     , CD_KAISYA ");
                sql.AppendLine("     , CD_TENPO ");
                sql.AppendLine("     , KJ_RIKUSIM ");
                sql.AppendLine("     , KB_NOSYASYU ");
                sql.AppendLine("     , CD_NOGYOTAI ");
                sql.AppendLine("     , NO_NOSEIRI ");
                sql.AppendLine("     , CD_HTSYUBETU ");
                sql.AppendLine("     , MJ_HTMEMO ");
                sql.AppendLine("     , DT_HTTR ");
                sql.AppendLine("     , KJ_HTTRMEI ");
                sql.AppendLine("     , DT_SAKUSEI ");
                sql.AppendLine("     , DT_KOSIN ");
                sql.AppendLine("     , CD_SKSISYA ");
                sql.AppendLine("     , CD_KSNSYA ");
                sql.AppendLine("     , CD_SKSIKINO ");
                sql.AppendLine("     , CD_KSNKINO ");
                sql.AppendLine(") ");
                sql.AppendLine("VALUES ( ");
                sql.AppendLine("       :CD_HTSYARYO ");
                sql.AppendLine("     , :CD_KAISYA ");
                sql.AppendLine("     , :CD_TENPO ");
                sql.AppendLine("     , :KJ_RIKUSIM ");
                sql.AppendLine("     , :KB_NOSYASYU ");
                sql.AppendLine("     , :CD_NOGYOTAI ");
                sql.AppendLine("     , :NO_NOSEIRI ");
                sql.AppendLine("     , :CD_HTSYUBETU ");
                sql.AppendLine("     , :MJ_HTMEMO ");
                sql.AppendLine("     , :DT_HTTR ");
                sql.AppendLine("     , :KJ_HTTRMEI ");
                sql.AppendLine("     , :DT_SAKUSEI ");
                sql.AppendLine("     , :DT_KOSIN ");
                sql.AppendLine("     , :CD_SKSISYA ");
                sql.AppendLine("     , :CD_KSNSYA ");
                sql.AppendLine("     , :CD_SKSIKINO ");
                sql.AppendLine("     , :CD_KSNKINO ");
                sql.AppendLine(") ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HTSYARYO", entity.CdHtsyaryo);
                command.Add(":CD_KAISYA", entity.CdKaisya);
                command.Add(":CD_TENPO", entity.CdTenpo);
                command.Add(":KJ_RIKUSIM", entity.KjRikusim);
                command.Add(":KB_NOSYASYU", entity.KbNosyasyu);
                command.Add(":CD_NOGYOTAI", entity.CdNogyotai);
                command.Add(":NO_NOSEIRI", entity.NoNoseiri);
                command.Add(":CD_HTSYUBETU", entity.CdHtsyubetu);
                command.Add(":MJ_HTMEMO", entity.MjHtmemo);
                command.Add(":DT_HTTR", entity.DtHttr);
                command.Add(":KJ_HTTRMEI", entity.KjHttrmei);
                command.Add(":DT_SAKUSEI", entity.DtSakusei);
                command.Add(":DT_KOSIN", entity.DtKosin);
                command.Add(":CD_SKSISYA", entity.CdSksisya);
                command.Add(":CD_KSNSYA", entity.CdKsnsya);
                command.Add(":CD_SKSIKINO", entity.CdSksikino);
                command.Add(":CD_KSNKINO", entity.CdKsnkino);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店通知を更新
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="entity">TVWL208TテーブルEntity</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        private int UpdateTVWL201T(DbTransaction tx, TVWL208TEntity entity, decimal rttCd)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("UPDATE TVWL201T ");
                sql.AppendLine("   SET CD_UKEST = :CD_UKEST ");
                sql.AppendLine("     , CD_UKESYA = :CD_UKESYA ");
                sql.AppendLine("     , DT_KOSIN = :DT_KOSIN ");
                sql.AppendLine("     , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("     , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine(" WHERE CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_UKEST", "5");
                command.Add(":CD_UKESYA", entity.CdKsnsya);
                command.Add(":DT_KOSIN", entity.DtKosin);
                command.Add(":CD_KSNSYA", entity.CdKsnsya);
                command.Add(":CD_KSNKINO", entity.CdKsnkino);
                command.Add(":CD_RTT", rttCd);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        #endregion
    }
}
