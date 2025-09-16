using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class HanbaitenCheckerRepository : BaseRepository, IHanbaitenCheckerRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public HanbaitenCheckerRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 販売店コードを取得
        /// </summary>
        /// <param name="hanbaitenCd"></param>
        /// <returns>販売店コード</returns>
        public string GetHanbaitenCd(string hanbaitenCd)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT CD_HANBAITEN");
            sql.AppendLine("FROM TVWL049M");
            sql.AppendLine("WHERE CD_HANBAITEN = :CD_HANBAITEN");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", hanbaitenCd);

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count == 1)
            {
                return dt.Rows[0].Field<string>(0);
            }

            return string.Empty;
        }
    }
}
