using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L1DbAccess.DTO;
using Lexus.Omotenashi.L1DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess
{
    class GetLastestUpdateRepository : BaseRepository, IGetLastestUpdateRepository
    {
        #region コンストラクタ
        public GetLastestUpdateRepository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// SMBの最新更新日を抽出します。
        /// </summary>
        /// <returns>最新更新日</returns>
        public LastestUpdateDTO GetLastestUpdate()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("select");
            sb.AppendLine(" CD_KAISYA");
            sb.AppendLine(",CD_TENPO");
            sb.AppendLine(",DT_LASTUPDATE_FROM");
            sb.AppendLine(",DT_LASTUPDATE_TO");
            sb.AppendLine(" from TVWL101M ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            // 検索結果が0件の場合は、nullを返す
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            LastestUpdateDTO lastestupdate = new LastestUpdateDTO();
            CommonUtil.SetDTOValueFromDataTable(lastestupdate, dt);

            return lastestupdate;
        }
        #endregion
    }
}
