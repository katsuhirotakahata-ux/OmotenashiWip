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
    /// SC9L20124_非通知追加確認画面のデータアクセスクラス
    /// </summary>
    class SC9L20124Repository : BaseRepository, ISC9L20124Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L20124Repository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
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
            sql.AppendLine("     , KJ_RIKUSIM");
            sql.AppendLine("     , KB_NOSYASYU");
            sql.AppendLine("     , CD_NOGYOTAI");
            sql.AppendLine("     , NO_NOSEIRI");
            sql.AppendLine("     , CD_GCAMERA");
            sql.AppendLine("  FROM TVWL225T");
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
        /// <param name="dto">TVWL208TテーブルDTO</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>処理結果</returns>
        public int CreateNonNotificationInfo(TVWL228TDTO dto, decimal rttCd)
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
                        ret = InsertTVWL208T(tx, dto);

                        // 来店通知を更新
                        ret = UpdateTVWL225T(tx, dto, rttCd);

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

        /// <summary>
        /// 非通知車両の登録情報重複チェックを行う
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="regNoRikusi">登録NO陸支名称</param>
        /// <param name="regNoSyasyu">登録NO車種コード</param>
        /// <param name="regNoGyotai">登録NO業態コード</param>
        /// <param name="regNoSeiri">登録NO整理番号</param>
        /// <returns>チェック結果</returns>
        public bool GetNonNotificationInfo(string kaisyaCd, string tenpoCd, string regNoRikusi, string regNoSyasyu, string regNoGyotai, string regNoSeiri)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT");
            sql.AppendLine("	 COUNT(*) AS COUNT");
            sql.AppendLine("FROM TVWL228T");
            sql.AppendLine("WHERE");
            sql.AppendLine("	CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("AND TRIM(KJ_RIKUSIM) = :KJ_RIKUSIM");
            sql.AppendLine("AND TRIM(KB_NOSYASYU) = :KB_NOSYASYU");
            sql.AppendLine("AND TRIM(CD_NOGYOTAI) = :CD_NOGYOTAI");
            sql.AppendLine("AND TRIM(NO_NOSEIRI) = :NO_NOSEIRI");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":KJ_RIKUSIM", regNoRikusi);
            command.Add(":KB_NOSYASYU", regNoSyasyu);
            command.Add(":CD_NOGYOTAI", regNoGyotai);
            command.Add(":NO_NOSEIRI", regNoSeiri);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);
            //重複チェックの結果
            bool result = true;

            //重複するレコードが1件以上存在する場合
            if (dt.Rows[0].Field<decimal>("COUNT") > 0)
            {
                result = false;
            }

            return result;
        }

        #endregion

        #region 非公開メソッド

        /// <summary>
        /// 来店通知_非通知車両を作成
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="dto">TVWL208TテーブルDTO</param>
        /// <returns>処理結果</returns>
        private int InsertTVWL208T(DbTransaction tx, TVWL228TDTO dto)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("INSERT ");
                sql.AppendLine("  INTO TVWL228T ( ");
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
                sql.AppendLine("     , SYSDATE ");
                sql.AppendLine("     , SYSDATE ");
                sql.AppendLine("     , :CD_SKSISYA ");
                sql.AppendLine("     , :CD_KSNSYA ");
                sql.AppendLine("     , :CD_SKSIKINO ");
                sql.AppendLine("     , :CD_KSNKINO ");
                sql.AppendLine(") ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HTSYARYO", dto.CdHtsyaryo);
                command.Add(":CD_KAISYA", dto.CdKaisya);
                command.Add(":CD_TENPO", dto.CdTenpo);
                command.Add(":KJ_RIKUSIM", dto.KjRikusim);
                command.Add(":KB_NOSYASYU", dto.KbNosyasyu);
                command.Add(":CD_NOGYOTAI", dto.CdNogyotai);
                command.Add(":NO_NOSEIRI", dto.NoNoseiri);
                command.Add(":CD_HTSYUBETU", dto.CdHtsyubetu);
                command.Add(":MJ_HTMEMO", dto.MjHtmemo);
                command.Add(":DT_HTTR", dto.DtHttr);
                command.Add(":KJ_HTTRMEI", dto.KjHttrmei);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 来店通知を更新
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="dto">TVWL208TテーブルDTO</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        private int UpdateTVWL225T(DbTransaction tx, TVWL228TDTO dto, decimal rttCd)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.Transaction = tx;

                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("UPDATE TVWL225T ");
                sql.AppendLine("   SET CD_UKEST = :CD_UKEST ");
                sql.AppendLine("     , CD_UKESYA = :CD_UKESYA ");
                sql.AppendLine("     , DT_KOSIN = SYSDATE ");
                sql.AppendLine("     , CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("     , CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine(" WHERE CD_RTT = :CD_RTT ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_UKEST", "50");
                command.Add(":CD_UKESYA", this.UserId.Split('@')[0]);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", rttCd);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        #endregion
    }
}
