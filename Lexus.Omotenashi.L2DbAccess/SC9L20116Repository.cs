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
    /// SC9L20116_来店情報 受付詳細画面のデータアクセスクラス
    /// </summary>
    class SC9L20116Repository : BaseRepository, ISC9L20116Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L20116Repository(BaseDbAccessContext context)
            : base(context)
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
            sql.AppendLine("SELECT *");
            sql.AppendLine("  FROM TVWL225T");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("   AND CD_RTT = :CD_RTT");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", notifyVisitId);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 来店通知チップのステータスチェック
        /// </summary>
        /// <returns>true/false</returns>
        public bool CheckNotifyVisitInfo(decimal notifyVisitId)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT COUNT(*)");
            sql.AppendLine("  FROM TVWL225T");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine(" AND CD_RTT = :CD_RTT");
            sql.AppendLine(" AND CD_UKEST IN ('00','10','20')");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", notifyVisitId);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            bool res = true;
            if (dt.Rows[0][0].ToString() == "0")
            {
                res = false;
            }
            return res;
        }

        /// <summary>
        /// 来店目的情報を更新する
        /// </summary>
        /// <returns>true/false</returns>
        public void UpdateNotifyVisitInfo(decimal notifyVisitId, DateTime DtUketsike, string CdUkest, string CdUkesya)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("UPDATE TVWL225T");
            sql.AppendLine("SET");
            sql.AppendLine("  DT_UKETSIKE = :DT_UKETSIKE");
            sql.AppendLine("  , CD_UKEST = :CD_UKEST");
            sql.AppendLine("  , CD_UKESYA = :CD_UKESYA");
            sql.AppendLine("  , DT_KOSIN = :DT_KOSIN");
            sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
            sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
            sql.AppendLine("WHERE");
            sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("  AND CD_RTT = :CD_RTT");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", notifyVisitId);
            command.Add(":DT_UKETSIKE", DtUketsike);
            command.Add(":CD_UKEST", CdUkest);
            command.Add(":CD_UKESYA", CdUkesya);
            command.Add(":DT_KOSIN", DtUketsike);
            command.Add(":CD_KSNSYA", CdUkesya);
            command.Add(":CD_KSNKINO", ProgramId);

            // 実行
            this.ExecuteNonQuery(command);
        }

        #endregion

        
    }
}
