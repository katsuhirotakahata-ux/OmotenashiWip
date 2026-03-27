using Lexus.Omotenashi.BC9L09903.Repository;
using Lexus.Omotenashi.BC9L09903.Repository.DTO;
using Lexus.Omotenashi.BC9L09903DbAccess;
using Lexus.Omotenashi.BC9P10103;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Lexus.Omotenashi.Common.Constant.L1Constant.TVWL101TConst;


namespace Lexus.Omotenashi.BC9P10103DbAccess
{
    public partial class BC9P10103DbAccessContext : BaseDbAccessContext
    {
        private INoticeDeleteRepository _NoticeDelete = null;
        public INoticeDeleteRepository NoticeDelete
        {
            get { return _NoticeDelete ?? (_NoticeDelete = new NoticeDeleteRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.BC9L09903.Repository
{
    public class NoticeDeleteRepository : BC9P10103BaseRepository, INoticeDeleteRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public NoticeDeleteRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region 対象の通知コード取得
        /// <summary>
        /// 対象の通知コード取得
        /// </summary>
        /// <param name="days">経過日数</param>
        /// <returns></returns>
        public List<string> GetCdTuti(string days)
        {
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine("SELECT CD_TUTI ");
            sql.AppendLine("  FROM TVWL701T  ");
            sql.AppendLine(" WHERE DD_TUTITO < SYSDATE -  :DAYS");
            cmd.CommandText = sql.ToString();
            cmd.Add(":DAYS", days);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<string> list = new List<string>();

            foreach (DataRow dr in dt.Rows)
            {
                list.Add(dr["CD_TUTI"].ToString());
            }
            return list;
        }

        /// <summary>
        ///  通知情報テーブルデータを削除
        /// </summary>
        /// <param name="days">経過日数</param>
        public void DeleteTVWL701T(string days)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.Append("DELETE FROM TVWL701T ");
                sql.Append("WHERE DD_TUTITO < SYSDATE - :DAYS  ");

                command.CommandText = sql.ToString();

                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":DAYS", days);

                this.ExecuteNonQuery(command);
            }
        }

        /// <summary>
        ///  アカウント表示情報テーブルデータを削除
        /// </summary>
        public void DeleteTVWL704T()
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.Append("DELETE FROM TVWL704T T704 ");
                sql.Append("WHERE NOT EXISTS ( ");
                sql.Append("    SELECT 1 ");
                sql.Append("    FROM TVWL701T T701 ");
                sql.Append("    WHERE T704.CD_TUTI = T701.CD_TUTI ");
                sql.Append(") ");

                command.CommandText = sql.ToString();

                this.ExecuteNonQuery(command);
            }
        }

        /// <summary>
        ///  添付ファイル詳細テーブルデータを削除
        /// </summary>
        public void DeleteTVWL706T()
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sql = new StringBuilder();
                sql.Append("DELETE FROM TVWL706T T706 ");
                sql.Append("WHERE NOT EXISTS ( ");
                sql.Append("    SELECT 1 ");
                sql.Append("    FROM TVWL701T T701 ");
                sql.Append("    WHERE T701.CD_TUTI = T706.CD_TUTI ");
                sql.Append(") ");

                command.CommandText = sql.ToString();

                this.ExecuteNonQuery(command);
            }
        }

        #endregion

    }
}
