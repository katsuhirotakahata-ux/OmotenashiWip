using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// ご用命入力補助マスタリポジトリ
    /// </summary>
    public class GoyomeiMasterRepository : BaseRepository, IGoyomeiMasterRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public GoyomeiMasterRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// ご用命入力補助マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ご用命入力補助マスタリスト</returns>
        public List<GoyomeiMasterDTO> GetGoyomeiMasterList(string cdKaisya, string cdTenpo)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("SELECT CD_GOYOMEI");
            sql.Append("     , MJ_TEXT");
            sql.Append("     , MJ_VALUE");
            sql.Append("  FROM TVWL220M ");
            sql.Append(" WHERE CD_KAISYA = :CD_KAISYA ");
            sql.Append("   AND CD_TENPO = :CD_TENPO ");
            sql.Append("   AND MJ_SIYOU = :MJ_SIYOU ");
            sql.Append(" ORDER BY CD_SORT ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":MJ_SIYOU", L0Constant.TVWL220MConst.MJ_SIYOU.Use);

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<GoyomeiMasterDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }
    }
}
